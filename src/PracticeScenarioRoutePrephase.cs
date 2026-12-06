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
        internal static void ValidateLateActor(PracticeAiRouteGrid grid,byte[] fleets,PracticeAiSharedBacking backing)
        {
            if(grid!=null&&(grid.TaskSlot==97||grid.TaskSlot==99)){byte[] task=backing.CopyTaskRecord(grid.TaskSlot);int at=grid.TaskSlot*492;if(fleets==null||fleets.Length!=123000||I(fleets,at)!=1||W(fleets,at+4)!=grid.TaskSlot||W(fleets,at+6)!=1||I(task,0)!=2||I(task,304)!=1||I(task,204)!=0x4b47a0+at||BitConverter.ToUInt32(task,208)!=grid.NormalizedTableReference||(task[284]!=0&&task[284]!=1&&task[284]!=0xa7))throw new NotSupportedException("Only separately compared owner1/task2 late actors97/99.");return;}ValidateActor(grid,fleets,backing);
        }
        internal static PracticeScenarioRoutePrephase Apply(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<192||old.Visit>=223||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared193..223 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock);
        }
        internal static PracticeScenarioRoutePrephase ApplyEighthCycle(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<224||old.Visit>=255||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared225..255 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock);
        }
        internal static PracticeScenarioRoutePrephase ApplyNinthCycle(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<256||old.Visit>=266||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared257..266 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock);
        }
        internal static PracticeScenarioRoutePrephase ApplyNinthTail(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<266||old.Visit>=287||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared267..287 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock);
        }
        internal static PracticeScenarioRoutePrephase ApplyComparedLate(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<288||old.Visit>=365||old.Visit==319||old.Visit==351||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared289..365 exceptaligned320/352 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock,true);
        }
        internal static PracticeScenarioRoutePrephase ApplyPostExpiry(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<365||old.Visit>=400||old.Visit==383||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared366..400 exceptaligned384 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock,true);
        }
        internal static PracticeScenarioRoutePrephase ApplyLaterImpact(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<400||old.Visit>=480||old.Visit==415||old.Visit==447||old.Visit==479||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared401..480 exceptaligned416/448/480 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock,true);
        }
        internal static PracticeScenarioRoutePrephase ApplyAfterImpact(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<480||old.Visit>=511||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Only separately compared481..511 beforealigned512 prephase.");
            return ApplyCore(old,fleets,terrain,backing,clock,true);
        }
        internal static PracticeScenarioRoutePrephase ApplyPlayerWorld(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit!=512||old.Phase!=0x13579de0||old.Clock!=854826||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Compared player next513 player world prephase only.");
            return ApplyCore(old,fleets,terrain,backing,clock,true);
        }
        internal static PracticeScenarioRoutePrephase ApplyPlayerFollow(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<513||old.Visit>=543||old.Phase!=0x13579be0u+(uint)old.Visit||old.Clock!=834346u+(uint)old.Visit*40||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Compared player continuation supplied514..543 prephase only.");
            return ApplyCore(old,fleets,terrain,backing,clock,true,true);
        }
        internal static PracticeScenarioRoutePrephase ApplyPlayerTail(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<544||old.Visit>=559||old.Phase!=0x13579be0u+(uint)old.Visit||old.Clock!=834346u+(uint)old.Visit*40||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Compared player continuation supplied545..559 prephase only.");
            return ApplyCore(old,fleets,terrain,backing,clock,true,true);
        }
        internal static PracticeScenarioRoutePrephase ApplyPlayerImpact(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock)
        {
            if(old==null||old.Visit<559||old.Visit>=603||old.Visit==575||old.Phase!=0x13579be0u+(uint)old.Visit||old.Clock!=834346u+(uint)old.Visit*40||old.SelectedFleet!=91||old.Waypoint!=-1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||terrain==null||terrain.Length!=246000)throw new NotSupportedException("Compared player continuation supplied560..603except576 prephase only.");
            return ApplyCore(old,fleets,terrain,backing,clock,true,true);
        }
        // Compared player route: same native task/grid shape; only new actor164 in supplied513..543 history.
        internal static void ValidatePlayerFollowActor(PracticeAiRouteGrid grid,byte[] fleets,PracticeAiSharedBacking backing,int clock) {
            if(grid==null||grid.TaskSlot!=164){ValidateLateActor(grid,fleets,backing);return;}
            if(clock<855346||clock>856066||fleets==null||fleets.Length!=123000||backing==null)throw new NotSupportedException("Compared player route actor164 clock/pools.");
            int at=164*492;byte[] task=backing.CopyTaskRecord(164);
            if(I(fleets,at)!=1||W(fleets,at+4)!=164||W(fleets,at+6)!=1||I(task,0)!=2||I(task,304)!=1||I(task,204)!=0x4b47a0+at||BitConverter.ToUInt32(task,208)!=grid.NormalizedTableReference||(task[284]!=0&&task[284]!=1&&task[284]!=0xa7))throw new NotSupportedException("Compared player route actor164 task/grid identity.");
        }
        static bool IsPlayerKind2Contact(PracticeScenarioCycleRecord old,byte[] f,byte[] task,int slot,int collision,bool playerFollow) {
            if(!playerFollow||old.Visit!=524||slot!=164||collision!=52||I(task,0)!=2||I(task,200)!=2||I(f,164*492)!=1||W(f,164*492+6)!=1||W(f,164*492+12)!=620||W(f,164*492+14)!=300||W(f,164*492+40)!=570||W(f,164*492+50)!=260)return false;
            // Verified41F99B..F9DB compares kind2, rounds identity down to quartet,
            // and returns only if the requested point matches a quartet member.
            for(int bay=52;bay<56;bay++)if(I(f,bay*492)!=2||W(f,bay*492+4)!=bay||W(f,bay*492+6)!=1||(W(f,164*492+40)==W(f,bay*492+12)&&W(f,164*492+50)==W(f,bay*492+14)))return false;
            return W(f,52*492+12)==610&&W(f,52*492+14)==300;
        }
        static PracticeScenarioRoutePrephase ApplyCore(PracticeScenarioCycleRecord old,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,uint clock,bool late=false,bool playerFollow=false)
        {
            var s=new PracticeScenarioRoutePrephase{Fleets=(byte[])fleets.Clone(),Rows=old.CopyRegion("Rows"),Backing=backing,Waypoint=old.Waypoint};
            for(int slot=0;slot<250;slot++){
                int at=slot*492,flag=s.Fleets[at+486],state=I(s.Fleets,at+472);byte[] task=s.Backing.CopyTaskRecord(slot);
                if(flag==1||flag==2||flag==3||(W(s.Fleets,at+40)==-1&&(state==5||state==6)))throw new NotSupportedException("Scenario policy/idle callback outside this finite navigation continuation.");
                int collision=s.Fleets[at+482],nav=I(task,304),x=W(s.Fleets,at+12),y=W(s.Fleets,at+14);
                bool needs=nav!=0&&(collision!=255||(W(s.Fleets,at+40)==x&&W(s.Fleets,at+50)==y))||nav==0&&collision!=255&&W(s.Fleets,at+6)!=-1&&W(s.Fleets,at+40)!=-1;
                if(!needs){s.Backing=PracticeNavigationGate.Evaluate(s.Fleets,s.Backing,slot).Backing;continue;}
                var cells=new byte[4096];Array.Copy(s.Rows,slot*4096,cells,0,4096);var grid=new PracticeAiRouteGrid(slot,cells);
                if(nav==0){
                    bool installation=late&&old.Visit>=358&&old.Visit<365&&((slot==99&&collision==87)||(slot==97&&collision==88))&&I(s.Fleets,collision*492)==11&&I(task,200)==2;
                    // Original2728: before517, actors96/100 only, in both supplied histories.
                    bool comparedPlayerGoal=playerFollow&&old.Visit==516&&(slot==96||slot==100)&&I(task,0)==2&&I(task,200)==2&&collision==254;
                    bool comparedPlayerKind2=IsPlayerKind2Contact(old,s.Fleets,task,slot,collision,playerFollow);
                    if(!installation&&!comparedPlayerGoal&&!comparedPlayerKind2&&(collision!=254||(I(task,200)!=4&&!(late&&old.Visit>=358&&old.Visit<365&&(slot>=96&&slot<=100)&&I(task,200)==2))))throw new NotSupportedException("Queued navigation visit="+(old.Visit+1)+" actor="+slot+" kind="+I(s.Fleets,at)+" task="+I(task,0)+" goal="+I(task,200)+" collision="+collision+" nav="+nav);
                    if(installation&&W(s.Fleets,at+40)==W(s.Fleets,collision*492+12)&&W(s.Fleets,at+50)==W(s.Fleets,collision*492+14))continue;
                    Put(task,304,1);s.Backing=s.Backing.WithTaskRecord(slot,task);if(playerFollow)ValidatePlayerFollowActor(grid,s.Fleets,s.Backing,checked((int)clock));else if(late)ValidateLateActor(grid,s.Fleets,s.Backing);else ValidateActor(grid,s.Fleets,s.Backing);
                    for(int n=4;n>0;n--){Word(s.Fleets,at+40+n*2,W(s.Fleets,at+40+(n-1)*2));Word(s.Fleets,at+50+n*2,W(s.Fleets,at+50+(n-1)*2));}
                    Put(task,296,W(s.Fleets,at+40));Put(task,300,W(s.Fleets,at+50));s.Backing=s.Backing.WithTaskRecord(slot,task);
                    var route=playerFollow?PracticeGoalRoute.BuildForPlayerFollow(grid,s.Fleets,terrain,s.Backing,checked((int)clock)):late?PracticeGoalRoute.BuildForScenario205Late(grid,s.Fleets,terrain,s.Backing,checked((int)clock)):PracticeGoalRoute.BuildForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock));s.Backing=route.Backing;grid=route.Grid;
                    Word(s.Fleets,at+40,x/10*10);Word(s.Fleets,at+50,y/10*10);
                    //41FA9D..FAE9: first-point rounding relative to the collided installation.
                    if(installation||comparedPlayerKind2){int other=collision*492;if(x>W(s.Fleets,other+12)&&W(s.Fleets,other+12)%10!=0&&x<630)Word(s.Fleets,at+40,W(s.Fleets,at+40)+10);if(W(s.Fleets,other+14)<y&&W(s.Fleets,other+14)%10!=0&&y<630)Word(s.Fleets,at+50,W(s.Fleets,at+50)+10);}
                    s.Fleets[at+482]=255;
                }else{
                    if(playerFollow)ValidatePlayerFollowActor(grid,s.Fleets,s.Backing,checked((int)clock));else if(late)ValidateLateActor(grid,s.Fleets,s.Backing);else ValidateActor(grid,s.Fleets,s.Backing);
                    if(I(task,296)==x&&I(task,300)==y){Put(task,304,0);s.Backing=s.Backing.WithTaskRecord(slot,task);}
                    else{
                        if(collision!=255){if(collision!=254)throw new NotSupportedException("Only compared active terrainFE replan.");var route=playerFollow?PracticeGoalRoute.BuildForPlayerFollow(grid,s.Fleets,terrain,s.Backing,checked((int)clock)):late?PracticeGoalRoute.BuildForScenario205Late(grid,s.Fleets,terrain,s.Backing,checked((int)clock)):PracticeGoalRoute.BuildForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock));s.Backing=route.Backing;grid=route.Grid;var point=playerFollow?PracticeGoalWaypoint.EvaluateForPlayerFollow(grid,s.Fleets,terrain,s.Backing,checked((int)clock),collision!=255):late?PracticeGoalWaypoint.EvaluateForScenario205Late(grid,s.Fleets,terrain,s.Backing,checked((int)clock),true):PracticeGoalWaypoint.EvaluateForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock),true);s.Fleets=point.CopyFleetPool();s.Backing=point.Backing;grid=point.Grid;s.Fleets[at+482]=255;}
                        if(W(s.Fleets,at+40)==x&&W(s.Fleets,at+50)==y){var point=playerFollow?PracticeGoalWaypoint.EvaluateForPlayerFollow(grid,s.Fleets,terrain,s.Backing,checked((int)clock),collision!=255):late?PracticeGoalWaypoint.EvaluateForScenario205Late(grid,s.Fleets,terrain,s.Backing,checked((int)clock),collision!=255):PracticeGoalWaypoint.EvaluateForScenario205(grid,s.Fleets,terrain,s.Backing,checked((int)clock),collision!=255);s.Fleets=point.CopyFleetPool();s.Backing=point.Backing;grid=point.Grid;}
                    }
                }
                grid.CopyCells().CopyTo(s.Rows,slot*4096);
            }
            return s;
        }
    }
}
