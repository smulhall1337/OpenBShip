using System;
using System.Drawing;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab {
    internal sealed class PracticeCachedFireCommandStudy : Form {
        readonly ComboBox target = new ComboBox(), weapon = new ComboBox(), ammo = new ComboBox(),
            rotation = new ComboBox(), offset = new ComboBox(), profile = new ComboBox();
        readonly Label status = new Label(), pending = new Label();
        readonly TextBox details = new TextBox();
        readonly CheckBox inputView = new CheckBox();
        readonly FlowLayoutPanel actions = new FlowLayoutPanel();
        readonly QueueMap canvas = new QueueMap();
        readonly HashSet<Keys> held = new HashSet<Keys>();
        bool closing;
        internal PracticeCachedFireCommandState State { get; private set; }

        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
        internal PracticeCachedFireCommandStudy(string programs) : this(PracticeCachedFireCommandState.Load(programs)) { }
        internal PracticeCachedFireCommandStudy(PracticeCachedFireCommandState state) {
            if (state == null) throw new ArgumentNullException("state");
            State = state; Name = "cachedFireStudy"; Text = "Cached player firing command - copied original rules";
            Font = SystemFonts.MessageBoxFont; AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1120,780); MinimumSize = SizeFromClientSize(new Size(980,690));
            StartPosition = FormStartPosition.CenterParent; KeyPreview = true;
            BackColor = Color.FromArgb(10,24,34); ForeColor = Color.WhiteSmoke;
            status.Name = "cachedStatus"; status.Dock = DockStyle.Top; status.Height = 86; status.Padding = new Padding(12,8,8,4);
            var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8), FlowDirection = FlowDirection.RightToLeft };
            var close = Button("cachedClose","Close"); close.Width = 120; close.Click += delegate { Close(); }; footer.Controls.Add(close);
            var jumpDetails = Button("cachedDetailsJump","Queue / command details"); jumpDetails.Width = 180;
            jumpDetails.Click += delegate { if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret(); };footer.Controls.Add(jumpDetails);
            var jumpActions = Button("cachedActionsJump","Actions");jumpActions.Width=120;
            jumpActions.Click += delegate { if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("cachedOriginal").Focus(); };footer.Controls.Add(jumpActions);
            var split = new SplitContainer { Dock=DockStyle.Fill,Size=new Size(1120,640),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=700,Panel1MinSize=460,Panel2MinSize=380 };
            Controls.Add(split);Controls.Add(status);Controls.Add(footer);
            canvas.Name="cachedCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            actions.Name="cachedControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label { Text="Player0 U175 / copied core512.\r\nOne cached command; world stays paused.",Height=38 });
            Add(Button("cachedOriginal","Load untouched original512 input"));
            Add(Button("cachedApply","Apply cached command (Enter)"));
            Add(Button("cachedReset","Reset applied command input"));
            pending.Name="cachedPending";pending.Height=42;Add(pending);
            Add(new Label { Text="Supplied comparison fixtures (load explicitly)",Height=24 });
            Configure(target,"cachedTarget",new object[]{60,80},80,"Target fleet:60 same owner /80 enemy");
            Configure(weapon,"cachedWeapon",new object[]{17,18},18,"Selected equipment and ordinary selector");
            Configure(ammo,"cachedAmmo",new object[]{0,7},7,"Supplied stock (queueing does not spend it)");
            Configure(rotation,"cachedRotation",new object[]{0,1,2,3},0,"Supplied target orientation");
            Configure(offset,"cachedOffset",new object[]{"4,7","0,0","9,9","-1,9","12,-3"},"4,7","World cursor minus target origin");
            Configure(profile,"cachedProfile",PracticeCachedFireCommandState.QueueNames,PracticeCachedFireCommandState.QueueNames[0],"Supplied input queue");
            Add(Button("cachedLoad","Load selected comparison fixture"));
            inputView.Name="cachedInputView";inputView.Text="Inspect input queue (view only)";inputView.Height=28;Add(inputView);
            details.Name="cachedDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=300;
            details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel { Name="cachedScrollEnd",Height=22,TabStop=false });
            C<Button>("cachedOriginal").Click+=delegate { if(closing)return;State=State.Original();inputView.Checked=false;Sync(); };
            C<Button>("cachedApply").Click+=delegate { Apply(); };
            C<Button>("cachedReset").Click+=delegate { if(closing)return;State=State.Reset();inputView.Checked=false;Sync(); };
            C<Button>("cachedLoad").Click+=delegate {
                if(closing)return;State=State.Prepare((int)target.SelectedItem,(int)weapon.SelectedItem,(int)ammo.SelectedItem,(int)rotation.SelectedItem,offset.SelectedIndex,profile.SelectedIndex);inputView.Checked=false;Sync();
            };
            inputView.CheckedChanged+=delegate { if(!closing)Inspect(); };
            foreach(var combo in new[]{target,weapon,ammo,rotation,offset,profile})combo.SelectedIndexChanged+=delegate { Pending(); };
            split.Panel2.Resize+=delegate { Fit(); };FormClosing+=delegate { closing=true;held.Clear(); };Deactivate+=delegate { held.Clear(); };
            Fit();Sync();
        }
        static Button Button(string name,string text) {
            var b=new Button { Name=name,Text=text,Height=33,Width=320,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false };
            b.EnabledChanged+=delegate { b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239); };return b;
        }
        void Configure(ComboBox box,string name,object[] values,object selected,string caption) {
            Add(new Label { Text=caption,Height=22 });box.Name=name;box.DropDownStyle=ComboBoxStyle.DropDownList;
            box.ForeColor=SystemColors.WindowText;box.BackColor=SystemColors.Window;box.Items.AddRange(values);box.SelectedItem=selected;Add(box);
        }
        void Add(Control c) { c.Margin=new Padding(2,3,2,4);actions.Controls.Add(c); }
        void Fit() { foreach(Control c in actions.Controls)c.Width=Math.Max(310,actions.ClientSize.Width-40); }
        T C<T>(string name) where T:Control { return (T)Controls.Find(name,true)[0]; }
        void Pending() {
            if(closing||State==null)return;
            bool same=!State.OriginalInput&&target.SelectedItem is int&&weapon.SelectedItem is int&&ammo.SelectedItem is int&&rotation.SelectedItem is int&&
                (int)target.SelectedItem==State.TargetFleet&&(int)weapon.SelectedItem==State.Weapon&&(int)ammo.SelectedItem==State.Ammo&&(int)rotation.SelectedItem==State.Rotation&&
                offset.SelectedIndex>=0&&PracticeCachedFireCommandState.Offsets[offset.SelectedIndex,0]==State.OffsetX&&PracticeCachedFireCommandState.Offsets[offset.SelectedIndex,1]==State.OffsetY&&profile.SelectedIndex==State.QueueProfile;
            pending.Text=State.OriginalInput?"Untouched512 input applied (30 rounds).\r\nSupplied controls change only after Load.":same?"Selected fixture is applied. Reset retains it.\r\nOne command per loaded copy.":"Fixture change pending: Load selected fixture.\r\nReset retains the currently applied input.";
        }
        void Apply() { if(closing||State.Executed)return;State=State.Apply();inputView.Checked=false;Sync(); }
        void Sync() { if(closing)return;C<Button>("cachedApply").Enabled=!State.Executed;Pending();Inspect(); }
        static int I(byte[] b,int at) { return BitConverter.ToInt32(b,at); }
        static int W(byte[] b,int at) { return BitConverter.ToInt16(b,at); }
        void Inspect() {
            if(closing||State==null)return;
            byte[] before=State.CopyOrders(true),orders=State.CopyOrders(inputView.Checked),ships=State.CopyShips(),fleets=State.CopyFleets();int at=175*52;
            var result=State.Result;
            string applied=State.OriginalInput?"untouched original512 input":"supplied fixture: "+PracticeCachedFireCommandState.QueueNames[State.QueueProfile];
            status.Text="Player0 Unit175 / "+applied+"\r\nTarget F"+State.TargetFleet+" / selected "+State.Weapon+" / stock "+State.Ammo+" / world cursor "+State.WorldX+","+State.WorldY+" / orientation "+State.Rotation+"\r\n"+
                (result==null?"Ready: one cached ordinary command.":"Result: "+result.Outcome+" / slot "+result.SelectedSlot+". No firing consumer or world update.");
            var b=new StringBuilder();
            b.AppendLine("Viewing "+(inputView.Checked||result==null?"INPUT":"OUTPUT")+" queue. Parent remains core512 / seed0 / F91,U175.");
            b.AppendLine("Kind "+I(orders,at)+" / timer "+I(orders,at+4)+" / target ref0x"+BitConverter.ToUInt32(orders,at+48).ToString("X8"));
            b.AppendLine("Slot : X,Y (-1 X is an empty sentinel)");
            for(int n=0;n<10;n++)b.AppendLine(n+": "+W(orders,at+8+n*2)+","+W(orders,at+28+n*2));
            b.AppendLine("\r\nInput last X: "+W(before,at+26)+". Last-slot guard precedes kind/target reset.");
            if(result!=null) {
                b.AppendLine("Opaque UI word reset to0 (meaning unresolved).");
                b.AppendLine("Audio requests: "+result.AudioRequests+" / selected-UI refresh requests: "+result.SelectedUiRefreshRequests+" / invalidation requests: "+result.InvalidateRequests+".");
                if(result.Outcome==PracticeCachedFireOutcome.EnqueueInvoked)b.AppendLine("Stored local "+result.LocalX+","+result.LocalY+" / slot "+result.SelectedSlot+" / derived storage code "+result.ComputedEnqueueCode+".");
                b.AppendLine("Source stock remains "+W(ships,175*268+196+State.Weapon*2)+"; no random draw or simulation time advance.");
            }
            b.AppendLine("\r\nSame-owner target returns before the last-slot test. Enemy with last X occupied returns even with an earlier hole or weapon change. An admitted ordinary command requests cannon1, subtracts target origin, inverse-rotates, then calls raw queue storage.");
            b.AppendLine("Raw queueing has no ammunition/range check, cell clamp or deduplication. Off-grid and X=-1 sentinel fixtures remain raw data. This does not establish upstream mouse/selection admission or a playable shot.");
            b.AppendLine("\r\nCompared1440 supplied contexts plus1 untouched original512 input. SourceUI/audio callbacks are counted and suppressed; no sound/movie/effect is played. Special31/32/33, network, firing consumer, world continuation and full Practice are outside this study. Gold cursor/cyan queue marks are modern inspection aids. Rows=X, columns=Y.");
            details.Text=b.ToString();details.Select(0,0);canvas.Set(State,orders,fleets);
        }
        internal bool StudyKey(Keys key,bool down) {
            if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;
            if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;
            if(key==Keys.Escape)Close();else Apply();return true;
        }
        internal void SynchronizeHeldKeys(bool enter,bool escape) {
            if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);
        }
        protected override bool ProcessCmdKey(ref Message m,Keys key) { if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key); }
        protected override void OnKeyUp(KeyEventArgs e) { if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e); }
        protected override void OnActivated(EventArgs e) { base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0); }

        sealed class QueueMap:Panel {
            PracticeCachedFireCommandState state;byte[] orders,fleets;
            internal QueueMap() { DoubleBuffered=true;ResizeRedraw=true; }
            internal void Set(PracticeCachedFireCommandState state,byte[] orders,byte[] fleets) { this.state=state;this.orders=orders;this.fleets=fleets;Invalidate(); }
            protected override void OnPaint(PaintEventArgs e) {
                base.OnPaint(e);if(state==null)return;Graphics g=e.Graphics;
                float side=Math.Max(100,Math.Min(Width-64,Height-180)),cell=side/10;var grid=new RectangleF(38,48,side,side);
                int targetAt=state.TargetFleet*492;g.DrawString("Fleet "+state.TargetFleet+" / "+(W(fleets,targetAt+6)==0?"same owner":"enemy")+" / schematic local grid",Font,Brushes.WhiteSmoke,12,10);
                using(var lines=new Pen(Color.FromArgb(75,99,112)))using(var gold=new Pen(Color.Gold,3))using(var cyan=new Pen(Color.Cyan,2))using(var center=new StringFormat { Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center }) {
                    for(int n=0;n<10;n++){g.DrawString(n.ToString(),Font,Brushes.LightSteelBlue,grid.X+n*cell+cell*.35f,grid.Y-18);g.DrawString(n.ToString(),Font,Brushes.LightSteelBlue,grid.X-22,grid.Y+n*cell+cell*.3f);}
                    for(int x=0;x<10;x++)for(int y=0;y<10;y++) {
                        int code=I(fleets,targetAt+64+(x*10+y)*4);var box=new RectangleF(grid.X+y*cell,grid.Y+x*cell,cell,cell);
                        Color color=code==8?Color.FromArgb(143,73,55):code>=2&&code<=7?Color.FromArgb(42,105,139):Color.FromArgb(23,46,62);
                        using(var fill=new SolidBrush(color))g.FillRectangle(fill,box);g.DrawRectangle(lines,box.X,box.Y,box.Width,box.Height);
                        if(code!=0)g.DrawString(code.ToString(),Font,Brushes.WhiteSmoke,box,center);
                    }
                    int cx=state.Rotation==0?state.OffsetX:state.Rotation==1?state.OffsetY:state.Rotation==2?9-state.OffsetX:9-state.OffsetY;
                    int cy=state.Rotation==0?state.OffsetY:state.Rotation==1?9-state.OffsetX:state.Rotation==2?9-state.OffsetY:state.OffsetX;
                    if(cx>=0&&cx<10&&cy>=0&&cy<10)g.DrawRectangle(gold,grid.X+cy*cell+2,grid.Y+cx*cell+2,cell-4,cell-4);
                    for(int n=0;n<10;n++) {
                        int x=W(orders,175*52+8+n*2),y=W(orders,175*52+28+n*2);
                        if(x<0||x>9||y<0||y>9)continue;
                        g.DrawEllipse(cyan,grid.X+y*cell+cell*.2f,grid.Y+x*cell+cell*.2f,cell*.6f,cell*.6f);
                    }
                }
                g.DrawString("Gold: supplied world cursor, inverse-rotated.\r\nCyan: visible queue cells; not shots or hits.\r\nRaw off-grid cells remain listed in details.\r\nWorld paused at core512. No source UI/audio playback.",Font,Brushes.WhiteSmoke,12,grid.Bottom+14);
            }
        }
    }
}
