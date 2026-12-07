using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticeCommandStudy : Form
    {
        readonly Label status=new Label(); readonly TextBox details=new TextBox();
        readonly FlowLayoutPanel actions=new FlowLayoutPanel(); readonly CommandCanvas canvas=new CommandCanvas();
        readonly HashSet<Keys> held=new HashSet<Keys>();
        readonly PracticeCommandStudyState state;
        int hover=-1,pointX=420,pointY=398,scale; bool closing,changing;
        string lastClick="No click inspected.";
        internal PracticeCommandView View { get; private set; }
        internal PracticeCommandHit LastHit { get; private set; }
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);

        internal PracticeCommandStudy(string assets):this(PracticeCommandStudyState.Load(assets)) { }
        internal PracticeCommandStudy(PracticeCommandStudyState model)
        {
            if(model==null) throw new ArgumentNullException("model"); state=model;
            Name="commandControlsStudy"; Text="Command controls - recovered software rendering and hit testing";
            Font=SystemFonts.MessageBoxFont; AutoScaleMode=AutoScaleMode.Dpi; KeyPreview=true;
            ClientSize=new Size(1120,790); MinimumSize=SizeFromClientSize(new Size(980,690)); StartPosition=FormStartPosition.CenterParent;
            BackColor=Color.FromArgb(10,24,34); ForeColor=Color.WhiteSmoke;
            status.Name="commandStatus";status.Dock=DockStyle.Top;status.Height=92;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel { Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft };
            var close=Button("commandClose","Close study");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var jump=Button("commandDetailsJump","Drawing / hit details");jump.Width=175;jump.Click+=delegate{if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(jump);
            var top=Button("commandActionsJump","Actions");top.Width=110;top.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<ComboBox>("commandProfile").Focus();};footer.Controls.Add(top);
            var split=new SplitContainer { Dock=DockStyle.Fill,Size=new Size(1120,650),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=725,Panel1MinSize=480,Panel2MinSize=365 };
            Controls.Add(split);Controls.Add(status);Controls.Add(footer);
            canvas.Name="commandCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            actions.Name="commandControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label { Text="Move over or click the recovered controls.\r\nHits are inspected; no order is executed.",Height=38 });
            Choice("commandProfile","Selected unit copy",new[]{"Original: weapon 18, stock 30","Empty weapon 18 stock","Select weapon 15"});
            Choice("commandOptions","Supplied source icon flags",new[]{"Original raw option 0","Raw option 1 (diagnostic)"});
            Choice("commandBounds","Source drawing bounds (not window size)",new[]{"640 × 480 baseline","420 × 480 raw diagnostic","640 × 360 raw diagnostic","640 × 480 raw overlap diagnostic"});
            Choice("commandScale","World pick scale pair",new[]{"9 / 6","15 / 10","147 / 98"});
            Toggle("commandPopup","Show source popup",true);Toggle("commandGate","Temporary paint gate (diagnostic)",false);Toggle("commandPattern","Captured test pattern background",false);
            Choice("commandZoom","Inspection view",new[]{"Fit complete source surface","Enlarge command panel"});
            var probe=Button("commandProbeWeapon","Inspect Ultra large guns row");probe.Click+=delegate{if(closing)return;byte[] p=View.Paint.Primary;int at=42*16;InspectPoint(BitConverter.ToInt16(p,at+6)+BitConverter.ToInt16(p,at+10)/2,BitConverter.ToInt16(p,at+8)+p[at+12]/2,true);};Add(probe);
            var corner=Button("commandProbeClose","Inspect corrected close corner");corner.Click+=delegate{if(closing)return;InspectPoint(View.Layout.X+View.Layout.Width+5,View.Layout.Y+5,true);};Add(corner);
            var reset=Button("commandReset","Reset inspection");reset.Click+=delegate{ResetStudy();};Add(reset);
            details.Name="commandDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=315;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel { Height=22,TabStop=false });
            canvas.Probe=InspectPoint;canvas.LeaveSource=delegate{if(closing||hover== -1)return;hover= -1;Rebuild();};
            split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();Rebuild();
        }
        static Button Button(string name,string text)
        { return new Button { Name=name,Text=text,Height=33,Width=325,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false }; }
        T C<T>(string name) where T:Control { return (T)Controls.Find(name,true)[0]; }
        void Add(Control c) { c.Width=325;c.Margin=new Padding(0,0,0,6);actions.Controls.Add(c); }
        void Choice(string name,string caption,string[] choices)
        {
            Add(new Label { Text=caption,Height=20 });
            var box=new ComboBox { Name=name,DropDownStyle=ComboBoxStyle.DropDownList,Height=26 };
            box.Items.AddRange(choices);box.SelectedIndex=0;Add(box);
            box.SelectedIndexChanged+=delegate{if(!closing&&!changing) { hover= -1;Rebuild(); } };
        }
        void Toggle(string name,string caption,bool value)
        {
            var check=new CheckBox { Name=name,Text=caption,Height=27,Checked=value };Add(check);
            check.CheckedChanged+=delegate{if(!closing&&!changing){hover= -1;Rebuild();}};
        }
        void Fit() { if(closing||IsDisposed)return;int w=Math.Max(300,actions.ClientSize.Width-30);foreach(Control c in actions.Controls)c.Width=w; }
        void Rebuild()
        {
            if(closing) return;
            scale=C<ComboBox>("commandScale").SelectedIndex;
            View=state.Build(C<ComboBox>("commandProfile").SelectedIndex,C<ComboBox>("commandOptions").SelectedIndex,C<ComboBox>("commandBounds").SelectedIndex,
                C<CheckBox>("commandPopup").Checked,C<CheckBox>("commandGate").Checked,hover,C<CheckBox>("commandPattern").Checked);
            canvas.Set(View,state.Palette,C<ComboBox>("commandZoom").SelectedIndex==1);
            LastHit=state.Probe(View,pointX,pointY,scale);Feedback();
        }
        internal void InspectPoint(int x,int y,bool click)
        {
            if(closing||IsDisposed||Disposing||View==null||x<0||x>=View.Bounds.Width||y<0||y>=View.Bounds.Height)return;
            pointX=x;pointY=y;LastHit=state.Probe(View,x,y,scale);
            int next=LastHit.Code>=0?LastHit.Code:-1;
            if(click) lastClick="Inspected hit "+LastHit.Code+" ("+state.CommandName(LastHit.Code)+"). No order queued.";
            if(next!=hover) { hover=next;Rebuild(); } else Feedback();
        }
        void Feedback()
        {
            if(closing)return;
            string hit=LastHit.Code+" / "+state.CommandName(LastHit.Code);
            status.Text="Recovered command controls | source U175 / F91 | parent stays at core 512"+
                "\r\nSource pixel "+pointX+","+pointY+" → world "+LastHit.WorldX+","+LastHit.WorldY+" | hit "+hit+
                "\r\n"+lastClick+"  Escape closes this study.";
            var b=new StringBuilder();b.AppendLine("Copied original command UI; inspection only.");
            b.AppendLine("Panel "+View.Layout.X+","+View.Layout.Y+" / "+View.Layout.Width+" × "+View.Layout.Height+" source pixels.");
            b.AppendLine("Popup input "+View.Popup+"; paint gate "+View.Gate+". Gate hides drawing temporarily and restores the popup byte; it is not a natural menu transition.");
            b.AppendLine("Sprite queue "+View.Paint.SpriteCount+"; text queue "+View.Paint.TextQueue.Length+" bytes. All compared sprite depths are zero.");
            b.AppendLine("\r\n"+lastClick);b.AppendLine("Current hit: "+hit);
            if(LastHit.Code>=0)
            {
                int at=LastHit.Code*16;byte[] p=View.Paint.Primary;
                b.AppendLine("Flags 0x"+p[at+4].ToString("X2")+"; rect "+BitConverter.ToInt16(p,at+6)+","+BitConverter.ToInt16(p,at+8)+" / "+BitConverter.ToInt16(p,at+10)+" × "+p[at+12]+".");
            }
            b.AppendLine("\r\nEvidence: original 42B270 / 42B8E0 registration, 414380 flags, 40A900 layout, 40AE80 paint, software sprite/text flushes and 4115B0 picking. Maintained painter matches 288 controlled cases across three indexed pixel phases.");
            b.AppendLine("Ammunition uses three fixed columns. Disabled rows reject picks; the first eligible record wins shared row-edge pixels. Painting adjusts close record 83.");
            b.AppendLine("\r\nBlank background and fit/enlarged views are modern inspection aids. The optional pattern is the supplied capture input. Palette uses the existing patched ISLAND colors and documented modern Windows reserved endpoints; no new original display/palette capture is claimed.");
            b.AppendLine("Raw bounds intentionally retain the original linear line-writing behavior, including in-buffer wrapping at width 420. They do not establish modern resizing behavior.");
            b.AppendLine("\r\nNo original executable runs here. No press dispatch, order execution, world rendering, clock update, sound or cinematic is run by this study. Full natural Practice input/frame/gameplay remains incomplete.");
            details.Text=b.ToString();details.Select(0,0);
        }
        internal void ResetStudy()
        {
            if(closing)return;changing=true;
            foreach(string name in new[]{"commandProfile","commandOptions","commandBounds","commandScale","commandZoom"})C<ComboBox>(name).SelectedIndex=0;
            C<CheckBox>("commandPopup").Checked=true;C<CheckBox>("commandGate").Checked=false;C<CheckBox>("commandPattern").Checked=false;
            changing=false;hover= -1;pointX=420;pointY=398;lastClick="No click inspected.";Rebuild();actions.AutoScrollPosition=Point.Empty;C<ComboBox>("commandProfile").Focus();
        }
        internal bool StudyKey(Keys key,bool down)
        { if(key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(held.Add(key))Close();return true; }
        internal void SynchronizeHeldKeys(bool escape) { if(closing||IsDisposed||Disposing)return;if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape); }
        protected override bool ProcessCmdKey(ref Message m,Keys key) { if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key); }
        protected override void OnKeyUp(KeyEventArgs e) { if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e); }
        protected override void OnActivated(EventArgs e) { base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0); }

        sealed class CommandCanvas:Panel
        {
            Bitmap image;PracticeCommandView view;bool enlarged;
            internal Action<int,int,bool> Probe;internal Action LeaveSource;
            internal CommandCanvas() { DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(16,35,47); }
            internal void Set(PracticeCommandView v,Color[] palette,bool zoom)
            {
                view=v;enlarged=zoom;var next=new IndexedImage { Width=v.Bounds.Width,Height=v.Bounds.Height,Pixels=v.Paint.Pixels,Palette=palette }.Bitmap();
                var previous=image;image=next;if(previous!=null)previous.Dispose();Invalidate();
            }
            Rectangle Source()
            { return enlarged?new Rectangle(view.Layout.X-10,view.Layout.Y-5,view.Layout.Width+30,view.Layout.Height+18):new Rectangle(0,0,image.Width,image.Height); }
            Rectangle Destination()
            {
                var s=Source();float scale=Math.Min((ClientSize.Width-24)/(float)s.Width,(ClientSize.Height-92)/(float)s.Height);
                if(enlarged)scale=Math.Min(3,scale);else scale=Math.Min(1,scale);
                int w=Math.Max(1,(int)(s.Width*scale)),h=Math.Max(1,(int)(s.Height*scale));return new Rectangle((Width-w)/2,46,w,h);
            }
            void Pointer(MouseEventArgs e,bool click)
            {
                if(view==null||image==null)return;var d=Destination();if(!d.Contains(e.Location)){if(LeaveSource!=null)LeaveSource();return;}
                var s=Source();int x=s.X+(e.X-d.X)*s.Width/d.Width,y=s.Y+(e.Y-d.Y)*s.Height/d.Height;
                if(Probe!=null)Probe(x,y,click);
            }
            protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e);Pointer(e,false); }
            protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e);if(e.Button==MouseButtons.Left)Pointer(e,true); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e);if(LeaveSource!=null)LeaveSource(); }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(view==null||image==null)return;
                e.Graphics.DrawString(enlarged?"Enlarged command panel · source coordinates retained":"Recovered indexed UI · blank inspection background",Font,Brushes.WhiteSmoke,12,12);
                var d=Destination();e.Graphics.InterpolationMode=InterpolationMode.NearestNeighbor;e.Graphics.PixelOffsetMode=PixelOffsetMode.Half;
                e.Graphics.DrawImage(image,d,Source(),GraphicsUnit.Pixel);
                e.Graphics.DrawString("Hover highlights eligible rows. Click inspects the recovered hit code.\r\nNo game command is executed. Use Close study to leave.",Font,Brushes.LightSteelBlue,12,d.Bottom+12);
            }
            protected override void Dispose(bool disposing) { if(disposing&&image!=null){image.Dispose();image=null;}base.Dispose(disposing); }
        }
    }
}
