using System;using System.IO;using System.Drawing;using System.Threading;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeQueuedFormChecks
    {
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}
        static T C<T>(Form f,string n)where T:Control{return(T)f.Controls.Find(n,true)[0];}
        static void Click(Form f,string n){C<Button>(f,n).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            PracticeQueuedStudyModel model=null;Func<PracticeQueuedStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateQueuedStudy();return model;};
            check("Queued presentation preserves picking when source row text blinks off and labels copied pending kind",delegate
            {
                using(var f=new PracticeQueuedStudy(load())){f.Show(owner);Application.DoEvents();Need(f.View.Counter==4&&f.View.Kind==18&&f.View.Hit.Code==42,"Initial queued row");int bytes=f.View.Paint.TextQueue.Length;Click(f,"queuedZero");Need(f.View.Counter==0&&f.View.Hit.Code==42&&f.View.Paint.TextQueue.Length<bytes,"Hidden row still pickable");C<CheckBox>(f,"queuedProbe").Checked=false;Need(f.View.Hit.Code== -1,"Probe off");C<ComboBox>(f,"queuedKind").SelectedIndex=1;C<CheckBox>(f,"queuedProbe").Checked=true;Need(f.View.Kind==15&&f.View.Hit.Code==39&&C<TextBox>(f,"queuedDetails").Text.Contains("not a captured weapon-selection action"),"Explicit copied-kind label");C<CheckBox>(f,"queuedPopup").Checked=false;Need(f.View.Hit.Code== -1&&f.View.Paint.TextQueue.Length==0,"Popup hidden");f.Close();}
            });
            check("Queued presentation prefix commits typed counter and handles nonzero pause and DWORD wrap",delegate
            {
                using(var f=new PracticeQueuedStudy(load())){f.Show(owner);Application.DoEvents();C<NumericUpDown>(f,"queuedCounter").Text="3";Click(f,"queuedAdvance");Need(f.View.Counter==4&&f.LastPrefix.Counter==4&&f.LastPrefix.SpriteCount==0,"Typed3 commits before increment");C<NumericUpDown>(f,"queuedCounter").Value=3;C<ComboBox>(f,"queuedPause").SelectedIndex=1;Click(f,"queuedAdvance");Need(f.View.Counter==3&&f.LastPrefix.SpriteCount==0,"Paused counter holds; sprite count reset");C<ComboBox>(f,"queuedPause").SelectedIndex=2;Click(f,"queuedAdvance");Need(f.View.Counter==3,"Negative nonzero pause holds");C<ComboBox>(f,"queuedPause").SelectedIndex=0;C<NumericUpDown>(f,"queuedCounter").Value=uint.MaxValue;Click(f,"queuedAdvance");Need(f.View.Counter==0,"Unsigned source counter wrap");var prefix=f.LastPrefix;C<CheckBox>(f,"queuedZoom").Checked=false;Need(ReferenceEquals(prefix,f.LastPrefix),"View zoom preserves prefix result");f.Close();}
            });
            check("Queued presentation minimum scrolling reset focus guards and disposal retain the parent",delegate
            {
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{using(var f=new PracticeQueuedStudy(load())){f.Show(owner);f.ClientSize=new Size(980,690);Application.DoEvents();Click(f,"queuedActionsJump");foreach(string n in new[]{"queuedCanvas","queuedStatus","queuedAdvance","queuedCounter","queuedClose","queuedActionsJump","queuedDetailsJump"}){var c=C<Control>(f,n);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Visible "+n);}Click(f,"queuedDetailsJump");var p=C<FlowLayoutPanel>(f,"queuedControls");var notes=C<TextBox>(f,"queuedDetails");Need(p.ClientRectangle.Contains(new Rectangle(p.PointToClient(notes.PointToScreen(Point.Empty)),notes.Size)),"Complete notes reachable");Click(f,"queuedReset");Need(f.View.Counter==4&&f.View.Kind==18&&f.View.Popup&&f.View.Probe&&!f.View.Pattern&&C<CheckBox>(f,"queuedZoom").Checked&&p.AutoScrollPosition.Y==0,"Complete reset");f.SynchronizeHeldKeys(true,true);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Escape,true);Need(f.View.Counter==4&&!f.IsDisposed,"Held keys suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,true);Need(f.View.Counter==5,"One fresh Enter prefix");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.AdvancePrefix();f.ResetStudy();f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);}Need(errors==0&&load().Parent.Current.World.Visit==512,"No late callback / parent change");}finally{Application.ThreadException-=handler;}
            });
        }
        internal static int WriteReport(string assets,string report){int passed=0,failed=0;var text=new System.Text.StringBuilder();Application.EnableVisualStyles();using(var owner=new Form{ShowInTaskbar=false}){owner.Show();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets,owner);owner.Close();}text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;}
        static void Save(Form f,string file){f.PerformLayout();f.Refresh();Application.DoEvents();using(var warm=new Bitmap(f.Width,f.Height))f.DrawToBitmap(warm,new Rectangle(Point.Empty,f.Size));Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(file,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            if(Directory.Exists(output))throw new IOException("Choose a fresh queued-presentation preview directory.");Directory.CreateDirectory(output);var model=PracticeInputStudyModel.Load(assets).CreateQueuedStudy();
            using(var owner=new Form{ShowInTaskbar=false})using(var f=new PracticeQueuedStudy(model)){owner.Show();f.Show(owner);Application.DoEvents();Save(f,Path.Combine(output,"00-counter4.png"));Click(f,"queuedZero");Save(f,Path.Combine(output,"01-counter0-hidden-row.png"));C<CheckBox>(f,"queuedProbe").Checked=false;Save(f,Path.Combine(output,"02-no-probe.png"));C<ComboBox>(f,"queuedKind").SelectedIndex=1;C<CheckBox>(f,"queuedProbe").Checked=true;Click(f,"queuedFour");Save(f,Path.Combine(output,"03-pending15.png"));Click(f,"queuedZero");Save(f,Path.Combine(output,"04-pending15-hidden.png"));C<NumericUpDown>(f,"queuedCounter").Value=uint.MaxValue;Click(f,"queuedAdvance");Save(f,Path.Combine(output,"05-source-wrap.png"));f.ClientSize=new Size(980,690);Click(f,"queuedActionsJump");Save(f,Path.Combine(output,"06-minimum-actions.png"));Click(f,"queuedDetailsJump");Save(f,Path.Combine(output,"07-minimum-details.png"));f.Close();owner.Close();}return 0;
        }
    }
}
