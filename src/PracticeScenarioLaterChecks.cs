using System;using System.IO;using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeScenarioLaterChecks
    {
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static bool Reject(Action a){try{a();return false;}catch(InvalidOperationException){return true;}catch(ArgumentException){return true;}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));var starts=new List<PracticeScenarioCycleState>();var completed=new List<PracticeScenarioCycleState>();
            check("Following scenario cycle matches2232 complete original2278 buffers and all124 clock/phase/scheduler/random records",delegate
            {
                int frames=0,buffers=0;
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var state=PracticeScenarioCycleState.Create(programs,map,presets,seed).AdvanceTo(31).CompleteNextDecision();starts.Add(state);
                    for(int visit=33;visit<64;visit++)
                    {
                        state=state.AdvanceFollowingCycle();var record=state.Current;string[] row=PracticeScenarioLaterGoldens.Frames[frames++].Split(',');
                        Need(row[0]==seed.ToString()&&row[1]==visit.ToString()&&row[2]==record.Clock.ToString()&&row[3]==record.Phase.ToString()&&row[4]==record.Cursor.ToString()&&row[5]==record.Cycles.ToString()&&row[6]==record.Random.ToString(),"Native2278 frame "+seed+" / "+visit);
                        string[] indexes=row[7].Split('|');Need(indexes.Length==18,"Complete18pools");
                        for(int pool=0;pool<18;pool++){string[] value=PracticeScenarioLaterGoldens.Catalog[int.Parse(indexes[pool])].Split(',');string name=PracticeScenarioCycleGoldens.Pools[pool];byte[] bytes=record.CopyRegion(name);Need(value[0]==name&&bytes.Length==int.Parse(value[1])&&Hash(bytes)==value[2],"Complete original2278 "+seed+" / "+visit+" / "+name);buffers++;}
                    }
                    Need(state.History.Count==64&&state.Current.Visit==63&&state.Current.Phase==0x13579c1f&&state.Current.Cursor==8&&state.Current.Cycles==2&&!state.CanAdvanceFollowingCycle,"Second scheduler wrap and stop before third AI");completed.Add(state);
                }
                Need(frames==124&&buffers==2232,"Four31visit histories, not2232gameplay scenarios");
            });
            check("Following cycle retains member requests while applying shifted scheduler movement resources and partial wrap",delegate
            {
                Need(completed.Count==4,"Comparison prerequisite");int moved=0,resources=0;
                for(int n=0;n<4;n++)
                {
                    var state=completed[n];string runtime=Hash(state.History[32].CopyRegion("Runtime"));uint random=state.History[32].Random;
                    for(int visit=33;visit<64;visit++){var record=state.History[visit];moved+=record.MovedFleets;resources+=record.ResourceMembers;Need(Hash(record.CopyRegion("Runtime"))==runtime&&record.Random==random&&record.RouteCallbacks==0,"No aligned member firing/random change on unaligned cores");}
                    Need(state.History[46].ResourceMembers==2&&state.History[47].MovedFleets==(n==1?3:4)&&state.History[48].MovedFleets==1,"Partial preceding wrap shifts active batches");
                    Need(string.Join(",",state.History[62].CopyVisitedSlots())=="244,245,246,247,248,249"&&string.Join(",",state.Current.CopyVisitedSlots())=="0,1,2,3,4,5,6,7","Actual partial second wrap");
                }
                Need(moved==19&&resources==8,"Native movement/resource totals");Need(W(completed[0].Current.CopyRegion("Fleets"),126*492+14)==224,"Seed0 second scheduled movement");
                byte[] ships=completed[0].Current.CopyRegion("Ships"),fleets=completed[0].Current.CopyRegion("Fleets");int unit=(int)((BitConverter.ToUInt32(fleets,120*492+16)-0x4fc340)/268);Need(W(ships,unit*268+96)==1990,"AWACS next resource decrement");
            });
            check("Following cycle batched actions exports history and reset preserve the original applied boundary",delegate
            {
                Need(starts.Count==4,"Comparison prerequisite");var before=starts[0];var full=completed[0];var batched=before.AdvanceFollowingTo(47).AdvanceFollowingTo(63);
                Need(before.Current.Visit==32&&before.History.Count==33&&before.CanAdvanceFollowingCycle,"Boundary remains immutable");
                foreach(string name in PracticeScenarioCycleGoldens.Pools){Need(Hash(batched.Current.CopyRegion(name))==Hash(full.Current.CopyRegion(name)),"Batched/source-step result "+name);Need(Hash(full.History[32].CopyRegion(name))==Hash(before.Current.CopyRegion(name)),"Earlier decision preserved "+name);byte[] exported=full.Current.CopyRegion(name);string hash=Hash(exported);exported[0]^=255;Need(Hash(full.Current.CopyRegion(name))==hash,"Owned export "+name);}
                var reset=full.Reset();Need(reset.Seed==0&&reset.Current.Visit==0&&reset.History.Count==1&&!reset.CanAdvanceFollowingCycle,"Reset returns to loaded first core");
            });
            check("Following cycle rejects early out-of-range and third-decision actions without changing completed history",delegate
            {
                Need(completed.Count==4,"Comparison prerequisite");var early=starts[0].Reset();Need(Reject(delegate{early.AdvanceFollowingCycle();})&&Reject(delegate{early.AdvanceTo(31).AdvanceFollowingCycle();}),"Second AI required first");
                var before=starts[0];Need(Reject(delegate{before.AdvanceFollowingTo(31);})&&Reject(delegate{before.AdvanceFollowingTo(64);}),"Compared interval only");var full=completed[0];string hash=Hash(full.Current.CopyRegion("Fleets"));
                Need(Reject(delegate{full.AdvanceFollowingCycle();})&&Reject(delegate{full.CompleteNextDecision();})&&Reject(delegate{full.Advance();}),"No hidden third AI or repeated first-cycle step");Need(full.History.Count==64&&Hash(full.Current.CopyRegion("Fleets"))==hash,"Rejected actions publish no state");
            });
        }
    }
}
