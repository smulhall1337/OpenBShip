using System;using System.IO;using System.Drawing;
namespace FleetLab
{
    public enum PracticeIntentAdmissionProfile{OwnerControlOff,OtherPlayerType,SuppressedPlayer,AdmittedOwner}
    // Original1258/1264, independent1259/1265, fresh1261/1268; 32 supplied
    // histories. Counter jumps and clocks are fixtures, not natural pacing.
    public sealed class PracticeInitializedIntent
    {
        readonly PracticeReinforcementTables tables;readonly string programs;readonly byte[] map,presets,orders,candidates,tail;
        readonly PracticeIntentPreparationRules preparation;readonly PracticeOwnerVisibilityRules visibility;
        public PracticeInitializedStartup Startup{get;private set;}public PracticeGeneratedReinforcements World{get{return Startup.World;}}
        public PracticeIntentAdmissionProfile AdmissionProfile{get;private set;}public uint FirstPhase{get;private set;}public bool ZeroInitialIntent{get;private set;}
        public int RecordIndex{get;private set;}public uint PhaseBefore{get;private set;}public uint PhaseCounter{get;private set;}
        public bool DriverCalled{get;private set;}public bool OwnerAdmitted{get;private set;}public bool ConsumerPolled{get;private set;}
        public uint CallerScratch{get;private set;}public int RouteUiRequests{get;private set;}public int SelectedWaypoint{get;private set;}
        public bool IsReleased{get{return Startup.IsReleased;}}public bool CanStep{get{return!IsReleased;}}
        public int RawOwnerControl{get{return AdmissionProfile==PracticeIntentAdmissionProfile.OwnerControlOff?0:1;}}
        public int PlayerType{get{return AdmissionProfile==PracticeIntentAdmissionProfile.OtherPlayerType?0:2;}}
        public int Suppression{get{return AdmissionProfile==PracticeIntentAdmissionProfile.SuppressedPlayer?1:0;}}
        public int TaskKind{get{return ReadRecord(0);}}public int Goal{get{return ReadRecord(200);}}public int Deadline{get{return ReadRecord(4);}}
        public int TargetReference{get{return ReadRecord(308);}}public Point Destination{get{return new Point(ReadRecord(8),ReadRecord(12));}}
        public Point FleetPosition{get{var f=World.CopyFleetPool();return new Point(BitConverter.ToInt16(f,16*492+12),BitConverter.ToInt16(f,16*492+14));}}
        public Point FirstWaypoint{get{var f=World.CopyFleetPool();return new Point(BitConverter.ToInt16(f,16*492+40),BitConverter.ToInt16(f,16*492+50));}}
        public static PracticeInitializedIntent Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,PracticeIntentAdmissionProfile profile,uint firstPhase,bool zeroIntent)
        {
            if(tables==null||programs==null||map==null||presets==null)throw new ArgumentNullException("Intent inputs");
            if(seed!=731&&seed!=0||profile<PracticeIntentAdmissionProfile.OwnerControlOff||profile>PracticeIntentAdmissionProfile.AdmittedOwner||firstPhase!=31&&firstPhase!=32)throw new NotSupportedException("Compared intent seeds0/731, four owner filters and first phases31/32 required.");
            return new PracticeInitializedIntent(tables,programs,map,presets,seed,profile,firstPhase,zeroIntent);
        }
        PracticeInitializedIntent(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,PracticeIntentAdmissionProfile profile,uint firstPhase,bool zeroIntent)
        {
            this.tables=tables;this.programs=programs;this.map=(byte[])map.Clone();this.presets=(byte[])presets.Clone();preparation=new PracticeIntentPreparationRules(programs);visibility=PracticeOwnerVisibilityRules.Load(programs);AdmissionProfile=profile;FirstPhase=firstPhase;ZeroInitialIntent=zeroIntent;PhaseBefore=PhaseCounter=firstPhase-1;CallerScratch=0x13579bdf;SelectedWaypoint=4;
            int corpus=(seed==731?0:8)+(int)profile*2+(firstPhase==31?0:1);var startup=PracticeInitializedStartup.CreateIntentFixture(tables,programs,map,presets,seed,corpus);var participants=startup.CopyParticipants();Put(participants,44,PlayerType);Put(participants,52,Suppression);Startup=startup.AdoptIntentWorld(startup.World.PrepareInitializedIntentFixture(zeroIntent),9,false,participants);
            orders=new byte[78000];for(int n=0;n<orders.Length;n++)orders[n]=(byte)(n*17+3);for(int n=0;n<1500;n++)Array.Clear(orders,n*52+48,4);
            candidates=new byte[1184];for(int n=0;n<candidates.Length;n++)candidates[n]=0xa7;for(int n=0;n<248;n++)Put(candidates,176+n*4,0x51a00000+n);tail=new byte[560];for(int n=0;n<16;n++)tail[n]=0xa7;ValidateWorld(World);
        }
        PracticeInitializedIntent(PracticeInitializedIntent source,PracticeInitializedStartup startup,int record,uint before,uint phase,bool driver,bool admitted,uint caller,int ui,int waypoint,byte[] scratch)
        {tables=source.tables;programs=source.programs;map=source.map;presets=source.presets;preparation=source.preparation;visibility=source.visibility;orders=source.orders;tail=source.tail;candidates=scratch;Startup=startup;AdmissionProfile=source.AdmissionProfile;FirstPhase=source.FirstPhase;ZeroInitialIntent=source.ZeroInitialIntent;RecordIndex=record;PhaseBefore=before;PhaseCounter=phase;DriverCalled=driver;ConsumerPolled=driver&&(phase&31)==0;OwnerAdmitted=admitted;CallerScratch=caller;RouteUiRequests=ui;SelectedWaypoint=waypoint;}
        public PracticeInitializedIntent Reset(){return Create(tables,programs,map,presets,Startup.StartupSeed,AdmissionProfile,FirstPhase,ZeroInitialIntent);}
        public PracticeInitializedIntent Step()
        {
            if(IsReleased)throw new InvalidOperationException("Intent study heap released; reset the applied copy.");
            if(RecordIndex==6){var cleanup=Startup.AdoptIntentWorld(World.PrepareDriverFrame(World.Clock),6,true,Startup.CopyParticipants());return new PracticeInitializedIntent(this,cleanup,7,PhaseCounter,PhaseCounter,false,false,0x13579bdf,0,SelectedWaypoint,(byte[])candidates.Clone());}
            ValidateWorld(World);int visit=RecordIndex+1;uint phase=visit==1?FirstPhase:(uint)(visit*32);uint before=visit==1?PhaseCounter:phase-1;uint clock=visit<=4?12345u:visit==5?44345u:44346u;
            byte[] f=World.CopyFleetPool(),r=World.CopyRuntimePool(),scratch=(byte[])candidates.Clone();uint random=World.RandomState;int waypoint=SelectedWaypoint,ui=0;bool poll=(phase&31)==0,admitted=poll&&RawOwnerControl!=0&&PlayerType==2&&Suppression==0;uint caller=poll?0x2468ace0u:0u;
            if(poll)
            {
                // All deadlines are -1 and the zero-object neutral planner has
                // no work. The source consumer still precedes visibility.
                f=visibility.Apply(f,-1,0,(short)Startup.LocalOwner,0,Startup.SelectedFleet).CopyFleetPool();
                if(admitted)
                {
                    f=visibility.Apply(f,1,0,(short)Startup.LocalOwner,0,Startup.SelectedFleet).CopyFleetPool();
                    var record=new byte[312];Array.Copy(r,16*312,record,0,312);int priorGoal=BitConverter.ToInt32(record,200);
                    var prepared=PracticePreparedTaskTwoIntent.Prepare(World.CopyShipPool(),f,record,scratch,random,waypoint,preparation);
                    var result=new PracticeTaskTwoIntent(prepared).Advance((int)clock);f=result.CopyFleetPool();result.CopyTaskRecord().CopyTo(r,16*312);scratch=prepared.CopyCandidateScratch();random=result.RandomState;waypoint=result.SelectedWaypoint;ui=result.RouteUiRequests;caller=priorGoal==0?0x41d98cu:1u;
                }
            }
            var world=World.WithIntentResult(f,r,random,clock);var startup=Startup.AdoptIntentWorld(world,7,false,Startup.CopyParticipants());return new PracticeInitializedIntent(this,startup,visit,before,phase,true,admitted,caller,ui,waypoint,scratch);
        }
        static void ValidateWorld(PracticeGeneratedReinforcements world)
        {
            if(world.PendingEvents!=0)throw new NotSupportedException("Intent fixture excludes pending reinforcement events.");
            var f=world.CopyFleetPool();var r=world.CopyRuntimePool();for(int n=0;n<250;n++){int at=n*492,p=n*312;if(BitConverter.ToInt32(f,at)!=(n==16?1:0)||f[at+482]!=255||f[at+486]!=0||BitConverter.ToInt32(f,at+472)!=0||BitConverter.ToInt32(r,p+204)!=0x4b47a0+at||BitConverter.ToUInt32(r,p+208)!=0x70000000u+(uint)(n*6432+16)||BitConverter.ToInt32(r,p+304)!=0)throw new NotSupportedException("Intent fixture identities, policy and navigation must stay within the compared profile.");}
        }
        int ReadRecord(int offset){return BitConverter.ToInt32(World.CopyRuntimePool(),16*312+offset);}static void Put(byte[] b,int p,int n){BitConverter.GetBytes(n).CopyTo(b,p);}
        public byte[] CopyOrders(){return(byte[])orders.Clone();}public byte[] CopyCandidateScratch(){return(byte[])candidates.Clone();}public byte[] CopySharedTail(){return(byte[])tail.Clone();}
        internal void WriteOriginalPacket(BinaryWriter writer)
        {
            writer.Write(RecordIndex);writer.Write(IsReleased?6:RecordIndex==0?9:7);Startup.WriteOriginalPacket(writer);writer.Write(PhaseBefore);writer.Write(PhaseCounter);writer.Write(0);writer.Write(DriverCalled?1u:0u);writer.Write(CallerScratch);writer.Write((uint)RouteUiRequests);writer.Write(0u);writer.Write(orders);writer.Write(candidates);writer.Write(tail);writer.Write(SelectedWaypoint);writer.Write(RawOwnerControl);writer.Write(PlayerType);writer.Write(Suppression);
        }
    }
}
