using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioFourthFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Separate fourth AI action requires applied startup1000 at95 and completes all four compared caller starts once",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))
                using(var f=parent.CreateCallerStudy())
                {
                    f.Show(owner);Application.DoEvents();Need(!C<Button>(f,"callerFourth").Enabled,"No early C40");Click(f,"callerFinish");Need(!C<Button>(f,"callerFourth").Enabled,"No zero-scale C40");
                    C<CheckBox>(f,"callerStartupRate").Checked=true;Need(!C<Button>(f,"callerFourth").Enabled,"Pending1000 does not admit C40");
                    for(int n=0;n<4;n++)
                    {
                        C<ComboBox>(f,"callerSeed").SelectedIndex=n;Click(f,"callerLoad");Need(!C<Button>(f,"callerFourth").Enabled,"Initial1000 still before boundary");
                        Click(f,"callerFinish");Need(f.State.Current.World.Visit==95&&C<Button>(f,"callerFourth").Enabled&&!C<Button>(f,"callerOne").Enabled,"ExistingFinishstill95");
                        Click(f,"callerFourth");Need(f.State.Current.World.Visit==96&&f.State.History.Count==97&&f.State.Current.World.Phase==0x13579c40&&f.State.Current.World.Cursor==20&&f.State.Current.World.Cycles==3,"One fourth aligned core");
                        Need(!C<Button>(f,"callerFourth").Enabled&&!C<Button>(f,"callerOne").Enabled&&C<Label>(f,"callerSummary").Text.Contains("Stopped96/C40"),"Finite new endpoint");
                    }
                    Need(parent.State.Current.Visit==0&&parent.State.TimingScale==0,"Parent preserved");
                }
            });
            check("Fourth AI details separate renewed preparation from queued shots and preserve applied history inspection and pending reset",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))
                using(var f=parent.CreateCallerStudy())
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"callerSeed").SelectedIndex=3;C<CheckBox>(f,"callerStartupRate").Checked=true;Click(f,"callerLoad");Click(f,"callerFinish");Click(f,"callerFourth");Click(f,"callerDetails");
                    Need(C<TextBox>(f,"callerWorldDetails").Text.Contains("FOURTH ALIGNED AI: 46 member waits renewed; 2 route callbacks; 7 shared LCG advances")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("preparation 0 -> 1")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("Active timed 1 / effects 0"),"Renewals and old shot distinguished");
                    var applied=f.State;C<ComboBox>(f,"callerView").SelectedIndex=95;
                    Need(Object.ReferenceEquals(applied,f.State)&&f.State.Current.World.Visit==96&&!C<TextBox>(f,"callerWorldDetails").Text.Contains("FOURTH ALIGNED AI"),"Earlier95record unchanged");
                    f.SelectFleet(126);Need(f.InspectedFleet==126&&f.State.Current.World.SelectedFleet==91&&f.State.Current.World.SelectedUnit==175,"Independent overlappingfleet inspector");
                    C<CheckBox>(f,"callerStartupRate").Checked=false;Click(f,"callerReset");Need(f.State.Current.World.Visit==0&&f.State.WorldState.TimingScale==1000&&C<Label>(f,"callerPending").Text.Contains("pending")&&!C<Button>(f,"callerFourth").Enabled,"Reset applied1000");
                }
            });
            check("Fourth AI action inspector clock fields and source limits stay usable at minimum size and completed teardown is clean",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var parent=new PracticeScenarioCycleStudy(programs))
                    using(var f=parent.CreateCallerStudy())
                    {
                        f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"callerTop");
                        foreach(string name in new[]{"callerFourth","callerFleet","callerClocks","callerSummary","callerClose"}){var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum "+name);}
                        Need(!C<Panel>(f,"callerScroll").HorizontalScroll.Visible,"No horizontal overflow");C<CheckBox>(f,"callerStartupRate").Checked=true;Click(f,"callerLoad");Click(f,"callerFinish");Click(f,"callerFourth");Click(f,"callerNotes");
                        Need(C<TextBox>(f,"callerSourceDetails").Text.Contains("721newimagebytes")&&C<TextBox>(f,"callerSourceDetails").Text.Contains("rejectzero-scale"),"Explicit new scope and guards");
                        f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Current.World.Visit==96,"Heldconfirm suppressed afterC40");Click(f,"callerClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed&&errors==0,"Clean later-endpoint exit");
                    }
                }
                finally{Application.ThreadException-=handler;}
            });
        }
    }
}
