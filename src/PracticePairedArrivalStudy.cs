using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticePairedArrivalStudy : Form
    {
        const int HistoryLimit = 192;
        readonly string programs;
        readonly PracticeReinforcementTables tables;
        readonly byte[] map, presets;
        readonly ComboBox seed = new ComboBox(), actor = new ComboBox();
        readonly Label pending = new Label(), summary = new Label(), status = new Label(), retained = new Label();
        readonly TextBox details = new TextBox();
        readonly DataGridView trace = new DataGridView();
        readonly ArrivalMap chart = new ArrivalMap();
        readonly List<PracticePairedArrival> history = new List<PracticePairedArrival>();
        readonly HashSet<Keys> held = new HashSet<Keys>();
        readonly Timer timer = new Timer { Interval = 15 };
        enum PlayTarget { Stopped, Navigation, Position, EmptyQueue, WaitMilestone, End }
        PlayTarget playback;
        int playActor, initialStart, initialClear, initialWait, initialEquality, initialEmission;
        bool syncing, closing;
        internal PracticePairedArrival Snapshot { get; private set; }
        internal bool IsPlaying { get { return playback != PlayTarget.Stopped; } }
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);

        internal PracticePairedArrivalStudy(string programs)
        {
            this.programs = programs; tables = PracticeReinforcementTables.Load(programs);
            string graphics = Path.Combine(Path.GetDirectoryName(programs), "Assets", "Graphics");
            map = File.ReadAllBytes(Path.Combine(graphics, "BSSB202.SCN")); presets = File.ReadAllBytes(Path.Combine(graphics, "WORLDDOM.FLT"));
            Name = "pairedArrivalStudy"; Text = "Two fleets: arrival and wait · bounded copied world";
            ClientSize = new Size(1240, 940); MinimumSize = SizeFromClientSize(new Size(960, 650));
            Font = SystemFonts.MessageBoxFont; AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(12, 25, 36); ForeColor = Color.WhiteSmoke; StartPosition = FormStartPosition.CenterParent; KeyPreview = true;
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); root.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,48)); Controls.Add(root);
            var scroll = new Panel { Name = "arrivalScroll", Dock = DockStyle.Fill, AutoScroll = true }; root.Controls.Add(scroll,0,0);
            var content = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, MinimumSize = new Size(920,0), Padding = new Padding(14) };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); scroll.Controls.Add(content);
            content.Controls.Add(Caption("Two original fleets share owner order, random state and movement batches, with separate navigation grids.\r\nSix intent visits → one copied obstacle → 8,192 supplied polls → release. This is a partial Practice study."));
            var choices = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            choices.Controls.Add(Caption("Startup seed")); Choice(seed,"arrivalSeed",new object[] {731u,0u}); choices.Controls.Add(seed);
            choices.Controls.Add(Caption("Inspect / playback actor")); Choice(actor,"arrivalActor",new object[] {16,17}); choices.Controls.Add(actor);
            choices.Controls.Add(Caption("First phase 32 · one copied obstacle · source selection F14 / U20")); content.Controls.Add(choices);
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            foreach(var item in new[] { new[] {"arrivalLoad","Load selected copy"}, new[] {"arrivalReset","Reset applied copy"},
                new[] {"arrivalPrepare","Prepare waypoints + terrain"}, new[] {"arrivalStep","Next source visit"}, new[] {"arrival32","32 normal polls"} })
                actions.Controls.Add(Button(item[0],item[1])); content.Controls.Add(actions);
            var playbackActions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            foreach(var item in new[] { new[] {"arrivalPlayNavigation","Watch next nav change"}, new[] {"arrivalPlayPosition","Watch position arrival"},
                new[] {"arrivalPlayQueue","Watch queue empty"}, new[] {"arrivalPlayWait","Watch next wait milestone"}, new[] {"arrivalPlayEnd","Watch to end + release"} })
                playbackActions.Controls.Add(Button(item[0],item[1])); content.Controls.Add(playbackActions);
            pending.Name="arrivalPending"; pending.AutoSize=true; pending.Dock=DockStyle.Fill; pending.Padding=new Padding(4,6,4,6); content.Controls.Add(pending);
            status.Name="arrivalStatus"; status.AutoSize=true; status.Dock=DockStyle.Fill; status.Padding=new Padding(4,6,4,6); content.Controls.Add(status);
            summary.Name="arrivalSummary"; summary.AutoSize=true; summary.Dock=DockStyle.Fill; summary.MinimumSize=new Size(880,145);
            summary.Padding=new Padding(8); summary.BackColor=Color.FromArgb(26,51,66); content.Controls.Add(summary);
            chart.Name="arrivalMap"; chart.Height=405; chart.MinimumSize=new Size(880,405); chart.Dock=DockStyle.Fill; content.Controls.Add(chart);
            trace.Name="arrivalTrace"; trace.Dock=DockStyle.Fill; trace.Height=220; trace.MinimumSize=new Size(880,220); trace.ReadOnly=true;
            trace.AllowUserToAddRows=false; trace.AllowUserToDeleteRows=false; trace.AllowUserToResizeRows=false; trace.MultiSelect=false;
            trace.RowHeadersVisible=false; trace.SelectionMode=DataGridViewSelectionMode.FullRowSelect; trace.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            trace.BackgroundColor=Color.FromArgb(9,20,30); trace.EnableHeadersVisualStyles=false;
            trace.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(26,51,66); trace.ColumnHeadersDefaultCellStyle.ForeColor=ForeColor;
            trace.DefaultCellStyle.BackColor=trace.BackgroundColor; trace.DefaultCellStyle.ForeColor=ForeColor;
            trace.DefaultCellStyle.SelectionBackColor=Color.FromArgb(44,76,98); trace.DefaultCellStyle.SelectionForeColor=ForeColor;
            foreach(string name in new[] {"Record","Poll","Clock ms","F16 X,Y","Goal16","Nav16","F17 X,Y","Goal17","Nav17","Live leases"})
            {int column=trace.Columns.Add(name,name);trace.Columns[column].SortMode=DataGridViewColumnSortMode.NotSortable;}
            trace.VirtualMode=true;
            trace.CellValueNeeded+=delegate(object sender,DataGridViewCellValueEventArgs e)
            {if(e.RowIndex>=0&&e.RowIndex<history.Count)e.Value=TraceValue(history[e.RowIndex],e.ColumnIndex);}; content.Controls.Add(trace);
            retained.Name="arrivalRetained"; retained.AutoSize=true; retained.Dock=DockStyle.Fill; content.Controls.Add(retained);
            details.Name="arrivalDetails"; details.Multiline=true; details.ReadOnly=true; details.WordWrap=false; details.ScrollBars=ScrollBars.Both;
            details.Height=280; details.MinimumSize=new Size(880,280); details.Dock=DockStyle.Fill; details.BackColor=trace.BackgroundColor; details.ForeColor=ForeColor; content.Controls.Add(details);
            content.Controls.Add(Caption("Evidence: 1,263 complete original samples and 32,768 nineteen-field actor observations across TWO histories.\r\nClock visits, other fleets, policies, visibility and geometry are supplied inputs; natural pacing, general AI and a complete Practice battle remain unfinished.\r\nMap colors, following local grid, playback and history are modern inspection aids. Playback is accelerated, not real-time simulation."));
            var footer=new FlowLayoutPanel { Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(5) };
            var close=Button("arrivalClose","Close");close.Click+=delegate{Close();};footer.Controls.Add(close);
            var pause=Button("arrivalPause","Pause playback");pause.Click+=delegate{StopPlayback("Playback paused.");};footer.Controls.Add(pause);
            footer.Controls.Add(Caption("Focus loss pauses playback; it never resumes automatically."));root.Controls.Add(footer,0,1);
            C<Button>("arrivalLoad").Click+=delegate{Safe(delegate{LoadCopy(false);});};C<Button>("arrivalReset").Click+=delegate{Safe(delegate{LoadCopy(true);});};
            C<Button>("arrivalPrepare").Click+=delegate{Safe(Prepare);};C<Button>("arrivalStep").Click+=delegate{Safe(delegate{Advance(1);});};
            C<Button>("arrival32").Click+=delegate{Safe(delegate{Advance(Math.Min(32,PracticePairedArrival.MaximumPolls-Snapshot.MotionPolls));});};
            C<Button>("arrivalPlayNavigation").Click+=delegate{StartPlayback(PlayTarget.Navigation);};
            C<Button>("arrivalPlayPosition").Click+=delegate{StartPlayback(PlayTarget.Position);};
            C<Button>("arrivalPlayQueue").Click+=delegate{StartPlayback(PlayTarget.EmptyQueue);};
            C<Button>("arrivalPlayWait").Click+=delegate{StartPlayback(PlayTarget.WaitMilestone);};
            C<Button>("arrivalPlayEnd").Click+=delegate{StartPlayback(PlayTarget.End);};
            seed.SelectedIndexChanged+=delegate{if(!syncing){StopPlayback("Seed edit pending; Load applies it.");Pending();}};
            actor.SelectedIndexChanged+=delegate{if(!syncing){StopPlayback("Playback actor changed; choose a playback action to continue.");Sync(false);}};
            trace.CurrentCellChanged+=delegate{if(!syncing){StopPlayback(null);Inspect();}};
            timer.Tick+=delegate{StudyTick();};LoadCopy(false);
        }

        T C<T>(string name) where T:Control { return (T)Controls.Find(name,true)[0]; }
        static Label Caption(string text) { return new Label { Text=text,AutoSize=true,Dock=DockStyle.Fill,Margin=new Padding(5,7,3,7) }; }
        static Button Button(string name,string text) { return new Button { Name=name,Text=text,AutoSize=true,MinimumSize=new Size(90,32),BackColor=SystemColors.Control,ForeColor=SystemColors.ControlText,UseVisualStyleBackColor=true }; }
        static void Choice(ComboBox box,string name,object[] items) { box.Name=name;box.DropDownStyle=ComboBoxStyle.DropDownList;box.Width=100;box.Items.AddRange(items);box.SelectedIndex=0; }
        static object TraceValue(PracticePairedArrival s,int column)
        {
            var a=s.Fleet(16);var b=s.Fleet(17);
            switch(column){case 0:return s.RecordIndex;case 1:return s.MotionPolls;case 2:return s.World.Clock;case 3:return a.Position.X+","+a.Position.Y;
                case 4:return a.Goal;case 5:return a.NavigationFlag;case 6:return b.Position.X+","+b.Position.Y;case 7:return b.Goal;case 8:return b.NavigationFlag;default:return s.Startup.LiveAllocations;}
        }
        void Safe(Action action) { try{action();}catch(Exception exception){StopPlayback("Study stopped: "+exception.Message);} }
        void LoadCopy(bool reset)
        {
            StopPlayback(null);
            var next=reset?Snapshot.Reset():PracticePairedArrival.Create(tables,programs,map,presets,(uint)seed.SelectedItem);
            Snapshot=next;history.Clear();history.Add(next);status.Text="Prepared copy. Use Prepare waypoints + terrain before playback.";Sync(true);
        }
        void Remember(PracticePairedArrival next) { Snapshot=next;history.Add(next);if(history.Count>HistoryLimit)history.RemoveAt(0); }
        void Prepare() { StopPlayback(null);while(!Snapshot.TerrainApplied&&Snapshot.CanStep)Remember(Snapshot.Step());status.Text="Six intent visits and copied terrain prepared; zero motion polls.";Sync(true); }
        void Advance(int count) { StopPlayback(null);int done=0;while(done<count&&Snapshot.CanStep){Remember(Snapshot.Step());done++;}status.Text="Advanced "+done+" source visits.";Sync(true); }
        void Pending() { if(Snapshot!=null)pending.Text=Snapshot.Startup.StartupSeed!=(uint)seed.SelectedItem?"Seed edit pending — Load applies it; Reset retains the applied seed.":"Controls match the applied seed. First phase and copied obstacle are fixed."; }
        static string At(int value) { return value==0?"not observed":value.ToString(); }
        static string WitnessLine(int slot,PracticePairedArrivalWitness w)
        {return "F"+slot+" polls: position "+At(w.PositionArrival)+" · nav clear "+At(w.NavigationClear)+" · empty queue "+At(w.EmptyQueue)+" · wait "+At(w.Wait)+" · equality "+At(w.Equality)+" · emission "+At(w.Emission);}
        void Sync(bool changed)
        {
            if(closing||IsDisposed||Disposing||Snapshot==null)return;Pending();var s=Snapshot;
            foreach(string name in new[]{"arrivalPrepare","arrivalStep","arrival32"})C<Button>(name).Enabled=s.CanStep&&!IsPlaying;
            C<Button>("arrivalPrepare").Enabled&=!s.TerrainApplied;C<Button>("arrival32").Enabled&=s.TerrainApplied&&s.MotionPolls<PracticePairedArrival.MaximumPolls;
            C<Button>("arrivalStep").Text=s.MotionPolls==PracticePairedArrival.MaximumPolls?"Release study heap":s.TerrainApplied?"1 normal poll":"Next source visit";
            summary.Text="Applied seed "+s.Startup.StartupSeed+" · poll "+s.MotionPolls+" /8192 · record "+s.RecordIndex+" /8200 · supplied clock "+s.World.Clock+" ms · phase "+s.PhaseCounter+"\r\n"+
                "F16 "+s.Fleet(16).Position+" · waypoint "+s.Fleet(16).FirstWaypoint+" · goal "+s.Fleet(16).Goal+" · navigation "+s.Fleet(16).NavigationFlag+"\r\n"+
                "F17 "+s.Fleet(17).Position+" · waypoint "+s.Fleet(17).FirstWaypoint+" · goal "+s.Fleet(17).Goal+" · navigation "+s.Fleet(17).NavigationFlag+"\r\n"+
                WitnessLine(16,s.Witness(16))+"\r\n"+WitnessLine(17,s.Witness(17))+"\r\n"+
                "Live / freed leases "+s.Startup.LiveAllocations+" / "+s.Startup.FreedAllocations+" · source F14/U20 · selected waypoint "+s.SelectedWaypoint;
            var w=s.Witness((int)actor.SelectedItem);
            foreach(string name in new[]{"arrivalPlayNavigation","arrivalPlayPosition","arrivalPlayQueue","arrivalPlayWait","arrivalPlayEnd"})
                C<Button>(name).Enabled=s.CanStep&&s.TerrainApplied&&!IsPlaying;
            C<Button>("arrivalPlayNavigation").Enabled&=w.NavigationClear==0&&!(s.Startup.StartupSeed==731&&(int)actor.SelectedItem==17);
            C<Button>("arrivalPlayPosition").Enabled&=w.PositionArrival==0;C<Button>("arrivalPlayQueue").Enabled&=w.EmptyQueue==0;
            C<Button>("arrivalPlayWait").Enabled&=w.Emission==0;C<Button>("arrivalPause").Enabled=IsPlaying;
            if(changed)
            {
                syncing=true;
                try{trace.RowCount=history.Count;trace.CurrentCell=trace.Rows[history.Count-1].Cells[0];
                    trace.FirstDisplayedScrollingRowIndex=Math.Max(0,history.Count-Math.Max(1,trace.DisplayedRowCount(false)));trace.Invalidate();}
                finally{syncing=false;}
            }
            retained.Text="Retained "+history.Count+" of at most192 inspection states. Earlier rows are dropped; selecting a row pauses playback and changes inspection only.";Inspect();
        }
        void Inspect()
        {
            if(closing||IsDisposed||Disposing||Snapshot==null||history.Count==0)return;
            int row=trace.CurrentCell==null?history.Count-1:trace.CurrentCell.RowIndex;if(row<0||row>=history.Count)return;
            var s=history[row];int selected=(int)actor.SelectedItem;chart.State=s;chart.Actor=selected;chart.Trail=history.GetRange(0,row+1).ToArray();chart.Invalidate();
            var text=new StringBuilder();text.AppendLine("Viewing historical poll "+s.MotionPolls+"; current applied poll "+Snapshot.MotionPolls+". Source selection remains fleet14/unit20.");
            var f=s.World.CopyFleetPool();
            foreach(int slot in new[]{16,17})
            {
                var unit=s.Fleet(slot);var witness=s.Witness(slot);int at=slot*492;
                text.AppendLine("Fleet "+slot+": "+unit.Position+"; cached destination "+unit.Destination+"; speed WORD "+unit.SpeedWord+"; heading WORD "+unit.HeadingWord+"; collision 0x"+f[at+482].ToString("X2")+".");
                var queue=new string[5];for(int point=0;point<5;point++)queue[point]=BitConverter.ToInt16(f,at+40+point*2)+":"+BitConverter.ToInt16(f,at+50+point*2);
                text.AppendLine("  Queue X:Y = "+string.Join(" | ",queue)+"; task "+unit.TaskKind+"; goal "+unit.Goal+"; nav "+unit.NavigationFlag+"; table 0x"+unit.TableReference.ToString("X8")+".");
                text.AppendLine("  Poll witnesses: collision "+At(witness.Collision)+"; nav start "+At(witness.NavigationStart)+"; position "+At(witness.PositionArrival)+"; nav clear "+At(witness.NavigationClear)+"; queue empty "+At(witness.EmptyQueue)+".");
                text.AppendLine("  First wait "+At(witness.Wait)+"; deadline "+witness.Deadline+" ms; exact equality "+At(witness.Equality)+"; later cached emission "+At(witness.Emission)+".");
            }
            text.AppendLine("Cost grid shown for actor "+selected+"; its following local view keeps source coordinates and grid orientation. CD is opaque initialized data, not known traversability.");
            text.AppendLine("Gold=F16; coral=F17; circles=current; diamonds=cached destination; cyan=first waypoint; red=copied obstacle.");
            text.AppendLine("Shared RNG "+s.World.RandomState+"; scheduler cursor "+s.Cursor+"; cycles "+s.CompletedCycles+"; phase "+s.PhaseBefore+" → "+s.PhaseCounter+".");
            text.AppendLine("The two grids may change; all other initialized heap rows and table identities remain preserved. Position arrival, navigation retirement and queue consumption are distinct.");
            text.AppendLine("Playback supplies accelerated40ms polls in batches of8; it does not establish real application pacing. Full world, combat, missions and general AI remain unfinished.");
            details.Text=text.ToString();
        }

        void StartPlayback(PlayTarget target)
        {
            Safe(delegate
            {
                StopPlayback(null);if(!Snapshot.CanStep||!Snapshot.TerrainApplied)return;
                playActor=(int)actor.SelectedItem;var w=Snapshot.Witness(playActor);
                initialStart=w.NavigationStart;initialClear=w.NavigationClear;initialWait=w.Wait;initialEquality=w.Equality;initialEmission=w.Emission;
                playback=target;status.Text="Accelerated playback for F"+playActor+". Pause, focus loss, a selector edit, history selection, Load, Reset or Close stops it.";
                timer.Start();Sync(false);
            });
        }
        internal void StudyTick()
        {
            if(closing||IsDisposed||Disposing||!IsPlaying)return;
            Safe(delegate
            {
                for(int n=0;n<8&&IsPlaying&&Snapshot.CanStep;n++)
                {
                    Remember(Snapshot.Step());var w=Snapshot.Witness(playActor);
                    bool reached=playback==PlayTarget.Navigation&&(w.NavigationStart!=initialStart||w.NavigationClear!=initialClear)||
                        playback==PlayTarget.Position&&w.PositionArrival!=0||playback==PlayTarget.EmptyQueue&&w.EmptyQueue!=0||
                        playback==PlayTarget.WaitMilestone&&(w.Wait!=initialWait||w.Equality!=initialEquality||w.Emission!=initialEmission);
                    if(reached||Snapshot.IsReleased)StopPlayback(Snapshot.IsReleased?"8,192-poll cap reached; all study leases released.":"Requested F"+playActor+" boundary reached at poll "+Snapshot.MotionPolls+".");
                }
                Sync(true);
            });
        }
        void StopPlayback(string message)
        {
            playback=PlayTarget.Stopped;if(closing||IsDisposed||Disposing)return;timer.Stop();if(message!=null)status.Text=message;
            if(Snapshot!=null)Sync(false);
        }
        internal void PauseForFocusLoss() { if(IsPlaying)StopPlayback("Playback paused on focus loss; choose a playback action to resume."); }
        internal bool StudyKey(Keys key,bool down)
        {
            if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;
            if(key==Keys.Escape)Close();else Safe(delegate{LoadCopy(false);});return true;
        }
        protected override bool ProcessCmdKey(ref Message message,Keys key) { if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref message,key); }
        protected override void OnKeyUp(KeyEventArgs e) { if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e); }
        protected override void OnActivated(EventArgs e) { base.OnActivated(e);foreach(Keys key in new[]{Keys.Enter,Keys.Escape})if((GetAsyncKeyState((int)key)&0x8000)!=0)held.Add(key); }
        protected override void OnDeactivate(EventArgs e) { if(!closing)PauseForFocusLoss();base.OnDeactivate(e); }
        protected override void OnFormClosing(FormClosingEventArgs e) { closing=true;playback=PlayTarget.Stopped;timer.Stop();base.OnFormClosing(e); }
        protected override void Dispose(bool disposing) { if(disposing){closing=true;playback=PlayTarget.Stopped;timer.Stop();timer.Dispose();}base.Dispose(disposing); }

        sealed class ArrivalMap : Panel
        {
            internal PracticePairedArrival State;
            internal int Actor=16;
            internal PracticePairedArrival[] Trail;
            readonly SolidBrush[] brushes=new SolidBrush[256];
            internal ArrivalMap() { DoubleBuffered=true;BackColor=Color.FromArgb(8,22,32);for(int n=0;n<256;n++)brushes[n]=new SolidBrush(CellColor(n)); }
            static Color CellColor(int value) { return value==255?Color.FromArgb(95,40,37):value==254?Color.FromArgb(28,45,58):value==205?Color.FromArgb(48,49,64):Color.FromArgb(22,70+Math.Min(value,150),100); }
            static PointF World(Point p) { return new PointF(20+p.X*.5f,40+p.Y*.5f); }
            static void Destination(Graphics g,Pen pen,Point p) { var c=World(p);g.DrawPolygon(pen,new[]{new PointF(c.X,c.Y-5),new PointF(c.X+5,c.Y),new PointF(c.X,c.Y+5),new PointF(c.X-5,c.Y)}); }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);var s=State;if(s==null)return;var g=e.Graphics;var grid=s.CopyGrid(Actor);var selected=s.Fleet(Actor);
                g.DrawString("World 0..630 · X → / Y ↓ · half pixel per unit",Font,Brushes.WhiteSmoke,20,8);
                using(var pen=new Pen(Color.FromArgb(50,76,90)))for(int n=0;n<=8;n++){g.DrawLine(pen,20+n*40,40,20+n*40,360);g.DrawLine(pen,20,40+n*40,340,40+n*40);}
                foreach(int slot in new[]{16,17})
                {
                    var f=s.Fleet(slot);Color color=slot==16?Color.Gold:Color.Coral;using(var pen=new Pen(color,2))using(var brush=new SolidBrush(color))
                    {
                        if(Trail!=null)for(int n=1;n<Trail.Length;n++)g.DrawLine(pen,World(Trail[n-1].Fleet(slot).Position),World(Trail[n].Fleet(slot).Position));
                        var p=World(f.Position);g.FillEllipse(brush,p.X-4,p.Y-4,8,8);
                        if(f.Destination.X>=0)Destination(g,pen,f.Destination);
                        if(f.FirstWaypoint.X>=0){var q=World(f.FirstWaypoint);using(var waypoint=new Pen(Color.Cyan))g.DrawRectangle(waypoint,q.X-5,q.Y-5,10,10);}
                    }
                }
                if(s.TerrainApplied&&s.Obstacle.HasValue){var p=World(s.Obstacle.Value);using(var pen=new Pen(Color.OrangeRed,2))g.DrawRectangle(pen,p.X-4,p.Y-4,8,8);}
                const int left=385,top=45,cell=38;int cx=selected.Position.X/10,cy=selected.Position.Y/10;
                g.DrawString("Following cost grid · F"+Actor+" · historical poll "+s.MotionPolls,Font,Brushes.WhiteSmoke,left,8);
                for(int x=-3;x<=3;x++)for(int y=-3;y<=3;y++)
                {
                    int gx=cx+x,gy=cy+y,px=left+(x+3)*cell,py=top+(y+3)*cell;
                    int value=gx<0||gy<0||gx>=64||gy>=64?255:grid.Cell(gx,gy);g.FillRectangle(brushes[value],px,py,cell-1,cell-1);
                    g.DrawString(value.ToString("X2"),Font,Brushes.WhiteSmoke,px+7,py+6);
                    if(x==0&&y==0)using(var pen=new Pen(Actor==16?Color.Gold:Color.Coral,2))g.DrawRectangle(pen,px+1,py+1,cell-3,cell-3);
                    if(selected.FirstWaypoint.X>=0&&gx==selected.FirstWaypoint.X/10&&gy==selected.FirstWaypoint.Y/10)
                        using(var pen=new Pen(Color.Cyan,2))g.DrawRectangle(pen,px+4,py+4,cell-9,cell-9);
                    if(s.TerrainApplied&&s.Obstacle.HasValue&&gx==s.Obstacle.Value.X/10&&gy==s.Obstacle.Value.Y/10)
                        using(var pen=new Pen(Color.OrangeRed,2)){g.DrawLine(pen,px+3,py+3,px+cell-3,py+cell-3);g.DrawLine(pen,px+cell-3,py+3,px+3,py+cell-3);}
                }
                g.DrawString("Gold F16 · coral F17\nCircle: current position\nDiamond: cached destination\nCyan: first waypoint\nRed: copied obstacle\n\nFF: blocked\nFE: unvisited\nCD: opaque initial byte\n\nLocal cell "+cx+","+cy+"\nFleet "+selected.Position+"\nWaypoint "+selected.FirstWaypoint,Font,Brushes.WhiteSmoke,685,45);
                g.DrawString("Recent retained trail only; earlier points are dropped. Both whole routes fit the fixed world view.\nFollowing grid centers on the inspected actor. Colors and transforms are modern inspection aids.",Font,Brushes.WhiteSmoke,20,375);
            }
            protected override void Dispose(bool disposing) { if(disposing)foreach(var brush in brushes)if(brush!=null)brush.Dispose();base.Dispose(disposing); }
        }
    }
}
