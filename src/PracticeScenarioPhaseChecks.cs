using System;
using System.IO;
using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeScenarioPhaseChecks
    {
        static void Need(bool value,string message){if(!value)throw new InvalidDataException(message);}
        static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}}
        static void Digests(PracticeScenarioState state,string[] goldens,int expected)
        {
            int count=0;foreach(string line in goldens)
            {
                string[] row=line.Split(',');if(row[0]!=state.Seed.ToString())continue;byte[] actual;
                switch(row[1])
                {
                    case "Runtime":actual=state.Current.CopyRuntime();break;
                    case "Shared":actual=state.Current.CopyShared();break;
                    case "Tables":actual=state.Startup.Ai.CopyTables();break;
                    case "Rows":actual=state.Startup.Ai.CopyRows();break;
                    case "Candidates":actual=state.Current.CopyCandidates();break;
                    case "Columns":actual=state.Startup.CopyColumns();break;
                    default:actual=state.Current.CopyRegion(row[1]);break;
                }
                Need(PracticeScenarioResources.Hash(actual)==row[2],"Original2177 complete buffer "+row[0]+" / "+state.Current.Stage+" / "+row[1]);count++;
            }
            Need(count==expected,"Exact original buffer extent");
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            var states=new List<PracticeScenarioState>();
            check("Scenario carried startup phase reaches first original decision with64 complete buffer digests",delegate
            {
                foreach(string profile in PracticeScenarioPhaseGoldens.Profiles)
                {
                    string[] row=profile.Split(',');uint seed=uint.Parse(row[0]);var cold=PracticeScenarioState.Create(programs,map,presets,seed);
                    Need(cold.CarriesStartupPhase&&cold.Current.Phase==uint.Parse(row[1])&&!cold.Current.PrefixMarkerAfter.HasValue,"Supplied initial counter");
                    Need(Reject(delegate{cold.FollowingSourcePass();}),"No cold continuation");var initialized=cold.Initialize();Need(Reject(delegate{initialized.FollowingSourcePass();}),"No pre-decision continuation");
                    var ready=initialized.FinishArrivals();foreach(var record in ready.History)Need(record.Phase==cold.Current.Phase&&!record.PrefixMarkerAfter.HasValue,"Startup and arrivals retain counter");
                    var state=ready.FirstDecision();var r=state.Current;
                    Need(r.Phase==uint.Parse(row[2])&&r.PrefixMarkerAfter==0&&r.Clock==uint.Parse(row[4])&&r.Random==uint.Parse(row[5])&&r.SelectedFleet==int.Parse(row[6])&&r.SelectedUnit==int.Parse(row[7])&&r.Waypoint==int.Parse(row[8]),"Original2177 carried scalar context");
                    Need(ready.History.Count==26&&state.History.Count==27&&state.CanFollow&&!state.CanDecide,"First decision action boundary");Digests(state,PracticeScenarioPhaseGoldens.First,16);states.Add(state);
                }
                Need(states.Count==4,"Four controlled histories, not arbitrary phases");
            });
            check("Scenario following unaligned return preserves68 original buffers and owned history with bounded actions",delegate
            {
                Need(states.Count==4,"First carried decision prerequisite");for(int n=0;n<states.Count;n++)
                {
                    var before=states[n];var after=before.FollowingSourcePass();var r=after.Current;string[] row=PracticeScenarioPhaseGoldens.Profiles[n].Split(',');
                    Need(r.Phase==uint.Parse(row[3])&&r.PrefixMarkerAfter==0&&r.Clock==before.Current.Clock&&r.Random==before.Current.Random&&r.SelectedFleet==91&&r.SelectedUnit==175&&r.Waypoint==-1,"Following held source context");
                    Need(r.Stage==PracticeScenarioStage.Following&&after.History.Count==28&&before.History.Count==27&&before.CanFollow&&!after.CanFollow&&!after.CanDecide&&!after.CanArrive,"One following pass then stop");
                    Need(r.MemberVisits==0&&r.GoalEmissions==0&&r.ServiceDestinations==0&&r.RouteRequests==0,"No new aligned-decision callbacks");Digests(after,PracticeScenarioPhaseGoldens.Following,17);
                    Need(Reject(delegate{after.FollowingSourcePass();})&&Reject(delegate{after.FirstDecision();})&&Reject(delegate{after.NextArrival();}),"Unsupported continuation refuses clearly");
                    byte[] shared=r.CopyShared();Need(shared.Length==78560,"Observed complete comparison backing");for(int k=78000;k<78560;k++)Need(shared[k]==(k<78016?0xA7:0),"Supplied canary/zero tail, not natural allocation");
                    string hash=PracticeScenarioResources.Hash(shared);shared[78000]^=1;Need(PracticeScenarioResources.Hash(r.CopyShared())==hash&&PracticeScenarioResources.Hash(before.Current.CopyShared())==hash,"Exports and earlier record remain immutable");
                    var reset=after.Reset();Need(reset.CarriesStartupPhase&&reset.Seed==after.Seed&&reset.CanInitialize&&reset.Current.Phase==0x13579bdf,"Reset retains applied carried profile");
                }
                var legacy=PracticeScenarioState.Create(programs,map,presets,0,false).Initialize().FinishArrivals().FirstDecision();
                Need(!legacy.CarriesStartupPhase&&legacy.Current.Phase==32&&legacy.FollowingSourcePass().Current.Phase==33&&!legacy.Reset().CarriesStartupPhase,"Earlier supplied32 comparison retained explicitly");
            });
        }
    }
}
