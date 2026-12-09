using System;using System.Drawing;using System.IO;using System.Threading;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeKeyHistoryFormChecks
    {
        static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}
        static T C<T>(Form f,string n)where T:Control{return(T)f.Controls.Find(n,true)[0];}
        static void Click(Form f,string n){C<Button>(f,n).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            PracticeFleetSelectionStudyModel loaded=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(loaded==null)loaded=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return loaded;};
            check("Keyboard history form keeps pending and loaded plans separate and phase inspection never advances source state",delegate{
                var m=load();using(var f=new PracticeKeyHistoryStudy(m.CreateKeyHistoryStudy(PracticeKeyHistoryChecks.Settled(m,640,0,92,23))))
                {
                    f.Show(owner);Application.DoEvents();Need(f.LoadedScenario==1&&f.State.Visits==0,"Default fresh-hold history");Click(f,"keyHistoryNext");Need(f.State.Visits==1&&f.State.State.Cache(37)==1&&f.State.State.Held(37)==1&&f.State.State.GoalX==195,"Original first visit");
                    var before=f.State;C<ComboBox>(f,"keyHistoryPhase").SelectedIndex=1;Need(Object.ReferenceEquals(before,f.State)&&f.DisplayedState.Cache(37)==2&&f.DisplayedState.Held(37)==1,"Read-only message phase before aging");Click(f,"keyHistoryNext");Need(f.State.Visits==2&&f.DisplayedState.Cache(37)==0&&f.DisplayedState.Held(37)==1&&f.State.State.GoalX==195,"Cached event expires while held persists");
                    C<ComboBox>(f,"keyHistoryScenario").SelectedIndex=8;Need(f.LoadedScenario==1&&f.State.Visits==2,"Pending plan held");Click(f,"keyHistoryReset");Need(f.State.Visits==0&&C<ComboBox>(f,"keyHistoryScenario").SelectedIndex==1,"Reset restores loaded plan");
                    C<ComboBox>(f,"keyHistoryScenario").SelectedIndex=8;Click(f,"keyHistoryLoad");Click(f,"keyHistoryNext");Need(f.State.Scenario==8&&f.State.State.Cache(37)==1&&f.State.State.Held(37)==0,"Repeat-only source event");Click(f,"keyHistoryComplete");Need(f.State.Visits==3&&!f.State.CanAdvance&&!C<Button>(f,"keyHistoryNext").Enabled&&!C<Button>(f,"keyHistoryComplete").Enabled,"Finite declared end");var end=f.State;f.Advance();f.Complete();Need(Object.ReferenceEquals(end,f.State),"No repeat at end");f.Close();
                }
            });
            check("Keyboard history minimum scrolling fresh-key focus and late disposal callbacks remain safe",delegate{
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{var m=load();using(var f=new PracticeKeyHistoryStudy(m.CreateKeyHistoryStudy(PracticeKeyHistoryChecks.Settled(m,420,4,91,15))))
                {
                    f.Show(owner);f.ClientSize=new Size(1000,700);Application.DoEvents();Click(f,"keyHistoryActionsJump");foreach(string n in new[]{"keyHistoryCanvas","keyHistoryStatus","keyHistoryNext","keyHistoryReset","keyHistoryDetailsJump","keyHistoryClose"}){var c=C<Control>(f,n);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Reachable "+n);}
                    Click(f,"keyHistoryDetailsJump");var pane=C<FlowLayoutPanel>(f,"keyHistoryControls");var d=C<TextBox>(f,"keyHistoryDetails");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(d.PointToScreen(Point.Empty)),d.Size)),"Complete source details reachable");Need(d.Text.Contains("outside this study")&&d.Text.Contains("not copied into the parent simulation"),"Visible source limits");
                    f.SynchronizeHeldKeys(true,true);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Escape,true);Need(f.State.Visits==0&&!f.IsDisposed,"Held focus keys suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);var one=f.State;f.StudyKey(Keys.Enter,true);Need(one.Visits==1&&Object.ReferenceEquals(one,f.State),"Fresh Enter advances once");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.Advance();f.Complete();f.LoadSelected();f.ResetStudy();f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);
                }Need(errors==0,"No UI thread errors");}finally{Application.ThreadException-=handler;}
            });
            check("Keyboard history real parent entry waits for source zoom and returns exact parent selection and history",delegate{
                var m=load();var grandparent=m.Parent.Current;int history=m.Parent.History.Count;using(var parent=new PracticeFleetSelectionStudy(m))
                {
                    parent.Show(owner);parent.ClientSize=new Size(1000,700);Application.DoEvents();Click(parent,"fleetSelectionKeyJump");var pane=C<FlowLayoutPanel>(parent,"fleetSelectionControls");var entry=C<Button>(parent,"fleetSelectionKeyOpen");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(entry.PointToScreen(Point.Empty)),entry.Size))&&!entry.Enabled,"Footer reaches disabled prerequisite entry");
                    for(int n=0;n<3;n++)parent.Advance();parent.ChooseStockedWeapon();Need(!entry.Enabled,"No entry before settled source scales");C<ComboBox>(parent,"fleetSelectionScaleOption").SelectedIndex=0;parent.ApplyScaleCall();Need(entry.Enabled,"Settled source enables history");var before=parent.State;bool opened=false,correct=false;
                    using(var timer=new System.Windows.Forms.Timer{Interval=50}){timer.Tick+=delegate{PracticeKeyHistoryStudy child=null;foreach(Form f in Application.OpenForms)if(f is PracticeKeyHistoryStudy)child=(PracticeKeyHistoryStudy)f;if(child==null)return;timer.Stop();opened=true;child.Advance();correct=child.State.Visits==1&&child.State.State.Cache(37)==1&&child.State.State.Held(37)==1;child.Close();};timer.Start();Click(parent,"fleetSelectionKeyJump");Click(parent,"fleetSelectionKeyOpen");timer.Stop();}
                    Need(opened&&correct&&Object.ReferenceEquals(before,parent.State)&&parent.Enabled,"Actual modal entry and exact parent return");parent.Close();
                }Need(Object.ReferenceEquals(grandparent,m.Parent.Current)&&history==m.Parent.History.Count&&m.Parent.Current.World.Visit==512,"Grandparent world/history held");
            });
        }
    }
}
