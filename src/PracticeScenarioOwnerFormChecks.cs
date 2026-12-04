using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioOwnerFormChecks
    {
        static T C<T>(Form form,string name)where T:Control{return(T)form.Controls.Find(name,true)[0];}
        static void Need(bool value,string text){if(!value)throw new Exception(text);}
        static void Click(Form form,string name){C<Button>(form,name).PerformClick();Application.DoEvents();}
        static void Fleet(Form form,int id){var box=C<ComboBox>(form,"cycleFleet");for(int n=0;n<box.Items.Count;n++)if(box.Items[n].ToString().StartsWith("Fleet "+id+" /")){box.SelectedIndex=n;Application.DoEvents();return;}throw new Exception("Missing fleet "+id);}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Next aligned AI action enables only at first-cycle end and completes all four compared starts once",delegate
            {
                using(var form=new PracticeScenarioCycleStudy(programs))
                {
                    form.Show(owner);Application.DoEvents();
                    for(int n=0;n<4;n++)
                    {
                        C<ComboBox>(form,"cycleSeed").SelectedIndex=n;Click(form,"cycleLoad");Need(!C<Button>(form,"cycleNextAi").Enabled,"No early next AI");Click(form,"cycleNextAi");Need(form.State.Current.Visit==0,"Disabled action holds state");
                        Click(form,"cycleFinish");Need(form.State.CanCompleteNextDecision&&C<Button>(form,"cycleNextAi").Enabled,"BFF separate action");Click(form,"cycleNextAi");var record=form.State.Current;string[] profile=PracticeScenarioOwnerGoldens.Profiles[n].Split(',');
                        Need(record.Visit==32&&record.Phase==0x13579c00&&record.Cursor==12&&form.State.History.Count==33&&record.Random.ToString()==profile[2]&&record.RouteCallbacks.ToString()==profile[3],"Exact next profile");
                        Need(!C<Button>(form,"cycleNextAi").Enabled&&!C<Button>(form,"cycleOne").Enabled&&!C<Button>(form,"cycleFinish").Enabled&&C<Label>(form,"cycleSummary").Text.Contains("following-cycle actions are available")&&C<Label>(form,"cycleSummary").Text.Contains("not shots fired"),"Stop is clear");var same=form.State;Click(form,"cycleNextAi");Need(Object.ReferenceEquals(same,form.State),"No repeated decision");
                    }
                }
            });
            check("Next AI history member details and reset preserve source selection and the applied record",delegate
            {
                using(var form=new PracticeScenarioCycleStudy(programs))
                {
                    form.Show(owner);Application.DoEvents();Click(form,"cycleFinish");Click(form,"cycleNextAi");var applied=form.State;Fleet(form,126);C<ComboBox>(form,"cycleView").SelectedIndex=31;
                    Need(Object.ReferenceEquals(applied,form.State)&&form.State.Current.Visit==32&&C<Label>(form,"cycleViewed").Text.Contains("VIEWING visit 31"),"View holds applied next AI");C<ComboBox>(form,"cycleView").SelectedIndex=32;
                    Need(C<TextBox>(form,"cycleDetails").Text.Contains("SECOND ALIGNED AI")&&C<TextBox>(form,"cycleDetails").Text.Contains(" / due ")&&form.State.Current.SelectedFleet==91&&form.State.Current.SelectedUnit==175,"Member observations and separate source selection");
                    C<ComboBox>(form,"cycleSeed").SelectedIndex=1;Click(form,"cycleReset");Need(form.State.Seed==0&&form.State.History.Count==1&&!C<Button>(form,"cycleNextAi").Enabled&&C<Label>(form,"cyclePending").Text.Contains("pending"),"Reset retains loaded seed");Click(form,"cycleLoad");Need(form.State.Seed==731&&form.State.Current.Visit==0,"Explicit load applies pending seed");
                }
            });
            check("Next AI control and summary fit minimum size and close safely after completion",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{using(var form=new PracticeScenarioCycleStudy(programs))
                {
                    form.Show(owner);Application.DoEvents();form.ClientSize=new Size(920,650);Click(form,"cycleTop");foreach(string name in new[]{"cycleNextAi","cycleSummary"}){var control=C<Control>(form,name);Need(form.ClientRectangle.Contains(new Rectangle(form.PointToClient(control.PointToScreen(Point.Empty)),control.Size)),"Fits minimum "+name);}
                    Click(form,"cycleFinish");Click(form,"cycleNextAi");Click(form,"cycleInspect");Need(C<TextBox>(form,"cycleDetails").Text.Contains("State2")||C<TextBox>(form,"cycleDetails").Text.Contains("state2"),"Reached-state limit visible");Click(form,"cycleNotes");Need(C<TextBox>(form,"cycleSourceDetails").Text.Contains("All72 complete original2250"),"Evidence scope shown");Click(form,"cycleClose");form.StudyKey(Keys.Enter,true);Need(form.IsDisposed,"Closed completed decision");
                }Need(errors==0,"No UI teardown exception");}finally{Application.ThreadException-=handler;}
            });
        }
    }
}
