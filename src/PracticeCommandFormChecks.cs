using System;
using System.IO;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticeCommandFormChecks
    {
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr window,int message,IntPtr w,IntPtr l);
        static void Need(bool b,string message) { if(!b)throw new InvalidDataException(message); }
        static T C<T>(Form f,string name) where T:Control { return (T)f.Controls.Find(name,true)[0]; }
        static void Click(Form f,string name) { C<Button>(f,name).PerformClick();Application.DoEvents(); }
        static void NativePoint(PracticeCommandStudy f,int x,int y)
        {
            var canvas=C<Panel>(f,"commandCanvas");
            float scale=Math.Min(1,Math.Min((canvas.ClientSize.Width-24)/(float)f.View.Bounds.Width,(canvas.ClientSize.Height-92)/(float)f.View.Bounds.Height));
            int width=(int)(f.View.Bounds.Width*scale),height=(int)(f.View.Bounds.Height*scale);
            int px=(canvas.Width-width)/2+(int)((x+.5)*width/f.View.Bounds.Width),py=46+(int)((y+.5)*height/f.View.Bounds.Height);
            IntPtr at=new IntPtr(px|(py<<16));SendMessage(canvas.Handle,0x200,IntPtr.Zero,at);SendMessage(canvas.Handle,0x201,new IntPtr(1),at);SendMessage(canvas.Handle,0x202,IntPtr.Zero,at);Application.DoEvents();
        }
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            PracticeCommandStudyState model=null;
            Func<PracticeCommandStudyState> state=delegate{if(model==null)model=PracticeCommandStudyState.Load(assets);return model;};
            check("Command controls have a direct entry and native pointer messages inspect the painted weapon and close regions",delegate
            {
                if(owner is MainForm)Need(owner.Controls.Find("openCommandControlsStudy",true).Length==1,"Direct recovered-map entry");
                using(var f=new PracticeCommandStudy(state()))
                {
                    f.Show(owner);Application.DoEvents();
                    foreach(Size size in new[]{new Size(1120,790),new Size(980,690)})
                    {
                        f.ClientSize=size;Application.DoEvents();NativePoint(f,440,403);
                        Need(f.LastHit.Code==42&&C<Label>(f,"commandStatus").Text.Contains("No order queued"),"Native weapon hit / "+size);
                        NativePoint(f,561,338);Need(f.LastHit.Code==83&&!f.IsDisposed,"Close corner inspects without dispatch");
                    }
                    Need(state().Parent.Current.World.Visit==512,"No world advance");f.Close();
                }
            });
            check("Command controls show recovered empty-stock selection popup and paint-gate differences",delegate
            {
                using(var f=new PracticeCommandStudy(state()))
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"commandProfile").SelectedIndex=1;
                    f.InspectPoint(440,403,true);Need(f.LastHit.Code== -1&&f.View.Paint.Primary[42*16+4]==0x93,"Disabled empty weapon");
                    C<ComboBox>(f,"commandProfile").SelectedIndex=2;Need(f.View.Paint.Primary[39*16+4]==0xc3,"Weapon15 selected");
                    C<CheckBox>(f,"commandPopup").Checked=false;Need(f.View.Paint.TextQueue.Length==0,"Popup hidden");
                    C<CheckBox>(f,"commandPopup").Checked=true;C<CheckBox>(f,"commandGate").Checked=true;
                    f.InspectPoint(440,403,true);Need(f.LastHit.Code==42&&f.View.Paint.TextQueue.Length==0,"Restored picker byte distinct from temporary gate");f.Close();
                }
            });
            check("Command controls retain source coordinates across raw bounds enlarged view and reset",delegate
            {
                using(var f=new PracticeCommandStudy(state()))
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"commandBounds").SelectedIndex=1;
                    C<ComboBox>(f,"commandOptions").SelectedIndex=1;C<ComboBox>(f,"commandScale").SelectedIndex=2;
                    C<ComboBox>(f,"commandZoom").SelectedIndex=1;C<CheckBox>(f,"commandPattern").Checked=true;
                    Need(f.View.Layout.X==270&&f.View.Bounds.Width==420,"Raw bounds remain independent of form size");
                    Click(f,"commandProbeWeapon");Need(f.LastHit.Code==42,"Enlarged view uses source coordinates");
                    Click(f,"commandReset");Need(f.View.Profile==0&&f.View.Options==0&&f.View.BoundsIndex==0&&f.View.Popup&&!f.View.Gate&&!f.View.Pattern&&C<ComboBox>(f,"commandZoom").SelectedIndex==0,"Complete inspection reset");f.Close();
                }
            });
            check("Command controls minimum layout keeps all actions and complete notes reachable",delegate
            {
                using(var f=new PracticeCommandStudy(state()))
                {
                    f.Show(owner);f.ClientSize=new Size(980,690);Application.DoEvents();Click(f,"commandActionsJump");
                    foreach(string name in new[]{"commandCanvas","commandStatus","commandProfile","commandOptions","commandBounds","commandScale","commandClose","commandActionsJump","commandDetailsJump"})
                    { var c=C<Control>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Visible "+name); }
                    Click(f,"commandDetailsJump");var panel=C<FlowLayoutPanel>(f,"commandControls");var details=C<TextBox>(f,"commandDetails");
                    Need(panel.ClientRectangle.Contains(new Rectangle(panel.PointToClient(details.PointToScreen(Point.Empty)),details.Size)),"Complete scrolling details reachable");
                    Click(f,"commandActionsJump");Need(panel.AutoScrollPosition.Y==0&&!panel.HorizontalScroll.Visible,"Return to controls");f.Close();
                }
            });
            check("Command controls suppress held Escape after activation and close without late callbacks",delegate
            {
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var f=new PracticeCommandStudy(state()))
                    {
                        f.Show(owner);Application.DoEvents();f.SynchronizeHeldKeys(true);f.StudyKey(Keys.Escape,true);Need(!f.IsDisposed,"Held close suppressed");
                        f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"New close edge");
                        f.InspectPoint(440,403,true);f.ResetStudy();f.SynchronizeHeldKeys(false);f.StudyKey(Keys.Escape,true);
                    }
                    Need(errors==0,"No late ThreadException");
                }
                finally { Application.ThreadException-=handler; }
            });
        }
        static void Save(Form f,string file)
        {
            f.PerformLayout();f.Refresh();Application.DoEvents();
            using(var warm=new Bitmap(f.Width,f.Height))f.DrawToBitmap(warm,new Rectangle(Point.Empty,f.Size));Application.DoEvents();
            using(var image=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(image,new Rectangle(Point.Empty,f.Size));image.Save(file,System.Drawing.Imaging.ImageFormat.Png);}
        }
        internal static int SavePreviews(string assets,string output)
        {
            if(Directory.Exists(output))throw new IOException("Choose a fresh command-control preview directory.");Directory.CreateDirectory(output);
            var state=PracticeCommandStudyState.Load(assets);
            using(var owner=new Form { ShowInTaskbar=false })using(var f=new PracticeCommandStudy(state))
            {
                owner.Show();f.Show(owner);Application.DoEvents();Save(f,Path.Combine(output,"00-baseline.png"));
                f.InspectPoint(440,403,true);Save(f,Path.Combine(output,"01-weapon-hit.png"));
                C<ComboBox>(f,"commandZoom").SelectedIndex=1;Save(f,Path.Combine(output,"02-enlarged.png"));
                C<ComboBox>(f,"commandProfile").SelectedIndex=1;f.InspectPoint(440,403,true);Save(f,Path.Combine(output,"03-empty-stock.png"));
                C<ComboBox>(f,"commandProfile").SelectedIndex=2;Save(f,Path.Combine(output,"04-selection.png"));
                C<CheckBox>(f,"commandPopup").Checked=false;Save(f,Path.Combine(output,"05-hidden.png"));
                f.ResetStudy();C<CheckBox>(f,"commandGate").Checked=true;f.InspectPoint(440,403,true);Save(f,Path.Combine(output,"06-paint-gate.png"));
                f.ResetStudy();C<ComboBox>(f,"commandBounds").SelectedIndex=1;C<CheckBox>(f,"commandPattern").Checked=true;Save(f,Path.Combine(output,"07-raw-narrow.png"));
                f.ResetStudy();f.ClientSize=new Size(980,690);Click(f,"commandActionsJump");Save(f,Path.Combine(output,"08-minimum-actions.png"));
                Click(f,"commandDetailsJump");Save(f,Path.Combine(output,"09-minimum-details.png"));f.Close();owner.Close();
            }
            return 0;
        }
    }
}
