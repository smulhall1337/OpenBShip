using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace FleetLab
{
    internal sealed class PracticeVisibleOwnerStudy:Form
    {
        readonly string programs;readonly PracticeReinforcementTables tables;readonly byte[] map,presets;
        readonly ComboBox seed=new ComboBox(),level=new ComboBox(),actor=new ComboBox();
        readonly Label summary=new Label(),status=new Label(),pending=new Label(),viewed=new Label();readonly TextBox details=new TextBox();
        readonly DataGridView members=new DataGridView(),trace=new DataGridView();readonly Panel scroll=new Panel(),mapRow=new Panel();readonly FlowLayoutPanel content=new FlowLayoutPanel(),footer=new FlowLayoutPanel();
        readonly TargetMap chart=new TargetMap();readonly Timer timer=new Timer();readonly List<PracticeVisibleOwnerState> history=new List<PracticeVisibleOwnerState>();readonly HashSet<Keys> held=new HashSet<Keys>();
        bool closing,syncing;int target=-1;
        internal PracticeVisibleOwnerState Snapshot{get;private set;}internal bool IsPlaying{get{return target>=0;}}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticeVisibleOwnerStudy(string programs)
        {
            this.programs=programs;tables=PracticeReinforcementTables.Load(programs);string assets=Path.Combine(Path.GetDirectoryName(programs),"Assets");map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            Text="Visible targets - copied original owner prefix";Font=new Font("Segoe UI",9);BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;ClientSize=new Size(1200,900);MinimumSize=new Size(980,690);AutoScaleMode=AutoScaleMode.Dpi;
            footer.Dock=DockStyle.Bottom;footer.Height=50;footer.Padding=new Padding(12,8,8,4);footer.FlowDirection=FlowDirection.RightToLeft;
            var close=Button("visibleOwnerClose","Close");close.Click+=delegate{Close();};footer.Controls.Add(close);var pause=Button("visibleOwnerPause","Pause playback");pause.Click+=delegate{Stop("Playback paused.");};footer.Controls.Add(pause);
            scroll.Name="visibleOwnerScroll";scroll.Dock=DockStyle.Fill;scroll.AutoScroll=true;content.FlowDirection=FlowDirection.TopDown;content.WrapContents=false;content.AutoSize=true;content.Padding=new Padding(16);content.Location=Point.Empty;scroll.Controls.Add(content);Controls.Add(scroll);Controls.Add(footer);
            content.Controls.Add(Caption("A copied human target is placed near F16, with its original sensor ranges restored.\r\nTwo original AI owner visits prepare targets; this study stops before any firing-ready member executes.",44));
            var choices=new FlowLayoutPanel{AutoSize=true,WrapContents=true};choices.Controls.Add(Caption("Seed",25,42));Choice(seed,"visibleOwnerSeed",new object[]{731u,0u},0,82);choices.Controls.Add(seed);choices.Controls.Add(Caption("Raw difficulty",25,90));Choice(level,"visibleOwnerLevel",new object[]{0,1,2,3},3,65);choices.Controls.Add(level);choices.Controls.Add(Caption("Local map",25,68));Choice(actor,"visibleOwnerActor",new object[]{16,17},0,65);choices.Controls.Add(actor);content.Controls.Add(choices);
            var actions=new FlowLayoutPanel{AutoSize=true,WrapContents=true};foreach(var p in new[]{new[]{"visibleOwnerLoad","Load selected copy"},new[]{"visibleOwnerReset","Reset applied copy"},new[]{"visibleOwnerPrepare","Place copied target"},new[]{"visibleOwnerStep","1 source frame"},new[]{"visibleOwnerFirst","Watch first AI visit"},new[]{"visibleOwnerSecond","Watch second AI visit"},new[]{"visibleOwnerEnd","Finish + release"}})actions.Controls.Add(Button(p[0],p[1]));content.Controls.Add(actions);
            pending.Name="visibleOwnerPending";pending.Height=25;content.Controls.Add(pending);status.Name="visibleOwnerStatus";status.Height=30;content.Controls.Add(status);summary.Name="visibleOwnerSummary";summary.Height=100;summary.BackColor=Color.FromArgb(23,49,65);summary.Padding=new Padding(6);content.Controls.Add(summary);
            viewed.Name="visibleOwnerViewed";viewed.Height=27;content.Controls.Add(viewed);Grid(members,"visibleOwnerMembers",new[]{"Fleet","Member","Unit","Weapon field","State","Ready at ms","Target"},145);content.Controls.Add(members);
            chart.Height=350;mapRow.Height=355;mapRow.Controls.Add(chart);details.Name="visibleOwnerDetails";details.Multiline=true;details.ReadOnly=true;details.WordWrap=true;details.ScrollBars=ScrollBars.Vertical;details.BackColor=Color.FromArgb(7,20,29);details.ForeColor=ForeColor;details.Height=325;mapRow.Controls.Add(details);content.Controls.Add(mapRow);
            Grid(trace,"visibleOwnerTrace",new[]{"Record","Frame","Phase","Task16","Goal16","M0 state","M1 state","Task17","Goal17"},155);content.Controls.Add(trace);
            content.Controls.Add(Caption("Evidence: 288 complete original states / eight supplied histories / 33 frames. Clock samples, isolated world and target placement are comparison inputs.\r\nHistory and schematic sensor squares are modern inspection aids. Selecting history pauses playback and changes the view; it does not rewind the applied copy.\r\nState 2 means ready in this prefix. No firing, damage, general opponent AI or complete Practice battle is established.",68));
            C<Button>("visibleOwnerLoad").Click+=delegate{Safe(delegate{LoadCopy(false);});};C<Button>("visibleOwnerReset").Click+=delegate{Safe(delegate{LoadCopy(true);});};C<Button>("visibleOwnerPrepare").Click+=delegate{Safe(delegate{Stop(null);Remember(Snapshot.Step());status.Text="Copied target placed. Choose the first or second AI visit.";});};C<Button>("visibleOwnerStep").Click+=delegate{Safe(delegate{Stop(null);Remember(Snapshot.Step());status.Text=Snapshot.IsReleased?"33-frame prefix complete; all study leases released. No firing state executed.":"Source frame "+Snapshot.WorldFrames+" processed.";});};
            C<Button>("visibleOwnerFirst").Click+=delegate{Start(1);};C<Button>("visibleOwnerSecond").Click+=delegate{Start(33);};C<Button>("visibleOwnerEnd").Click+=delegate{Start(34);};
            foreach(var c in new[]{seed,level})c.SelectedIndexChanged+=delegate{if(!syncing){Stop("Edits pending; Load applies them.");Sync();}};
            actor.SelectedIndexChanged+=delegate{Stop(null);Inspect();};trace.CurrentCellChanged+=delegate{if(!syncing){Stop(null);Inspect();}};
            timer.Interval=60;timer.Tick+=delegate{StudyTick();};scroll.SizeChanged+=delegate{Fit();};LoadCopy(false);Fit();
        }
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        static Label Caption(string text,int height,int width=300){return new Label{Text=text,Height=height,Width=width,Margin=new Padding(2,3,2,4)};}
        static Button Button(string name,string text){return new Button{Name=name,Text=text,AutoSize=true,MinimumSize=new Size(92,30),ForeColor=Color.Black,BackColor=Color.WhiteSmoke,UseVisualStyleBackColor=true,Margin=new Padding(3)};}
        static void Choice(ComboBox c,string name,object[] values,int selected,int width){c.Name=name;c.DropDownStyle=ComboBoxStyle.DropDownList;c.Items.AddRange(values);c.SelectedIndex=selected;c.Width=width;}
        void Grid(DataGridView g,string name,string[] columns,int height)
        {
            g.Name=name;g.Height=height;g.ReadOnly=true;g.AllowUserToAddRows=false;g.AllowUserToDeleteRows=false;g.AllowUserToResizeRows=false;g.RowHeadersVisible=false;g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;g.SelectionMode=DataGridViewSelectionMode.FullRowSelect;g.MultiSelect=false;g.BackgroundColor=Color.FromArgb(12,30,42);g.EnableHeadersVisualStyles=false;g.DefaultCellStyle.BackColor=Color.FromArgb(22,46,62);g.DefaultCellStyle.ForeColor=ForeColor;g.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(30,58,74);g.ColumnHeadersDefaultCellStyle.ForeColor=ForeColor;
            foreach(string c in columns)g.Columns.Add(c,c);
        }
        void Fit(){if(closing||IsDisposed)return;int width=Math.Max(900,scroll.ClientSize.Width-40);content.Width=width+32;foreach(Control c in content.Controls)c.Width=width;chart.Width=Math.Min(350,width/2);chart.Location=Point.Empty;details.Location=new Point(chart.Width+10,0);details.Width=width-chart.Width-15;}
        void Safe(Action action){if(closing||IsDisposed)return;try{action();}catch(Exception e){Stop("Study stopped: "+e.Message);}}
        void LoadCopy(bool reset){Stop(null);var n=reset?Snapshot.Reset():PracticeVisibleOwnerState.Create(tables,programs,map,presets,(uint)seed.SelectedItem,(int)level.SelectedItem);history.Clear();syncing=true;try{trace.Rows.Clear();}finally{syncing=false;}Remember(n);status.Text="Prepared source copy. Place the copied target before stepping.";}
        void Remember(PracticeVisibleOwnerState s)
        {
            Snapshot=s;history.Add(s);syncing=true;try{trace.Rows.Add(s.RecordIndex,s.WorldFrames,s.PhaseCounter,s.Fleet(16).TaskKind,s.Fleet(16).Goal,s.MemberValue(16,0,212),s.MemberValue(16,1,212),s.Fleet(17).TaskKind,s.Fleet(17).Goal);trace.CurrentCell=trace.Rows[history.Count-1].Cells[0];}finally{syncing=false;}Sync();
        }
        void Sync()
        {
            if(closing||IsDisposed||Snapshot==null)return;var s=Snapshot;var appliedFleets=s.World.CopyFleetPool();
            pending.Text=s.Seed!=(uint)seed.SelectedItem||s.Level!=(int)level.SelectedItem?"Edits pending - Load applies them; Reset retains the applied seed and difficulty.":"Controls match the applied copy. Source selection remains F14 / U20.";
            summary.Text="Applied seed "+s.Seed+" / raw difficulty "+s.Level+" / copied weights "+string.Join(" / ",Array.ConvertAll(s.Startup.CopyWeights(),x=>x.ToString()))+"\r\nSource frame "+s.WorldFrames+" / 33; phase "+s.PhaseBefore+" -> "+s.PhaseCounter+"; body game "+s.BodyClock.GameMilliseconds+" ms; completed delta "+s.Clock.DeltaMilliseconds+" ms\r\nF16: task "+s.Fleet(16).TaskKind+" / goal "+s.Fleet(16).Goal+" / cached target "+s.Fleet(16).Destination+". F17: task "+s.Fleet(17).TaskKind+" / goal "+s.Fleet(17).Goal+"\r\nPositions: F16 "+s.Fleet(16).Position+" / F17 "+s.Fleet(17).Position+" / target15 "+(s.Prepared?new Point(BitConverter.ToInt16(appliedFleets,15*492+12),BitConverter.ToInt16(appliedFleets,15*492+14)).ToString():"not placed")+"\r\nLive / freed leases "+s.Startup.LiveAllocations+" / "+s.Startup.FreedAllocations+"; source UI requests "+s.UiRequests+"; retained states "+history.Count+" / 36";
            foreach(string id in new[]{"visibleOwnerLoad","visibleOwnerReset"})C<Button>(id).Enabled=true;
            C<Button>("visibleOwnerPrepare").Enabled=s.CanStep&&!s.Prepared&&!IsPlaying;C<Button>("visibleOwnerStep").Enabled=s.CanStep&&s.Prepared&&!IsPlaying;C<Button>("visibleOwnerStep").Text=s.WorldFrames==33?"Release study heap":"1 source frame";
            C<Button>("visibleOwnerFirst").Enabled=s.CanStep&&s.Prepared&&s.WorldFrames<1&&!IsPlaying;C<Button>("visibleOwnerSecond").Enabled=s.CanStep&&s.Prepared&&s.WorldFrames<33&&!IsPlaying;C<Button>("visibleOwnerEnd").Enabled=s.CanStep&&s.Prepared&&!IsPlaying;C<Button>("visibleOwnerPause").Enabled=IsPlaying;Inspect();
        }
        void Inspect()
        {
            if(closing||IsDisposed||Snapshot==null||history.Count==0)return;int row=trace.CurrentCell==null?history.Count-1:trace.CurrentCell.RowIndex;if(row<0||row>=history.Count)return;var s=history[row];var f=s.World.CopyFleetPool();var ships=s.World.CopyShipPool();
            viewed.Text="Viewing source frame "+s.WorldFrames+" / record "+s.RecordIndex+". Applied copy remains at frame "+Snapshot.WorldFrames+" / record "+Snapshot.RecordIndex+".";
            members.Rows.Clear();foreach(int a in new[]{16,17})for(int m=0;m<6;m++){uint pointer=BitConverter.ToUInt32(f,a*492+16+m*4);if(pointer==0)continue;int u=(int)((pointer-0x4fc340u)/268),state=s.MemberValue(a,m,212);members.Rows.Add(a,m,u,BitConverter.ToInt32(ships,u*268+84),state,state==0?"(not set)":s.MemberValue(a,m,236).ToString(),state==0?"(not set)":s.MemberValue(a,m,260).ToString());}members.ClearSelection();
            var b=new StringBuilder();b.AppendLine("Target15 visibility level: "+f[15*492+467]+". F16 contact: "+f[16*492+480]+"; F17 contact: "+f[17*492+480]+".");b.AppendLine("Visibility is shared by owner1. Both fleets can prepare against15 even when only F16 has a contact flag.");b.AppendLine();
            b.AppendLine("Member state0: not prepared. State1: waiting for its deadline. State2: ready; this prefix stops before executing it.");b.AppendLine("F16 prepares member0 at every level. It also prepares member1 at raw2/3. F17 member0 has no admitted weapon; member1 prepares against15.");b.AppendLine("Ready deadlines: raw0=22345, raw1=17345, raw2=14845, raw3=13595 ms. The second aligned AI visit is frame33 / body13625 ms; only raw3 becomes ready.");b.AppendLine();
            b.AppendLine("F16's contact selects task4 and caches the target position. Re-selecting task4 resets goal1, then the target selector returns to goal2. F17 keeps task2 and draws a random destination at the second visit.");b.AppendLine("Target placement is deliberately supplied (+10 X from F16). Original map data remains unchanged. The sensor squares use the recovered per-axis distance rule.");b.AppendLine();
            b.AppendLine("Before current/game/delta: "+s.BeforeClock.CurrentMilliseconds+" / "+s.BeforeClock.GameMilliseconds+" / "+s.BeforeClock.DeltaMilliseconds);b.AppendLine("Inside body current/game/delta: "+s.BodyClock.CurrentMilliseconds+" / "+s.BodyClock.GameMilliseconds+" / "+s.BodyClock.DeltaMilliseconds);b.AppendLine("After current/game/delta: "+s.Clock.CurrentMilliseconds+" / "+s.Clock.GameMilliseconds+" / "+s.Clock.DeltaMilliseconds);
            b.AppendLine("Shared RNG: "+s.World.RandomState+". Supplied samples are40 ms; playback is an inspection aid,not established natural application pacing.");details.Text=b.ToString();chart.State=s;chart.Actor=(int)actor.SelectedItem;chart.Invalidate();
        }
        void Start(int frame){Safe(delegate{Stop(null);if(!Snapshot.Prepared||!Snapshot.CanStep)return;target=frame;timer.Start();status.Text="Source-frame playback; focus loss, edits, history, reset or close pauses it.";Sync();});}
        internal void StudyTick(){if(closing||IsDisposed||Disposing||!IsPlaying)return;Safe(delegate{Remember(Snapshot.Step());if(Snapshot.IsReleased||target!=34&&Snapshot.WorldFrames>=target)Stop(Snapshot.IsReleased?"33-frame prefix complete; all study leases released. No firing state executed.":"Requested original AI visit reached.");});}
        void Stop(string message){target=-1;if(closing||IsDisposed||Disposing)return;timer.Stop();if(message!=null)status.Text=message;Sync();}
        internal void PauseForFocusLoss(){if(IsPlaying)Stop("Playback paused on focus loss; choose an action to resume.");}
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else Safe(delegate{LoadCopy(false);});return true;}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);foreach(Keys k in new[]{Keys.Enter,Keys.Escape})if((GetAsyncKeyState((int)k)&0x8000)!=0)held.Add(k);}
        protected override void OnDeactivate(EventArgs e){if(!closing)PauseForFocusLoss();base.OnDeactivate(e);}
        protected override void OnFormClosing(FormClosingEventArgs e){closing=true;target=-1;timer.Stop();base.OnFormClosing(e);}
        protected override void Dispose(bool disposing){if(disposing){closing=true;target=-1;timer.Stop();timer.Dispose();}base.Dispose(disposing);}
        sealed class TargetMap:Panel
        {
            internal PracticeVisibleOwnerState State;internal int Actor=16;internal TargetMap(){DoubleBuffered=true;}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(State==null)return;var g=e.Graphics;var f=State.World.CopyFleetPool();Point center=State.Fleet(Actor).Position;var area=new Rectangle(28,28,260,260);g.DrawString("Local view: F"+Actor+" / squares at10 world units",Font,Brushes.WhiteSmoke,6,2);
                using(var pen=new Pen(Color.FromArgb(48,75,90)))for(int n=0;n<=8;n++){g.DrawLine(pen,area.Left+n*32.5f,area.Top,area.Left+n*32.5f,area.Bottom);g.DrawLine(pen,area.Left,area.Top+n*32.5f,area.Right,area.Top+n*32.5f);}
                if(State.Prepared&&Actor==16)using(var p=new Pen(Color.FromArgb(95,120,145))){p.DashStyle=System.Drawing.Drawing2D.DashStyle.Dash;foreach(int r in new[]{10,20,40})g.DrawRectangle(p,area.Left+130-r*3.25f,area.Top+130-r*3.25f,r*6.5f,r*6.5f);}
                foreach(int id in new[]{15,16,17})
                {
                    int at=id*492;if(BitConverter.ToInt32(f,at)==0)continue;int x=BitConverter.ToInt16(f,at+12),y=BitConverter.ToInt16(f,at+14);float px=area.Left+130+(x-center.X)*3.25f,py=area.Top+130+(y-center.Y)*3.25f;if(!area.Contains((int)px,(int)py))continue;
                    Brush brush=id==15?Brushes.Tomato:id==16?Brushes.Gold:Brushes.Coral;g.FillEllipse(brush,px-5,py-5,10,10);g.DrawString("F"+id,Font,brush,px+7,py-16);
                }
                g.DrawString("Gold F16 / coral F17 / red human target15\r\nOriginal F16 ranges10 /20 /40; X right, Y down.\r\nSchematic only; no shot is launched here.",Font,Brushes.WhiteSmoke,6,291);
            }
        }
    }
}
