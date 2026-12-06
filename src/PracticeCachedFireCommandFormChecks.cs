using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab {
    internal static class PracticeCachedFireCommandFormChecks {
        static void Need(bool b,string text) { if(!b)throw new InvalidDataException(text); }
        static T C<T>(Form f,string name)where T:Control { return (T)f.Controls.Find(name,true)[0]; }
        static void Click(Form f,string name) { C<Button>(f,name).PerformClick();Application.DoEvents(); }
        static void Fixture(Form f,int target,int weapon,int ammo,int rotation,int offset,int profile) {
            C<ComboBox>(f,"cachedTarget").SelectedItem=target;C<ComboBox>(f,"cachedWeapon").SelectedItem=weapon;
            C<ComboBox>(f,"cachedAmmo").SelectedItem=ammo;C<ComboBox>(f,"cachedRotation").SelectedItem=rotation;
            C<ComboBox>(f,"cachedOffset").SelectedIndex=offset;C<ComboBox>(f,"cachedProfile").SelectedIndex=profile;Click(f,"cachedLoad");
        }
        internal static void Run(Action<string,Action> check,string assets,Form owner) {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var original=PracticeCachedFireCommandState.Load(programs);
            check("Cached player direct entry uses untouched selected512 input and stops after one command",delegate {
                if(owner is MainForm)Need(owner.Controls.Find("openCachedFireStudy",true).Length==1,"One direct cached entry");
                using(var f=new PracticeCachedFireCommandStudy(original)) {
                    f.Show(owner);Application.DoEvents();Need(f.State.OriginalInput&&!f.State.Executed&&f.State.Ammo==30,"Original512 input");
                    Click(f,"cachedApply");Need(f.State.Result.Outcome==PracticeCachedFireOutcome.EnqueueInvoked&&f.State.Result.LocalX==4&&f.State.Result.LocalY==7&&f.State.Result.SelectedUiRefreshRequests==1,"Native original command result");
                    var end=f.State;Click(f,"cachedApply");Need(Object.ReferenceEquals(end,f.State)&&!C<Button>(f,"cachedApply").Enabled&&f.State.Parent.Current.World.Visit==512,"Finite one-command state");
                    Need(C<TextBox>(f,"cachedDetails").Text.Contains("no random draw or simulation time advance")&&C<TextBox>(f,"cachedDetails").Text.Contains("no sound/movie/effect is played"),"Explicit paused/callback limits");f.Close();
                }
            });
            check("Cached last-slot UI distinguishes an earlier hole and blocks before weapon reset",delegate {
                using(var f=new PracticeCachedFireCommandStudy(original)) {
                    f.Show(owner);Application.DoEvents();
                    foreach(int profile in new[]{3,7}) {
                        Fixture(f,80,18,7,0,0,profile);string before=PracticeScenarioResources.Hash(f.State.CopyOrders(true));Click(f,"cachedApply");
                        Need(f.State.Result.Outcome==PracticeCachedFireOutcome.LastXOccupied&&f.State.Result.AudioRequests==0&&f.State.Result.SelectedUiRefreshRequests==0&&PracticeScenarioResources.Hash(f.State.CopyOrders(false))==before,"Last X guard before storage/reset");
                    }
                    Need(C<Label>(f,"cachedStatus").Text.Contains("LastXOccupied"),"Guard visible in status");f.Close();
                }
            });
            check("Cached rotated zero-stock and raw sentinel fixtures report queueing without a shot",delegate {
                using(var f=new PracticeCachedFireCommandStudy(original)) {
                    f.Show(owner);Application.DoEvents();Fixture(f,80,18,0,1,0,0);Click(f,"cachedApply");
                    Need(f.State.Result.LocalX==7&&f.State.Result.LocalY==5&&f.State.Result.AudioRequests==1&&f.State.Ammo==0&&C<Label>(f,"cachedStatus").Text.Contains("stock 0"),"Original rotated zero-stock request");
                    Fixture(f,80,18,7,0,3,0);Click(f,"cachedApply");Need(f.State.Result.LocalX==-1&&f.State.Result.LocalY==9&&f.State.Result.SelectedSlot==0&&BitConverter.ToInt16(f.State.CopyOrders(false),175*52+8)==-1,"Raw sentinel displayed/stored");f.Close();
                }
            });
            check("Cached same-owner duplicate and tenth-slot outcomes use their compared command branches",delegate {
                using(var f=new PracticeCachedFireCommandStudy(original)) {
                    f.Show(owner);Application.DoEvents();Fixture(f,60,18,7,0,0,0);Click(f,"cachedApply");Need(f.State.Result.Outcome==PracticeCachedFireOutcome.SameOwner&&f.State.Result.AudioRequests==0,"Same owner returns");
                    Fixture(f,80,18,7,0,0,6);Click(f,"cachedApply");Need(f.State.Result.SelectedSlot==1&&f.State.Result.LocalX==4&&f.State.Result.LocalY==7,"Duplicate appended");
                    Fixture(f,80,18,7,0,0,1);Click(f,"cachedApply");Need(f.State.Result.SelectedSlot==9&&f.State.Result.ComputedEnqueueCode==12&&f.State.Result.InvalidateRequests==0,"Tenth slot protocol");f.Close();
                }
            });
            check("Cached pending fixture input inspection reset and original reload leave parent512 untouched",delegate {
                using(var f=new PracticeCachedFireCommandStudy(original)) {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"cachedTarget").SelectedItem=60;Click(f,"cachedApply");Need(f.State.TargetFleet==80&&f.State.OriginalInput,"Pending controls do not change applied input");
                    var end=f.State;C<CheckBox>(f,"cachedInputView").Checked=true;Need(Object.ReferenceEquals(end,f.State)&&C<TextBox>(f,"cachedDetails").Text.Contains("Viewing INPUT"),"Input is inspection only");
                    Fixture(f,80,17,0,2,2,4);Click(f,"cachedApply");C<ComboBox>(f,"cachedAmmo").SelectedItem=7;Click(f,"cachedReset");
                    Need(!f.State.Executed&&f.State.Weapon==17&&f.State.Ammo==0&&f.State.Rotation==2&&C<Label>(f,"cachedPending").Text.Contains("pending"),"Reset preserves applied fixture and pending edits");
                    Click(f,"cachedOriginal");Need(f.State.OriginalInput&&f.State.Ammo==30&&!f.State.Executed&&Object.ReferenceEquals(f.State.Parent,original.Parent)&&original.Parent.Current.World.Visit==512&&!original.Executed,"Original reload/immutable parent");f.Close();
                }
            });
            check("Cached minimum980x690 keeps footer actions and full queue details reachable",delegate {
                using(var f=new PracticeCachedFireCommandStudy(original)) {
                    f.Show(owner);Application.DoEvents();f.ClientSize=new Size(980,690);Click(f,"cachedActionsJump");
                    foreach(string name in new[]{"cachedCanvas","cachedStatus","cachedOriginal","cachedApply","cachedReset","cachedClose","cachedActionsJump","cachedDetailsJump"}) {
                        var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Visible "+name);
                    }
                    foreach(string name in new[]{"cachedTarget","cachedWeapon","cachedAmmo","cachedRotation","cachedOffset","cachedProfile"})Need(C<ComboBox>(f,name).ForeColor==SystemColors.WindowText&&C<ComboBox>(f,name).BackColor==SystemColors.Window,"System combo contrast");
                    Click(f,"cachedDetailsJump");var scroll=C<FlowLayoutPanel>(f,"cachedControls");var box=C<TextBox>(f,"cachedDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(box.PointToScreen(Point.Empty)),box.Size)),"Full queue text reachable");
                    Click(f,"cachedActionsJump");Need(scroll.AutoScrollPosition.Y==0&&!scroll.HorizontalScroll.Visible,"Actions return without horizontal clipping");f.Close();
                }
            });
            check("Cached held focus edges and close after queueing avoid repeats and late control access",delegate {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate { errors++; };Application.ThreadException+=handler;
                try {
                    using(var f=new PracticeCachedFireCommandStudy(original)) {
                        f.Show(owner);Application.DoEvents();f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(!f.State.Executed,"Held Enter suppressed");
                        f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Executed,"Fresh Enter executes once");var end=f.State;f.StudyKey(Keys.Enter,true);Need(Object.ReferenceEquals(end,f.State),"Held confirmation no repeat");
                        f.SynchronizeHeldKeys(false,true);f.StudyKey(Keys.Escape,true);Need(!f.IsDisposed,"Held Escape suppressed");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.StudyKey(Keys.Enter,true);
                    }
                    using(var f=new PracticeCachedFireCommandStudy(original)){f.Show(owner);Application.DoEvents();Click(f,"cachedApply");Click(f,"cachedClose");f.StudyKey(Keys.Enter,true);Need(f.IsDisposed,"Close after command");}
                    Need(errors==0,"No ThreadException");
                } finally { Application.ThreadException-=handler; }
            });
        }
        static void Save(Form f,string path) { f.PerformLayout();f.Refresh();Application.DoEvents();using(var warm=new Bitmap(f.Width,f.Height))f.DrawToBitmap(warm,new Rectangle(Point.Empty,f.Size));Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(path,System.Drawing.Imaging.ImageFormat.Png);} }
        internal static int SavePreviews(string assets,string output) {
            Directory.CreateDirectory(output);
            try {
                var original=PracticeCachedFireCommandState.Load(Path.Combine(Path.GetDirectoryName(assets),"Programs"));
                using(var f=new PracticeCachedFireCommandStudy(original)) {
                    f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.ShowInTaskbar=false;f.Show();Application.DoEvents();Save(f,Path.Combine(output,"00-original512-ready.png"));
                    Click(f,"cachedApply");Save(f,Path.Combine(output,"01-original-command.png"));C<CheckBox>(f,"cachedInputView").Checked=true;Save(f,Path.Combine(output,"02-original-input-inspection.png"));C<CheckBox>(f,"cachedInputView").Checked=false;
                    Fixture(f,80,18,7,0,0,3);Click(f,"cachedApply");Save(f,Path.Combine(output,"03-last-slot-block.png"));
                    Fixture(f,80,18,0,1,0,0);Click(f,"cachedApply");Save(f,Path.Combine(output,"04-rotated-zero-stock.png"));
                    Fixture(f,80,18,7,0,3,0);Click(f,"cachedApply");Save(f,Path.Combine(output,"05-raw-sentinel.png"));
                    Fixture(f,60,18,7,0,0,0);Click(f,"cachedApply");Save(f,Path.Combine(output,"06-same-owner.png"));
                    f.ClientSize=new Size(980,690);Click(f,"cachedActionsJump");Save(f,Path.Combine(output,"07-minimum-actions.png"));Click(f,"cachedDetailsJump");Save(f,Path.Combine(output,"08-minimum-details.png"));f.Close();
                }
                return 0;
            } catch(Exception error) { File.WriteAllText(Path.Combine(output,"Error.txt"),error.ToString());return 1; }
        }
    }
}
