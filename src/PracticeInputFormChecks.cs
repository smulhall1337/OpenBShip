using System;
using System.IO;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticeInputFormChecks
    {
        static void Need(bool b,string text){if(!b)throw new InvalidDataException(text);}
        static T C<T>(Form f,string n)where T:Control{return(T)f.Controls.Find(n,true)[0];}
        static void Click(Form f,string n){C<Button>(f,n).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            PracticeInputStudyModel model=null;Func<PracticeInputStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets);return model;};
            check("Source input direct entry steps press held release and retains earlier snapshots",delegate
            {
                if(owner is MainForm)Need(owner.Controls.Find("openSourceInputStudy",true).Length==1,"Direct recovered-map entry");
                using(var f=new PracticeInputStudy(load())){f.Show(owner);Application.DoEvents();Need(f.State.NextStep==0&&!C<Button>(f,"inputWorld").Enabled,"Initial state");Click(f,"inputStep");Need(f.State.NextStep==1&&f.State.CurrentMask==0,"Move");Click(f,"inputStep");Need(f.State.Calls=="PH"&&f.State.AudioRequests==1&&BitConverter.ToInt16(f.State.Copy("PrimaryOrders"),175*52+8)==4,"One press queues");string hash=PracticeInputUiState.Hash(f.State.Copy("PrimaryOrders"));Click(f,"inputStep");Need(f.State.Calls=="H"&&f.State.AudioRequests==0,"Held no repeat");Click(f,"inputStep");Need(f.State.Calls=="R"&&f.State.CurrentMask==0&&f.State.RawDownFlag==1&&f.HistoryCount==5,"Release retains source down flag");Need(PracticeInputUiState.Hash(f.State.Copy("PrimaryOrders"))==hash&&!C<Button>(f,"inputStep").Enabled,"Queue retained / finite endpoint");C<ComboBox>(f,"inputView").SelectedIndex=0;Need(f.Viewed.NextStep==0&&f.State.NextStep==4&&C<Label>(f,"inputStatus").Text.Contains("viewing 0"),"View-only history");Click(f,"inputReset");Need(f.HistoryCount==1&&f.State.NextStep==0,"Reset");f.Close();}
            });
            check("Source input selectors stay pending until load and held GUI route changes hover only",delegate
            {
                using(var f=new PracticeInputStudy(load())){f.Show(owner);Application.DoEvents();C<ComboBox>(f,"inputPosition").SelectedIndex=1;C<ComboBox>(f,"inputVariant").SelectedIndex=1;C<ComboBox>(f,"inputRoute").SelectedIndex=1;C<ComboBox>(f,"inputScale").SelectedIndex=0;Need(!f.State.Near&&f.State.Scale==2,"Pending selectors");Click(f,"inputLoad");Need(f.State.Near&&f.State.Scale==0,"Loaded selectors");Click(f,"inputFinish");Need(f.State.Hit.Code==42&&f.State.PixelX==488&&f.State.AudioRequests==0&&BitConverter.ToInt32(f.State.Copy("Ships"),175*268+84)==18,"GUI hover not weapon dispatch");C<CheckBox>(f,"inputZoom").Checked=true;Click(f,"inputReset");Need(f.State.Near&&f.State.Scale==0&&f.HistoryCount==1,"Reset retains loaded context");C<CheckBox>(f,"inputPopup").Checked=false;Click(f,"inputLoad");Click(f,"inputFinish");Need(f.State.Hit.Code== -1&&f.State.Paint.TextQueue.Length==0,"Hidden popup route");f.Close();}
            });
            check("Source input world link compares shared pools and preserves the applied input copy",delegate
            {
                using(var f=new PracticeInputStudy(load())){f.Show(owner);Application.DoEvents();int opened=0;f.OpenWorld=delegate(PracticePlayerFlightHistory w){opened++;Need(w.Visit==512&&w.Parent==load().Parent,"Separate matched world parent");foreach(string n in PracticePlayerFireGoldens.Pools)Need(PracticeInputUiState.Hash(f.State.Copy(n))==PracticeScenarioResources.Hash(w.Caller.Current.World.CopyRegion(n)),"Complete pool "+n);};Click(f,"inputFinish");var before=f.State;Click(f,"inputWorld");Need(opened==1&&ReferenceEquals(before,f.State)&&f.HistoryCount==5&&load().Parent.Current.World.Visit==512,"World link keeps input/parent");f.Close();}
            });
            check("Source input minimum layout keeps actions notes and close reachable",delegate
            {
                using(var f=new PracticeInputStudy(load())){f.Show(owner);f.ClientSize=new Size(980,690);Application.DoEvents();Click(f,"inputActionsJump");foreach(string n in new[]{"inputCanvas","inputStatus","inputStep","inputFinish","inputReset","inputClose","inputActionsJump","inputDetailsJump"}){var c=C<Control>(f,n);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Visible "+n);}Click(f,"inputDetailsJump");var p=C<FlowLayoutPanel>(f,"inputControls");var notes=C<TextBox>(f,"inputDetails");Need(p.ClientRectangle.Contains(new Rectangle(p.PointToClient(notes.PointToScreen(Point.Empty)),notes.Size)),"Complete notes reachable");Click(f,"inputActionsJump");Need(p.AutoScrollPosition.Y==0&&!p.HorizontalScroll.Visible,"Return to actions");f.Close();}
            });
            check("Source input suppresses held Enter and Escape on focus return and closes without late callbacks",delegate
            {
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{using(var f=new PracticeInputStudy(load())){f.Show(owner);Application.DoEvents();f.SynchronizeHeldKeys(true,true);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Escape,true);Need(f.State.NextStep==0&&!f.IsDisposed,"Held keys suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,true);Need(f.State.NextStep==1,"One fresh Enter poll");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.Advance(true);f.ResetStudy();f.LoadSelected();f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);}Need(errors==0,"No ThreadException after disposal");}finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form f,string file){f.PerformLayout();f.Refresh();Application.DoEvents();using(var warm=new Bitmap(f.Width,f.Height))f.DrawToBitmap(warm,new Rectangle(Point.Empty,f.Size));Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(file,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int WriteReport(string assets,string report)
        {
            int passed=0,failed=0;var text=new System.Text.StringBuilder();Application.EnableVisualStyles();
            using(var owner=new Form{ShowInTaskbar=false}){owner.Show();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets,owner);owner.Close();}
            text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;
        }
        internal static int SavePreviews(string assets,string output)
        {
            if(Directory.Exists(output))throw new IOException("Choose a fresh source-input preview directory.");Directory.CreateDirectory(output);var model=PracticeInputStudyModel.Load(assets);
            using(var owner=new Form{ShowInTaskbar=false})using(var f=new PracticeInputStudy(model))
            {owner.Show();f.Show(owner);Application.DoEvents();Save(f,Path.Combine(output,"00-initial.png"));Click(f,"inputStep");Click(f,"inputStep");Save(f,Path.Combine(output,"01-pressed.png"));C<ComboBox>(f,"inputRoute").SelectedIndex=1;Click(f,"inputLoad");Click(f,"inputFinish");Save(f,Path.Combine(output,"02-held-route-complete.png"));C<CheckBox>(f,"inputZoom").Checked=true;Save(f,Path.Combine(output,"03-enlarged.png"));C<ComboBox>(f,"inputView").SelectedIndex=0;Save(f,Path.Combine(output,"04-earlier-state.png"));f.ClientSize=new Size(980,690);Click(f,"inputActionsJump");Save(f,Path.Combine(output,"05-minimum-actions.png"));Click(f,"inputDetailsJump");Save(f,Path.Combine(output,"06-minimum-details.png"));C<CheckBox>(f,"inputPopup").Checked=false;Click(f,"inputLoad");Click(f,"inputFinish");Click(f,"inputActionsJump");Save(f,Path.Combine(output,"07-hidden-popup.png"));f.Close();owner.Close();}return 0;
        }
    }
}
