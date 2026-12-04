using System;using System.IO;using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeScenarioOwnerChecks
    {
        static void Need(bool b,string message){if(!b)throw new InvalidDataException(message);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}catch(InvalidDataException){return true;}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
            var starts=new List<PracticeScenarioCycleState>();var completed=new List<PracticeScenarioCycleState>();
            check("Second aligned scenario decision matches72 complete original2250 buffers and all four random/callback profiles",delegate
            {
                int buffers=0;
                for(int n=0;n<4;n++)
                {
                    var before=PracticeScenarioCycleState.Create(programs,map,presets,PracticeScenarioResources.Seeds[n]).AdvanceTo(31);starts.Add(before);var next=before.CompleteNextDecision();completed.Add(next);var record=next.Current;string[] profile=PracticeScenarioOwnerGoldens.Profiles[n].Split(',');
                    Need(profile[0]==next.Seed.ToString()&&profile[1]==record.Clock.ToString()&&profile[2]==record.Random.ToString()&&profile[3]==record.RouteCallbacks.ToString(),"Native scalar profile "+next.Seed);
                    Need(record.Visit==32&&record.Phase==0x13579c00&&record.Cursor==12&&record.Cycles==1&&record.SelectedFleet==91&&record.SelectedUnit==175&&record.Waypoint==-1&&record.IsSecondDecision,"Actual C00 world core and selection");
                    foreach(string line in PracticeScenarioOwnerGoldens.Pools){string[] row=line.Split(',');if(row[0]!=profile[0])continue;byte[] actual=record.CopyRegion(row[1]);Need(actual.Length==int.Parse(row[2])&&Hash(actual)==row[3],"Original2250 complete "+next.Seed+" / "+row[1]);buffers++;}
                    Need(string.Join(",",record.CopyVisitedSlots())=="4,5,6,7,8,9,10,11"&&record.MovedFleets==0&&record.ResourceMembers==0,"Installation-only second core");
                }
                Need(buffers==72&&completed.Count==4,"Four histories, not72 gameplay scenarios");
            });
            check("Second scenario member waits advance1to2 with original neutral due overrides and lost-contact task pop",delegate
            {
                Need(completed.Count==4,"Original-state comparison prerequisite");
                for(int n=0;n<4;n++)
                {
                    var old=starts[n].Current;var next=completed[n].Current;byte[] before=old.CopyRegion("Runtime"),after=next.CopyRegion("Runtime"),fleets=next.CopyRegion("Fleets");int transitions=0,forced=0;
                    for(int actor=0;actor<250;actor++)for(int member=0;member<6;member++)
                    {
                        int at=actor*312+212+member*4;if(I(before,at)==I(after,at))continue;
                        Need(I(before,at)==1&&I(after,at)==2,"Only recovered wait-to-request boundary");transitions++;
                        if(W(fleets,actor*492+6)==-1){Need(I(after,actor*312+236+member*4)==2,"Neutral owner forces due2");forced++;}
                        else Need(I(before,actor*312+236+member*4)==I(after,actor*312+236+member*4),"CPU due retained");
                    }
                    string[] profile=PracticeScenarioOwnerGoldens.Profiles[n].Split(',');Need(transitions==int.Parse(profile[4])&&forced==int.Parse(profile[5]),"Native member transition totals");
                }
                byte[] initial=starts[3].Current.CopyRegion("Runtime"),final=completed[3].Current.CopyRegion("Runtime");Need(I(initial,99*312)==4&&I(final,99*312)!=4,"Fourth history loses task4 contact and pops it");
            });
            check("Second scenario action preserves all earlier history and exports and reset keeps the loaded start",delegate
            {
                Need(completed.Count==4,"Comparison prerequisite");var before=starts[0];var next=completed[0];Need(before.History.Count==32&&before.CanCompleteNextDecision&&next.History.Count==33&&!next.CanCompleteNextDecision&&!next.CanAdvance,"Separate finite action");
                foreach(string name in PracticeScenarioCycleGoldens.Pools)
                {
                    Need(Hash(before.Current.CopyRegion(name))==Hash(next.History[31].CopyRegion(name)),"Previous record preserved "+name);
                    byte[] bytes=next.Current.CopyRegion(name);string original=Hash(bytes);bytes[0]^=255;Need(Hash(next.Current.CopyRegion(name))==original,"No mutable exported pool "+name);
                }
                Need(next.Reset().History.Count==1&&next.Reset().Current.Visit==0&&next.Reset().Seed==0,"Reset retains loaded seed and discards continuation");
                var repeated=before.CompleteNextDecision();foreach(string name in PracticeScenarioCycleGoldens.Pools)Need(Hash(repeated.Current.CopyRegion(name))==Hash(next.Current.CopyRegion(name)),"Repeat from immutable same boundary "+name);
            });
            check("Scenario owner factories retain first-visit limits and reject unsupported phase member state and repeated continuation",delegate
            {
                Need(starts.Count==4,"Comparison prerequisite");var initial=starts[0].Reset();var before=starts[0];var final=completed[0];
                Need(Reject(delegate{initial.CompleteNextDecision();})&&Reject(delegate{initial.AdvanceTo(30).CompleteNextDecision();})&&Reject(delegate{final.CompleteNextDecision();})&&Reject(delegate{final.Advance();}),"Only BFF to C00 action admitted");
                byte[] ships=before.Current.CopyRegion("Ships"),fleets=before.Current.CopyRegion("Fleets"),runtime=before.Current.CopyRegion("Runtime");int actor=-1;
                for(int n=0;n<250&&actor<0;n++)for(int m=0;m<6;m++)if(I(runtime,n*312+212+m*4)==1){actor=n;break;}Need(actor>=0,"Original state1 fixture");
                var task=new byte[312];Array.Copy(runtime,actor*312,task,0,312);int chosen=actor,clock=(int)before.Current.Clock+40;
                Need(Reject(delegate{PracticeFleetMemberPreparation.ScenarioFirstVisit(programs,ships,fleets,task,chosen,clock,-1);}),"Legacy state0 factory still rejects state1");
                Need(Reject(delegate{PracticeFleetMemberPreparation.ScenarioContinuedVisit(programs,ships,fleets,task,chosen,clock,-1,1,0x13579bff);})&&Reject(delegate{PracticeFleetMemberPreparation.ScenarioContinuedVisit(programs,ships,fleets,task,chosen,clock,-1,3,0x13579c00);}),"Continued phase and participant bounds");
                BitConverter.GetBytes(2).CopyTo(task,212);Need(Reject(delegate{PracticeFleetMemberPreparation.ScenarioContinuedVisit(programs,ships,fleets,task,chosen,clock,-1,1,0x13579c00);}),"Reached state2 is observable but never executes firing here");
            });
        }
    }
}
