using System;using System.IO;using System.Drawing;
namespace FleetLab
{
    // Original1290R2 / independent1291 / recovery1292-1293. The AI stops
    // after emitting its first waypoint. Movement then consumes that queue;
    // this is not an interleaved AI/world loop or a natural clock driver.
    public sealed class PracticeInitializedMotion
    {
        public const int MaximumPolls=128;
        readonly PracticeInitializedIntent intent;
        readonly PracticeFleetBatchState batch;
        readonly PracticeAiSharedBacking backing;
        readonly PracticeInitializedStartup startup;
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
        public uint PhaseCounter{get{return intent.PhaseCounter;}}
        public static PracticeInitializedMotion Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,uint firstPhase)
        {return new PracticeInitializedMotion(PracticeInitializedIntent.Create(tables,programs,map,presets,seed,PracticeIntentAdmissionProfile.AdmittedOwner,firstPhase,false),null,null,null,0);}
        PracticeInitializedMotion(PracticeInitializedIntent intent,PracticeInitializedStartup startup,PracticeFleetBatchState batch,PracticeAiSharedBacking backing,int polls)
        {this.intent=intent;this.startup=startup;this.batch=batch;this.backing=backing;MotionPolls=polls;}
        public PracticeInitializedMotion Reset(){return new PracticeInitializedMotion(intent.Reset(),null,null,null,0);}
        public PracticeInitializedMotion Step()
        {
            if(IsReleased)throw new InvalidOperationException("Movement study heap released; reset the applied copy.");
            if(intent.RecordIndex<6)return new PracticeInitializedMotion(intent.Step(),null,null,null,0);
            if(MotionPolls==MaximumPolls)return new PracticeInitializedMotion(intent,Startup.AdoptIntentWorld(World.PrepareDriverFrame(World.Clock),6,true,Startup.CopyParticipants()),batch,backing,MotionPolls);
            var shared=backing;
            var current=batch;
            if(current==null)
            {
                var bytes=new byte[PracticeAiSharedBacking.RegionBytes];World.CopyRuntimePool().CopyTo(bytes,0);intent.CopySharedTail().CopyTo(bytes,78000);shared=new PracticeAiSharedBacking(bytes);
                current=new PracticeFleetBatchState(new PracticeMovementState(World.CopyFleetPool(),World.CopyTerrainPool(),shared.CopyMovementAuxiliary(),Startup.SelectedFleet,SelectedWaypoint),new PracticeFleetScheduler(0,0),new byte[61500]);
            }
            var advance=current.AdvanceNormalPoll();shared=shared.WithMovementAuxiliary(advance.State.Movement.CopyAuxiliary());
            uint clock=(uint)(44346+(MotionPolls+1)*40);
            var world=World.WithIntentResult(advance.State.Movement.CopyFleetPool(),shared.CopyTaskPool(),World.RandomState,clock);
            return new PracticeInitializedMotion(intent,Startup.AdoptIntentWorld(world,10,false,Startup.CopyParticipants()),advance.State,shared,MotionPolls+1);
        }
        public byte[] CopyOrders(){return intent.CopyOrders();}
        public byte[] CopyCandidateScratch(){return intent.CopyCandidateScratch();}
        public byte[] CopySharedTail(){if(backing==null)return intent.CopySharedTail();var bytes=backing.CopyRegion();var tail=new byte[560];Array.Copy(bytes,78000,tail,0,560);return tail;}
        internal void WriteOriginalPacket(BinaryWriter w)
        {
            if(startup==null)intent.WriteOriginalPacket(w);
            else
            {
                w.Write(RecordIndex);w.Write(IsReleased?6:10);Startup.WriteOriginalPacket(w);w.Write(192u);w.Write(192u);w.Write(0);w.Write(0u);w.Write(0x13579bdfu);w.Write(0u);w.Write(0u);w.Write(CopyOrders());w.Write(CopyCandidateScratch());w.Write(CopySharedTail());w.Write(SelectedWaypoint);w.Write(1);w.Write(2);w.Write(0);
            }
            w.Write(Cursor);w.Write(CompletedCycles);w.Write(SelectedFlag);w.Write(0u);w.Write(MotionPolls);w.Write(40);
        }
    }
}
