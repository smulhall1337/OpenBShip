using System;using System.IO;using System.Drawing;
namespace FleetLab
{
    public enum PracticeInitializedMotionAiMode{FrozenAfterWaypoint,InterleavedOwner}
    // Original1290R2/1301, independent1291/1302R3, fresh1293/1304. Frozen
    // mode stops AI after the waypoint; the optional closed owner mode keeps
    // source visits running. Both use a supplied clock and bounded world.
    public sealed class PracticeInitializedMotion
    {
        public const int MaximumPolls=128;
        readonly PracticeInitializedIntent intent;
        readonly PracticeFleetBatchState batch;
        readonly PracticeAiSharedBacking backing;
        readonly PracticeInitializedStartup startup;
        readonly PracticeIntentPreparationRules rules;readonly PracticeOwnerVisibilityRules visibility;
        readonly byte[] scratch;readonly uint phaseBefore,phaseAfter,caller;readonly bool driver;
        public PracticeInitializedMotionAiMode AiMode{get;private set;}
        public PracticeInitializedStartup Startup{get{return startup??intent.Startup;}}
        public PracticeGeneratedReinforcements World{get{return Startup.World;}}
        public uint FirstPhase{get{return intent.FirstPhase;}}
        public int MotionPolls{get;private set;}
        public int RecordIndex{get{return intent.RecordIndex+MotionPolls+(IsReleased?1:0);}}
        public int IntentVisits{get{return intent.RecordIndex;}}
        public bool IsReleased{get{return Startup.IsReleased;}}
        public bool CanStep{get{return!IsReleased;}}
        public bool HasWaypoint{get{return intent.RecordIndex==6;}}
        public int Cursor{get{return batch==null?0:batch.Schedule.BatchStart;}}
        public uint CompletedCycles{get{return batch==null?0:batch.Schedule.CompletedCycles;}}
        public int SelectedFlag{get{return 37;}}
        public int SelectedWaypoint{get{return intent.SelectedWaypoint;}}
        public Point Destination{get{return intent.Destination;}}
        public Point FleetPosition{get{var f=World.CopyFleetPool();return new Point(BitConverter.ToInt16(f,16*492+12),BitConverter.ToInt16(f,16*492+14));}}
        public Point InitialPosition{get{return intent.FleetPosition;}}
        public int TaskKind{get{return BitConverter.ToInt32(World.CopyRuntimePool(),16*312);}}
        public int Goal{get{return BitConverter.ToInt32(World.CopyRuntimePool(),16*312+200);}}
        public int Deadline{get{return intent.Deadline;}}
        public uint PhaseCounter{get{return startup==null?intent.PhaseCounter:phaseAfter;}}
        public uint PhaseBefore{get{return startup==null?intent.PhaseBefore:phaseBefore;}}
        public bool DriverCalled{get{return startup==null?intent.DriverCalled:driver;}}
        public uint CallerScratch{get{return startup==null?intent.CallerScratch:caller;}}
        public int MovingOwnerVisits{get{return AiMode==PracticeInitializedMotionAiMode.InterleavedOwner?MotionPolls/32:0;}}
        public static PracticeInitializedMotion Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,uint firstPhase)
        {return Create(tables,programs,map,presets,seed,firstPhase,PracticeInitializedMotionAiMode.FrozenAfterWaypoint);}
        public static PracticeInitializedMotion Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,uint firstPhase,PracticeInitializedMotionAiMode mode)
        {
            if(mode<PracticeInitializedMotionAiMode.FrozenAfterWaypoint||mode>PracticeInitializedMotionAiMode.InterleavedOwner)throw new NotSupportedException("Only the compared frozen and interleaved-owner movement modes are supported.");
            var intent=PracticeInitializedIntent.Create(tables,programs,map,presets,seed,PracticeIntentAdmissionProfile.AdmittedOwner,firstPhase,false);
            return new PracticeInitializedMotion(intent,null,null,null,0,mode,mode==PracticeInitializedMotionAiMode.InterleavedOwner?new PracticeIntentPreparationRules(programs):null,mode==PracticeInitializedMotionAiMode.InterleavedOwner?PracticeOwnerVisibilityRules.Load(programs):null);
        }
        PracticeInitializedMotion(PracticeInitializedIntent intent,PracticeInitializedStartup startup,PracticeFleetBatchState batch,PracticeAiSharedBacking backing,int polls,PracticeInitializedMotionAiMode mode,PracticeIntentPreparationRules rules,PracticeOwnerVisibilityRules visibility,byte[] scratch=null,uint before=192,uint after=192,uint caller=0x13579bdf,bool driver=false)
        {this.intent=intent;this.startup=startup;this.batch=batch;this.backing=backing;MotionPolls=polls;AiMode=mode;this.rules=rules;this.visibility=visibility;this.scratch=scratch;phaseBefore=before;phaseAfter=after;this.caller=caller;this.driver=driver;}
        public PracticeInitializedMotion Reset(){return new PracticeInitializedMotion(intent.Reset(),null,null,null,0,AiMode,rules,visibility);}
        public PracticeInitializedMotion Step()
        {
            if(IsReleased)throw new InvalidOperationException("Movement study heap released; reset the applied copy.");
            if(intent.RecordIndex<6)return new PracticeInitializedMotion(intent.Step(),null,null,null,0,AiMode,rules,visibility);
            if(MotionPolls==MaximumPolls)return new PracticeInitializedMotion(intent,Startup.AdoptIntentWorld(World.PrepareDriverFrame(World.Clock),6,true,Startup.CopyParticipants()),batch,backing,MotionPolls,AiMode,rules,visibility,scratch,PhaseCounter,PhaseCounter);
            var shared=backing;
            var current=batch;
            if(current==null)
            {
                var bytes=new byte[PracticeAiSharedBacking.RegionBytes];World.CopyRuntimePool().CopyTo(bytes,0);intent.CopySharedTail().CopyTo(bytes,78000);shared=new PracticeAiSharedBacking(bytes);
                current=new PracticeFleetBatchState(new PracticeMovementState(World.CopyFleetPool(),World.CopyTerrainPool(),shared.CopyMovementAuxiliary(),Startup.SelectedFleet,SelectedWaypoint),new PracticeFleetScheduler(0,0),new byte[61500]);
            }
            uint nextPhase=PhaseCounter,diagnostic=0x13579bdf;bool callsDriver=AiMode==PracticeInitializedMotionAiMode.InterleavedOwner;byte[] candidate=CopyCandidateScratch();
            if(callsDriver)
            {
                nextPhase=unchecked(PhaseCounter+1);var owner=PracticeMovingIntentVisit.Evaluate(World.CopyShipPool(),current.Movement.CopyFleetPool(),shared,candidate,nextPhase,Startup.SelectedFleet,SelectedWaypoint,rules,visibility);shared=owner.Backing;candidate=owner.CopyCandidateScratch();
                // Task and movement views alias the same region. Carry the AI
                // write into the movement view before either batch executes.
                current=new PracticeFleetBatchState(new PracticeMovementState(owner.CopyFleetPool(),World.CopyTerrainPool(),shared.CopyMovementAuxiliary(),Startup.SelectedFleet,SelectedWaypoint),current.Schedule,current.CopySecondaryPool());diagnostic=(nextPhase&31)==0?1u:0u;
            }
            var advance=current.AdvanceNormalPoll();shared=shared.WithMovementAuxiliary(advance.State.Movement.CopyAuxiliary());
            uint clock=(uint)(44346+(MotionPolls+1)*40);
            var world=World.WithIntentResult(advance.State.Movement.CopyFleetPool(),shared.CopyTaskPool(),World.RandomState,clock);
            return new PracticeInitializedMotion(intent,Startup.AdoptIntentWorld(world,10,false,Startup.CopyParticipants()),advance.State,shared,MotionPolls+1,AiMode,rules,visibility,candidate,PhaseCounter,nextPhase,diagnostic,callsDriver);
        }
        public byte[] CopyOrders(){return intent.CopyOrders();}
        public byte[] CopyCandidateScratch(){return scratch==null?intent.CopyCandidateScratch():(byte[])scratch.Clone();}
        public byte[] CopySharedTail(){if(backing==null)return intent.CopySharedTail();var bytes=backing.CopyRegion();var tail=new byte[560];Array.Copy(bytes,78000,tail,0,560);return tail;}
        internal void WriteOriginalPacket(BinaryWriter w)
        {
            if(startup==null)intent.WriteOriginalPacket(w);
            else
            {
                w.Write(RecordIndex);w.Write(IsReleased?6:10);Startup.WriteOriginalPacket(w);w.Write(PhaseBefore);w.Write(PhaseCounter);w.Write(0);w.Write(DriverCalled?1u:0u);w.Write(CallerScratch);w.Write(0u);w.Write(0u);w.Write(CopyOrders());w.Write(CopyCandidateScratch());w.Write(CopySharedTail());w.Write(SelectedWaypoint);w.Write(1);w.Write(2);w.Write(0);
            }
            w.Write(Cursor);w.Write(CompletedCycles);w.Write(SelectedFlag);w.Write(0u);w.Write(MotionPolls);w.Write(40);
        }
    }
}
