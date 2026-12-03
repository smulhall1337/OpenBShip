using System;
using System.IO;
using System.Drawing;
namespace FleetLab
{
    // Original1972 controlled final-pair composition;separate422-frame
    // Reset0 queues and timed/primary/effect order. Existing request-only factories stay unchanged.
    internal sealed partial class PracticeContinuingSalvoState
    {
        internal const int MaximumFrames=422;
        // Recorded4FB3D8 view context, distinct from Startup.SourceMode (4E3868 game state).
        internal const int ComparedViewContext=5;
        // Original2026 / independent2027 / fresh2029: original4141A0 context5 cache is separate
        // from the existing packet layout. Visits are a modern diagnostic.
        internal bool IncludesSelectionCache{get;private set;}
        internal int SelectedRecordCache{get;private set;}
        internal int SelectedCacheVisits{get;private set;}

        PracticePairedClock basis;PracticeContinuingSalvoVisit owner;PracticeAiSharedBacking backing;PracticeFleetScheduler schedule;
        PracticeAiRouteGrid first,second;byte[] scratch,orders;
        internal PracticeInitializedStartup Startup{get;private set;}internal PracticeGeneratedReinforcements World{get{return Startup.World;}}
        internal OriginalFrameClock BeforeClock{get;private set;}internal OriginalFrameClock BodyClock{get;private set;}internal OriginalFrameClock Clock{get;private set;}
        internal bool Prepared{get;private set;}internal int WorldFrames{get;private set;}internal uint PhaseBefore{get;private set;}internal uint PhaseCounter{get;private set;}
        internal uint Sample{get;private set;}internal uint Caller{get;private set;}internal int SelectedWaypoint{get;private set;}internal int UiRequests{get;private set;}internal bool HeaderCalled{get;private set;}
        internal int Level{get{return Startup.Difficulty;}}internal uint Seed{get{return Startup.StartupSeed;}}internal bool IsReleased{get{return Startup.IsReleased;}}internal bool CanStep{get{return !IsReleased;}}
        internal int RecordIndex{get{return (Prepared?1:0)+WorldFrames+(IsReleased?1:0);}}
        internal static PracticeContinuingSalvoState Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,int level){return Create(tables,programs,map,presets,seed,level,false);}
        internal static PracticeContinuingSalvoState Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,int level,bool includePostVisibility){return Create(tables,programs,map,presets,seed,level,includePostVisibility,false);}
        internal static PracticeContinuingSalvoState Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,int level,bool includePostVisibility,bool includeSelectionCache)
        {
            if(includeSelectionCache&&!includePostVisibility)throw new NotSupportedException("The compared cache coupling requires the post-visibility profile.");
            if(level!=3)throw new NotSupportedException("The request composition admits only compared raw difficulty3.");
            var b=level==0?PracticePairedClock.CreateCadence(tables,programs,map,presets,seed,PracticeIntentTerrainProfile.Clear):level==3?PracticePairedClock.CreateDifficultyCadence(tables,programs,map,presets,seed,PracticeIntentTerrainProfile.Clear,3):PracticePairedClock.CreateIntermediateDifficultyCadence(tables,programs,map,presets,seed,PracticeIntentTerrainProfile.Clear,level);
            var state=new PracticeContinuingSalvoState{IncludesSelectionCache=includeSelectionCache,basis=b,owner=new PracticeContinuingSalvoVisit(programs),Startup=b.Startup,first=b.CopyGrid(16),second=b.CopyGrid(17),scratch=b.CopyCandidateScratch(),orders=b.CopyOrders(),schedule=new PracticeFleetScheduler(0,0),BeforeClock=b.Clock,BodyClock=b.Clock,Clock=b.Clock,PhaseBefore=31,PhaseCounter=31,Sample=12345,Caller=0x13579bdf,SelectedWaypoint=4};state.InitializeBundle(programs,includePostVisibility);return state;
        }
        internal PracticeContinuingSalvoState Reset()
        {var n=(PracticeContinuingSalvoState)MemberwiseClone();n.Startup=basis.Startup;n.backing=null;n.first=basis.CopyGrid(16);n.second=basis.CopyGrid(17);n.scratch=basis.CopyCandidateScratch();n.orders=basis.CopyOrders();n.schedule=new PracticeFleetScheduler(0,0);n.Prepared=false;n.WorldFrames=0;n.BeforeClock=n.BodyClock=n.Clock=basis.Clock;n.PhaseBefore=n.PhaseCounter=31;n.Sample=12345;n.Caller=0x13579bdf;n.SelectedWaypoint=4;n.UiRequests=0;n.HeaderCalled=false;n.SelectedRecordCache=0;n.SelectedCacheVisits=0;n.ResetBundle();return n;}
        internal byte[] CopyCandidateScratch(){return(byte[])scratch.Clone();}internal byte[] CopyOrders(){return(byte[])orders.Clone();}internal byte[] CopySharedTail(){return basis.CopySharedTail();}
        internal PracticePairedFleetState Fleet(int actor){if(actor!=16&&actor!=17)throw new ArgumentOutOfRangeException("actor");return new PracticePairedFleetState(actor,World.CopyFleetPool(),World.CopyRuntimePool());}
        internal int MemberValue(int actor,int member,int offset)
        {if((actor!=16&&actor!=17)||member<0||member>=6||(offset!=212&&offset!=236&&offset!=260))throw new ArgumentOutOfRangeException("member field");return BitConverter.ToInt32(World.CopyRuntimePool(),actor*312+offset+member*4);}
        internal PracticeContinuingSalvoState Step()
        {
            if(IsReleased)throw new InvalidOperationException("Visible prefix released;reset the applied copy.");var n=(PracticeContinuingSalvoState)MemberwiseClone();n.UiRequests=0;
            if(!Prepared)
            {
                var fleets=World.CopyFleetPool();var original=World.CopyExistingFleetPool();int target=15*492,actor=16*492;
                if(BitConverter.ToInt32(original,target)!=1||BitConverter.ToInt16(original,target+6)!=0||original[actor+464]==0||original[actor+465]==0||original[actor+466]==0)throw new NotSupportedException("Original human target15 and positive F16 sensor ranges required.");
                BitConverter.GetBytes(1).CopyTo(fleets,target);BitConverter.GetBytes((short)(BitConverter.ToInt16(fleets,actor+12)+10)).CopyTo(fleets,target+12);Array.Copy(fleets,actor+14,fleets,target+14,2);Array.Copy(original,actor+464,fleets,actor+464,3);
                n.Startup=Startup.AdoptPairedArrivalWorld(World.WithPreparedMemberResult(World.CopyShipPool(),fleets,World.CopyRuntimePool(),World.RandomState,World.Clock),first,second,11,false);n.Prepared=true;return n;
            }
            if(WorldFrames==MaximumFrames)
            {n.Startup=Startup.AdoptPairedArrivalWorld(World.PrepareDriverFrame(World.Clock),first,second,6,true);n.BeforeClock=n.BodyClock=n.Clock=Clock;n.PhaseBefore=n.PhaseCounter=PhaseCounter;n.Sample=0;n.HeaderCalled=false;n.Caller=0x13579bdf;return n;}
            int frame=WorldFrames+1;uint sample=PracticePairedClock.CadenceSampleAt(frame);var body=Clock.BeginFrame(sample,0);uint phase=PhaseCounter+1;
            var shared=backing;if(shared==null){var bytes=new byte[78560];World.CopyRuntimePool().CopyTo(bytes,0);basis.CopySharedTail().CopyTo(bytes,78000);shared=new PracticeAiSharedBacking(bytes);}
            var visit=(frame<=65||frame==97||frame==129||frame==161||frame==193||frame==225||frame==257||frame==289||frame==321||frame==353||frame==385||frame==417)?owner.Advance(World.CopyShipPool(),World.CopyFleetPool(),World.CopyTerrainPool(),shared,scratch,phase,unchecked((int)body.GameMilliseconds),World.RandomState,SelectedWaypoint,frame,Level,orders):FutureOwner(shared,phase,frame);
            var moved=new PracticeFleetBatchState(new PracticeMovementState(visit.Fleets,World.CopyTerrainPool(),visit.Backing.CopyMovementAuxiliary(),14,visit.Selected),schedule,new byte[61500]).AdvanceNormalPoll();
            shared=visit.Backing.WithMovementAuxiliary(moved.State.Movement.CopyAuxiliary());var after=body.CompleteFrame();var run=bundle.Advance(visit.Ships,moved.State.Movement.CopyFleetPool(),visit.Orders,secondaryOrders,timed,effects,lastTarget,phase,body.GameMilliseconds,body.DeltaMilliseconds,visit.Random,scores,RawSelector);var world=World.WithPreparedMemberResult(run.Ships,run.Fleets,shared.CopyTaskPool(),run.Random,after.GameMilliseconds);
            var participants=Startup.CopyParticipants();Array.Copy(run.Scores,0,participants,16,160);var paired=Startup.AdoptPairedArrivalWorld(world,first,second,10,false);n.Startup=paired.AdoptIntentWorld(world,10,false,participants).WithComparedUiRefreshRequests(run.UiRequests);n.backing=shared;n.schedule=moved.State.Schedule;n.scratch=visit.Scratch;n.orders=run.Primary;n.AdoptBundle(run);if(IncludesSelectionCache){n.SelectedRecordCache=PracticeSelectedRecordCache.NextValue(run.Fleets,n.Startup.SelectedFleet,ComparedViewContext);n.SelectedCacheVisits=SelectedCacheVisits+1;}n.WorldFrames=frame;n.BeforeClock=Clock;n.BodyClock=body;n.Clock=after;n.PhaseBefore=PhaseCounter;n.PhaseCounter=phase;n.Sample=sample;n.SelectedWaypoint=visit.Selected;n.UiRequests=visit.Ui;n.HeaderCalled=true;n.Caller=visit.Ui!=0?0x41d98cu:(phase&31)==0?1u:0u;return n;
        }
        static void WriteClock(BinaryWriter w,OriginalFrameClock c){w.Write(c.PreviousMilliseconds);w.Write(c.CurrentMilliseconds);w.Write(c.GameMilliseconds);w.Write(c.DeltaMilliseconds);}
        internal void WriteOriginalPacket(BinaryWriter w)
        {
            w.Write(RecordIndex);w.Write(IsReleased?6:WorldFrames!=0?10:Prepared?11:9);Startup.WriteOriginalPacket(w,World.RandomState);
            w.Write(PhaseBefore);w.Write(PhaseCounter);w.Write(0);w.Write(HeaderCalled?1u:0u);w.Write(Caller);w.Write((uint)UiRequests);w.Write(0u);w.Write(CopyOrders());w.Write(scratch);w.Write(CopySharedTail());w.Write(SelectedWaypoint);w.Write(1);w.Write(2);w.Write(0);
            w.Write(schedule.BatchStart);w.Write(schedule.CompletedCycles);w.Write(RawSelector);w.Write(0u);w.Write(WorldFrames);w.Write(Clock.DeltaMilliseconds);w.Write(World.CopyTerrainPool());
            w.Write(7+Level);w.Write(WorldFrames);w.Write(WorldFrames);w.Write(Sample);WriteClock(w,BeforeClock);WriteClock(w,BodyClock);WriteClock(w,Clock);w.Write(HeaderCalled?1u:0u);w.Write(HeaderCalled?1u:0u);w.Write(timed);w.Write(secondaryOrders);w.Write(effects);w.Write(lastTarget);w.Write(5u);w.Write(1000u);w.Write(0);w.Write(0u);w.Write(scores);w.Write(UiTotal);w.Write(0u);
        }
    }
}
