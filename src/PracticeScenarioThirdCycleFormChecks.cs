using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticeScenarioThirdCycleFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Requests(Form f){Click(f,"cycleFinish");Click(f,"cycleNextAi");Click(f,"cycleLaterFinish");Click(f,"cycleRequests");}
        static void Fleet(Form f,int id)
        {
            var combo=C<ComboBox>(f,"cycleFleet");for(int n=0;n<combo.Items.Count;n++)if(combo.Items[n].ToString().StartsWith("Fleet "+id+" /")){combo.SelectedIndex=n;Application.DoEvents();return;}throw new Exception("Missing fleet "+id);
        }
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Continuing-volley controls enable only after C20 and finish four compared starts at the third scheduler wrap",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();
                    for(int n=0;n<4;n++)
                    {
                        C<ComboBox>(f,"cycleSeed").SelectedIndex=n;Click(f,"cycleLoad");Need(!C<Button>(f,"cycleVolleyOne").Enabled&&!C<Button>(f,"cycleVolleyFinish").Enabled,"No early impacts");
                        Requests(f);Need(f.State.Current.Visit==64&&C<Button>(f,"cycleVolleyOne").Enabled,"Separate C20 launch boundary");
                        Click(f,"cycleVolleyOne");Need(f.State.Current.Visit==65,"One supplied future core");
                        Click(f,"cycleVolleyFinish");Need(f.State.Current.Visit==95&&f.State.Current.Phase==0x13579c3f&&f.State.Current.Cursor==12&&f.State.Current.Cycles==3&&f.State.History.Count==96,"Third wrap and immutable96records");
                        Need(!C<Button>(f,"cycleVolleyOne").Enabled&&!C<Button>(f,"cycleVolleyFinish").Enabled&&C<Label>(f,"cycleSummary").Text.Contains("before fourth aligned"),"Finite fourth-AI boundary");
                    }
                }
            });
            check("Volley history shows the map-object scatter queue depletion and aging effects without rewinding applied state",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"cycleSeed").SelectedIndex=3;Click(f,"cycleLoad");Requests(f);Fleet(f,129);Click(f,"cycleVolleyOne");Click(f,"cycleVolleyOne");Click(f,"cycleInspect");
                    Need(f.State.Current.Visit==66&&C<TextBox>(f,"cycleDetails").Text.Contains("Impact ScatteredMiss / victim 144 / scatter attempts 2")&&C<TextBox>(f,"cycleDetails").Text.Contains("7 queued cells"),"Compared scatter details");
                    Click(f,"cycleVolleyFinish");var applied=f.State;
                    Need(C<TextBox>(f,"cycleDetails").Text.Contains("Active timed 0 / effects 2")&&C<TextBox>(f,"cycleDetails").Text.Contains("selected weapon 18 / ammunition 20"),"Final numeric effects and ammunition");
                    C<ComboBox>(f,"cycleView").SelectedIndex=64;Need(C<TextBox>(f,"cycleDetails").Text.Contains("350 cells in 35 rows")&&!C<TextBox>(f,"cycleDetails").Text.Contains("CONTINUING VOLLEY"),"Earlier C20 record has no future impact");
                    C<ComboBox>(f,"cycleView").SelectedIndex=66;Need(C<TextBox>(f,"cycleDetails").Text.Contains("Impact ScatteredMiss")&&Object.ReferenceEquals(applied,f.State)&&f.State.Current.Visit==95&&f.State.Current.SelectedFleet==91&&f.State.Current.SelectedUnit==175,"Inspector and applied source state remain distinct");
                    C<ComboBox>(f,"cycleSeed").SelectedIndex=1;Click(f,"cycleReset");Need(f.State.Seed==143514006&&f.State.Current.Visit==0&&C<Label>(f,"cyclePending").Text.Contains("pending")&&!C<Button>(f,"cycleVolleyOne").Enabled,"Reset loaded seed");
                }
            });
            check("Continuing-volley controls timing notes and close remain usable at the supported minimum size",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var f=new PracticeScenarioCycleStudy(programs))
                    {
                        f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"cycleTop");
                        foreach(string name in new[]{"cycleVolleyOne","cycleVolleyFinish","cycleSummary","cycleClose"}){var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum "+name);}
                        Requests(f);Click(f,"cycleVolleyFinish");Click(f,"cycleNotes");
                        Need(C<TextBox>(f,"cycleSourceDetails").Text.Contains("prior-frame duration40")&&C<TextBox>(f,"cycleSourceDetails").Text.Contains("map25 defense-only"),"Honest timing and unsupported-damage limits");
                        f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Current.Visit==95,"Held confirm suppressed");
                        Click(f,"cycleClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed&&errors==0,"Safe completed teardown");
                    }
                }
                finally{Application.ThreadException-=handler;}
            });
        }
    }
}
