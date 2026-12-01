using System;using System.IO;using System.Drawing;using System.Security.Cryptography;
namespace FleetLab
{
    // Two supplied 8192-poll histories, original1313/independent1314/fresh1316.
    // Phase, clock, single fleet and zero geometry are comparison inputs.
    public sealed class PracticeLongIntent
    {
        public const int MaximumPolls=8192;
        readonly PracticeInitializedIntent intent;readonly PracticeInitializedStartup startup;
        readonly PracticeLongIntentOwner owner;readonly PracticeFleetBatchState batch;readonly PracticeAiSharedBacking backing;readonly byte[] scratch;
        readonly Point[] trail;readonly uint before,after,caller;readonly bool driver;
        readonly Point pose,destination,waypoint;readonly int task,goal,deadline,speed,heading,rawIntent;
        public PracticeInitializedStartup Startup{get{return startup??intent.Startup;}}public PracticeGeneratedReinforcements World{get{return Startup.World;}}
        public int IntentVisits{get{return intent.RecordIndex;}}public int MotionPolls{get;private set;}public int RecordIndex{get{return IntentVisits+MotionPolls+(IsReleased?1:0);}}
        public bool HasWaypoint{get{return IntentVisits==6;}}public bool IsReleased{get{return Startup.IsReleased;}}public bool CanStep{get{return!IsReleased;}}
        public int Cursor{get{return batch==null?0:batch.Schedule.BatchStart;}}public uint CompletedCycles{get{return batch==null?0:batch.Schedule.CompletedCycles;}}
        public uint PhaseBefore{get{return startup==null?intent.PhaseBefore:before;}}public uint PhaseCounter{get{return startup==null?intent.PhaseCounter:after;}}public bool DriverCalled{get{return startup==null?intent.DriverCalled:driver;}}public uint CallerScratch{get{return startup==null?intent.CallerScratch:caller;}}
        public int SelectedWaypoint{get{return intent.SelectedWaypoint;}}public int FirstArrivalPoll{get;private set;}public PracticeMovementOutcome? FleetVisitOutcome{get;private set;}
        public int TaskKind{get{return task;}}public int Goal{get{return goal;}}public int Deadline{get{return deadline;}}
        public Point Destination{get{return destination;}}public Point InitialPosition{get{return trail[0];}}
        public Point FleetPosition{get{return pose;}}public Point FirstWaypoint{get{return waypoint;}}
        public int SpeedWord{get{return speed;}}public int HeadingWord{get{return heading;}}public int IntentByte{get{return rawIntent;}}
        public static PracticeLongIntent Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed)
        {
            Pin(map,8890,"1355582241BD807AE2943F5A67D32BB23EA58A77A388BE8928AEA41F5E892F4F");Pin(presets,20137,"DB37974B1A6A343D4534EB769F5069B01457CA04DAB8AC8C7E15C103B4F588C5");
            var intent=PracticeInitializedIntent.Create(tables,programs,map,presets,seed,PracticeIntentAdmissionProfile.AdmittedOwner,32,false);
            return new PracticeLongIntent(intent,null,new PracticeLongIntentOwner(programs),null,null,null,0,0,null,new[]{intent.FleetPosition});
        }
        static void Pin(byte[] bytes,int length,string expected){if(bytes==null)throw new ArgumentNullException("map/presets");using(var h=SHA256.Create())if(bytes.Length!=length||BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","")!=expected)throw new NotSupportedException("Long intent compares the supplied BSSB202 and WORLDDOM inputs only.");}
        PracticeLongIntent(PracticeInitializedIntent intent,PracticeInitializedStartup startup,PracticeLongIntentOwner owner,PracticeFleetBatchState batch,PracticeAiSharedBacking backing,byte[] scratch,int polls,int arrival,PracticeMovementOutcome? outcome,Point[] trail,uint before=192,uint after=192,uint caller=0x13579bdf,bool driver=false)
        {
            this.intent=intent;this.startup=startup;this.owner=owner;this.batch=batch;this.backing=backing;this.scratch=scratch;MotionPolls=polls;FirstArrivalPoll=arrival;FleetVisitOutcome=outcome;this.trail=trail;this.before=before;this.after=after;this.caller=caller;this.driver=driver;
            var f=World.CopyFleetPool();var r=World.CopyRuntimePool();int at=16*492,p=16*312;pose=new Point(BitConverter.ToInt16(f,at+12),BitConverter.ToInt16(f,at+14));waypoint=new Point(BitConverter.ToInt16(f,at+40),BitConverter.ToInt16(f,at+50));destination=new Point(BitConverter.ToInt32(r,p+8),BitConverter.ToInt32(r,p+12));task=BitConverter.ToInt32(r,p);goal=BitConverter.ToInt32(r,p+200);deadline=BitConverter.ToInt32(r,p+4);speed=BitConverter.ToInt16(f,at+60);heading=BitConverter.ToInt16(f,at+62);rawIntent=f[at+485];
        }
        public PracticeLongIntent Reset(){var reset=intent.Reset();return new PracticeLongIntent(reset,null,owner,null,null,null,0,0,null,new[]{reset.FleetPosition});}
        public PracticeLongIntent Step()
        {
            if(IsReleased)throw new InvalidOperationException("Long study heap released; reset the applied copy.");
            if(IntentVisits<6)return new PracticeLongIntent(intent.Step(),null,owner,null,null,null,0,0,null,trail);
            if(MotionPolls==MaximumPolls)return new PracticeLongIntent(intent,Startup.AdoptIntentWorld(World.PrepareDriverFrame(World.Clock),6,true,Startup.CopyParticipants()),owner,batch,backing,scratch,MotionPolls,FirstArrivalPoll,FleetVisitOutcome,trail,PhaseCounter,PhaseCounter);
            var shared=backing;var schedule=batch==null?new PracticeFleetScheduler(0,0):batch.Schedule;
            if(shared==null){var bytes=new byte[78560];World.CopyRuntimePool().CopyTo(bytes,0);intent.CopySharedTail().CopyTo(bytes,78000);shared=new PracticeAiSharedBacking(bytes);}
            int poll=MotionPolls+1,clock=44346+poll*40;uint phase=unchecked(PhaseCounter+1);
            var visited=owner.Advance(World.CopyShipPool(),World.CopyFleetPool(),shared,CopyCandidateScratch(),phase,clock);shared=visited.Backing;
            var movement=new PracticeFleetBatchState(new PracticeMovementState(visited.CopyFleetPool(),World.CopyTerrainPool(),shared.CopyMovementAuxiliary(),Startup.SelectedFleet,SelectedWaypoint),schedule,new byte[61500]);
            var advance=movement.AdvanceNormalPoll();shared=shared.WithMovementAuxiliary(advance.State.Movement.CopyAuxiliary());
            var fleets=advance.State.Movement.CopyFleetPool();var world=World.WithIntentResult(fleets,shared.CopyTaskPool(),World.RandomState,(uint)clock);Point pose=advance.State.Movement.Origin(16);var path=trail;if(pose!=trail[trail.Length-1]){path=new Point[trail.Length+1];trail.CopyTo(path,0);path[path.Length-1]=pose;}
            int arrival=FirstArrivalPoll;if(arrival==0&&pose==Destination&&BitConverter.ToInt16(fleets,16*492+40)==-1)arrival=poll;
            PracticeMovementOutcome? outcome=null;foreach(var update in advance.FleetUpdates)if(update.Slot==16)outcome=update.Update.Outcome;
            return new PracticeLongIntent(intent,Startup.AdoptIntentWorld(world,10,false,Startup.CopyParticipants()),owner,advance.State,shared,visited.CopyCandidateScratch(),poll,arrival,outcome,path,PhaseCounter,phase,(phase&31)==0?1u:0u,true);
        }
        public byte[] CopyOrders(){return intent.CopyOrders();}public byte[] CopyCandidateScratch(){return scratch==null?intent.CopyCandidateScratch():(byte[])scratch.Clone();}public Point[] CopyTrail(){return(Point[])trail.Clone();}
        public byte[] CopySharedTail(){if(backing==null)return intent.CopySharedTail();var region=backing.CopyRegion();var tail=new byte[560];Array.Copy(region,78000,tail,0,560);return tail;}
        // The capture index is a diagnostic ordinal chosen by the original
        // sampling harness, not an original game frame or simulation counter.
        internal void WriteOriginalPacket(BinaryWriter w,int captureIndex)
        {
            if(captureIndex<0||captureIndex>=900)throw new ArgumentOutOfRangeException("captureIndex");
            if(startup==null){if(captureIndex!=intent.RecordIndex)throw new InvalidDataException("Prefix capture ordinal");intent.WriteOriginalPacket(w);}
            else{w.Write(captureIndex);w.Write(IsReleased?6:10);Startup.WriteOriginalPacket(w);w.Write(PhaseBefore);w.Write(PhaseCounter);w.Write(0);w.Write(DriverCalled?1u:0u);w.Write(CallerScratch);w.Write(0u);w.Write(0u);w.Write(CopyOrders());w.Write(CopyCandidateScratch());w.Write(CopySharedTail());w.Write(SelectedWaypoint);w.Write(1);w.Write(2);w.Write(0);}
            w.Write(Cursor);w.Write(CompletedCycles);w.Write(37);w.Write(0u);w.Write(MotionPolls);w.Write(40);
        }
    }
}
