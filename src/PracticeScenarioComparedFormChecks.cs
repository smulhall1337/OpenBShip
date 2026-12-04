using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioComparedFormChecks
    {
        static T C<T>(Form form,string name)where T:Control{return(T)form.Controls.Find(name,true)[0];}
        static void Need(bool value,string message){if(!value)throw new InvalidDataException(message);}
        static void Click(Form form,string name){C<Button>(form,name).PerformClick();Application.DoEvents();}
        static void Target(Form form,int value){C<NumericUpDown>(form,"callerComparedTarget").Value=value;Application.DoEvents();}
        static void Load(Form form,int seed)
        {
            C<ComboBox>(form,"callerSeed").SelectedIndex=seed;
            C<CheckBox>(form,"callerStartupRate").Checked=true;Click(form,"callerLoad");
        }
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Compared caller controls retain95/96/127/128 endpoints and independently reach165 once for all four supplied starts",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))using(var form=parent.CreateCallerStudy())
                {
                    form.Show(owner);Application.DoEvents();
                    for(int seed=0;seed<4;seed++)
                    {
                        Load(form,seed);Click(form,"callerFinish");Need(form.State.Current.World.Visit==95,"Legacy95 endpoint");
                        Click(form,"callerFourth");Need(form.State.Current.World.Visit==96,"Legacy96 endpoint");
                        Click(form,"callerFourthFinish");Need(form.State.Current.World.Visit==127,"Legacy127 endpoint");
                        Click(form,"callerFifth");Need(form.State.Current.World.Visit==128&&C<Button>(form,"callerComparedOne").Enabled,"Legacy128 and separate compared action");
                        Target(form,165);Click(form,"callerComparedRun");
                        Need(form.State.Current.World.Visit==165&&form.State.History.Count==166&&form.State.Current.World.Phase==0x13579c85&&form.State.Current.World.Cursor==68&&form.State.Current.World.Cycles==5,"Compared finite endpoint");
                        Need(!C<Button>(form,"callerComparedOne").Enabled&&!C<Button>(form,"callerComparedRun").Enabled&&!C<Button>(form,"callerFifth").Enabled&&C<Label>(form,"callerSummary").Text.Contains("Stopped165/C85"),"All advance actions stop");
                        var before=form.State;Click(form,"callerComparedOne");Click(form,"callerComparedRun");Need(Object.ReferenceEquals(before,form.State),"Disabled actions do not repeat");
                    }
                    Need(parent.State.Current.Visit==0&&parent.State.TimingScale==0,"Independent parent preserved");form.Close();
                }
            });
            check("Compared caller presents164 equality and165 firing separately from history and gold fleet inspection",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))using(var form=parent.CreateCallerStudy())
                {
                    form.Show(owner);Application.DoEvents();Load(form,3);Target(form,164);Click(form,"callerComparedRun");
                    var equal=form.State.Current.World;
                    Need(equal.Clock==819906&&equal.FlightFrame.Created==0&&equal.FlightFrame.RemainingCells==10&&equal.FlightFrame.ActiveTimed==1,"Original equality state");
                    Need(C<TextBox>(form,"callerWorldDetails").Text.Contains("EQUALITY: clock819906")&&C<TextBox>(form,"callerWorldDetails").Text.Contains("Source323 ammo 29 / next-fire 819906"),"Equality feedback");
                    Click(form,"callerComparedOne");var after=form.State.Current.World;
                    Need(after.Clock==819946&&after.FlightFrame.Created==1&&after.FlightFrame.RemainingCells==9&&after.FlightFrame.ActiveTimed==2,"Strictly later firing state");
                    Need(C<TextBox>(form,"callerWorldDetails").Text.Contains("AFTER EQUALITY: clock819946")&&C<TextBox>(form,"callerWorldDetails").Text.Contains("Source323 ammo 28 / next-fire 823946")&&C<TextBox>(form,"callerWorldDetails").Text.Contains("deadline827906"),"Actual-now firing and separate expiry feedback");
                    var applied=form.State;C<ComboBox>(form,"callerView").SelectedIndex=164;form.SelectFleet(126);
                    Need(Object.ReferenceEquals(applied,form.State)&&C<TextBox>(form,"callerWorldDetails").Text.Contains("Recorded visit 164 / applied visit 165")&&C<TextBox>(form,"callerWorldDetails").Text.Contains("EQUALITY: clock819906")&&!C<TextBox>(form,"callerWorldDetails").Text.Contains("AFTER EQUALITY"),"History is inspection only");
                    Need(form.InspectedFleet==126&&form.State.Current.World.SelectedFleet==91&&form.State.Current.World.SelectedUnit==175,"Gold remains separate from source selection");form.Close();
                }
            });
            check("Compared caller disables unapplied zero-scale equal and backwards targets while preserving pending seed profile and target across reset",delegate
            {
                using(var parent=new PracticeScenarioCycleStudy(programs))using(var form=parent.CreateCallerStudy())
                {
                    form.Show(owner);Application.DoEvents();Need(!C<Button>(form,"callerComparedOne").Enabled&&!C<Button>(form,"callerComparedRun").Enabled,"Zero-profile comparison disabled");
                    C<CheckBox>(form,"callerStartupRate").Checked=true;Need(!C<Button>(form,"callerComparedRun").Enabled&&form.State.WorldState.TimingScale==0,"Pending checkbox does not apply");
                    Click(form,"callerLoad");Target(form,0);Need(C<Button>(form,"callerComparedOne").Enabled&&!C<Button>(form,"callerComparedRun").Enabled,"Equal target disabled");
                    Target(form,160);Click(form,"callerComparedRun");Need(form.State.Current.World.Visit==160&&C<TextBox>(form,"callerWorldDetails").Text.Contains("SIXTH ALIGNED AI / C80"),"Separate request boundary");
                    Target(form,128);Need(!C<Button>(form,"callerComparedRun").Enabled&&C<Button>(form,"callerComparedOne").Enabled,"Backwards target disabled");
                    var before=form.State;Click(form,"callerComparedRun");Need(Object.ReferenceEquals(before,form.State),"No backward state mutation");
                    C<ComboBox>(form,"callerSeed").SelectedIndex=3;C<CheckBox>(form,"callerStartupRate").Checked=false;Click(form,"callerReset");
                    Need(form.State.Seed==0&&form.State.WorldState.TimingScale==1000&&form.State.Current.World.Visit==0&&C<NumericUpDown>(form,"callerComparedTarget").Value==128&&C<Label>(form,"callerPending").Text.Contains("pending"),"Reset retains applied profile and pending target");
                    Click(form,"callerLoad");Need(form.State.Seed==143514006&&form.State.WorldState.TimingScale==0&&!C<Button>(form,"callerComparedRun").Enabled,"Load applies pending zero scale");form.Close();
                }
            });
            check("Compared caller row wraps at minimum size and preserves source limits held confirmation deactivation and clean close",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var parent=new PracticeScenarioCycleStudy(programs))using(var form=parent.CreateCallerStudy())
                    {
                        form.Show(owner);Application.DoEvents();form.ClientSize=new Size(920,650);Click(form,"callerTop");
                        foreach(string name in new[]{"callerComparedTarget","callerComparedOne","callerComparedRun","callerSeed","callerView","callerClocks","callerClose"})
                        {
                            Control c=C<Control>(form,name);Need(form.ClientRectangle.Contains(new Rectangle(form.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum client "+name);
                            for(Control ancestor=c.Parent;ancestor!=null;ancestor=ancestor.Parent)Need(ancestor.RectangleToScreen(ancestor.ClientRectangle).Contains(c.RectangleToScreen(c.ClientRectangle)),"Ancestor clipping "+name);
                        }
                        Need(!C<Panel>(form,"callerScroll").HorizontalScroll.Visible,"No horizontal scroll");Load(form,3);Target(form,165);Click(form,"callerComparedRun");
                        form.SynchronizeHeldKeys(true,false);form.StudyKey(Keys.Enter,true);Need(form.State.Current.World.Visit==165,"Held confirmation does not reset endpoint");
                        Click(form,"callerNotes");Need(C<TextBox>(form,"callerSourceDetails").Text.Contains("BOUNDED COMPARED RUNNER")&&C<TextBox>(form,"callerSourceDetails").Text.Contains("not natural initialization")&&C<TextBox>(form,"callerSourceDetails").Text.Contains("not additional gameplay scenarios"),"Scope and supplied context");
                        Click(form,"callerClose");form.StudyKey(Keys.Enter,true);form.StudyKey(Keys.Escape,true);Need(form.IsDisposed&&errors==0,"Closed endpoint no teardown exception");
                    }
                }
                finally{Application.ThreadException-=handler;}
            });
        }
    }
}
