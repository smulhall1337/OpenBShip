using System;using System.IO;using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeScenarioCycleChecks
    {
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}
        static bool Reject(Action a){try{a();return false;}catch(InvalidOperationException){return true;}catch(ArgumentException){return true;}}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));var completed=new List<PracticeScenarioCycleState>();
            check("Scenario first cycle matches2304 complete original buffers across four32-visit histories",delegate
            {
                int count=0,moved=0,resources=0,frame=0;
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var state=PracticeScenarioCycleState.Create(programs,map,presets,seed);
                    for(int visit=0;visit<32;visit++)
                    {
                        if(visit>0)state=state.Advance();var current=state.Current;string[] metadata=PracticeScenarioCycleGoldens.Frames[frame++].Split(',');
                        Need(metadata[0]==seed.ToString()&&metadata[1]==visit.ToString()&&metadata[2]==current.Clock.ToString()&&metadata[3]==current.Phase.ToString()&&metadata[4]==current.Cursor.ToString()&&metadata[5]==current.Cycles.ToString()&&metadata[6]==current.Random.ToString(),"Original clock/phase/cursor/cycle/RNG "+seed+" / "+visit);
                        Need(current.SelectedFleet==91&&current.SelectedUnit==175,"Source selection stays distinct");
                        string[] hashes=metadata[7].Split('|');Need(hashes.Length==18,"Complete18pool record");
                        for(int pool=0;pool<18;pool++){string[] original=PracticeScenarioCycleGoldens.Catalog[int.Parse(hashes[pool])].Split(',');string name=PracticeScenarioCycleGoldens.Pools[pool];byte[] bytes=current.CopyRegion(name);Need(original[0]==name&&bytes.Length==int.Parse(original[1])&&Hash(bytes)==original[2],"Complete original2235 "+seed+" / "+visit+" / "+name);count++;}
                        moved+=current.MovedFleets;resources+=current.ResourceMembers;
                    }
                    Need(state.Current.Visit==31&&state.Current.Cursor==4&&state.Current.Cycles==1&&state.Current.Phase==0x13579bff&&!state.CanAdvance,"Actual first wrap and stop before next aligned AI");
                    int[] slots=state.Current.CopyVisitedSlots();Need(string.Join(",",slots)=="248,249,0,1,2,3","Partial last batch and wrapped second batch");completed.Add(state);
                }
                Need(count==2304&&frame==128&&moved==19&&resources==8,"Finite four histories, not2304 gameplays");
            });
            check("Scenario cycle batched actions and reset preserve immutable applied history",delegate
            {
                Need(completed.Count==4,"Completed comparison prerequisite");var full=completed[0];var initial=full.History[0];var reset=full.Reset();Need(reset.Seed==0&&reset.Current.Visit==0&&reset.History.Count==1&&reset.Current.Clock==initial.Clock,"Reset keeps loaded start");
                var active=reset.AdvanceTo(15);Need(active.Current.MovedFleets==2&&active.Current.ResourceMembers==2&&active.Current.Cursor==128,"First scheduled active bodies");
                Need(W(active.Current.CopyRegion("Fleets"),126*492+14)==222&&W(initial.CopyRegion("Fleets"),126*492+14)==220,"Earlier record never mutated");
                var second=active.AdvanceTo(31);foreach(string name in PracticeScenarioCycleGoldens.Pools)Need(Hash(second.Current.CopyRegion(name))==Hash(full.Current.CopyRegion(name)),"Batched versus one-step action "+name);
                foreach(string name in PracticeScenarioCycleGoldens.Pools){byte[] exported=second.Current.CopyRegion(name);string before=Hash(exported);exported[0]^=255;Need(Hash(second.Current.CopyRegion(name))==before,"Owned export "+name);}
                int[] visited=second.Current.CopyVisitedSlots();visited[0]=9;Need(second.Current.CopyVisitedSlots()[0]==248,"Visited slot export isolated");
            });
            check("Scenario cycle rejects wrong startup boundaries and stops without changing completed state",delegate
            {
                var cold=PracticeScenarioState.Create(programs,map,presets,0);Need(Reject(delegate{PracticeScenarioCycleState.FromCore(cold);}),"Cold input rejected");
                var decision=cold.Initialize().FinishArrivals().FirstDecision();Need(Reject(delegate{PracticeScenarioCycleState.FromCore(decision);}),"Decision needs complete core");
                var core=decision.CompleteFirstWorldCore();var copied=PracticeScenarioCycleState.FromCore(core);Need(core.History.Count==28&&core.Current.Phase==0x13579be0&&core.Current.WorldCursor==8&&core.CanFollow,"Parent state preserved when child opens");
                Need(Reject(delegate{PracticeScenarioCycleState.FromCore(core.FollowingSourcePass());}),"Following AI-only record is not a world step");
                var full=completed[0];string before=Hash(full.Current.CopyRegion("Fleets"));Need(Reject(delegate{full.Advance();})&&Reject(delegate{copied.AdvanceTo(-1);})&&Reject(delegate{copied.AdvanceTo(32);}),"Finite source boundary");Need(Hash(full.Current.CopyRegion("Fleets"))==before&&full.History.Count==32,"Failed action does not publish state");
            });
            check("Scenario cycle keeps real secondary objects and rejects positive enemy contacts",delegate
            {
                var state=completed[0].Reset();byte[] fleets=state.Current.CopyRegion("Fleets"),secondary=state.Current.CopyRegion("SecondaryObjects");int active=0;for(int n=0;n<125;n++)if(BitConverter.ToInt32(secondary,n*492)!=0)active++;Need(active==64,"All original secondary objects retained");
                PracticeScenarioCycleState.RequireNoSecondaryContact(fleets,secondary,new[]{126});
                BitConverter.GetBytes(1).CopyTo(secondary,0);BitConverter.GetBytes((short)0).CopyTo(secondary,6);BitConverter.GetBytes((short)W(fleets,126*492+12)).CopyTo(secondary,12);BitConverter.GetBytes((short)W(fleets,126*492+14)).CopyTo(secondary,14);string before=Hash(fleets);
                bool rejected=false;try{PracticeScenarioCycleState.RequireNoSecondaryContact(fleets,secondary,new[]{126});}catch(NotSupportedException){rejected=true;}Need(rejected&&Hash(fleets)==before,"Positive actual AABB predicate rejected without mutation");
            });
        }
    }
}
