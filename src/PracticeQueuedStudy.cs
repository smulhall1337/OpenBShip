using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticeQueuedStudy : Form
    {
        readonly PracticeQueuedStudyModel model;readonly Label status=new Label();readonly TextBox details=new TextBox();
        readonly FlowLayoutPanel actions=new FlowLayoutPanel();readonly QueueCanvas canvas=new QueueCanvas();readonly HashSet<Keys> held=new HashSet<Keys>();
        bool closing,changing;uint beforeCounter,beforeSprites;short lastPause;bool hasPrefix;
        internal PracticeQueuedView View {get;private set;}
        internal PracticePresentationPrefix LastPrefix {get;private set;}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticeQueuedStudy(PracticeQueuedStudyModel state)
        {
            if(state==null)throw new ArgumentNullException("state");model=state;Name="queuedPresentationStudy";Text="Queued command presentation - explicit source refresh and counter";
            Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;ClientSize=new Size(1120,790);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;KeyPreview=true;BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="queuedStatus";status.Dock=DockStyle.Top;status.Height=94;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("queuedClose","Close study");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var notes=Button("queuedDetailsJump","Counter / row details");notes.Width=175;notes.Click+=delegate{if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(notes);
            var top=Button("queuedActionsJump","Actions");top.Width=110;top.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("queuedAdvance").Focus();};footer.Controls.Add(top);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1120,650),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=725,Panel1MinSize=480,Panel2MinSize=365};Controls.Add(split);Controls.Add(status);Controls.Add(footer);canvas.Name="queuedCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            actions.Name="queuedControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label{Text="Separate original-position queued copy.\r\nExplicit UI refresh; no world time advances.",Height=38});
            var advance=Button("queuedAdvance","Advance source presentation prefix");advance.Click+=delegate{AdvancePrefix();};Add(advance);
            Choice("queuedKind","Pending kind in the copied queue",new[]{"18: same as selected weapon","15: copied pending-kind override"});
            Add(new Label{Text="Supplied raw presentation DWORD",Height=22});var counter=new NumericUpDown{Name="queuedCounter",Minimum=0,Maximum=uint.MaxValue,DecimalPlaces=0,Height=27,Value=4};Add(counter);counter.ValueChanged+=delegate{Changed();};
            Choice("queuedPause","Raw source pause WORD (prefix only)",new[]{"0: counter advances","1: counter holds","-1: nonzero counter holds"});
            var off=Button("queuedZero","Supply counter 0 (row drawing off)");off.Click+=delegate{SetCounter(0);};Add(off);
            var on=Button("queuedFour","Supply counter 4 (row drawing on)");on.Click+=delegate{SetCounter(4);};Add(on);
            Toggle("queuedPopup","Show source popup",true);Toggle("queuedProbe","Probe the pending row (view only)",true);Toggle("queuedZoom","Enlarge command panel",true);Toggle("queuedPattern","Captured test pattern background",false);
            var reset=Button("queuedReset","Reset presentation comparison");reset.Click+=delegate{ResetStudy();};Add(reset);
            details.Name="queuedDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=350;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Height=22,TabStop=false});
            split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();Rebuild();
        }
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,Height=33,Width=325,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};return b;}
        void Add(Control c){c.Width=325;c.Margin=new Padding(0,0,0,6);actions.Controls.Add(c);}
        T C<T>(string n)where T:Control{return(T)Controls.Find(n,true)[0];}
        void Choice(string name,string text,string[] values){Add(new Label{Text=text,Height=22});var c=new ComboBox{Name=name,DropDownStyle=ComboBoxStyle.DropDownList,Height=27};c.Items.AddRange(values);c.SelectedIndex=0;Add(c);c.SelectedIndexChanged+=delegate{Changed();};}
        void Toggle(string name,string text,bool value){var c=new CheckBox{Name=name,Text=text,Height=27,Checked=value};Add(c);c.CheckedChanged+=delegate{if(name=="queuedZoom"){if(!closing&&!changing)Rebuild();}else Changed();};}
        void Fit(){if(closing||IsDisposed)return;int width=Math.Max(300,actions.ClientSize.Width-30);foreach(Control c in actions.Controls)c.Width=width;}
        void Changed(){if(closing||changing||IsDisposed||Disposing)return;hasPrefix=false;LastPrefix=null;Rebuild();}
        void SetCounter(uint value){if(closing)return;C<NumericUpDown>("queuedCounter").Value=value;hasPrefix=false;LastPrefix=null;Rebuild();}
        internal void AdvancePrefix()
        {
            if(closing||IsDisposed||Disposing||View==null)return;uint parsed=(uint)C<NumericUpDown>("queuedCounter").Value;if(parsed!=View.Counter)Rebuild();beforeCounter=parsed;beforeSprites=(uint)View.Paint.SpriteCount;lastPause=new short[]{0,1,-1}[C<ComboBox>("queuedPause").SelectedIndex];
            LastPrefix=new PracticePresentationPrefix(beforeCounter,lastPause,beforeSprites).Advance();hasPrefix=true;changing=true;C<NumericUpDown>("queuedCounter").Value=LastPrefix.Counter;changing=false;Rebuild();
        }
        internal void ResetStudy()
        {
            if(closing||IsDisposed||Disposing)return;changing=true;C<ComboBox>("queuedKind").SelectedIndex=0;C<ComboBox>("queuedPause").SelectedIndex=0;C<NumericUpDown>("queuedCounter").Value=4;
            C<CheckBox>("queuedPopup").Checked=true;C<CheckBox>("queuedProbe").Checked=true;C<CheckBox>("queuedZoom").Checked=true;C<CheckBox>("queuedPattern").Checked=false;changing=false;hasPrefix=false;LastPrefix=null;Rebuild();actions.AutoScrollPosition=Point.Empty;C<Button>("queuedAdvance").Focus();
        }
        void Rebuild()
        {
            if(closing)return;View=model.Build(C<ComboBox>("queuedKind").SelectedIndex==0?18:15,(uint)C<NumericUpDown>("queuedCounter").Value,C<CheckBox>("queuedPopup").Checked,C<CheckBox>("queuedProbe").Checked,C<CheckBox>("queuedPattern").Checked);
            int flag=View.Paint.Primary[(View.Kind+24)*16+4];bool draw=(View.Counter&4)!=0;
            status.Text="Separate queued copy | selected weapon 18 | pending kind "+View.Kind+" | counter "+View.Counter+" | bit 2 "+(draw?"on":"off")+
                "\r\nPending row flag 0x"+flag.ToString("X2")+" | source probe "+View.PixelX+","+View.PixelY+" | hit "+View.Hit.Code+
                "\r\nEnter: one source prefix. No live timing, world update, sound or movie. Escape closes.";
            byte[] q=model.CopyOrderPool(View.Kind);int at=175*52;var b=new StringBuilder();
            b.AppendLine("This is a separate copied baseline, independent of the parent input history and its loaded position/scale choices.");
            b.AppendLine("Original unit 175 / fleet91 / selected weapon18 / stock30. Queue kind "+View.Kind+", timer "+BitConverter.ToInt32(q,at+4)+", first cell4,7, target fleet80.");
            if(View.Kind==15)b.AppendLine("Kind15 changes only a copied pending-kind DWORD. This is not a captured weapon-selection action; the selected weapon remains18.");
            b.AppendLine("\r\nExplicit source UI refresh marks the pending row. Bit2 (value4) of the raw presentation counter gates that row's text and sprites. Other counter bits do not supply a time unit.");
            b.AppendLine("The picker ignores that drawing bit: with popup/probe on, a hidden pending row stays pickable. Its cyan hover fill can remain even while its text is absent. The gold probe is a modern cue.");
            if(hasPrefix)b.AppendLine("\r\nLast prefix: counter "+beforeCounter+" -> "+LastPrefix.Counter+", raw pause "+lastPause+". Sprite count "+beforeSprites+" -> "+LastPrefix.SpriteCount+" before this redraw; redraw now queues "+View.Paint.SpriteCount+" sprites. Source prefix resets the count, leaving descriptor backing bytes untouched.");
            else b.AppendLine("\r\nCounter/choices are supplied inspection values. Advance source presentation prefix applies five recovered instructions: reset sprite count; increment the DWORD only if the raw pause WORD is zero. Unsigned display preserves 32-bit wrap.");
            b.AppendLine("\r\nQueue hash:\r\n"+PracticeInputUiState.Hash(q));b.AppendLine("Text queue "+View.Paint.TextQueue.Length+" bytes; sprite count "+View.Paint.SpriteCount+".");
            b.AppendLine("\r\nNo original executable runs here. This prefix ends before the source network/clock wait and world/input/draw calls; drawing is a separate compared operation. Natural blink cadence, complete original frame/world rendering, other commands and full Practice remain incomplete.");
            details.Text=b.ToString();details.Select(0,0);canvas.Set(View,model.Palette,C<CheckBox>("queuedZoom").Checked);
        }
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(held.Add(key)){if(key==Keys.Escape)Close();else AdvancePrefix();}return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        sealed class QueueCanvas:Panel
        {
            Bitmap image;PracticeQueuedView view;bool enlarged;
            internal QueueCanvas(){DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(16,35,47);}
            internal void Set(PracticeQueuedView v,Color[] palette,bool zoom){view=v;enlarged=zoom;var next=new IndexedImage{Width=640,Height=480,Pixels=v.Paint.Pixels,Palette=palette}.Bitmap();var old=image;image=next;if(old!=null)old.Dispose();Invalidate();}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(image==null)return;var src=enlarged?new Rectangle(410,328,176,152):new Rectangle(0,0,640,480);float scale=Math.Min(enlarged?3:1,Math.Min((Width-24)/(float)src.Width,(Height-104)/(float)src.Height));int w=Math.Max(1,(int)(src.Width*scale)),h=Math.Max(1,(int)(src.Height*scale));var dst=new Rectangle((Width-w)/2,46,w,h);
                e.Graphics.DrawString("Recovered queued-row drawing · view-only",Font,Brushes.WhiteSmoke,12,12);e.Graphics.InterpolationMode=InterpolationMode.NearestNeighbor;e.Graphics.PixelOffsetMode=PixelOffsetMode.Half;e.Graphics.DrawImage(image,dst,src,GraphicsUnit.Pixel);
                if(view.Probe&&src.Contains(view.PixelX,view.PixelY)){int x=dst.X+(view.PixelX-src.X)*w/src.Width,y=dst.Y+(view.PixelY-src.Y)*h/src.Height;using(var p=new Pen(Color.Gold,2))e.Graphics.DrawEllipse(p,x-6,y-6,12,12);}
                e.Graphics.DrawString("Gold = supplied pending-row probe (modern cue).\r\nCounter 0 hides row drawing; counter 4 shows it.",Font,Brushes.LightSteelBlue,12,dst.Bottom+12);
            }
            protected override void Dispose(bool disposing){if(disposing&&image!=null){image.Dispose();image=null;}base.Dispose(disposing);}
        }
    }
}
