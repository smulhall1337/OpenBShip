using System;
using System.IO;
namespace FleetLab
{
    // Separate bounded visible-contact composition;old no-target owner guards
    // remain closed. One deliberately placed human surface target15 only.
    internal sealed class PracticeContinuingSalvoVisit
    {
        readonly PracticeIntentPreparationRules rules;readonly PracticeOwnerVisibilityRules visibility;readonly PracticeContinuingSalvoPreparation preparation;
        internal PracticeContinuingSalvoVisit(string programs){rules=new PracticeIntentPreparationRules(programs);visibility=PracticeOwnerVisibilityRules.Load(programs);preparation=new PracticeContinuingSalvoPreparation(programs);}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static void Put(byte[] b,int at,int value){BitConverter.GetBytes(value).CopyTo(b,at);}static void Word(byte[] b,int at,int value){BitConverter.GetBytes((short)value).CopyTo(b,at);}
        internal sealed class Result
        {
            internal byte[] Ships,Fleets,Scratch,Orders;internal PracticeAiSharedBacking Backing;internal uint Random;internal int Selected,Ui;
        }
        internal Result Advance(byte[] ships,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,byte[] scratch,uint phase,int clock,uint random,int selected,int frame,int level,byte[] orders)
        {
            if(ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||terrain==null||terrain.Length!=246000||backing==null||scratch==null||scratch.Length!=1184)throw new InvalidDataException("Complete visible owner inputs required.");
            if(orders==null||orders.Length!=78000)throw new InvalidDataException("Complete carried primary request pool required.");
            if(frame<1||frame>417||(frame>65&&frame!=97&&frame!=129&&frame!=161&&frame!=193&&frame!=225&&frame!=257&&frame!=289&&frame!=321&&frame!=353&&frame!=385&&frame!=417)||level!=3||phase!=31+frame||clock!=12345+(frame-1)*40)throw new NotSupportedException("Only the captured first65 and next aligned97/129/161/193/225/257/289/321/353/385/417 raw3 request visits is admitted.");
            foreach(byte b in terrain)if(b!=0)throw new NotSupportedException("The visible target comparison excludes terrain.");
            for(int slot=0;slot<250;slot++)
            {
                int at=slot*492;var task=backing.CopyTaskRecord(slot);bool active=slot==15||slot==16||slot==17;
                if(I(fleets,at)!=(active?1:0)||I(fleets,at+472)!=0||fleets[at+482]!=255||fleets[at+486]!=0||I(task,304)!=0||(W(fleets,at+40)!=-1&&!(slot==17&&(frame==225||frame==257||frame==289||frame==321||frame==353||frame==385||frame==417)&&((W(fleets,at+40)==250&&W(fleets,at+50)==0&&W(fleets,at+12)==230&&W(fleets,at+14)==(frame==225?247:frame==257?244:frame==289?241:frame==321?238:frame==353?235:frame==385?232:229))||(W(fleets,at+40)==530&&W(fleets,at+50)==490&&W(fleets,at+12)==(frame==225?451:frame==257?452:frame==289?453:frame==321?454:frame==353?455:frame==385?456:457)&&W(fleets,at+14)==(frame==225?193:frame==257?196:frame==289?199:frame==321?202:frame==353?205:frame==385?208:211))))))throw new NotSupportedException("Visible owner fixture excludes other actors,service,collision,navigation and active routes.");
                if(active&&W(fleets,at+6)!=(slot==15?0:1))throw new InvalidDataException("Visible original owners required.");
                if(slot==16||slot==17)for(int m=0;m<6;m++)if(I(task,212+m*4)==2&&(phase&31)==0&&frame!=65&&frame!=161&&frame!=193&&frame!=225&&frame!=257&&frame!=289&&frame!=321&&frame!=353&&frame!=385&&frame!=417)throw new NotSupportedException("Ready members may execute only at the captured aligned65 visit.");
                backing=PracticeNavigationGate.Evaluate(fleets,backing,slot).Backing;
            }
            var result=new Result{Ships=(byte[])ships.Clone(),Fleets=(byte[])fleets.Clone(),Scratch=(byte[])scratch.Clone(),Orders=(byte[])orders.Clone(),Backing=backing,Random=random,Selected=selected};
            if((phase&31)!=0)return result;
            result.Fleets=visibility.Apply(result.Fleets,-1,0,0,0,14).CopyFleetPool();result.Fleets=visibility.Apply(result.Fleets,1,0,0,0,14).CopyFleetPool();
            for(int actor=16;actor<=17;actor++)
            {
                int at=actor*492;var task=result.Backing.CopyTaskRecord(actor);
                if(result.Fleets[at+480]!=0)
                {
                    if(actor!=16||result.Fleets[15*492+467]!=3||Math.Max(Math.Abs(W(result.Fleets,at+12)-W(result.Fleets,15*492+12)),Math.Abs(W(result.Fleets,at+14)-W(result.Fleets,15*492+14)))>result.Fleets[at+466])throw new NotSupportedException("Only the compared nearby human contact is admitted.");
                    // 41BEB0 ->41C1E0:mode5/kind1 policyDWORD004487C8=0.
                    // Other policy cells/target kinds are outside this admission.
                    if(I(task,0)!=4){Push(task,4);for(int n=0;n<5;n++)Word(result.Fleets,at+40+n*2,-1);result.Selected=-1;result.Ui++;}
                    Put(task,200,1); // same-kind PushTask also resets goal1.
                }
                bool carried=actor==17&&(frame==225||frame==257||frame==289||frame==321||frame==353||frame==385||frame==417);
                if(carried){for(int n=1;n<5;n++)if(W(result.Fleets,at+40+n*2)!=-1)throw new NotSupportedException("Only the captured one carried waypoint is admitted.");Put(task,200,2);Word(result.Fleets,at+40,I(task,8));Word(result.Fleets,at+50,I(task,12));}
                var scan=PracticeFleetCandidates.Evaluate(result.Ships,result.Fleets,task,rules.Metadata,rules.Ranges,actor,1,1);
                if(!scan.EquipmentFound||scan.RouteUiRequests!=0||scan.Candidates.Count!=1||scan.Candidates[0]!=15)throw new NotSupportedException("The owner-produced visible target15 is required for both actor scans.");
                result.Fleets=scan.CopyFleetPool();task=scan.CopyTaskRecord();scan.CopyScratchBytes().CopyTo(result.Scratch,0);Put(result.Scratch,176,15);Put(result.Scratch,180,-1);
                result.Orders=preparation.Apply(result.Ships,result.Fleets,task,actor,level,clock,10000/(1<<level),result.Orders);
                int goal=I(task,200);
                if(carried){if(goal!=2||I(task,0)!=2)throw new InvalidDataException("Carried225 waypoint holds task2 goal2 without entering empty-route intent.");}
                else if(goal==0){if(actor!=17||I(task,0)!=0)throw new NotSupportedException("Only the second fleet retains the initial task0 selector.");Push(task,2);Put(task,200,1);result.Selected=-1;result.Ui++;}
                else if(goal==1&&I(task,0)==4)
                {
                    // Whole41D9B0 ->41E300 chooses the one nearby target;
                    // signed division truncates toward zero in original units.
                    Put(task,308,15);Put(task,8,W(result.Fleets,15*492+12)/10*10);Put(task,12,W(result.Fleets,15*492+14)/10*10);result.Fleets[at+485]=3;Put(task,200,2);
                }
                else if(goal==1&&I(task,0)==2)
                {
                    result.Random=unchecked(result.Random*214013u+2531011u);int x=(int)((result.Random>>16)&32767u)%64*10;
                    result.Random=unchecked(result.Random*214013u+2531011u);int y=(int)((result.Random>>16)&32767u)%64*10;
                    Put(task,8,x);Put(task,12,y);Put(task,308,-2);Put(task,200,2);result.Fleets[at+485]=2;
                }
                else if(goal==2&&I(task,0)==2&&actor==17&&frame==65){Put(task,4,unchecked(clock+4000));Put(task,200,3);}
                else if(goal==3&&I(task,0)==2&&actor==17&&(frame==97||frame==129||frame==161)&&clock<I(task,4)){} // Supplied task2 wait remains before18905.
                else if(goal==3&&I(task,0)==2&&actor==17&&frame==193&&clock==20025)
                {
                    var delayed=PracticeGoalDelay.EmitWhenDue(result.Fleets,result.Backing.WithTaskRecord(actor,task),actor,clock);
                    if(delayed.Outcome!=PracticeGoalDelayOutcome.WaypointEmitted)throw new InvalidDataException("Captured193 wait must emit its first waypoint.");
                    result.Fleets=delayed.CopyFleetPool();task=delayed.Backing.CopyTaskRecord(actor);
                }
                else throw new NotSupportedException("Request target task transition is outside the compared prefix.");
                result.Backing=result.Backing.WithTaskRecord(actor,task);
            }
            return result;
        }
        static void Push(byte[] task,int kind){Array.Copy(task,0,task,20,180);Array.Clear(task,0,20);Put(task,0,kind);}
    }
}
