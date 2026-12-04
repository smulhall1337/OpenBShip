using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticeScenarioRequestFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return (T)f.Controls.Find(name,true)[0];}
        static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Fleet(Form f,int id)
        {
            var combo=C<ComboBox>(f,"cycleFleet");
            for(int n=0;n<combo.Items.Count;n++)if(combo.Items[n].ToString().StartsWith("Fleet "+id+" /")){combo.SelectedIndex=n;Application.DoEvents();return;}
            throw new Exception("Missing fleet "+id);
        }
        static void ThroughFollowing(Form f){Click(f,"cycleFinish");Click(f,"cycleNextAi");Click(f,"cycleLaterFinish");}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Third AI request action enables only after the following cycle and completes all four original starts once",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();
                    for(int seed=0;seed<4;seed++)
                    {
                        C<ComboBox>(f,"cycleSeed").SelectedIndex=seed;Click(f,"cycleLoad");
                        Need(!C<Button>(f,"cycleRequests").Enabled,"No premature firing action");
                        Click(f,"cycleFinish");Click(f,"cycleNextAi");Need(!C<Button>(f,"cycleRequests").Enabled,"Second decision only reaches readiness");
                        Click(f,"cycleLaterFinish");Need(C<Button>(f,"cycleRequests").Enabled&&f.State.Current.Visit==63,"Explicit C1F boundary");
                        Click(f,"cycleRequests");Need(f.State.Current.Visit==64&&f.State.Current.Phase==0x13579c20&&f.State.History.Count==65,"One C20 core");
                        Need(!C<Button>(f,"cycleRequests").Enabled&&!C<Button>(f,"cycleLaterOne").Enabled&&C<Label>(f,"cycleSummary").Text.Contains("requests")&&C<Label>(f,"cycleSummary").Text.Contains("impact"),"Finite stop and honest summary");
                        int cells=seed==0?470:seed==1?400:seed==2?450:350;
                        Need(C<TextBox>(f,"cycleDetails").Text.Contains("Produced "+cells+" cells"),"Producer count is observable");
                    }
                }
            });
            check("Scenario request details distinguish produced queues launch and earlier history without changing source selection",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"cycleSeed").SelectedIndex=3;Click(f,"cycleLoad");ThroughFollowing(f);Click(f,"cycleRequests");Fleet(f,129);Click(f,"cycleInspect");
                    var applied=f.State;string details=C<TextBox>(f,"cycleDetails").Text;
                    Need(details.Contains("350 cells in 35 rows")&&details.Contains("9 queued cells remain")&&details.Contains("source unit 323")&&details.Contains("no hit/miss outcome")&&details.Contains("Requests: 10 before consumer -> 9 remain"),"Positive launch and request row details");
                    C<ComboBox>(f,"cycleView").SelectedIndex=63;Need(!C<TextBox>(f,"cycleDetails").Text.Contains("THIRD ALIGNED AI")&&Object.ReferenceEquals(applied,f.State),"Prior history has no future firing result");
                    C<ComboBox>(f,"cycleView").SelectedIndex=64;Need(C<TextBox>(f,"cycleDetails").Text.Contains("Producer random 2612310432 -> final 1092028899")&&f.State.Current.SelectedFleet==91&&f.State.Current.SelectedUnit==175,"Both RNG boundaries and original selection");
                    C<ComboBox>(f,"cycleSeed").SelectedIndex=1;Click(f,"cycleReset");
                    Need(f.State.Seed==143514006&&f.State.Current.Visit==0&&C<Label>(f,"cyclePending").Text.Contains("pending")&&!C<Button>(f,"cycleRequests").Enabled,"Reset preserves loaded seed");
                }
            });
            check("Scenario request controls fit minimum size and completed study closes safely after focus and late input",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var f=new PracticeScenarioCycleStudy(programs))
                    {
                        f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"cycleTop");
                        foreach(string name in new[]{"cycleRequests","cycleSummary","cycleClose"})
                        {
                            var control=C<Control>(f,name);
                            Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(control.PointToScreen(Point.Empty)),control.Size)),"Minimum client "+name);
                        }
                        ThroughFollowing(f);Click(f,"cycleRequests");Click(f,"cycleNotes");
                        Need(C<TextBox>(f,"cycleSourceDetails").Text.Contains("1670")&&C<TextBox>(f,"cycleSourceDetails").Text.Contains("timing scale0"),"Source context is reachable");
                        f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Current.Visit==64,"Held confirm cannot reset completed request result");
                        Click(f,"cycleClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed&&errors==0,"No teardown exception");
                    }
                }
                finally{Application.ThreadException-=handler;}
            });
        }
    }
}
