using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace FleetLab {
    internal sealed class PracticePlayerWorldStudy : Form {
        readonly Label status=new Label();readonly TextBox details=new TextBox();readonly ComboBox view=new ComboBox();
        readonly FlowLayoutPanel actions=new FlowLayoutPanel();readonly WorldMap canvas=new WorldMap();readonly HashSet<Keys> held=new HashSet<Keys>();
        bool closing,syncing;string error;internal PracticePlayerFlightHistory State {get;private set;}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticePlayerWorldStudy(PracticeScenarioCallerState parent,bool near) {
            State=new PracticePlayerFlightHistory(parent,near);Name="playerWorldStudy";Text="Player command, flight and expiry - original comparison";
            Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;ClientSize=new Size(1120,780);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;KeyPreview=true;
            BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="worldStatus";status.Dock=DockStyle.Top;status.Height=92;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("worldClose","Close");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var jump=Button("worldDetailsJump","State / comparison details");jump.Width=200;jump.Click+=delegate{if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(jump);
            var top=Button("worldActionsJump","Actions");top.Width=120;top.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("worldOriginal").Focus();};footer.Controls.Add(top);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1120,640),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=700,Panel1MinSize=460,Panel2MinSize=380};
            Controls.Add(split);Controls.Add(status);Controls.Add(footer);canvas.Name="worldCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            actions.Name="worldControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label{Text="One queued player command at512.\r\nEach update supplies40 ms; stop at603.",Height=38});
            Add(Button("worldOriginal","Load original positions / queue"));Add(Button("worldNear","Load nearby copied positions / queue"));
            Add(Button("worldStep","Advance one update (+40 ms)"));Add(Button("worldLast","Advance through AI update544"));Add(Button("worldReset","Reset this comparison to512"));
            Add(new Label{Text="Inspect an applied update (view only)",Height=23});view.Name="worldView";view.DropDownStyle=ComboBoxStyle.DropDownList;view.Height=28;Add(view);
            details.Name="worldDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=300;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Height=22,TabStop=false});
            C<Button>("worldOriginal").Click+=delegate{LoadCopy(false);};C<Button>("worldNear").Click+=delegate{LoadCopy(true);};
            C<Button>("worldStep").Click+=delegate{Apply(false);};C<Button>("worldLast").Click+=delegate{Apply(true);};
            C<Button>("worldReset").Click+=delegate{if(closing)return;State=State.Reset();error=null;Sync();};
            view.SelectedIndexChanged+=delegate{if(!syncing&&!closing)Inspect();};split.Panel2.Resize+=delegate{Fit();};
            FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();Sync();
        }
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,Height=33,Width=320,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        void Add(Control c){c.Width=320;c.Margin=new Padding(0,0,0,6);actions.Controls.Add(c);}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        void Fit(){if(closing||IsDisposed)return;int width=Math.Max(300,actions.ClientSize.Width-30);foreach(Control c in actions.Controls)c.Width=width;}
        void LoadCopy(bool near){if(closing)return;State=new PracticePlayerFlightHistory(State.Parent,near);error=null;Sync();}
        void Apply(bool last){if(closing||error!=null||!State.CanAdvance)return;try{State=last?State.ToNextCheckpoint():State.Step();}catch(Exception e){error=e.ToString();}Sync();}
        void Sync(){if(closing)return;syncing=true;view.Items.Clear();for(int n=512;n<=State.Visit;n++)view.Items.Add(n);view.SelectedIndex=view.Items.Count-1;syncing=false;
            C<Button>("worldStep").Enabled=C<Button>("worldLast").Enabled=error==null&&State.CanAdvance;
            int next=State.NextCheckpoint;C<Button>("worldLast").Text=next==544?"Advance through AI update544":next==559?"Advance through AI expiry559":next==576?"Advance through AI update576":"Advance through player expiry603";Inspect();}
        void Inspect(){if(closing||view.SelectedIndex<0)return;int visit=(int)view.SelectedItem;var w=State.Snapshot(visit);byte[] s=w.CopyRegion("Ships"),f=w.CopyRegion("Fleets"),t=w.CopyRegion("Timed"),o=w.CopyRegion("PrimaryOrders");
            int active=0;for(int n=0;n<80;n++)if(BitConverter.ToInt32(t,n*268)!=0)active++;
            status.Text=(State.Near?"Nearby copied positions":"Original captured positions")+" | applied update "+State.Visit+" | viewing "+visit+" | stock "+BitConverter.ToInt16(s,175*268+232)+" | active projectiles "+active+
                "\r\n"+State.ComparedStates+" compared world updates / "+(State.ComparedStates*18)+" whole-pool states in this history. "+(State.CanAdvance?"Enter: advance one update.":"Verified endpoint603 reached.")+
                "\r\nSupplied40 ms clock. Modern inspection diagrams; no movie playback. Escape: close.";
            var b=new StringBuilder();b.AppendLine(visit==State.Visit?"Viewing latest applied state.":"Viewing retained earlier snapshot; applied state stays at "+State.Visit+".");
            b.AppendLine("Update "+visit+" / clock "+w.Clock+" ms / phase0x"+w.Phase.ToString("X8")+".");b.AppendLine("World RNG "+w.Random+"; scheduler cursor "+w.Cursor+", completed cycles "+w.Cycles+".");
            b.AppendLine("Selected player0 / F91 / Unit175 / weapon18; target F80 cell4,7. F91 origin "+BitConverter.ToInt16(f,91*492+12)+","+BitConverter.ToInt16(f,91*492+14)+".");
            b.AppendLine("\r\n"+(visit==512?"Command queued; no new world update yet.":"All18 pools and caller header match the captured original for this update."));
            if(visit>512){var flight=w.FlightFrame;b.AppendLine("This update: created "+flight.Created+", consumed "+flight.Consumed+", rejected "+flight.Rejected+", expired "+flight.Expired+" (maintained counters).");if(visit==513)b.AppendLine(State.Near?"Player shot admitted; stock30 ->29; movie3 selected from actual parent RNG. No playback.":"Player shot rejected at original positions; stock30 retained; no movie request.");}
            if((visit==544||visit==576))b.AppendLine("\r\nAI owner/member pass resumed: route callbacks "+w.RouteCallbacks+", member visits "+w.MemberVisits+". Selected-weapon18 ammo test retained. "+(State.Near?"F80 contact task stack also changes in this nearby context.":"Original-position contact context retained."));
            if(visit==559)b.AppendLine("\r\nOlder AI projectile expires here: NonshipCell / one effect. "+(State.Near?"The newer near-player projectile remains active.":"This history has no player projectile."));
            if(visit==603)b.AppendLine(State.Near?"\r\nPlayer expiry603: NonshipCell / one effect; no ship or fleet data changed in this update.":"\r\nNo player projectile exists in the original-position history; no player expiry603.");
            b.AppendLine("\r\nActive timed records (deadline is absolute game ms):");for(int n=0;n<80;n++){int at=n*268;if(BitConverter.ToInt32(t,at)==0)continue;b.AppendLine("Slot "+n+": type "+BitConverter.ToInt32(t,at)+", sourceU"+BitConverter.ToInt16(t,at+16)+", targetF"+BitConverter.ToInt16(t,at+12)+", deadline "+BitConverter.ToUInt32(t,at+24)+".");}
            b.AppendLine("\r\nUnit175 queue: kind "+BitConverter.ToInt32(o,175*52)+", timer "+BitConverter.ToInt32(o,175*52+4)+". Parent512 remains immutable.");
            b.AppendLine("\r\nNear fixture changes only copied F91 origin200,60 ->370,380 before the command. No movement is used to prepare it. Source updates can move other fleets; the diagram highlights only the compared source and target.");
            b.AppendLine("\r\nSeparate from the isolated consumer study's BADC0FFE random input/movie123. This sequence retains world RNG and selects movie3 for the near shot. No natural mouse selection, live pacing, source presentation, unrestricted impacts, full Practice or campaign is established.");
            if(error!=null){status.Text="Comparison stopped; reset or reload to retry.\r\n"+status.Text;b.AppendLine("\r\nERROR: "+error);}details.Text=b.ToString();details.Select(0,0);canvas.Set(f,State.Near,visit,active);
        }
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else Apply(false);return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(view.DroppedDown)return base.ProcessCmdKey(ref m,key);if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        sealed class WorldMap:Panel {
            byte[] fleets;bool near;int visit,active;
            internal WorldMap(){DoubleBuffered=true;BackColor=Color.FromArgb(10,24,34);}
            internal void Set(byte[] f,bool n,int v,int a){fleets=(byte[])f.Clone();near=n;visit=v;active=a;Invalidate();}
            protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);if(fleets==null||Width<100||Height<100)return;var g=e.Graphics;g.DrawString("World coordinates: source / target comparison",Font,Brushes.WhiteSmoke,20,14);
                float size=Math.Max(40,Math.Min(Width-90,Height-170)),left=48,top=52,scale=size/640f;
                using(var line=new Pen(Color.FromArgb(44,69,85)))for(int n=0;n<=8;n++){float p=n*size/8;g.DrawLine(line,left+p,top,left+p,top+size);g.DrawLine(line,left,top+p,left+size,top+p);g.DrawString((n*80).ToString(),Font,Brushes.LightSteelBlue,left+p-9,top-20);g.DrawString((n*80).ToString(),Font,Brushes.LightSteelBlue,left-30,top+p-5);}
                float sx=left+BitConverter.ToInt16(fleets,91*492+12)*scale,sy=top+BitConverter.ToInt16(fleets,91*492+14)*scale,tx=left+390*scale,ty=top+380*scale;
                using(var range=new Pen(Color.FromArgb(130,153,104),1)){range.DashStyle=System.Drawing.Drawing2D.DashStyle.Dash;g.DrawRectangle(range,sx-60*scale,sy-60*scale,120*scale,120*scale);}
                using(var guide=new Pen(Color.SlateGray,1)){guide.DashStyle=System.Drawing.Drawing2D.DashStyle.Dot;g.DrawLine(guide,sx,sy,tx,ty);}
                using(var gold=new Pen(Color.Gold,3))g.DrawRectangle(gold,sx-5,sy-5,10,10);g.FillEllipse(Brushes.Cyan,tx-5,ty-5,10,10);
                if(near&&visit==603)using(var effect=new Pen(Color.Magenta,2))g.DrawEllipse(effect,tx+4*scale-8,ty+7*scale-8,16,16);
                g.DrawString("F91",Font,Brushes.Gold,sx-20,sy-25);g.DrawString("F80",Font,Brushes.Cyan,tx+10,ty+7);
                g.DrawString("Gold: source F91. Cyan: target F80.\r\nDashed square: range60 using maximum axis distance.\r\nDotted line: position guide, not projectile travel.\r\n\r\nViewed update "+visit+" / "+active+" active timed records.\r\n"+(near?"Nearby copied source origin.":"Original source origin.")+" "+(near&&visit==603?"Player nonship-cell effect at603.":"Player expiry is compared at603."),Font,Brushes.WhiteSmoke,20,top+size+20);
            }
        }
    }
}
