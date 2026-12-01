using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    internal enum PracticePairedClockProfile { FastSamples, RepeatedSample, RepeatedAndPaused, Cadence40Milliseconds, Difficulty3Cadence, Difficulty1Cadence, Difficulty2Cadence }

    // Separate original1422/independent1423/archive1424R2/fresh1425 contract.
    // Clock samples and pause words are supplied,not a natural application loop.
    internal sealed class PracticePairedClock
    {
        internal const int MaximumFrames=256;
        internal int FrameLimit {get{return (Profile==PracticePairedClockProfile.Cadence40Milliseconds||Profile==PracticePairedClockProfile.Difficulty3Cadence||Profile==PracticePairedClockProfile.Difficulty1Cadence||Profile==PracticePairedClockProfile.Difficulty2Cadence)?1024:MaximumFrames;}}
        readonly PracticePairedIntent initial;
        readonly PracticePairedClockOwner owner;
        readonly PracticeAiSharedBacking backing;
        readonly PracticeAiRouteGrid first,second;
        readonly PracticeFleetBatchState batch;
        readonly byte[] scratch;
        readonly PracticePairedFleetState fleet16,fleet17;
        internal PracticeInitializedStartup Startup { get; private set; }
        internal PracticeGeneratedReinforcements World { get { return Startup.World; } }
        internal PracticePairedClockProfile Profile { get; private set; }
        internal PracticeIntentTerrainProfile TerrainProfile { get; private set; }
        internal OriginalFrameClock BeforeClock { get; private set; }
        internal OriginalFrameClock BodyClock { get; private set; }
        internal OriginalFrameClock Clock { get; private set; }
        internal int WorldFrames { get; private set; }
        internal int ActivePolls { get; private set; }
        internal short PauseWord { get; private set; }
        internal bool TerrainApplied { get; private set; }
        internal uint Sample { get; private set; }
        internal uint PhaseBefore { get; private set; }
        internal uint PhaseCounter { get; private set; }
        internal uint CallerScratch { get; private set; }
        internal int RouteUiRequests { get; private set; }
        internal int SelectedWaypoint { get; private set; }
        internal bool HeaderCalled { get; private set; }
        internal bool DriverCalled { get; private set; }
        internal bool IsReleased { get { return Startup.IsReleased; } }
        internal bool CanStep { get { return !IsReleased; } }
        internal int RecordIndex { get { return (TerrainApplied?1:0)+WorldFrames+(IsReleased?1:0); } }
        internal int Cursor { get { return batch==null?0:batch.Schedule.BatchStart; } }
        internal uint CompletedCycles { get { return batch==null?0:batch.Schedule.CompletedCycles; } }
        internal Point? Obstacle { get { if(TerrainProfile==PracticeIntentTerrainProfile.Clear)return null;var p=initial.Fleet(16).Position;return new Point(p.X,p.Y+(Startup.StartupSeed==731?-10:10)); } }

        internal static void ValidateProfile(PracticePairedClockProfile profile)
        {if(profile!=PracticePairedClockProfile.FastSamples&&profile!=PracticePairedClockProfile.RepeatedSample&&profile!=PracticePairedClockProfile.RepeatedAndPaused)throw new NotSupportedException("Only the three compared clock profiles are admitted.");}
        internal static uint SampleAt(PracticePairedClockProfile profile,int frame)
        {
            ValidateProfile(profile);if(frame<1||frame>MaximumFrames)throw new ArgumentOutOfRangeException("frame");
            return (uint)(12345+((profile!=PracticePairedClockProfile.FastSamples&&frame==65)?63:frame-1)*1000);
        }
        internal static short PauseAt(PracticePairedClockProfile profile,int frame)
        {ValidateProfile(profile);if(frame<1||frame>MaximumFrames)throw new ArgumentOutOfRangeException("frame");return(short)(profile==PracticePairedClockProfile.RepeatedAndPaused&&frame>=65&&frame<=67?-32768:0);}
        internal static int ActiveAt(PracticePairedClockProfile profile,int frame)
        {ValidateProfile(profile);if(frame<0||frame>MaximumFrames)throw new ArgumentOutOfRangeException("frame");return frame-(profile==PracticePairedClockProfile.RepeatedAndPaused?Math.Min(3,Math.Max(0,frame-64)):0);}

        // Original1440/independent1441/archive1442/fresh1443. Separate admission;
        // old Create/SampleAt/PauseAt/ActiveAt retain their256-frame contract.
        internal static uint CadenceSampleAt(int frame)
        {if(frame<1||frame>1024)throw new ArgumentOutOfRangeException("frame");return(uint)(12345+(frame-1)*40);}
        internal static uint SourceSampleAt(PracticePairedClockProfile profile,int frame)
        {return (profile==PracticePairedClockProfile.Cadence40Milliseconds||profile==PracticePairedClockProfile.Difficulty3Cadence||profile==PracticePairedClockProfile.Difficulty1Cadence||profile==PracticePairedClockProfile.Difficulty2Cadence)?CadenceSampleAt(frame):SampleAt(profile,frame);}
        internal static short SourcePauseAt(PracticePairedClockProfile profile,int frame)
        {if(profile==PracticePairedClockProfile.Cadence40Milliseconds||profile==PracticePairedClockProfile.Difficulty3Cadence||profile==PracticePairedClockProfile.Difficulty1Cadence||profile==PracticePairedClockProfile.Difficulty2Cadence){CadenceSampleAt(frame);return 0;}return PauseAt(profile,frame);}
        internal static int SourceActiveAt(PracticePairedClockProfile profile,int frame)
        {if(profile==PracticePairedClockProfile.Cadence40Milliseconds||profile==PracticePairedClockProfile.Difficulty3Cadence||profile==PracticePairedClockProfile.Difficulty1Cadence||profile==PracticePairedClockProfile.Difficulty2Cadence){if(frame<0||frame>1024)throw new ArgumentOutOfRangeException("frame");return frame;}return ActiveAt(profile,frame);}
        internal static PracticePairedClock CreateCadence(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,
            uint seed,PracticeIntentTerrainProfile terrain)
        {
            if(terrain!=PracticeIntentTerrainProfile.Clear&&terrain!=PracticeIntentTerrainProfile.SingleCopiedObstacle)throw new NotSupportedException("Only compared cadence clear/copied terrain is admitted.");
            return Initial(PracticePairedIntent.Create(tables,programs,map,presets,seed,32),new PracticePairedClockOwner(programs),terrain,PracticePairedClockProfile.Cadence40Milliseconds);
        }
        // Separate rawdifficulty3 capture;the old256 andraw0 factories retain
        // their admissions. Copied weights are4000/1250/5000 after source init.
        internal static PracticePairedClock CreateDifficultyCadence(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,
            uint seed,PracticeIntentTerrainProfile terrain,int rawDifficulty)
        {
            if(rawDifficulty!=3||terrain!=PracticeIntentTerrainProfile.Clear&&terrain!=PracticeIntentTerrainProfile.SingleCopiedObstacle)
                throw new NotSupportedException("Only compared rawdifficulty3 clear/copied terrain is admitted here.");
            return Initial(PracticePairedIntent.CreateDifficultyFixture(tables,programs,map,presets,seed,3),new PracticePairedClockOwner(programs),terrain,PracticePairedClockProfile.Difficulty3Cadence);
        }
        internal static PracticePairedClock CreateIntermediateDifficultyCadence(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,PracticeIntentTerrainProfile terrain,int rawDifficulty)
        {
            if((rawDifficulty!=1&&rawDifficulty!=2)||(terrain!=PracticeIntentTerrainProfile.Clear&&terrain!=PracticeIntentTerrainProfile.SingleCopiedObstacle))throw new NotSupportedException("Only compared raw difficulty 1/2 clear/copied terrain is admitted here.");
            return Initial(PracticePairedIntent.CreateIntermediateDifficultyFixture(tables,programs,map,presets,seed,rawDifficulty),new PracticePairedClockOwner(programs),terrain,rawDifficulty==1?PracticePairedClockProfile.Difficulty1Cadence:PracticePairedClockProfile.Difficulty2Cadence);
        }        internal static PracticePairedClock Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,
            uint seed,PracticeIntentTerrainProfile terrain,PracticePairedClockProfile profile)
        {
            ValidateProfile(profile);if(terrain!=PracticeIntentTerrainProfile.Clear&&terrain!=PracticeIntentTerrainProfile.SingleCopiedObstacle)throw new NotSupportedException("Only compared clear/copied-obstacle terrain is admitted.");
            return Initial(PracticePairedIntent.Create(tables,programs,map,presets,seed,32),new PracticePairedClockOwner(programs),terrain,profile);
        }
        static PracticePairedClock Initial(PracticePairedIntent initial,PracticePairedClockOwner owner,PracticeIntentTerrainProfile terrain,PracticePairedClockProfile profile)
        {
            var rows=initial.Startup.CopyHeapRows();var a=new byte[4096];var b=new byte[4096];Array.Copy(rows,16*4096,a,0,4096);Array.Copy(rows,17*4096,b,0,4096);
            var clock=new OriginalFrameClock(12265,12305,12345,40);
            return new PracticePairedClock(initial,owner,initial.Startup,null,null,new PracticeAiRouteGrid(16,a),new PracticeAiRouteGrid(17,b),null,
                terrain,profile,false,0,0,clock,clock,clock,12345,31,31,4,0,false,false,0x13579bdf,0);
        }
        PracticePairedClock(PracticePairedIntent initial,PracticePairedClockOwner owner,PracticeInitializedStartup startup,
            PracticeAiSharedBacking backing,PracticeFleetBatchState batch,PracticeAiRouteGrid first,PracticeAiRouteGrid second,byte[] scratch,
            PracticeIntentTerrainProfile terrain,PracticePairedClockProfile profile,bool applied,int frames,int active,
            OriginalFrameClock before,OriginalFrameClock body,OriginalFrameClock after,uint sample,uint phaseBefore,uint phaseAfter,
            int selected,int ui,bool header,bool driver,uint caller,short pause)
        {
            this.initial=initial;this.owner=owner;Startup=startup;this.backing=backing;this.batch=batch;this.first=first;this.second=second;this.scratch=scratch;
            TerrainProfile=terrain;Profile=profile;TerrainApplied=applied;WorldFrames=frames;ActivePolls=active;
            BeforeClock=before;BodyClock=body;Clock=after;Sample=sample;PhaseBefore=phaseBefore;PhaseCounter=phaseAfter;
            SelectedWaypoint=selected;RouteUiRequests=ui;HeaderCalled=header;DriverCalled=driver;CallerScratch=caller;PauseWord=pause;
            var fleets=World.CopyFleetPool();var records=World.CopyRuntimePool();fleet16=new PracticePairedFleetState(16,fleets,records);fleet17=new PracticePairedFleetState(17,fleets,records);
        }
        internal PracticePairedFleetState Fleet(int slot) {if(slot==16)return fleet16;if(slot==17)return fleet17;throw new ArgumentOutOfRangeException("slot");}
        internal PracticeAiRouteGrid CopyGrid(int slot) {var g=slot==16?first:slot==17?second:null;if(g==null)throw new ArgumentOutOfRangeException("slot");return new PracticeAiRouteGrid(slot,g.CopyCells());}
        internal byte[] CopyCandidateScratch() {return scratch==null?initial.CopyCandidateScratch():(byte[])scratch.Clone();}
        internal byte[] CopySharedTail() {if(backing==null)return initial.CopySharedTail();var bytes=backing.CopyRegion();var tail=new byte[560];Array.Copy(bytes,78000,tail,0,560);return tail;}
        internal byte[] CopyOrders() {return initial.CopyOrders();}
        internal PracticePairedClock Reset() {return Initial(initial.Reset(),owner,TerrainProfile,Profile);}

        internal PracticePairedClock Step()
        {
            if(IsReleased)throw new InvalidOperationException("Clocked study released;reset the applied copy.");
            if(!TerrainApplied)
            {
                var terrain=new byte[246000];if(Obstacle.HasValue){BitConverter.GetBytes(1).CopyTo(terrain,0);BitConverter.GetBytes((short)Obstacle.Value.X).CopyTo(terrain,12);BitConverter.GetBytes((short)Obstacle.Value.Y).CopyTo(terrain,14);}
                var startup=Startup.AdoptPairedArrivalWorld(World.WithNavigationTerrain(terrain),first,second,11,false);
                return new PracticePairedClock(initial,owner,startup,null,null,first,second,null,TerrainProfile,Profile,true,0,0,Clock,Clock,Clock,12345,31,31,4,0,false,false,0x13579bdf,0);
            }
            if(WorldFrames==FrameLimit)
            {
                var startup=Startup.AdoptPairedArrivalWorld(World.PrepareDriverFrame(World.Clock),first,second,6,true);
                return new PracticePairedClock(initial,owner,startup,backing,batch,first,second,scratch,TerrainProfile,Profile,true,WorldFrames,ActivePolls,
                    Clock,Clock,Clock,0,PhaseCounter,PhaseCounter,SelectedWaypoint,0,false,false,0x13579bdf,0);
            }
            int frame=WorldFrames+1;uint sample=SourceSampleAt(Profile,frame);short pause=SourcePauseAt(Profile,frame);
            var body=Clock.BeginFrame(sample,0);uint phase=new OriginalPracticePhase(PhaseCounter).Advance(pause).Value;
            var shared=backing;if(shared==null){var bytes=new byte[78560];World.CopyRuntimePool().CopyTo(bytes,0);initial.CopySharedTail().CopyTo(bytes,78000);shared=new PracticeAiSharedBacking(bytes);}
            var fleets=World.CopyFleetPool();var a=first;var b=second;var nextBatch=batch;var candidate=CopyCandidateScratch();
            uint random=World.RandomState,caller=0x13579bdf;int selected=SelectedWaypoint,ui=0,active=ActivePolls;
            if(pause==0)
            {
                var visit=owner.Advance(World.CopyShipPool(),fleets,World.CopyTerrainPool(),shared,a,b,candidate,phase,
                    unchecked((int)body.GameMilliseconds),random,selected,frame,Profile);
                fleets=visit.CopyFleetPool();shared=visit.Backing;a=visit.FirstGrid;b=visit.SecondGrid;candidate=visit.CopyCandidateScratch();random=visit.Random;selected=visit.SelectedWaypoint;ui=visit.UiRequests;
                var moved=new PracticeFleetBatchState(new PracticeMovementState(fleets,World.CopyTerrainPool(),shared.CopyMovementAuxiliary(),14,selected),
                    batch==null?new PracticeFleetScheduler(0,0):batch.Schedule,new byte[61500]).AdvanceNormalPoll();
                fleets=moved.State.Movement.CopyFleetPool();shared=shared.WithMovementAuxiliary(moved.State.Movement.CopyAuxiliary());nextBatch=moved.State;active++;
                caller=ui!=0?0x41d98cu:(phase&31)==0?1u:0u;
            }
            // Completion is LAST,including paused frames;AI seesbody.Game and
            // the prior delta. Do not substitute thisafter.Game into theowner.
            var after=body.CompleteFrame();var world=World.WithIntentResult(fleets,shared.CopyTaskPool(),random,after.GameMilliseconds);
            return new PracticePairedClock(initial,owner,Startup.AdoptPairedArrivalWorld(world,a,b,10,false),shared,nextBatch,a,b,candidate,
                TerrainProfile,Profile,true,frame,active,Clock,body,after,sample,PhaseCounter,phase,selected,ui,true,pause==0,caller,pause);
        }

        static void WriteClock(BinaryWriter writer,OriginalFrameClock clock)
        {writer.Write(clock.PreviousMilliseconds);writer.Write(clock.CurrentMilliseconds);writer.Write(clock.GameMilliseconds);writer.Write(clock.DeltaMilliseconds);}
        internal void WriteOriginalPacket(BinaryWriter writer)
        {
            writer.Write(RecordIndex);writer.Write(IsReleased?6:WorldFrames!=0?10:TerrainApplied?11:9);
            // PC142201's legacy diagnostic RNGslot isCURRENT,asdocumented in
            // the sealed original corpus. World.WriteOriginalSnapshot also
            // records the actual current RNG;this isnot anoriginal gamefield.
            Startup.WriteOriginalPacket(writer,World.RandomState);
            writer.Write(PhaseBefore);writer.Write(PhaseCounter);writer.Write((int)PauseWord);writer.Write(DriverCalled?1u:0u);writer.Write(CallerScratch);
            writer.Write((uint)RouteUiRequests);writer.Write(0u);writer.Write(CopyOrders());writer.Write(CopyCandidateScratch());writer.Write(CopySharedTail());
            writer.Write(SelectedWaypoint);writer.Write(1);writer.Write(2);writer.Write(0);
            writer.Write(Cursor);writer.Write(CompletedCycles);writer.Write(37);writer.Write(0u);writer.Write(ActivePolls);writer.Write(Clock.DeltaMilliseconds);writer.Write(World.CopyTerrainPool());
            writer.Write((int)Profile);writer.Write(WorldFrames);writer.Write(ActivePolls);writer.Write(Sample);
            WriteClock(writer,BeforeClock);WriteClock(writer,BodyClock);WriteClock(writer,Clock);writer.Write(HeaderCalled?1u:0u);writer.Write(HeaderCalled?1u:0u);
        }
    }
}
