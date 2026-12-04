using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioCallerFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Frame caller opens an independent initial copy and four controlled starts finish with derived duration",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))
                {
                    parent.Show(owner);Application.DoEvents();Click(parent,"cycleFinish");var saved=parent.State;
                    using(var f=parent.CreateCallerStudy())
                    {
                        f.Show(parent);Application.DoEvents();Need(f.State.Current.World.Visit==0&&parent.State.Current.Visit==31,"Child reset copy");
                        for(int n=0;n<4;n++)
                        {
                            C<ComboBox>(f,"callerSeed").SelectedIndex=n;Click(f,"callerLoad");Click(f,"callerOne");
                            Need(f.State.Current.Body.DeltaMilliseconds==0&&f.State.Current.Completed.DeltaMilliseconds==40&&C<Label>(f,"callerClocks").Text.Contains("Body:"),"First body retains initial prior duration");
                            Click(f,"callerRequests");Need(f.State.Current.World.Visit==64&&f.State.Current.World.RequestCore!=null,"Requests boundary");
                            Click(f,"callerFinish");Need(f.State.Current.World.Visit==95&&f.State.History.Count==96&&!C<Button>(f,"callerOne").Enabled&&!C<Button>(f,"callerFinish").Enabled&&C<Label>(f,"callerSummary").Text.Contains("before fourth"),"Finite caller endpoint");
                        }
                        Need(Object.ReferenceEquals(saved,parent.State),"Parent immutable during child operation");
                    }
                }
            });
            check("Frame caller clock history and copied volley feedback remain distinct from applied state and pending seed",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))
                using(var f=parent.CreateCallerStudy())
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"callerSeed").SelectedIndex=3;Click(f,"callerLoad");Click(f,"callerScatter");
                    Need(f.State.Current.World.Visit==66&&C<TextBox>(f,"callerWorldDetails").Text.Contains("ScatteredMiss")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("prior duration 40"),"Actual compared scatter and derived prior duration");
                    Click(f,"callerFinish");var applied=f.State;f.SelectFleet(126);Need(f.InspectedFleet==126&&C<ComboBox>(f,"callerFleet").SelectedItem.ToString().StartsWith("Fleet 126 /")&&Object.ReferenceEquals(applied,f.State)&&f.State.Current.World.SelectedFleet==91,"Map inspection changes marker only");C<ComboBox>(f,"callerView").SelectedIndex=1;
                    Need(C<Label>(f,"callerClocks").Text.Contains("VIEW visit 1")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("prior duration 0")&&Object.ReferenceEquals(applied,f.State),"Historical clocks do not rewind applied end");
                    C<ComboBox>(f,"callerSeed").SelectedIndex=1;Click(f,"callerReset");
                    Need(f.State.Seed==143514006&&f.State.Current.World.Visit==0&&C<Label>(f,"callerPending").Text.Contains("pending"),"Reset keeps applied seed");
                }
            });
            check("Frame caller controls notes held-confirm suppression and teardown work at supported minimum size",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var parent=new PracticeScenarioCycleStudy(programs))
                    using(var f=parent.CreateCallerStudy())
                    {
                        f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"callerTop");
                        foreach(string name in new[]{"callerOne","callerRequests","callerScatter","callerFinish","callerSummary","callerClocks","callerFleet","callerClose"})
                        {var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum "+name);}
                        Click(f,"callerOne");f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Current.World.Visit==1,"Held confirm suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Current.World.Visit==0,"Released press loads once");
                        Click(f,"callerNotes");Need(C<TextBox>(f,"callerSourceDetails").Text.Contains("not claim normal initialization")&&C<TextBox>(f,"callerSourceDetails").Text.Contains("prior delta"),"Explicit source clock and initialization limits");
                        Click(f,"callerClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed&&errors==0,"Clean child teardown");
                    }
                }
                finally{Application.ThreadException-=handler;}
            });
        }
    }
}
