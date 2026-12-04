using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioStartupRateFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool value,string message){if(!value)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Startup timing selection stays pending until load and four copied caller profiles match finite source endpoints",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))
                using(var f=parent.CreateCallerStudy())
                {
                    f.Show(owner);Application.DoEvents();C<CheckBox>(f,"callerStartupRate").Checked=true;
                    Need(f.State.WorldState.TimingScale==0&&C<Label>(f,"callerPending").Text.Contains("pending"),"Profile change does not mutate applied state");
                    for(int n=0;n<4;n++)
                    {
                        C<ComboBox>(f,"callerSeed").SelectedIndex=n;Click(f,"callerLoad");Need(f.State.WorldState.TimingScale==1000&&f.State.Current.World.Visit==0,"Applied copied rate");
                        Click(f,"callerFinish");Need(f.State.Current.World.Visit==95&&f.State.History.Count==96&&f.State.Current.Completed.DeltaMilliseconds==40,"Finite caller endpoint with derived delta");
                        if(n==3)Need(f.State.Current.World.Random==1092028899&&C<TextBox>(f,"callerWorldDetails").Text.Contains("Active timed 1 / effects 0"),"Positive shot remains in flight");
                    }
                    Need(parent.State.Current.Visit==0&&parent.State.TimingScale==0,"Parent unchanged");
                }
            });
            check("Timing profile reset and history preserve applied rate while source deadlines and legacy zero-scale effects remain readable",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))
                using(var f=parent.CreateCallerStudy())
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"callerSeed").SelectedIndex=3;C<CheckBox>(f,"callerStartupRate").Checked=true;Click(f,"callerLoad");Click(f,"callerRequests");
                    Need(C<TextBox>(f,"callerWorldDetails").Text.Contains("deadline 827906")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("scale1000"),"Recorded startup-rate deadline and context");
                    Click(f,"callerFinish");var applied=f.State;C<ComboBox>(f,"callerView").SelectedIndex=64;
                    Need(Object.ReferenceEquals(applied,f.State)&&C<Label>(f,"callerClocks").Text.Contains("VIEW visit 64")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("Timing scale 1000"),"History keeps profile and applied end");
                    C<CheckBox>(f,"callerStartupRate").Checked=false;Click(f,"callerReset");
                    Need(f.State.WorldState.TimingScale==1000&&f.State.Current.World.Visit==0&&C<Label>(f,"callerPending").Text.Contains("pending"),"Reset preserves applied1000 despite pending0");
                    Click(f,"callerLoad");Click(f,"callerFinish");Need(f.State.WorldState.TimingScale==0&&f.State.Current.World.Random==2848138203&&C<TextBox>(f,"callerWorldDetails").Text.Contains("Active timed 0 / effects 2"),"Earlier zero comparison still available");
                }
            });
            check("Startup timing controls and exact-instruction limits fit minimum window and completed child exits cleanly",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var parent=new PracticeScenarioCycleStudy(programs))
                    using(var f=parent.CreateCallerStudy())
                    {
                        f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"callerTop");
                        foreach(string name in new[]{"callerStartupRate","callerLoad","callerReset","callerOne","callerFinish","callerClocks","callerClose"})
                        {var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum "+name);}
                        Need(!C<Panel>(f,"callerScroll").HorizontalScroll.Visible,"No horizontal overflow");
                        C<CheckBox>(f,"callerStartupRate").Checked=true;Click(f,"callerLoad");Click(f,"callerFinish");Click(f,"callerNotes");
                        Need(C<TextBox>(f,"callerSourceDetails").Text.Contains("ten-byte MOV")&&C<TextBox>(f,"callerSourceDetails").Text.Contains("not run")&&C<TextBox>(f,"callerSourceDetails").Text.Contains("12seconds"),"Explicit startup/flight limits");
                        Click(f,"callerClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed&&errors==0,"Clean startup-rate teardown");
                    }
                }
                finally{Application.ThreadException-=handler;}
            });
        }
    }
}
