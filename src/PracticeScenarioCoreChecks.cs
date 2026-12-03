using System;using System.IO;using System.Collections.Generic;
namespace FleetLab
{
 internal static class PracticeScenarioCoreChecks
 {
  static void Need(bool b,string message){if(!b)throw new InvalidDataException(message);}static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}}
  static int Digests(PracticeScenarioState state,string stage)
  {
   int count=0;foreach(string line in PracticeScenarioCoreGoldens.Buffers)
   {
    string[] row=line.Split(',');if(row[0]!=state.Seed.ToString()||row[1]!=stage)continue;byte[] bytes;
    switch(row[2]){case "Runtime":bytes=state.Current.CopyRuntime();break;case "Shared":bytes=state.Current.CopyShared();break;case "Tables":bytes=state.Startup.Ai.CopyTables();break;case "Rows":bytes=state.Startup.Ai.CopyRows();break;case "Candidates":bytes=state.Current.CopyCandidates();break;case "Columns":bytes=state.Startup.CopyColumns();break;default:bytes=state.Current.CopyRegion(row[2]);break;}
    Need(PracticeScenarioResources.Hash(bytes)==row[3],"Complete original2200 "+state.Seed+" / "+stage+" / "+row[2]);count++;
   }
   Need(count==17,"Exact core original buffer extent");return count;
  }
  internal static void Run(Action<string,Action> check,string assets)
  {
   string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));var cores=new List<PracticeScenarioState>();
   check("Scenario first world core and following pass match136 complete original buffers across four histories",delegate
   {
    int count=0;foreach(uint seed in PracticeScenarioResources.Seeds)
    {
     var decision=PracticeScenarioState.Create(programs,map,presets,seed).Initialize().FinishArrivals().FirstDecision();Need(decision.CanCompleteCore&&!decision.Current.CoversFirstWorldCore&&decision.Current.WorldCursor==0,"First decision leaves optional core pending");
     var core=decision.CompleteFirstWorldCore();Need(core.Current.Stage==PracticeScenarioStage.Core&&core.Current.CoversFirstWorldCore&&core.Current.WorldCursor==8&&core.Current.VisibilityChanges==(seed==143514006?7:5)&&core.History.Count==28&&core.CanFollow&&!core.CanCompleteCore,"Source core cursor and local visibility");
     Need(core.Current.Phase==decision.Current.Phase&&core.Current.Clock==decision.Current.Clock&&core.Current.Random==decision.Current.Random&&core.Current.SelectedFleet==91&&core.Current.SelectedUnit==175,"Held phase, game clock, RNG and source selection");count+=Digests(core,"Core");
     var following=core.FollowingSourcePass();Need(following.History.Count==29&&following.Current.CoversFirstWorldCore&&following.Current.WorldCursor==8&&following.Current.Phase==0x13579be1&&following.Current.Clock==core.Current.Clock&&following.Current.Random==core.Current.Random,"Following source phase retains core coverage");count+=Digests(following,"Following");cores.Add(core);
    }
    Need(count==136&&cores.Count==4,"Four histories, not136 gameplay scenarios");
   });
   check("Scenario core history visibility fields reset and unsupported action boundaries remain isolated",delegate
   {
    Need(cores.Count==4,"Core prerequisite");foreach(var core in cores)
    {
     var before=core.History[26];var current=core.Current;byte[] old=before.CopyRegion("Fleets"),now=current.CopyRegion("Fleets");int changed=0;
     for(int n=0;n<old.Length;n++)if(old[n]!=now[n]){Need(n%492==467||n%492==480,"Only compared visibility bytes changed");changed++;}
     Need(changed==current.VisibilityChanges&&old[62*492+467]==0&&now[62*492+467]==1&&before.WorldCursor==0&&!before.CoversFirstWorldCore,"Historical CPU and local views remain separate");
     string hash=PracticeScenarioResources.Hash(now);now[62*492+467]=255;Need(PracticeScenarioResources.Hash(current.CopyRegion("Fleets"))==hash,"Core export isolated");
     Need(Reject(delegate{core.CompleteFirstWorldCore();})&&Reject(delegate{core.FirstDecision();})&&Reject(delegate{core.NextArrival();}),"One core boundary only");
     var following=core.FollowingSourcePass();Need(!following.CanCompleteCore&&Reject(delegate{following.CompleteFirstWorldCore();}),"No late backfill after next phase");
     var reset=following.Reset();Need(reset.CanInitialize&&!reset.CanCompleteCore&&!reset.Current.CoversFirstWorldCore&&reset.Current.WorldCursor==0&&reset.Seed==core.Seed,"Reset keeps seed and clears applied core");
    }
    var cold=PracticeScenarioState.Create(programs,map,presets,0);Need(Reject(delegate{cold.CompleteFirstWorldCore();}),"Cold core refused");
    var legacy=PracticeScenarioState.Create(programs,map,presets,0,false).Initialize().FinishArrivals().FirstDecision();Need(!legacy.CanCompleteCore&&Reject(delegate{legacy.CompleteFirstWorldCore();})&&legacy.FollowingSourcePass().Current.Phase==33,"Earlier supplied32 comparison retained");
    var decisionOnly=PracticeScenarioState.Create(programs,map,presets,0).Initialize().FinishArrivals().FirstDecision().FollowingSourcePass();Need(decisionOnly.History.Count==28&&!decisionOnly.Current.CoversFirstWorldCore&&decisionOnly.Current.WorldCursor==0&&!decisionOnly.CanCompleteCore,"Earlier decision-only public path retained");
   });
  }
 }
}
