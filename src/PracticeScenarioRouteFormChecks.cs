using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace FleetLab
{
 internal static class PracticeScenarioRouteFormChecks
 {
  static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}static void Need(bool b,string m){if(!b)throw new InvalidDataException(m);}static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
  internal static void Run(Action<string,Action> check,string assets,Form owner)
  {
   string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
   Func<uint,PracticeScenarioCallerState> source=delegate(uint seed){return PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,seed).WithStartupRate()).AdvanceComparedTo(165);};
   check("Route child entry enables only at applied165 and allfourstarts stop223 without mutating parent",delegate{
    using(var parent=new PracticeScenarioCycleStudy(programs))using(var caller=parent.CreateCallerStudy()){caller.Show(owner);Application.DoEvents();Need(!C<Button>(caller,"callerRoute").Enabled,"Wrong profile/boundary disabled");C<CheckBox>(caller,"callerStartupRate").Checked=true;Click(caller,"callerLoad");C<NumericUpDown>(caller,"callerComparedTarget").Value=165;Click(caller,"callerComparedRun");Need(C<Button>(caller,"callerRoute").Enabled,"Applied165 child entry");caller.Close();}
    foreach(uint seed in PracticeScenarioResources.Seeds){var start=source(seed);using(var f=new PracticeScenarioRouteStudy(programs,start)){f.Show(owner);Application.DoEvents();Click(f,"routeRun");Need(f.State.Caller.Current.World.Visit==223&&f.State.Caller.History.Count==224&&!C<Button>(f,"routeOne").Enabled&&!C<Button>(f,"routeRun").Enabled,"Finite route223 UI endpoint");Need(start.Current.World.Visit==165&&start.History.Count==166,"Parent retained");var applied=f.State;Click(f,"routeOne");Click(f,"routeRun");Need(Object.ReferenceEquals(applied,f.State),"Disabled actions do not advance");f.Close();}}
   });
   check("Route child shows202terrain grid and203followup whilehistory andgoldselection remain independent",delegate{
    using(var f=new PracticeScenarioRouteStudy(programs,source(0))){f.Show(owner);Application.DoEvents();C<NumericUpDown>(f,"routeTarget").Value=202;Click(f,"routeRun");Need(f.State.Caller.Current.World.Visit==202&&f.InspectedActor==98&&C<TextBox>(f,"routeDetails").Text.Contains("4096/4096")&&C<TextBox>(f,"routeDetails").Text.Contains("navigation 1"),"Reached original route-grid branch");Click(f,"routeOne");var applied=f.State;C<ComboBox>(f,"routeHistory").SelectedItem=201;C<ComboBox>(f,"routeActor").SelectedItem=100;Need(f.ViewedVisit==201&&f.InspectedActor==100&&Object.ReferenceEquals(applied,f.State)&&f.State.Caller.Current.World.Visit==203,"Inspection does not rewind");Need(f.State.Caller.Current.World.SelectedFleet==91&&f.State.Caller.Current.World.SelectedUnit==175,"Source selection retained");f.Close();}
   });
   check("Route target edits equalandbackwards targets andreset retain appliedseed parent andpending target",delegate{
    using(var f=new PracticeScenarioRouteStudy(programs,source(143514006))){f.Show(owner);Application.DoEvents();C<NumericUpDown>(f,"routeTarget").Value=192;Click(f,"routeRun");Need(f.State.Caller.Current.World.Visit==192&&!C<Button>(f,"routeRun").Enabled,"Equal target disabled");var applied=f.State;C<NumericUpDown>(f,"routeTarget").Value=166;Click(f,"routeRun");Need(Object.ReferenceEquals(applied,f.State)&&C<Button>(f,"routeOne").Enabled,"Backwards disabled without mutation");Click(f,"routeReset");Need(f.State.Caller.Seed==143514006&&f.State.Caller.Current.World.Visit==165&&C<NumericUpDown>(f,"routeTarget").Value==166&&C<Button>(f,"routeRun").Enabled,"Applied165 reset with pending target");f.Close();}
   });
   check("Route childminimum980x690 retainsvisiblecanvas essentialcontrols andscrollabledetails without horizontalscroll",delegate{
    using(var f=new PracticeScenarioRouteStudy(programs,source(0))){f.Show(owner);Application.DoEvents();f.ClientSize=new Size(980,690);Application.DoEvents();foreach(string name in new[]{"routeCanvas","routeTarget","routeOne","routeRun","routeReset","routeHistory","routeActor","routeStatus","routeClose"}){var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Minimum client "+name);for(Control p=c.Parent;p!=null;p=p.Parent)Need(p.RectangleToScreen(p.ClientRectangle).Contains(c.RectangleToScreen(c.ClientRectangle)),"Ancestor clipping "+name);}Need(!C<FlowLayoutPanel>(f,"routeControls").HorizontalScroll.Visible&&C<TextBox>(f,"routeDetails").ScrollBars==ScrollBars.Vertical,"Scrollable readable details");f.Close();}
   });
   check("Route childcleanclose at165and223 hasno threadexception and no defaultEnter advance",delegate{
    int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;try{var start=source(0);for(int n=0;n<2;n++){using(var f=new PracticeScenarioRouteStudy(programs,start)){f.Show(owner);Application.DoEvents();if(n==1)Click(f,"routeRun");Need(f.AcceptButton==null,"Held confirmation has no implicit step binding");f.Close();Application.DoEvents();Need(f.IsDisposed,"Disposed afterclose");}}Need(errors==0&&start.Current.World.Visit==165,"Clean close independent parent");}finally{Application.ThreadException-=handler;}
   });
  }
 }
}
