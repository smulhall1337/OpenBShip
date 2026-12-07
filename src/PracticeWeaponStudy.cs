using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Text;using System.Windows.Forms;
namespace FleetLab
{
    internal sealed class PracticeWeaponStudy:Form
    {
        readonly PracticeWeaponStudyModel model;readonly Label status=new Label();readonly TextBox details=new TextBox();
        readonly FlowLayoutPanel actions=new FlowLayoutPanel();readonly WeaponCanvas canvas=new WeaponCanvas();readonly HashSet<Keys> held=new HashSet<Keys>();
        bool closing,changing;internal PracticeWeaponPrepared Prepared{get;private set;}internal PracticeWeaponSelection Result{get;private set;}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticeWeaponStudy(PracticeWeaponStudyModel state)
        {
            if(state==null)throw new ArgumentNullException("state");model=state;Name="weaponSelectionStudy";Text="Weapon selection - recovered mode changes and camera";
            Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;KeyPreview=true;ClientSize=new Size(1120,790);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="weaponStatus";status.Dock=DockStyle.Top;status.Height=96;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("weaponClose","Close study");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var notes=Button("weaponDetailsJump","State / menu details");notes.Width=170;notes.Click+=delegate{if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(notes);
            var top=Button("weaponActionsJump","Actions");top.Width=110;top.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("weaponApply").Focus();};footer.Controls.Add(top);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1120,650),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=725,Panel1MinSize=480,Panel2MinSize=365};Controls.Add(split);Controls.Add(status);Controls.Add(footer);canvas.Name="weaponCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            actions.Name="weaponControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label{Text="Separate copied source comparison.\r\nOne supplied press + held visit.",Height=38});
            var apply=Button("weaponApply","Apply one source weapon press");apply.Click+=delegate{Dispatch();};Add(apply);
            var reset=Button("weaponReset","Reset loaded copy");reset.Click+=delegate{ResetStudy();};Add(reset);
            Choice("weaponKind","Clicked weapon row",new[]{"15: Medium Guns","16: Large Guns","18: Ultra Large Guns","22: Cruise Missile"},0);
            Choice("weaponProfile","Row admission comparison",new[]{"Popup shown / normal stock","Zero clicked-weapon stock","Hidden popup / normal stock"},0);
            Choice("weaponPosition","Fleet position copy",new[]{"Original fleet positions","Nearby copied Fleet 91"},0);
            Choice("weaponOpaque","Supplied raw UI WORD",new[]{"0: intermediate fleet menu","1: intermediate unit menu"},0);
            var queue=new CheckBox{Name="weaponQueued",Text="Keep pending weapon 18 order",Checked=true,Height=27};queue.EnabledChanged+=delegate{queue.BackColor=queue.Enabled?Color.Transparent:Color.FromArgb(230,235,239);};Add(queue);
            var load=Button("weaponLoad","Load selected copy");load.Click+=delegate{LoadSelected();};Add(load);
            Add(new Label{Text="Selectors apply when loaded. Rejected rows use the compared original / WORD0 / empty-queue context.",Height=44});
            details.Name="weaponDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=350;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Height=22,TabStop=false});
            C<ComboBox>("weaponProfile").SelectedIndexChanged+=delegate{ProfileChanged();};split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();LoadSelected();
        }
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,Height=33,Width=325,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        void Add(Control c){c.Width=325;c.Margin=new Padding(0,0,0,6);actions.Controls.Add(c);}
        T C<T>(string n)where T:Control{return(T)Controls.Find(n,true)[0];}
        void Choice(string name,string label,string[] values,int selected){Add(new Label{Text=label,Height=22});var c=new ComboBox{Name=name,DropDownStyle=ComboBoxStyle.DropDownList,Height=27};c.Items.AddRange(values);c.SelectedIndex=selected;Add(c);}
        void Fit(){if(closing||IsDisposed)return;int width=Math.Max(300,actions.ClientSize.Width-30);foreach(Control c in actions.Controls)c.Width=width;}
        void ProfileChanged()
        {
            if(closing||changing||IsDisposed||Disposing)return;bool normal=C<ComboBox>("weaponProfile").SelectedIndex==0;
            if(!normal){C<ComboBox>("weaponPosition").SelectedIndex=0;C<ComboBox>("weaponOpaque").SelectedIndex=0;C<CheckBox>("weaponQueued").Checked=false;}
            C<ComboBox>("weaponPosition").Enabled=normal;C<ComboBox>("weaponOpaque").Enabled=normal;C<CheckBox>("weaponQueued").Enabled=normal;
        }
        internal void LoadSelected()
        {
            if(closing||IsDisposed||Disposing)return;ProfileChanged();int profile=C<ComboBox>("weaponProfile").SelectedIndex;
            Prepared=model.Prepare(new[]{15,16,18,22}[C<ComboBox>("weaponKind").SelectedIndex],C<ComboBox>("weaponPosition").SelectedIndex==1,(short)C<ComboBox>("weaponOpaque").SelectedIndex,C<CheckBox>("weaponQueued").Checked,profile!=1,profile!=2);Result=null;Sync();actions.AutoScrollPosition=Point.Empty;C<Button>("weaponApply").Focus();
        }
        internal void Dispatch(){if(closing||IsDisposed||Disposing||Prepared==null||Result!=null)return;Result=Prepared.Dispatch();Sync();}
        internal void ResetStudy()
        {
            if(closing||IsDisposed||Disposing||Prepared==null)return;changing=true;
            C<ComboBox>("weaponKind").SelectedIndex=Array.IndexOf(new[]{15,16,18,22},Prepared.Weapon);C<ComboBox>("weaponProfile").SelectedIndex=!Prepared.StockPresent?1:!Prepared.Popup?2:0;C<ComboBox>("weaponPosition").SelectedIndex=Prepared.Near?1:0;C<ComboBox>("weaponOpaque").SelectedIndex=Prepared.Opaque;C<CheckBox>("weaponQueued").Checked=Prepared.Queued;
            changing=false;ProfileChanged();Result=null;Sync();actions.AutoScrollPosition=Point.Empty;C<Button>("weaponApply").Focus();
        }
        void Sync()
        {
            if(closing||IsDisposed||Disposing||Prepared==null)return;var p=Prepared;var result=Result;C<Button>("weaponApply").Enabled=result==null;
            status.Text="Separate weapon copy | clicked "+p.Weapon+" | source hit "+p.Hit+" | "+(result==null?"prepared, no dispatch":result.Admitted?"admitted, popup closed":"rejected, popup closed")+
                "\r\nSelected "+(result==null?18:result.Weapon)+" | mode "+(result==null?6:result.Mode)+" | camera "+(result==null?"395,385":result.CameraX+","+result.CameraY)+" | desired zoom "+(result==null?147:result.DesiredZoom)+" | current scales 147 / 98"+
                "\r\nEnter: apply once. Escape: close. No world update, sound, movie or live frame.";
            var b=new StringBuilder();b.AppendLine("Loaded: "+(p.Near?"nearby":"original")+" fleet copy; raw WORD "+p.Opaque+"; "+(p.Queued?"pending18 retained":"empty queue")+"; popup "+(p.Popup?1:0)+"; clicked-weapon stock "+(p.StockPresent?"normal":"zero")+".");
            b.AppendLine("Supplied mouse row center: "+p.PixelX+","+p.PixelY+". The source picker returns "+p.Hit+".");
            if(result!=null){b.AppendLine("\r\nDispatch: "+(result.Admitted?"mode6 -> mode1 -> mode9; two UI refreshes before equipment changes":"no admitted row; only popup close / previous mask commit")+".");b.AppendLine("Cursor requests: "+result.CursorRequests+" (counted, OS cursor application omitted). UI refreshes: "+result.UiRefreshRequests+".");b.AppendLine("Cached weapon "+result.CachedWeapon+", shadow mode "+result.ShadowMode+", previous mask "+result.PreviousMask+".");}
            b.AppendLine("\r\nThe retained before-click menu uses recovered software drawing on a blank inspection background. Gold is the supplied click probe. Background, probe and camera diagram are modern inspection aids; the diagram is not original world rendering.");
            b.AppendLine("After-click drawing is not reconstructed here. An admitted click closes the popup. Its retained menu records still use selected weapon18 because the original refreshes them before storing the new weapon.");
            b.AppendLine("\r\nRetained weapon-row flags (before -> after):");byte[] before=p.CopyBefore("Primary"),after=result==null?before:result.Copy("Primary");foreach(int weapon in new[]{15,16,18,22})b.AppendLine("Weapon "+weapon+": 0x"+before[(weapon+24)*16+4].ToString("X2")+" -> 0x"+after[(weapon+24)*16+4].ToString("X2"));
            b.AppendLine("\r\nOrder pool remains unchanged by weapon selection:\r\n"+PracticeInputUiState.Hash(result==null?p.CopyBefore("PrimaryOrders"):result.Copy("PrimaryOrders")));
            b.AppendLine("\r\nForty controlled original comparisons establish these supplied contexts. Clock854826 and diagnostic leaf RNG0xBADC0FFE stay fixed; the parent world/history stay separate. Release, next frame, natural cursor/timing, other command contexts and full Practice remain incomplete.");details.Text=b.ToString();details.Select(0,0);canvas.Set(p,result,model.Palette);
        }
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(held.Add(key)){if(key==Keys.Escape)Close();else Dispatch();}return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        sealed class WeaponCanvas:Panel
        {
            Bitmap image;PracticeWeaponPrepared prepared;PracticeWeaponSelection result;
            internal WeaponCanvas(){DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(16,35,47);}
            internal void Set(PracticeWeaponPrepared p,PracticeWeaponSelection r,Color[] palette){prepared=p;result=r;var next=new IndexedImage{Width=640,Height=480,Pixels=p.Display.Pixels,Palette=palette}.Bitmap();var old=image;image=next;if(old!=null)old.Dispose();Invalidate();}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(image==null||prepared==null)return;var g=e.Graphics;
                g.DrawString("Before-click recovered menu (retained view)",Font,Brushes.WhiteSmoke,12,10);
                var src=new Rectangle(412,328,166,152);float scale=Math.Min(2,Math.Min((Width-24)/(float)src.Width,Math.Max(1,Height-250)/(float)src.Height));int w=(int)(src.Width*scale),h=(int)(src.Height*scale);var dst=new Rectangle((Width-w)/2,36,w,h);
                g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;g.DrawImage(image,dst,src,GraphicsUnit.Pixel);int px=dst.X+(prepared.PixelX-src.X)*w/src.Width,py=dst.Y+(prepared.PixelY-src.Y)*h/src.Height;using(var pen=new Pen(Color.Gold,2))g.DrawEllipse(pen,px-6,py-6,12,12);
                int top=dst.Bottom+18,size=Math.Max(100,Math.Min(190,Height-top-42));var map=new Rectangle(18,top,size,size);using(var brush=new SolidBrush(Color.FromArgb(10,26,38)))g.FillRectangle(brush,map);g.DrawRectangle(Pens.SteelBlue,map);
                Func<int,int,Point> point=delegate(int x,int y){return new Point(map.X+x*map.Width/640,map.Y+y*map.Height/640);};Point own=point(prepared.Near?375:205,prepared.Near?385:65),target=point(395,385),camera=point(result==null?395:result.CameraX,result==null?385:result.CameraY);
                using(var pen=new Pen(Color.WhiteSmoke,2)){g.DrawLine(pen,target,camera);g.DrawEllipse(pen,camera.X-7,camera.Y-7,14,14);}g.FillRectangle(Brushes.Gold,own.X-3,own.Y-3,6,6);g.FillRectangle(Brushes.IndianRed,target.X-3,target.Y-3,6,6);
                string text="Modern camera diagram (0..640)\r\nGold: selected Fleet91 center\r\nRed: target Fleet80 center\r\nWhite: current camera center\r\n\r\n"+(result==null?"Prepared camera 395,385":result.Admitted?"Camera centers selected fleet.\r\nPopup closes; desired zoom "+result.DesiredZoom+".":"Rejected row keeps mode6\r\nand camera 395,385.")+"\r\nProjection scales remain147 /98.";
                g.DrawString(text,Font,Brushes.LightSteelBlue,new RectangleF(map.Right+14,top,Math.Max(100,Width-map.Right-26),size+30));g.DrawString("Blank background / gold probe are modern aids. After-click drawing pending.",Font,Brushes.LightSteelBlue,12,Height-26);
            }
            protected override void Dispose(bool disposing){if(disposing&&image!=null){image.Dispose();image=null;}base.Dispose(disposing);}
        }
    }
}
