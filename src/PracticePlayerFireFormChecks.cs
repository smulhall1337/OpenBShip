using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab {
    internal static class PracticePlayerFireFormChecks {
        static void Need(bool b,string text){if(!b)throw new InvalidDataException(text);}
        static T C<T>(Form f,string n)where T:Control{return(T)f.Controls.Find(n,true)[0];}
        static void Click(Form f,string n){C<Button>(f,n).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner){
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var original=PracticePlayerFireState.Load(programs);
            check("Player shot direct entry queues and rejects original-position request without spending stock",delegate{
                if(owner is MainForm)Need(owner.Controls.Find("openPlayerFireStudy",true).Length==1,"One direct player consumer entry");
                using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();Need(!f.State.Near&&f.State.CanQueue&&!C<Button>(f,"playerConsume").Enabled,"Original ready");
                    Click(f,"playerQueue");Need(f.State.CanConsume&&C<Button>(f,"playerConsume").Enabled&&!C<Button>(f,"playerQueue").Enabled,"Queue stage");Click(f,"playerConsume");
                    Need(f.State.Complete&&!f.State.Consumer.Admission.Allowed&&f.State.Consumer.CreatedCount==0&&BitConverter.ToInt16(f.State.Copy("Ships",false),175*268+232)==30,"Original denied consumer");
                    Need(C<Label>(f,"playerStatus").Text.Contains("Command rejected")&&C<TextBox>(f,"playerDetails").Text.Contains("No playback"),"Result and media limit visible");f.Close();}
            });
            check("Player near-position request displays created timed object stock and chosen media metadata",delegate{
                using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();Click(f,"playerNear");Click(f,"playerQueue");Click(f,"playerConsume");
                    Need(f.State.Near&&f.State.Consumer.Admission.Allowed&&f.State.Consumer.CreatedSlot==1&&f.State.Consumer.Movie==PracticePlayerFireGoldens.Movie,"Original admitted local launch");
                    Need(C<Label>(f,"playerStatus").Text.Contains("Projectile created")&&C<Label>(f,"playerStatus").Text.Contains("stock 29")&&C<TextBox>(f,"playerDetails").Text.Contains("Timed slot1")&&C<TextBox>(f,"playerDetails").Text.Contains(ClassicWeapons.Clip(PracticePlayerFireGoldens.Movie)),"Readable projectile/media feedback");f.Close();}
            });
            check("Player consumer form stops after one queued command and one supplied consumer step",delegate{
                using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();Click(f,"playerNear");Click(f,"playerQueue");var queued=f.State;Click(f,"playerQueue");Need(Object.ReferenceEquals(queued,f.State),"Repeated queue disabled");
                    Click(f,"playerConsume");var end=f.State;Click(f,"playerQueue");Click(f,"playerConsume");Need(Object.ReferenceEquals(end,f.State)&&!C<Button>(f,"playerQueue").Enabled&&!C<Button>(f,"playerConsume").Enabled&&f.State.Parent.Current.World.Visit==512,"One finite consumer");f.Close();}
            });
            check("Player loaded-input inspection preserves applied projectile and separate copied pool views",delegate{
                using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();Click(f,"playerNear");Click(f,"playerQueue");Click(f,"playerConsume");var end=f.State;
                    C<CheckBox>(f,"playerInputView").Checked=true;Need(Object.ReferenceEquals(end,f.State)&&C<TextBox>(f,"playerDetails").Text.Contains("Viewing LOADED INPUT")&&C<TextBox>(f,"playerDetails").Text.Contains("Stock: 30"),"Input view is inspection");
                    C<CheckBox>(f,"playerInputView").Checked=false;Need(C<TextBox>(f,"playerDetails").Text.Contains("Stock: 29")&&f.State.Consumer.CreatedCount==1,"Applied output restored without replay");f.Close();}
            });
            check("Player reset retains loaded near comparison while explicit original reload restores source positions",delegate{
                using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();Click(f,"playerNear");Click(f,"playerQueue");Click(f,"playerConsume");Click(f,"playerReset");
                    Need(f.State.Near&&f.State.CanQueue&&!f.State.Complete&&BitConverter.ToInt16(f.State.Copy("Ships",false),175*268+232)==30,"Reset retains near fixture");
                    Click(f,"playerOriginal");Need(!f.State.Near&&f.State.SourceX==200&&f.State.SourceY==60&&f.State.CanQueue&&Object.ReferenceEquals(f.State.Parent,original.Parent),"Explicit original reload");f.Close();}
            });
            check("Player minimum980x690 keeps actions footer and complete scrolling admission details reachable",delegate{
                using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();f.ClientSize=new Size(980,690);Click(f,"playerActionsJump");
                    foreach(string n in new[]{"playerCanvas","playerStatus","playerOriginal","playerNear","playerQueue","playerConsume","playerReset","playerClose","playerActionsJump","playerDetailsJump"}){var c=C<Control>(f,n);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Visible "+n);}
                    Click(f,"playerDetailsJump");var scroll=C<FlowLayoutPanel>(f,"playerControls");var box=C<TextBox>(f,"playerDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(box.PointToScreen(Point.Empty)),box.Size)),"Full details reachable");
                    Click(f,"playerActionsJump");Need(scroll.AutoScrollPosition.Y==0&&!scroll.HorizontalScroll.Visible,"No horizontal clipping");f.Close();}
            });
            check("Player held focus edges require a fresh Enter per stage and close avoids late control access",delegate{
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.CanQueue,"Held Enter suppressed");
                        f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.CanConsume,"Fresh Enter queues");var queued=f.State;f.StudyKey(Keys.Enter,true);Need(Object.ReferenceEquals(queued,f.State),"Held Enter cannot run consumer");
                        f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Complete,"Second fresh Enter consumes");f.SynchronizeHeldKeys(false,true);f.StudyKey(Keys.Escape,true);Need(!f.IsDisposed,"Held Escape suppressed");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.StudyKey(Keys.Enter,true);}
                    using(var f=new PracticePlayerFireStudy(original)){f.Show(owner);Application.DoEvents();Click(f,"playerNear");Click(f,"playerQueue");Click(f,"playerConsume");Click(f,"playerClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed,"Close after launch");}Need(errors==0,"No late ThreadException");}
                finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form f,string path){f.PerformLayout();f.Refresh();Application.DoEvents();using(var warm=new Bitmap(f.Width,f.Height))f.DrawToBitmap(warm,new Rectangle(Point.Empty,f.Size));Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(path,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output){
            if(Directory.Exists(output))throw new IOException("Choose a fresh player firing preview directory.");Directory.CreateDirectory(output);var original=PracticePlayerFireState.Load(Path.Combine(Path.GetDirectoryName(assets),"Programs"));
            using(var owner=new Form { ShowInTaskbar=false })using(var f=new PracticePlayerFireStudy(original)){owner.Show();f.ShowInTaskbar=false;f.Show(owner);Application.DoEvents();Save(f,Path.Combine(output,"00-original-ready.png"));
                Click(f,"playerQueue");Save(f,Path.Combine(output,"01-original-queued.png"));Click(f,"playerConsume");Save(f,Path.Combine(output,"02-original-rejected.png"));
                Click(f,"playerNear");Save(f,Path.Combine(output,"03-near-ready.png"));Click(f,"playerQueue");Save(f,Path.Combine(output,"04-near-queued.png"));Click(f,"playerConsume");Save(f,Path.Combine(output,"05-near-created.png"));
                C<CheckBox>(f,"playerInputView").Checked=true;Save(f,Path.Combine(output,"06-near-input-inspection.png"));C<CheckBox>(f,"playerInputView").Checked=false;
                f.ClientSize=new Size(980,690);Click(f,"playerActionsJump");Save(f,Path.Combine(output,"07-minimum-actions.png"));Click(f,"playerDetailsJump");Save(f,Path.Combine(output,"08-minimum-details.png"));f.Close();owner.Close();}
            return 0;
        }
    }
}
