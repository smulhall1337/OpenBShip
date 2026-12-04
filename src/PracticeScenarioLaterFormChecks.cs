using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioLaterFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool b,string s){if(!b)throw new Exception(s);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Fleet(Form f,int id){var box=C<ComboBox>(f,"cycleFleet");for(int n=0;n<box.Items.Count;n++)if(box.Items[n].ToString().StartsWith("Fleet "+id+" /")){box.SelectedIndex=n;Application.DoEvents();return;}throw new Exception("Missing fleet "+id);}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Following-cycle controls require the next AI core and complete all four compared starts through the second wrap",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();for(int n=0;n<4;n++)
                {
                    C<ComboBox>(f,"cycleSeed").SelectedIndex=n;Click(f,"cycleLoad");Need(!C<Button>(f,"cycleLaterOne").Enabled&&!C<Button>(f,"cycleLaterFinish").Enabled,"No early following cycle");Click(f,"cycleFinish");Need(!C<Button>(f,"cycleLaterOne").Enabled,"First wrap needs AI");Click(f,"cycleNextAi");Need(f.State.Current.Visit==32&&C<Button>(f,"cycleLaterOne").Enabled,"Separate source boundary");
                    Click(f,"cycleLaterOne");Need(f.State.Current.Visit==33,"One following core");Click(f,"cycleLaterFinish");Need(f.State.Current.Visit==63&&f.State.Current.Phase==0x13579c1f&&f.State.Current.Cursor==8&&f.State.Current.Cycles==2&&f.State.History.Count==64,"Completed controlled second cycle");Need(!C<Button>(f,"cycleLaterOne").Enabled&&!C<Button>(f,"cycleLaterFinish").Enabled&&C<Label>(f,"cycleSummary").Text.Contains("before the third aligned"),"Explicit finite stop");
                    Fleet(f,120);Need(C<TextBox>(f,"cycleDetails").Text.Contains("resource WORD96 1990")&&C<TextBox>(f,"cycleDetails").Text.Contains("target inactive (raw0xA7A7A7A7)"),"Second resource update and explicit inactive raw target");
                }}
            });
            check("Following-cycle history views and reset keep the applied state source selection and loaded seed separate",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();Click(f,"cycleFinish");Click(f,"cycleNextAi");Click(f,"cycleLaterFinish");var applied=f.State;Fleet(f,126);C<ComboBox>(f,"cycleView").SelectedIndex=15;Need(C<TextBox>(f,"cycleDetails").Text.Contains("Position 350, 222")&&Object.ReferenceEquals(applied,f.State),"Earlier first movement inspected only");C<ComboBox>(f,"cycleView").SelectedIndex=63;Need(C<TextBox>(f,"cycleDetails").Text.Contains("Position 350, 224")&&f.State.Current.SelectedFleet==91&&f.State.Current.SelectedUnit==175,"Second movement and source selection");C<ComboBox>(f,"cycleSeed").SelectedIndex=1;Click(f,"cycleReset");Need(f.State.Seed==0&&f.State.Current.Visit==0&&C<Label>(f,"cyclePending").Text.Contains("pending")&&!C<Button>(f,"cycleLaterOne").Enabled,"Reset applied seed");}
            });
            check("Following-cycle controls fit the minimum client and closing a completed64record study raises no exception",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"cycleTop");foreach(string name in new[]{"cycleLaterOne","cycleLaterFinish","cycleSummary"}){var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum client "+name);}Click(f,"cycleFinish");Click(f,"cycleNextAi");Click(f,"cycleLaterFinish");Click(f,"cycleNotes");Need(C<TextBox>(f,"cycleSourceDetails").Text.Contains("All2232 new complete original2278"),"Source scope shown");Click(f,"cycleClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed&&errors==0,"Safe teardown");}}finally{Application.ThreadException-=handler;}
            });
        }
    }
}
