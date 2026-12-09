using System;using System.IO;using System.Drawing;using System.Threading;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeFleetSelectionFormChecks
    {
        static void Need(bool value,string name){if(!value)throw new InvalidDataException(name);}
        static T C<T>(Form form,string name)where T:Control{return(T)form.Controls.Find(name,true)[0];}
        static void Click(Form form,string name){C<Button>(form,name).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            PracticeFleetSelectionStudyModel model=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return model;};
            check("Fleet selection form applies two compared presses andreset restoresloaded ratherthan pending choices",delegate
            {
                using(var f=new PracticeFleetSelectionStudy(load()))
                {
                    f.Show(owner);Application.DoEvents();Need(f.State.Stage==0&&f.State.Target==92&&f.State.Fleet==91&&f.State.Popup==0,"Prepared defaults");
                    Click(f,"fleetSelectionNext");Need(f.State.Stage==1&&f.State.Fleet==92&&f.State.Unit==179&&f.State.Mode==9&&f.State.Popup==1&&f.State.DesiredZoom==27,"First original endpoint");
                    C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;C<ComboBox>(f,"fleetSelectionWidth").SelectedIndex=1;Need(f.State.Target==92&&f.State.Width==640,"Pending selectors");
                    Click(f,"fleetSelectionNext");Need(f.State.Stage==2&&f.State.Mode==1&&f.State.Popup==1&&f.State.DesiredZoom==147&&!C<Button>(f,"fleetSelectionNext").Enabled,"Second endpoint keeps popup");
                    f.Advance();Need(f.State.Stage==2,"No extra action");Click(f,"fleetSelectionReset");Need(f.State.Stage==0&&f.State.Target==92&&f.State.Width==640&&C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex==1,"Reset loaded context");f.Close();
                }
            });
            check("Fleet selection form loads supportednarrowblinkcopy andchanges inspectionview withoutparent advance",delegate
            {
                int history=load().Parent.History.Count;using(var f=new PracticeFleetSelectionStudy(load()))
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"fleetSelectionWidth").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionCounter").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;Click(f,"fleetSelectionLoad");Click(f,"fleetSelectionNext");
                    Need(f.State.Width==420&&f.State.Counter==4&&f.State.Fleet==91&&f.State.Unit==175&&f.State.Selection.Segments==5,"Loaded narrow Fleet91");string hash=PracticeInputUiState.Hash(f.State.Copy("Primary"));
                    C<ComboBox>(f,"fleetSelectionView").SelectedIndex=1;C<CheckBox>(f,"fleetSelectionPattern").Checked=true;Need(PracticeInputUiState.Hash(f.State.Copy("Primary"))==hash,"Display does not mutate press input");
                    Need(C<TextBox>(f,"fleetSelectionDetails").Text.Contains("does not dispatch")&&C<TextBox>(f,"fleetSelectionDetails").Text.Contains("full Practice remain incomplete"),"Visible limits");f.Close();
                }
                Need(load().Parent.History.Count==history&&load().Parent.Current.World.Visit==512,"Parent world held");
            });
            check("Fleet selection minimumscrolling freshkeyfocus guards andlate close callbacks remain safe",delegate
            {
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var f=new PracticeFleetSelectionStudy(load()))
                    {
                        f.Show(owner);f.ClientSize=new Size(1000,700);Application.DoEvents();Click(f,"fleetSelectionActionsJump");
                        foreach(string n in new[]{"fleetSelectionCanvas","fleetSelectionStatus","fleetSelectionNext","fleetSelectionClose","fleetSelectionDetailsJump"})
                        {var c=C<Control>(f,n);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Reachable "+n);}
                        Click(f,"fleetSelectionDetailsJump");var pane=C<FlowLayoutPanel>(f,"fleetSelectionControls");var details=C<TextBox>(f,"fleetSelectionDetails");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(details.PointToScreen(Point.Empty)),details.Size)),"Details reachable");
                        Click(f,"fleetSelectionReset");Need(pane.AutoScrollPosition.Y==0,"Reset reaches actions");f.SynchronizeHeldKeys(true,true);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Escape,true);Need(f.State.Stage==0&&!f.IsDisposed,"Held focus keys suppressed");
                        f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,true);Need(f.State.Stage==1,"One fresh key action");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Stage==2,"Second fresh key action");
                        f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.Advance();f.ResetStudy();f.LoadSelected();f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);
                    }
                    Need(errors==0,"No late UI exceptions");
                }
                finally{Application.ThreadException-=handler;}
            });
        }
        internal static int WriteReport(string assets,string report)
        {
            int passed=0,failed=0;var text=new System.Text.StringBuilder();Application.EnableVisualStyles();using(var owner=new Form{ShowInTaskbar=false}){owner.Show();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets,owner);owner.Close();}text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;
        }
        static void Save(Form form,string path)
        {form.PerformLayout();form.Refresh();Application.DoEvents();using(var warm=new Bitmap(form.Width,form.Height))form.DrawToBitmap(warm,new Rectangle(Point.Empty,form.Size));Application.DoEvents();using(var b=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(b,new Rectangle(Point.Empty,form.Size));b.Save(path,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            if(Directory.Exists(output))throw new IOException("Choose a fresh fleet selection preview directory.");Directory.CreateDirectory(output);var model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();
            using(var owner=new Form{ShowInTaskbar=false})using(var f=new PracticeFleetSelectionStudy(model))
            {
                owner.Show();f.Show(owner);Application.DoEvents();Save(f,Path.Combine(output,"00-prepared-roster.png"));Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"01-first-fleet92.png"));Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"02-second-fleet92.png"));C<ComboBox>(f,"fleetSelectionView").SelectedIndex=1;Save(f,Path.Combine(output,"03-enlarged-fleet-orders.png"));
                C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;C<ComboBox>(f,"fleetSelectionCounter").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionView").SelectedIndex=0;Click(f,"fleetSelectionLoad");Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"04-fleet91-blink.png"));Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"05-second-fleet91.png"));
                C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionWidth").SelectedIndex=1;Click(f,"fleetSelectionLoad");Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"06-narrow-fleet92.png"));Click(f,"fleetSelectionNext");C<CheckBox>(f,"fleetSelectionPattern").Checked=true;Save(f,Path.Combine(output,"07-narrow-pattern-orders.png"));
                C<CheckBox>(f,"fleetSelectionPattern").Checked=false;f.ClientSize=new Size(1000,700);Click(f,"fleetSelectionActionsJump");Save(f,Path.Combine(output,"08-minimum-actions.png"));Click(f,"fleetSelectionDetailsJump");Save(f,Path.Combine(output,"09-minimum-details.png"));f.Close();owner.Close();
            }
            return 0;
        }
    }
}
