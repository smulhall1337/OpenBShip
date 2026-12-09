using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticeInputStudy : Form
    {
        readonly PracticeInputStudyModel model;
        readonly List<PracticeInputUiState> history=new List<PracticeInputUiState>();
        readonly Label status=new Label();readonly TextBox details=new TextBox();
        readonly FlowLayoutPanel actions=new FlowLayoutPanel();readonly InputCanvas canvas=new InputCanvas();
        readonly ComboBox view=new ComboBox();readonly HashSet<Keys> held=new HashSet<Keys>();
        bool closing,syncing,loadedNear,loadedPopup=true,loadedRoute;int loadedScale=2,loadedVariant;string error;
        internal Action<PracticePlayerFlightHistory> OpenWorld;
        internal PracticeInputUiState State { get { return history[history.Count-1]; } }
        internal PracticeInputUiState Viewed { get { return history[Math.Max(0,view.SelectedIndex)]; } }
        internal int HistoryCount { get { return history.Count; } }
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);

        internal PracticeInputStudy(string assets):this(PracticeInputStudyModel.Load(assets)) { }
        internal PracticeInputStudy(PracticeInputStudyModel state)
        {
            if(state==null)throw new ArgumentNullException("state");model=state;
            Name="sourceInputStudy";Text="Source input sequence - recovered command and redraw";
            Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;KeyPreview=true;
            ClientSize=new Size(1120,790);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;
            BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="inputStatus";status.Dock=DockStyle.Top;status.Height=94;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("inputClose","Close study");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var notes=Button("inputDetailsJump","Input / queue details");notes.Width=170;notes.Click+=delegate{if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(notes);
            var top=Button("inputActionsJump","Actions");top.Width=110;top.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("inputStep").Focus();};footer.Controls.Add(top);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1120,650),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=725,Panel1MinSize=480,Panel2MinSize=365};
            Controls.Add(split);Controls.Add(status);Controls.Add(footer);canvas.Name="inputCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            actions.Name="inputControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label{Text="Four supplied source input polls.\r\nCanvas is a view; use Next source poll.",Height=38});
            var step=Button("inputStep","Next source poll: move");step.Click+=delegate{Advance(false);};Add(step);
            var finish=Button("inputFinish","Complete remaining input polls");finish.Click+=delegate{Advance(true);};Add(finish);
            var reset=Button("inputReset","Reset loaded sequence");reset.Click+=delegate{ResetStudy();};Add(reset);
            Choice("inputPosition","Fleet position copy",new[]{"Original fleet positions","Nearby copied Fleet 91"},0);
            Choice("inputScale","Source pick scale pair",new[]{"9 / 6","15 / 10","147 / 98"},2);
            Choice("inputVariant","Prepared target pixel",new[]{"Original compared pixel","Middle of same target pixel region"},0);
            Choice("inputRoute","Held-button pointer route",new[]{"Stay on world target","Move onto command row while held"},0);
            var popup=new CheckBox{Name="inputPopup",Text="Show source popup",Checked=true,Height=27};Add(popup);
            var load=Button("inputLoad","Load selected sequence");load.Click+=delegate{LoadSelected();};Add(load);
            Add(new Label{Text="Selectors apply only when loaded.",Height=22});
            view.Name="inputView";view.DropDownStyle=ComboBoxStyle.DropDownList;Add(new Label{Text="Inspect retained state (view only)",Height=22});Add(view);
            var zoom=new CheckBox{Name="inputZoom",Text="Enlarge recovered command panel",Height=27};zoom.CheckedChanged+=delegate{if(!closing)Inspect();};Add(zoom);
            var world=Button("inputWorld","Open matched world continuation…");world.Click+=delegate{if(closing||State.CanAdvance)return;try{var matched=model.MatchedWorld(State);if(OpenWorld!=null)OpenWorld(matched);else using(var f=new PracticePlayerWorldStudy(model.Parent,State.Near))f.ShowDialog(this);}catch(Exception e){error=e.ToString();Sync();}};Add(world);
            var queued=Button("inputQueuedPresentation","Queued rows / counter (separate copy)\u2026");queued.Click+=delegate{if(closing)return;try{using(var f=new PracticeQueuedStudy(model.CreateQueuedStudy()))f.ShowDialog(this);}catch(Exception e){error=e.ToString();Sync();}};Add(queued);
            var weapon=Button("inputWeaponSelection","Weapon selection (separate copy)\u2026");weapon.Click+=delegate{if(closing)return;try{using(var f=new PracticeWeaponStudy(model.CreateWeaponStudy()))f.ShowDialog(this);}catch(Exception e){error=e.ToString();Sync();}};Add(weapon);
            var roster=Button("inputRosterStudy","Fleet roster (separate copy)\u2026");roster.Click+=delegate{if(closing)return;try{using(var f=new PracticeRosterStudy(model.CreateRosterStudy()))f.ShowDialog(this);}catch(Exception e){error=e.ToString();Sync();}};Add(roster);
            var fleetSelection=Button("inputFleetSelectionStudy","Fleet selection (separate copy)\u2026");fleetSelection.Click+=delegate{if(closing)return;try{using(var f=new PracticeFleetSelectionStudy(model.CreateFleetSelectionStudy()))f.ShowDialog(this);}catch(Exception e){error=e.ToString();Sync();}};Add(fleetSelection);
            details.Name="inputDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=350;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Height=22,TabStop=false});
            view.SelectedIndexChanged+=delegate{if(!syncing&&!closing)Inspect();};split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};
            Fit();ResetStudy();
        }
        static Button Button(string name,string text)
        {var b=new Button{Name=name,Text=text,Height=33,Width=325,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        void Add(Control c){c.Width=325;c.Margin=new Padding(0,0,0,6);actions.Controls.Add(c);}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        void Choice(string name,string text,string[] choices,int selected){Add(new Label{Text=text,Height=22});var c=new ComboBox{Name=name,DropDownStyle=ComboBoxStyle.DropDownList,Height=27};c.Items.AddRange(choices);c.SelectedIndex=selected;Add(c);}
        void Fit(){if(closing||IsDisposed)return;int width=Math.Max(300,actions.ClientSize.Width-30);foreach(Control c in actions.Controls)c.Width=width;}
        internal void LoadSelected()
        {
            if(closing||IsDisposed||Disposing)return;
            loadedNear=C<ComboBox>("inputPosition").SelectedIndex==1;loadedScale=C<ComboBox>("inputScale").SelectedIndex;
            loadedVariant=C<ComboBox>("inputVariant").SelectedIndex;loadedRoute=C<ComboBox>("inputRoute").SelectedIndex==1;loadedPopup=C<CheckBox>("inputPopup").Checked;ResetStudy();
        }
        internal void ResetStudy()
        {
            if(closing||IsDisposed||Disposing)return;
            history.Clear();history.Add(model.Create(loadedNear,loadedScale,loadedPopup));error=null;Sync();actions.AutoScrollPosition=Point.Empty;C<Button>("inputStep").Focus();
        }
        internal void Advance(bool finish)
        {
            if(closing||IsDisposed||Disposing||error!=null||!State.CanAdvance)return;
            try{do{history.Add(PracticeInputStudyModel.Advance(State,loadedVariant,loadedRoute));}while(finish&&State.CanAdvance);}catch(Exception e){error=e.ToString();}Sync();
        }
        void Sync()
        {
            if(closing)return;syncing=true;view.Items.Clear();view.Items.Add("Initial copied input");for(int n=1;n<history.Count;n++)view.Items.Add(new[]{"Move","Left down + held","Held move","Left up"}[n-1]);view.SelectedIndex=history.Count-1;syncing=false;
            C<Button>("inputStep").Enabled=C<Button>("inputFinish").Enabled=error==null&&State.CanAdvance;
            C<Button>("inputStep").Text=State.CanAdvance?"Next source poll: "+new[]{"move","left down","held move","left up"}[State.NextStep]:"Four input polls complete";
            C<Button>("inputWorld").Enabled=error==null&&!State.CanAdvance;Inspect();
        }
        void Inspect()
        {
            if(closing||history.Count==0||view.SelectedIndex<0)return;var s=Viewed;byte[] q=s.Copy("PrimaryOrders");int at=175*52;
            status.Text=(loadedNear?"Nearby copied positions":"Original positions")+" | applied polls "+State.NextStep+" / 4 | viewing "+s.NextStep+
                "\r\nSource pixel "+s.PixelX+","+s.PixelY+" → world "+s.Hit.WorldX+","+s.Hit.WorldY+" | hit "+s.Hit.Code+" | held mask "+s.CurrentMask+
                "\r\n"+(State.CanAdvance?"Enter: next source poll. ":"Sequence complete. ")+"World stays at 512; no audio or movie. Escape closes.";
            var b=new StringBuilder();b.AppendLine(s==State?"Viewing latest applied state.":"Viewing earlier retained state; this does not rewind the applied sequence.");
            b.AppendLine("Loaded: scale "+new[]{"9 / 6","15 / 10","147 / 98"}[loadedScale]+"; "+(loadedVariant==0?"original pixel":"middle pixel")+"; "+(loadedRoute?"held move onto GUI":"stay on target")+"; popup "+loadedPopup+".");
            b.AppendLine("Input calls: "+(s.Calls==""?"none":s.Calls)+" (P = press, H = held, R = release). Current / previous masks "+s.CurrentMask+" / "+s.PreviousMask+".");
            b.AppendLine("Raw down flag "+s.RawDownFlag+"; opaque UI word 0x"+((ushort)s.OpaqueUiWord).ToString("X4")+"; source latch "+s.Latch+". The down flag is not cleared by this release path.");
            b.AppendLine("This poll: sound requests "+s.AudioRequests+", selected-UI refresh requests "+s.UiRefreshRequests+"; playback suppressed.");
            b.AppendLine("Unit 175 queue: kind "+BitConverter.ToInt32(q,at)+", timer "+BitConverter.ToInt32(q,at+4)+", first cell "+BitConverter.ToInt16(q,at+8)+","+BitConverter.ToInt16(q,at+28)+", next X "+BitConverter.ToInt16(q,at+10)+".");
            b.AppendLine("Weapon 18 stock remains 30. Queue hash:\r\n"+PracticeInputUiState.Hash(q));
            b.AppendLine("\r\nFirst down queues one request. Held movement and release add none. Moving over row 42 while held changes hover only; this comparison's zoom-drag marker stays zero.");
            b.AppendLine("Source queue clearing refreshes the UI before the new coordinate is committed. Retained flags stay at that callback result; this view does not invent a post-enqueue refresh or blink timing.");
            b.AppendLine("\r\nThe world-continuation button compares all four shared copied pools, then opens a separate matched world study at 512. That world keeps its actual parent RNG and supplied 40 ms updates. Input history and parent stay unchanged.");
            b.AppendLine("\r\nRecovered software UI on a blank modern background. Gold pointer and caption are inspection aids. Original world rendering, natural OS delivery and frame pacing, other commands and complete Practice remain incomplete.");
            if(error!=null)b.AppendLine("\r\nStopped: "+error);details.Text=b.ToString();details.Select(0,0);
            canvas.Set(s,model.Palette,C<CheckBox>("inputZoom").Checked);
        }
        internal bool StudyKey(Keys key,bool down)
        {if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(held.Add(key)){if(key==Keys.Escape)Close();else Advance(false);}return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}

        sealed class InputCanvas:Panel
        {
            Bitmap image;PracticeInputUiState state;bool enlarged;
            internal InputCanvas(){DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(16,35,47);}
            internal void Set(PracticeInputUiState s,Color[] palette,bool zoom)
            {state=s;enlarged=zoom;var p=s.RenderOnBackground(new byte[640*480]);var next=new IndexedImage{Width=640,Height=480,Pixels=p.Pixels,Palette=palette}.Bitmap();var old=image;image=next;if(old!=null)old.Dispose();Invalidate();}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(image==null)return;var src=enlarged?new Rectangle(410,328,176,152):new Rectangle(0,0,640,480);
                float scale=Math.Min(enlarged?3:1,Math.Min((Width-24)/(float)src.Width,(Height-104)/(float)src.Height));int w=Math.Max(1,(int)(src.Width*scale)),h=Math.Max(1,(int)(src.Height*scale));var dst=new Rectangle((Width-w)/2,46,w,h);
                e.Graphics.DrawString(enlarged?"Enlarged recovered command panel":"Recovered UI · blank inspection background",Font,Brushes.WhiteSmoke,12,12);
                e.Graphics.InterpolationMode=InterpolationMode.NearestNeighbor;e.Graphics.PixelOffsetMode=PixelOffsetMode.Half;e.Graphics.DrawImage(image,dst,src,GraphicsUnit.Pixel);
                if(state.NextStep>0&&src.Contains(state.PixelX,state.PixelY)){int x=dst.X+(state.PixelX-src.X)*w/src.Width,y=dst.Y+(state.PixelY-src.Y)*h/src.Height;using(var pen=new Pen(Color.Gold,2)){e.Graphics.DrawEllipse(pen,x-6,y-6,12,12);e.Graphics.DrawLine(pen,x-10,y,x+10,y);e.Graphics.DrawLine(pen,x,y-10,x,y+10);}}
                e.Graphics.DrawString("Gold = supplied pointer (modern cue). Canvas is view-only.\r\nNext source poll applies one message; no world time advances.",Font,Brushes.LightSteelBlue,12,dst.Bottom+12);
            }
            protected override void Dispose(bool disposing){if(disposing&&image!=null){image.Dispose();image=null;}base.Dispose(disposing);}
        }
    }
}
