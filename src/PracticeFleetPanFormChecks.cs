using System;using System.IO;using System.Drawing;using System.Threading;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeFleetPanFormChecks
    {
        static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            PracticeFleetSelectionStudyModel model=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return model;};
            check("Fleet pan form applies one loaded supplied case and preserves pending selectors through reset",delegate
            {
                var m=load();using(var f=new PracticeFleetPanStudy(m.CreatePanStudy(PracticeFleetPanChecks.Settled(m,640,0,92,23))))
                {
                    f.Show(owner);Application.DoEvents();Need(f.State==null&&f.LoadedGoal==0&&f.LoadedPixel==4&&f.LoadedMask==0,"Default supplied case");Click(f,"fleetPanApply");Need(f.State.GoalX==195&&f.State.GoalY==505&&f.State.Step==10&&!C<Button>(f,"fleetPanApply").Enabled,"Original one right-edge tail");
                    C<ComboBox>(f,"fleetPanGoal").SelectedIndex=1;C<ComboBox>(f,"fleetPanPixel").SelectedIndex=11;Need(f.LoadedGoal==0&&f.State.GoalX==195,"Pending selectors do not alter case");Click(f,"fleetPanReset");Need(f.State==null&&C<ComboBox>(f,"fleetPanGoal").SelectedIndex==0,"Reset restores loaded choice");
                    C<ComboBox>(f,"fleetPanGoal").SelectedIndex=1;C<ComboBox>(f,"fleetPanPixel").SelectedIndex=11;Click(f,"fleetPanLoad");Click(f,"fleetPanApply");Need(f.State.GoalX==10&&f.State.GoalY==0,"Sequential corner clamp");Click(f,"fleetPanReset");C<ComboBox>(f,"fleetPanMask").SelectedIndex=2;Click(f,"fleetPanLoad");Click(f,"fleetPanApply");Need(f.State.GoalX==0&&f.State.GoalY==0&&f.State.CameraX==0&&f.State.CameraY==0,"Blocked edge still copies supplied goal in explicit camera call");f.Close();
                }
            });
            check("Fleet pan minimum layout fresh-key focus and late close callbacks remain safe",delegate
            {
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{var m=load();using(var f=new PracticeFleetPanStudy(m.CreatePanStudy(PracticeFleetPanChecks.Settled(m,420,4,91,15))))
                {
                    f.Show(owner);f.ClientSize=new Size(1000,700);Application.DoEvents();Click(f,"fleetPanActionsJump");foreach(string name in new[]{"fleetPanCanvas","fleetPanStatus","fleetPanApply","fleetPanClose","fleetPanDetailsJump"}){var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Reachable "+name);}
                    Click(f,"fleetPanDetailsJump");var pane=C<FlowLayoutPanel>(f,"fleetPanControls");var details=C<TextBox>(f,"fleetPanDetails");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(details.PointToScreen(Point.Empty)),details.Size)),"Source details reachable");Need(details.Text.Contains("explicitly outside this study")&&details.Text.Contains("not the original rendered scene"),"Visible scope");
                    f.SynchronizeHeldKeys(true,true);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Escape,true);Need(f.State==null&&!f.IsDisposed,"Held focus keys suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);var state=f.State;f.StudyKey(Keys.Enter,true);Need(state!=null&&Object.ReferenceEquals(state,f.State),"One fresh finite action");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.Apply();f.LoadSelected();f.ResetStudy();f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);
                }Need(errors==0,"No late UI exceptions");}finally{Application.ThreadException-=handler;}
            });
            check("Fleet pan real parent entry waits for zoom target and returns exact unchanged source state",delegate
            {
                var m=load();int history=m.Parent.History.Count;using(var parent=new PracticeFleetSelectionStudy(m))
                {
                    parent.Show(owner);Application.DoEvents();Need(!C<Button>(parent,"fleetSelectionPanOpen").Enabled,"Entry disabled before selection");for(int n=0;n<3;n++)parent.Advance();parent.ChooseStockedWeapon();Need(!C<Button>(parent,"fleetSelectionPanOpen").Enabled,"Entry disabled before settling");C<ComboBox>(parent,"fleetSelectionScaleOption").SelectedIndex=0;parent.ApplyScaleCall();Need(C<Button>(parent,"fleetSelectionPanOpen").Enabled,"Settled source entry enabled");var before=parent.State;bool opened=false,correct=false;
                    using(var timer=new System.Windows.Forms.Timer{Interval=50})
                    {
                        timer.Tick+=delegate{PracticeFleetPanStudy child=null;foreach(Form f in Application.OpenForms)if(f is PracticeFleetPanStudy)child=(PracticeFleetPanStudy)f;if(child==null)return;timer.Stop();opened=true;child.Apply();correct=child.State!=null;child.Close();};timer.Start();Click(parent,"fleetSelectionPanOpen");timer.Stop();
                    }
                    Need(opened&&correct&&Object.ReferenceEquals(before,parent.State)&&parent.Enabled,"Actual modal entry and exact parent identity");parent.Close();
                }Need(m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512,"Parent world/history512 held");
            });
        }
    }
}
