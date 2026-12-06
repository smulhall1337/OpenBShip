using System;
using System.Drawing;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab {
    internal sealed class PracticePlayerFireStudy : Form {
        readonly Label status=new Label();readonly TextBox details=new TextBox();readonly CheckBox input=new CheckBox();
        readonly FlowLayoutPanel actions=new FlowLayoutPanel();readonly FireMap canvas=new FireMap();readonly HashSet<Keys> held=new HashSet<Keys>();
        bool closing;internal PracticePlayerFireState State { get; private set; }
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticePlayerFireStudy(string programs):this(PracticePlayerFireState.Load(programs)) { }
        internal PracticePlayerFireStudy(PracticePlayerFireState state) {
            if(state==null)throw new ArgumentNullException("state");State=state;
            Name="playerFireStudy";Text="Player command and shot admission - copied original rules";Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;
            ClientSize=new Size(1120,780);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;KeyPreview=true;
            BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="playerStatus";status.Dock=DockStyle.Top;status.Height=92;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel { Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft };
            var close=Button("playerClose","Close");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var detailJump=Button("playerDetailsJump","Admission / queue details");detailJump.Width=190;detailJump.Click+=delegate{if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(detailJump);
            var actionJump=Button("playerActionsJump","Actions");actionJump.Width=120;actionJump.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("playerOriginal").Focus();};footer.Controls.Add(actionJump);
            var split=new SplitContainer { Dock=DockStyle.Fill,Size=new Size(1120,640),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=700,Panel1MinSize=460,Panel2MinSize=380 };
            Controls.Add(split);Controls.Add(status);Controls.Add(footer);canvas.Name="playerCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            actions.Name="playerControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label { Text="One copied command, then one consumer update.\r\nChoose a position comparison to begin.",Height=38 });
            Add(Button("playerOriginal","Load original fleet positions"));Add(Button("playerNear","Load nearby copied fleet positions"));
            Add(Button("playerQueue","1. Queue command"));Add(Button("playerConsume","2. Run consumer (+40 ms)"));Add(Button("playerReset","Reset applied position comparison"));Add(Button("playerWorld","Follow command through expiry (512-603)..."));
            input.Name="playerInputView";input.Text="Inspect loaded input (view only)";input.Height=28;Add(input);
            details.Name="playerDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=300;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel { Height=22,TabStop=false });
            C<Button>("playerOriginal").Click+=delegate{LoadCopy(false);};C<Button>("playerNear").Click+=delegate{LoadCopy(true);};
            C<Button>("playerQueue").Click+=delegate{Queue();};C<Button>("playerConsume").Click+=delegate{Consume();};C<Button>("playerReset").Click+=delegate{if(closing)return;State=State.Reset();input.Checked=false;Sync();};
            C<Button>("playerWorld").Click+=delegate{if(closing)return;using(var f=new PracticePlayerWorldStudy(State.Parent,State.Near))f.ShowDialog(this);};
            input.CheckedChanged+=delegate{if(!closing)Inspect();};split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();Sync();
        }
        static Button Button(string name,string text) {
            var b=new Button { Name=name,Text=text,Height=33,Width=320,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false };
            b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;
        }
        void Add(Control c){c.Width=320;c.Margin=new Padding(0,0,0,6);actions.Controls.Add(c);}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        void Fit(){if(closing||IsDisposed)return;int width=Math.Max(300,actions.ClientSize.Width-30);foreach(Control c in actions.Controls)c.Width=width;}
        void LoadCopy(bool near){if(closing)return;State=State.Prepare(near);input.Checked=false;Sync();}
        void Queue(){if(closing||!State.CanQueue)return;State=State.Queue();input.Checked=false;Sync();}
        void Consume(){if(closing||!State.CanConsume)return;State=State.Consume();input.Checked=false;Sync();}
        void Sync(){if(closing)return;C<Button>("playerQueue").Enabled=State.CanQueue;C<Button>("playerConsume").Enabled=State.CanConsume;
            int stock=BitConverter.ToInt16(State.Copy("Ships",false),175*268+232);
            status.Text=State.Stage+" | "+(State.Near?"Nearby copied positions":"Original captured positions")+" | stock "+stock+
                "\r\nSource F91 ("+State.SourceX+","+State.SourceY+") -> target F80 (390,380), local cell X4,Y7. Distance "+(State.Near?20:320)+" / range60."+
                "\r\nOne supplied consumer step; parent world stays at512. No flight, impact or media playback. Enter: next step. Escape: close.";Inspect();}
        void Inspect(){if(closing)return;byte[] ships=State.Copy("Ships",input.Checked),orders=State.Copy("PrimaryOrders",input.Checked),timed=State.Copy("Timed",input.Checked);
            var b=new StringBuilder();b.AppendLine(input.Checked?"Viewing LOADED INPUT; applied state is retained.":"Viewing APPLIED OUTPUT.");
            b.AppendLine("Stage: "+State.Stage+"; supplied clock "+State.SuppliedClock+" ms. Parent remains512 / clock854826.");
            b.AppendLine("Stock: "+BitConverter.ToInt16(ships,175*268+232)+". Queue kind "+BitConverter.ToInt32(orders,175*52)+"; timer "+BitConverter.ToInt32(orders,175*52+4)+".");
            if(State.Consumer!=null&&!input.Checked){var c=State.Consumer;b.AppendLine("\r\nOriginal admission: "+(c.Admission.Allowed?"allowed":"denied")+". Maintained reason: "+c.Admission.Denial+" (not a native branch trace).");
                b.AppendLine("Consumed "+c.Schedule.ConsumedOrders+"; rejected "+c.Schedule.RejectedOrders+"; created "+c.CreatedCount+"; selected UI requests "+c.SelectedUiRequests+" (suppressed).");
                b.AppendLine("Movie requests "+c.MovieRequests+"; chosen movie "+c.Movie+(c.MovieRequests==0?"":" / "+ClassicWeapons.Clip(c.Movie))+". Shared random after "+c.RandomAfter+". No playback.");
                if(c.CreatedCount!=0)b.AppendLine("Timed slot1: type "+BitConverter.ToInt32(timed,268)+", source "+BitConverter.ToInt16(timed,284)+", target "+BitConverter.ToInt16(timed,280)+", deadline "+BitConverter.ToUInt32(timed,292)+" ms.");}
            if(State.Consumer!=null&&input.Checked)b.AppendLine("Applied result retained. Uncheck input inspection for admission / movie / created-object details.");
            b.AppendLine(State.Near?"\r\nFixture: only copied F91 origin changes200,60 ->370,380. No movement ran.":"\r\nOriginal captured ship, fleet, order and timed pools at seed0/core512.");
            b.AppendLine("Selected player0 Unit175, weapon18, target80, world394,387, orientation0. Rate scale1000; request/media random input BADC0FFE is supplied separately from parent RNG.");
            if(State.Command!=null)b.AppendLine("Command requests: audio "+State.Command.AudioRequests+", selected UI "+State.Command.SelectedUiRefreshRequests+". Counted only; no sound is played.");
            for(int n=0;n<10;n++)b.AppendLine("Queue "+n+": X"+BitConverter.ToInt16(orders,175*52+8+n*2)+", Y"+BitConverter.ToInt16(orders,175*52+28+n*2));
            b.AppendLine("\r\nNumeric comparison only. Both contexts stop here. No full world frame, movement, projectile travel, impact, natural mouse input, full Practice or campaign is advanced. Original UI/media callbacks are counted and suppressed under the compared disabled-media gates. The existing world consumer keeps its local-owner boundary.");
            b.AppendLine("Gold source/cursor, cyan queue and magenta newly created object are modern inspection marks. Local rows=X, columns=Y. Position diagrams are schematic.");
            details.Text=b.ToString();details.Select(0,0);canvas.Set(State,orders,State.Copy("Fleets",input.Checked),!input.Checked&&State.Consumer!=null&&State.Consumer.CreatedCount!=0);}
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else if(State.CanQueue)Queue();else Consume();return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        sealed class FireMap:Panel {
            PracticePlayerFireState state;byte[] orders,fleets;bool created;
            internal FireMap(){DoubleBuffered=true;ResizeRedraw=true;}
            internal void Set(PracticePlayerFireState s,byte[] q,byte[] f,bool c){state=s;orders=q;fleets=f;created=c;Invalidate();}
            protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);if(state==null)return;Graphics g=e.Graphics;
                g.DrawString("Fleet positions / range square - schematic",Font,Brushes.WhiteSmoke,12,10);
                float top=44,mapHeight=Math.Max(145,Height*.35f),minX=Math.Min(state.SourceX-70,380),maxX=Math.Max(state.SourceX+70,410),minY=Math.Min(state.SourceY-70,370),maxY=Math.Max(state.SourceY+70,400);
                float scale=Math.Min((Width-84)/(maxX-minX),mapHeight/(maxY-minY));float left=(Width-(maxX-minX)*scale)/2;
                PointF source=new PointF(left+(state.SourceX-minX)*scale,top+(state.SourceY-minY)*scale),target=new PointF(left+(390-minX)*scale,top+(380-minY)*scale);
                using(var range=new Pen(Color.FromArgb(85,114,132)))using(var line=new Pen(Color.LightSlateGray)){g.DrawRectangle(range,source.X-60*scale,source.Y-60*scale,120*scale,120*scale);g.DrawLine(line,source,target);}
                using(var gold=new Pen(Color.Gold,3)){g.DrawRectangle(gold,source.X-5,source.Y-5,10,10);}g.FillEllipse(Brushes.Cyan,target.X-4,target.Y-4,8,8);if(created)using(var magenta=new Pen(Color.Magenta,3))g.DrawEllipse(magenta,source.X-11,source.Y-11,22,22);
                float gridTop=top+mapHeight+45;g.DrawString("Gold: F91 source. Cyan: F80 target."+(created?" Magenta: new slot1.":""),Font,Brushes.WhiteSmoke,12,gridTop-34);
                float cell=Math.Max(12,Math.Min((Width-220)/10f,(Height-gridTop-48)/10f)),gx=40;using(var line=new Pen(Color.FromArgb(75,99,112)))using(var gold=new Pen(Color.Gold,3))using(var cyan=new Pen(Color.Cyan,2))using(var center=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
                    for(int n=0;n<10;n++){g.DrawString(n.ToString(),Font,Brushes.LightSteelBlue,gx+n*cell+cell*.25f,gridTop-18);g.DrawString(n.ToString(),Font,Brushes.LightSteelBlue,gx-20,gridTop+n*cell+cell*.25f);}
                    for(int x=0;x<10;x++)for(int y=0;y<10;y++){int code=BitConverter.ToInt32(fleets,80*492+64+(x*10+y)*4);var box=new RectangleF(gx+y*cell,gridTop+x*cell,cell,cell);using(var fill=new SolidBrush(code==8?Color.FromArgb(143,73,55):code>=2&&code<=7?Color.FromArgb(42,105,139):Color.FromArgb(23,46,62)))g.FillRectangle(fill,box);g.DrawRectangle(line,box.X,box.Y,box.Width,box.Height);if(code!=0)g.DrawString(code.ToString(),Font,Brushes.WhiteSmoke,box,center);}
                    g.DrawRectangle(gold,gx+7*cell+2,gridTop+4*cell+2,cell-4,cell-4);int x0=BitConverter.ToInt16(orders,175*52+8),y0=BitConverter.ToInt16(orders,175*52+28);if(x0>=0&&x0<10&&y0>=0&&y0<10)g.DrawEllipse(cyan,gx+y0*cell+cell*.2f,gridTop+x0*cell+cell*.2f,cell*.6f,cell*.6f);
                }
                g.DrawString("F80 local grid\r\nRows X / columns Y\r\n\r\nGold: inspected4,7\r\nCyan ring: queued cell\r\n\r\nOne consumer step.\r\nNo travel or impact.",Font,Brushes.WhiteSmoke,gx+10*cell+18,gridTop+4);
            }
        }
    }
}
