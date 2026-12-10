using System;using System.Collections.Generic;
namespace FleetLab
{
 internal sealed class PracticeScaleCommandPhase
 {
  internal readonly string Name;internal readonly PracticeScaleCommandState State;
  internal PracticeScaleCommandPhase(string name,PracticeScaleCommandState state){Name=name;State=state;}
 }
 internal sealed class PracticeScaleCommandSnapshot
 {
  readonly PracticeScaleCommandPhase[] phases;
  internal readonly PracticeScaleCommandModel Owner;
  internal readonly int Scenario,GameState;
  internal PracticeScaleCommandState State{get{return phases[phases.Length-1].State;}}
  internal bool CanAdvance{get{return State.Phase<4;}}
  internal PracticeScaleCommandSnapshot(PracticeScaleCommandModel owner,int scenario,int game,PracticeScaleCommandPhase[] history){Owner=owner;Scenario=scenario;GameState=game;phases=(PracticeScaleCommandPhase[])history.Clone();}
  internal PracticeScaleCommandPhase[] CopyPhases(){return(PracticeScaleCommandPhase[])phases.Clone();}
 }
 // Six finite comparisons, with supplied initial scales and cached values.
 // This sequencer is a modern inspection aid, not an original frame loop.
 internal sealed class PracticeScaleCommandModel
 {
  static readonly string[] Plans={"Increase from the weapon scale","Decrease 27 to 21: fleet controls","Both keys: 147 becomes 141","Both keys with option 0: 147 then 9","No key: camera recentres at 147","Decrease 33 to 27: keep mode 9"};
  readonly byte[][] pools;readonly byte[] roster;readonly PracticeUiFont font;readonly string[] labels,names;readonly short initialHit;
  internal readonly PracticeFleetSelectionSnapshot Baseline;
  internal readonly PracticeScenarioCallerState Parent;
  internal PracticeScaleCommandModel(PracticeFleetSelectionStudyModel owner,PracticeFleetSelectionSnapshot source,PracticeUiFont sourceFont,string[] commands,string[] unitNames)
  {
   if(owner==null||source==null||sourceFont==null||commands==null||unitNames==null)throw new ArgumentNullException("source");
   if(source.Stage!=4||source.Choice==null||source.Mode!=9||source.Popup!=0||source.Opaque!=1||source.ScaleX!=source.DesiredZoom||source.ScaleY!=source.DesiredZoom*2/3)throw new InvalidOperationException("Choose a compared stocked weapon and reach its source scale first.");
   Baseline=source;Parent=owner.Parent;font=sourceFont;labels=(string[])commands.Clone();names=(string[])unitNames.Clone();pools=source.CopyPools();pools[4]=source.Copy("PaintedPrimary");roster=source.Copy("Roster");
   initialHit=PracticeFleetScaledPick.Resolve(pools[4],roster,320,240,source.Fleet,source.DesiredZoom,source.DesiredZoom,source.DesiredZoom*2/3,(short)source.Fleet).Code;
  }
  internal static string Name(int scenario){if(scenario<0||scenario>=Plans.Length)throw new ArgumentOutOfRangeException("scenario");return Plans[scenario];}
  internal PracticeScaleCommandSnapshot Create(int scenario,int game)
  {
   Name(scenario);if(game!=2&&game!=20)throw new NotSupportedException("Compared raw source states 2/20 only.");
   int desired=scenario==0?Baseline.DesiredZoom:scenario==1?27:scenario==5?33:147,scale=scenario==0?Baseline.DesiredZoom:147,option=scenario==3?0:1;byte mask=(byte)(scenario==0?1:scenario==1||scenario==5?2:scenario==4?0:3);
   var state=new PracticeScaleCommandState(pools,Baseline.Fleet,Baseline.Width,font,labels,names,desired,scale,option,game,mask,0,640,initialHit,(short)Baseline.Fleet);
   return new PracticeScaleCommandSnapshot(this,scenario,game,new[]{new PracticeScaleCommandPhase("Supplied",state)});
  }
  void Owned(PracticeScaleCommandSnapshot state){if(state==null)throw new ArgumentNullException("state");if(!Object.ReferenceEquals(state.Owner,this))throw new InvalidOperationException("A comparison belongs to the study that created it.");}
  internal PracticeScaleCommandSnapshot Reset(PracticeScaleCommandSnapshot state){Owned(state);return Create(state.Scenario,state.GameState);}
  internal PracticeScaleCommandSnapshot Advance(PracticeScaleCommandSnapshot snapshot)
  {
   Owned(snapshot);if(!snapshot.CanAdvance)throw new InvalidOperationException("Comparison complete;reset or load another plan.");var state=snapshot.State;string name;
   if(state.Phase==0){state=state.Keyboard();name="Keyboard";}
   else if(state.Phase==1||state.Phase==2&&!state.Stable){state=state.Zoom();name="Scale call "+state.ZoomCalls+(state.Stable?" (stable)":"");}
   else if(state.Phase==2){state=state.Camera();name="Camera";}
   else{state=state.Query(roster);name="Diagnostic pick";}
   var phases=new List<PracticeScaleCommandPhase>(snapshot.CopyPhases());phases.Add(new PracticeScaleCommandPhase(name,state));return new PracticeScaleCommandSnapshot(this,snapshot.Scenario,snapshot.GameState,phases.ToArray());
  }
  internal PracticeScaleCommandSnapshot Complete(PracticeScaleCommandSnapshot state){Owned(state);for(int n=0;n<28&&state.CanAdvance;n++)state=Advance(state);if(state.CanAdvance)throw new InvalidOperationException("Comparison exceeded its verified finite bound.");return state;}
 }
}
