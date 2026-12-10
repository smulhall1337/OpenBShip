using System;using System.IO;
namespace FleetLab
{
 internal static class PracticeScaleCommandModelChecks
 {
  static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}static bool Reject(Action a){try{a();return false;}catch(ArgumentException){return true;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}}
  internal static void Run(Action<string,Action> check,string assets)
  {
   PracticeFleetSelectionStudyModel loaded=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(loaded==null)loaded=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return loaded;};
   check("Scale-command study completes six source plans in both rawstates while retaining exact parent world/history",delegate{
    var m=load();var parent=m.Parent.Current;int history=m.Parent.History.Count;
    foreach(int fleet in new[]{91,92}){var source=PracticeKeyHistoryChecks.Settled(m,640,0,fleet,fleet==91?15:23);var study=m.CreateScaleCommandStudy(source);string ships=PracticeInputUiState.Hash(source.Copy("Ships"));
     for(int plan=0;plan<6;plan++)foreach(int game in new[]{2,20}){var initial=study.Create(plan,game);var step=initial;while(step.CanAdvance)step=study.Advance(step);var complete=study.Complete(initial);Need(step.State.Desired==complete.State.Desired&&step.State.Mode==complete.State.Mode&&step.State.ScaleX==complete.State.ScaleX&&step.State.Hit==complete.State.Hit&&step.CopyPhases().Length<=29,"Bounded stepped/complete agreement");Need(initial.State.Phase==0&&initial.State.GoalX==0&&study.Reset(step).State.Phase==0,"Initial snapshot andreset");Need(!step.CanAdvance&&Reject(delegate{study.Advance(step);}),"Finite endpoint");int desired=plan==0?source.DesiredZoom+6:plan==1?21:plan==2?141:plan==3?9:plan==4?147:27;Need(step.State.Desired==desired&&step.State.ScaleX==desired&&step.State.ScaleY==desired*2/3&&step.State.Mode==(plan==1||plan==3?0:9),"Readable source endpoints");}
     Need(Object.ReferenceEquals(source,study.Baseline)&&ships==PracticeInputUiState.Hash(source.Copy("Ships")),"Exact selectedparent andworld pools held");
    }Need(Object.ReferenceEquals(parent,m.Parent.Current)&&history==m.Parent.History.Count&&m.Parent.Current.World.Visit==512,"Grandparent512/history held");
   });
   check("Scale study rejects unfinished or foreign entries and phase-list inspection cannot mutate its history",delegate{
    var m=load();var source=PracticeKeyHistoryChecks.Settled(m,420,4,92,23);var study=m.CreateScaleCommandStudy(source);Need(Reject(delegate{m.CreateScaleCommandStudy(m.Create(420,4,92));}),"Unfinished entry rejected");var other=m.CreateScaleCommandStudy(source);var initial=study.Create(1,2);Need(Reject(delegate{other.Advance(initial);})&&Reject(delegate{study.Create(-1,2);})&&Reject(delegate{study.Create(6,2);})&&Reject(delegate{study.Create(0,3);}),"Foreign/out-of-scope choices");var first=study.Advance(initial);var list=first.CopyPhases();list[0]=null;Need(first.CopyPhases()[0]!=null&&initial.State.Mode==9&&first.State.Mode==0&&first.State.ScaleX==147,"Immutablephase list and immediate mode0 keyboard transition");var reset=study.Reset(first);Need(reset.Scenario==1&&reset.GameState==2&&reset.CopyPhases().Length==1,"Resetloadedplan");
   });
  }
 }
}
