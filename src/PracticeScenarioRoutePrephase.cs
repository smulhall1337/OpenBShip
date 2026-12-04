using System;using System.IO;
namespace FleetLab
{
    // Pinned RIP B9A8...6A569; original2486R2 four scenario205 histories.
    // Only copied startup1000 cores193..223, no aligned owner decision.
    internal sealed class PracticeScenarioRoutePrephase
    {
        internal byte[] Fleets,Rows;internal PracticeAiSharedBacking Backing;internal int Waypoint;
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static void Put(byte[] b,int p,int v){BitConverter.GetBytes(v).CopyTo(b,p);}static void Word(byte[] b,int p,int v){BitConverter.GetBytes(unchecked((short)v)).CopyTo(b,p);}
        internal static void ValidateActor(PracticeAiRouteGrid grid,byte[] fleets,PracticeAiSharedBacking backing)
        {
            if(grid==null||backing==null||fleets==null||fleets.Length!=123000)throw new InvalidDataException("Complete scenario navigation input required.");
            int slot=grid.TaskSlot,at=slot*492;byte[] task=backing.CopyTaskRecord(slot);
            if((slot!=96&&slot!=98&&slot!=100)||(I(fleets,at)!=1&&!(slot==100&&I(fleets,at)==9))||W(fleets,at+6)!=1||I(task,0)!=2||I(task,304)!=1||I(task,204)!=0x4b47a0+at||BitConverter.ToUInt32(task,208)!=grid.NormalizedTableReference||(task[284]!=0&&task[284]!=1&&task[284]!=0xa7))throw new NotSupportedException("Only compared scenario205 owner1 task2 navigation actors96/98/100.");
        }
        internal static PracticeScenarioRoutePrephase Apply(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<192||old.Visit>=223||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared193..223 prephase.");
            var s=new PracticeScenarioRoutePrephase{Fleets=(byte[])fleets.Clone(),Rows=old.CopyRegion("Rows"),Backing=backing,Waypoint=old.Waypoint};
            for(int slot=0;slot<250;slot++){
                int at=slot*492,flag=s.Fleets[at+486],state=I(s.Fleets,at+472);byte[] task=s.Backing.CopyTaskRecord(slot);
                if(flag==1||flag==2||flag==3||(W(s.Fleets,at+40)==-1&&(state==5||state==6)))throw new NotSupportedException("Scenario policy/idle callback outside this finite navigation continuation.");
                int collision=s.Fleets[at+482],nav=I(task,304),x=W(s.Fleets,at+12),y=W(s.Fleets,at+14);
                bool needs=nav!=0&&(collision!=255||(W(s.Fleets,at+40)==x&&W(s.Fleets,at+50)==y))||nav==0&&collision!=255&&W(s.Fleets,at+6)!=-1&&W(s.Fleets,at+40)!=-1;
                if(!needs){s.Backing=PracticeNavigationGate.Evaluate(s.Fleets,s.Backing,slot).Backing;continue;}
                var cells=new byte[4096];Array.Copy(s.Rows,slot*4096,cells,0,4096);var grid=new PracticeAiRouteGrid(slot,cells);
                if(nav==0){
                    if(collision!=254||I(task,200)!=4)throw new NotSupportedException("Only compared queued goal4 terrainFE start.");
                    Put(task,304,1);s.Backing=s.Backing.WithTaskRecord(slot,task);ValidateActor(grid,s.Fleets,s.Backing);
                    for(int n=4;n>0;n--){Word(s.Fleets,at+40+n*2,W(s.Fleets,at+40+(n-1)*2));Word(s.Fleets,at+50+n*2,W(s.Fleets,at+50+(n-1)*2));}
                    Put(task,296,W(s.Fleets,at+40));Put(task,300,W(s.Fleets,at+50));s.Backing=s.Backing.WithTaskRecord(slot,task);
                    var route=PracticeGoalRoute.BuildForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock));s.Backing=route.Backing;grid=route.Grid;
                    Word(s.Fleets,at+40,x/10*10);Word(s.Fleets,at+50,y/10*10);s.Fleets[at+482]=255;
                }else{
                    ValidateActor(grid,s.Fleets,s.Backing);
                    if(I(task,296)==x&&I(task,300)==y){Put(task,304,0);s.Backing=s.Backing.WithTaskRecord(slot,task);}
                    else{
                        if(collision!=255){if(collision!=254)throw new NotSupportedException("Only compared active terrainFE replan.");var route=PracticeGoalRoute.BuildForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock));s.Backing=route.Backing;grid=route.Grid;var point=PracticeGoalWaypoint.EvaluateForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock),true);s.Fleets=point.CopyFleetPool();s.Backing=point.Backing;grid=point.Grid;s.Fleets[at+482]=255;}
                        if(W(s.Fleets,at+40)==x&&W(s.Fleets,at+50)==y){var point=PracticeGoalWaypoint.EvaluateForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock),collision!=255);s.Fleets=point.CopyFleetPool();s.Backing=point.Backing;grid=point.Grid;}
                    }
                }
                grid.CopyCells().CopyTo(s.Rows,slot*4096);
            }
            return s;
        }
    }
}
