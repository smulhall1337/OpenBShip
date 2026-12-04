using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
 internal static class PracticeScenarioWaitFormChecks
 {
  static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
  static void Need(bool value,string message){if(!value)throw new Exception(message);}
  static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
  internal static void Run(Action<string,Action> check,string assets,Form owner)
  {
   string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
   check("Separate fourth-cycle and fifth-AI controls keep old endpoints and advance all four compared starts to128 exactly once",delegate{
    using(var parent=new PracticeScenarioCycleStudy(programs))using(var f=parent.CreateCallerStudy()){
     f.Show(owner);Application.DoEvents();Need(!C<Button>(f,"callerFourthOne").Enabled&&!C<Button>(f,"callerFifth").Enabled,"No early later core");Click(f,"callerFinish");Need(!C<Button>(f,"callerFourthFinish").Enabled,"No zero-scale fourth cycle");C<CheckBox>(f,"callerStartupRate").Checked=true;
     for(int n=0;n<4;n++){
      C<ComboBox>(f,"callerSeed").SelectedIndex=n;Click(f,"callerLoad");Click(f,"callerFinish");Need(f.State.Current.World.Visit==95&&!C<Button>(f,"callerFourthOne").Enabled,"OldFinish95 retained");Click(f,"callerFourth");Need(f.State.Current.World.Visit==96&&C<Button>(f,"callerFourthOne").Enabled&&!C<Button>(f,"callerFifth").Enabled,"Separate96 endpoint retained");
      Click(f,"callerFourthOne");Need(f.State.Current.World.Visit==97,"One later caller frame");Click(f,"callerFourthFinish");Need(f.State.Current.World.Visit==127&&C<Button>(f,"callerFifth").Enabled&&!C<Button>(f,"callerFourthFinish").Enabled,"Finish beforeC60");Click(f,"callerFifth");Need(f.State.Current.World.Visit==128&&f.State.History.Count==129&&f.State.Current.World.Cursor==24&&f.State.Current.World.Cycles==4,"C60 endpoint");Need(!C<Button>(f,"callerFifth").Enabled&&!C<Button>(f,"callerFourthOne").Enabled&&C<Label>(f,"callerSummary").Text.Contains("Stopped128/C60"),"Finite new endpoint");
     }Need(parent.State.Current.Visit==0&&parent.State.TimingScale==0,"Parent preserved");
    }
   });
   check("Fifth-AI details distinguish ready waits from firing and preserve gold inspection earlier history and pending profile reset",delegate{
    using(var parent=new PracticeScenarioCycleStudy(programs))using(var f=parent.CreateCallerStudy()){
     f.Show(owner);Application.DoEvents();C<ComboBox>(f,"callerSeed").SelectedIndex=3;C<CheckBox>(f,"callerStartupRate").Checked=true;Click(f,"callerLoad");Click(f,"callerFinish");Click(f,"callerFourth");Click(f,"callerFourthFinish");Click(f,"callerFifth");Click(f,"callerDetails");
     Need(C<TextBox>(f,"callerWorldDetails").Text.Contains("FIFTH ALIGNED AI: 46 member waits ready; 2 route callbacks; 7 shared LCG advances")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("preparation 1 -> 2")&&C<TextBox>(f,"callerWorldDetails").Text.Contains("Active timed 1 / effects 0"),"Ready states and projectile distinguished");
     var applied=f.State;C<ComboBox>(f,"callerView").SelectedIndex=127;Need(Object.ReferenceEquals(applied,f.State)&&f.State.Current.World.Visit==128&&!C<TextBox>(f,"callerWorldDetails").Text.Contains("FIFTH ALIGNED AI"),"History127 inspection only");f.SelectFleet(126);Need(f.InspectedFleet==126&&f.State.Current.World.SelectedFleet==91&&f.State.Current.World.SelectedUnit==175,"Independent fleet inspector");C<CheckBox>(f,"callerStartupRate").Checked=false;Click(f,"callerReset");Need(f.State.Current.World.Visit==0&&f.State.WorldState.TimingScale==1000&&C<Label>(f,"callerPending").Text.Contains("pending"),"Reset retained applied1000");
    }
   });
   check("Fourth-cycle fifth-AI controls clock rows and source limits fit minimum size and close without held-key repeats or teardown errors",delegate{
    int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
    try{using(var parent=new PracticeScenarioCycleStudy(programs))using(var f=parent.CreateCallerStudy()){
     f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"callerTop");
     foreach(string name in new[]{"callerFourthOne","callerFourthFinish","callerFifth","callerFleet","callerClocks","callerSummary","callerClose"}){Control c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum "+name);}
     Need(!C<Panel>(f,"callerScroll").HorizontalScroll.Visible,"No horizontal overflow");C<CheckBox>(f,"callerStartupRate").Checked=true;Click(f,"callerLoad");Click(f,"callerFinish");Click(f,"callerFourth");Click(f,"callerFourthFinish");Click(f,"callerFifth");Click(f,"callerNotes");Need(C<TextBox>(f,"callerSourceDetails").Text.Contains("178memberwaits change1 ->2")&&C<TextBox>(f,"callerSourceDetails").Text.Contains("No state2 firing"),"Explicit C60 scope");f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Current.World.Visit==128,"Heldconfirm suppressed at new endpoint");Click(f,"callerClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed&&errors==0,"Clean new endpoint close");
    }}finally{Application.ThreadException-=handler;}
   });
  }
 }
}
