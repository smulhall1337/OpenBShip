using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticePairedClockStudy : Form
    {
        readonly string programs;
        readonly PracticeReinforcementTables tables;
        readonly byte[] map,presets;
        readonly ComboBox seed=new ComboBox(),profile=new ComboBox(),terrain=new ComboBox(),actor=new ComboBox();
        readonly Label pending=new Label(),summary=new Label(),status=new Label(),viewed=new Label();
        readonly DataGridView clocks=new DataGridView(),trace=new DataGridView();
        readonly TextBox details=new TextBox();
        readonly ClockMap chart=new ClockMap();
        readonly List<PracticePairedClock> history=new List<PracticePairedClock>();
        readonly HashSet<Keys> held=new HashSet<Keys>();
        readonly Timer timer=new Timer{Interval=15};
        enum Target {Stopped,Frame64,Frame65,Frame68,NextOwner,Movement,Navigation,End}
        Target playback;int startedFrame,startedActor,startedNavigation;Point startedPosition;bool closing,syncing;
        internal PracticePairedClock Snapshot {get;private set;}
        internal bool IsPlaying {get{return playback!=Target.Stopped;}}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);

        internal PracticePairedClockStudy(string programs,bool cadence=false,int rawDifficulty=0)
        {
            if(rawDifficulty<0||rawDifficulty>3||rawDifficulty!=0&&!cadence)throw new NotSupportedException("Only the four compared raw difficulty cadence settings are admitted.");
            this.programs=programs;tables=PracticeReinforcementTables.Load(programs);
            string graphics=Path.Combine(Path.GetDirectoryName(programs),"Assets","Graphics");
            map=File.ReadAllBytes(Path.Combine(graphics,"BSSB202.SCN"));presets=File.ReadAllBytes(Path.Combine(graphics,"WORLDDOM.FLT"));
            Name="pairedClockStudy";Text="Clock + initialized fleets · before / body / after";
            ClientSize=new Size(1240,940);MinimumSize=SizeFromClientSize(new Size(960,650));AutoScaleMode=AutoScaleMode.Dpi;
            Font=SystemFonts.MessageBoxFont;BackColor=Color.FromArgb(12,25,36);ForeColor=Color.WhiteSmoke;StartPosition=FormStartPosition.CenterParent;KeyPreview=true;
            var root=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,48));Controls.Add(root);
            var scroll=new Panel{Name="clockPairScroll",Dock=DockStyle.Fill,AutoScroll=true};root.Controls.Add(scroll,0,0);
            var content=new TableLayoutPanel{Dock=DockStyle.Top,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=1,MinimumSize=new Size(920,0),Padding=new Padding(14)};
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));scroll.Controls.Add(content);
            content.Controls.Add(Caption("The original header samples time before active AI and completes the clock afterward.\r\nContinuous phase starts at 31; two original fleets choose their first tasks under this supplied clock. This is a partial Practice study."));
            var choices=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true};
            choices.Controls.Add(Caption("Seed"));Choice(seed,"clockPairSeed",new object[]{731u,0u},0,85);choices.Controls.Add(seed);
            choices.Controls.Add(Caption("Clock experiment"));Choice(profile,"clockPairProfile",new object[]{"1,000 ms sample steps","Repeat sample at frame 65","Repeat + pause frames 65–67","40 ms · 1,024 frames","40 ms · raw difficulty 3","40 ms · raw difficulty 1","40 ms · raw difficulty 2"},rawDifficulty==1?5:rawDifficulty==2?6:rawDifficulty==3?4:cadence?3:1,245);choices.Controls.Add(profile);
            Choice(terrain,"clockPairTerrain",new object[]{"Clear terrain","One copied obstacle for F16"},1,195);choices.Controls.Add(terrain);
            choices.Controls.Add(Caption("Inspect actor"));Choice(actor,"clockPairActor",new object[]{16,17},0,70);choices.Controls.Add(actor);content.Controls.Add(choices);
            var actions=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill};
            foreach(var item in new[]{new[]{"clockPairLoad","Load selected copy"},new[]{"clockPairReset","Reset applied copy"},new[]{"clockPairPrepare","Apply copied terrain"},new[]{"clockPairStep","1 source frame"},new[]{"clockPair32","32 source frames"}})actions.Controls.Add(Button(item[0],item[1]));content.Controls.Add(actions);
            var watching=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill};
            foreach(var item in new[]{new[]{"clockPair64","Watch to frame 64"},new[]{"clockPair65","Watch to frame 65"},new[]{"clockPair68","Watch to frame 68"},new[]{"clockPairOwner","Watch next AI visit"},new[]{"clockPairMove","Watch next movement"},new[]{"clockPairNav","Watch next nav change"},new[]{"clockPairEnd","Watch to end + release"}})watching.Controls.Add(Button(item[0],item[1]));content.Controls.Add(watching);
            pending.Name="clockPairPending";pending.AutoSize=true;pending.Dock=DockStyle.Fill;pending.Padding=new Padding(4,6,4,6);content.Controls.Add(pending);
            status.Name="clockPairStatus";status.AutoSize=true;status.Dock=DockStyle.Fill;content.Controls.Add(status);
            summary.Name="clockPairSummary";summary.AutoSize=true;summary.Dock=DockStyle.Fill;summary.MinimumSize=new Size(880,100);summary.Padding=new Padding(8);summary.BackColor=Color.FromArgb(26,51,66);content.Controls.Add(summary);
            viewed.Name="clockPairViewed";viewed.AutoSize=true;viewed.Dock=DockStyle.Fill;viewed.Padding=new Padding(4,6,4,6);content.Controls.Add(viewed);
            Grid(clocks,"clockPairClocks",new[]{"Clock view","Previous ms","Current ms","Game ms","Delta ms"},115);clocks.Rows.Add("Before header",0,0,0,0);clocks.Rows.Add("Inside body",0,0,0,0);clocks.Rows.Add("After header",0,0,0,0);content.Controls.Add(clocks);
            chart.Name="clockPairMap";chart.Height=375;chart.MinimumSize=new Size(880,375);chart.Dock=DockStyle.Fill;content.Controls.Add(chart);
            Grid(trace,"clockPairTrace",new[]{"Record","Frame","Active","Body game","After game","Body delta","After delta","Phase","Pause","Goal16","Goal17"},220);
            trace.VirtualMode=true;trace.CellValueNeeded+=delegate(object sender,DataGridViewCellValueEventArgs e){if(e.RowIndex>=0&&e.RowIndex<history.Count)e.Value=TraceValue(history[e.RowIndex],e.ColumnIndex);};content.Controls.Add(trace);
            details.Name="clockPairDetails";details.Multiline=true;details.ReadOnly=true;details.WordWrap=false;details.ScrollBars=ScrollBars.Both;
            details.Dock=DockStyle.Fill;details.Height=260;details.MinimumSize=new Size(880,260);details.BackColor=trace.BackgroundColor;details.ForeColor=ForeColor;content.Controls.Add(details);
            content.Controls.Add(Caption("Evidence: 3,108 records / twelve original 256-frame histories; separate 4,108 / four raw-0 and 4,108 / four raw-3 40 ms histories.\r\nA frame includes the header even when pause holds AI and movement. An active update includes the recovered owner and two movement batches.\r\nThe 40 ms / 1,000 ms samples, repeated timestamp, pause words and terrain are supplied experiments. Playback is accelerated; natural pacing, general AI and a complete Practice battle remain unfinished.\r\nHistory is limited to 192 inspection snapshots. Selecting a row pauses playback and changes only the table, map and details; it does not rewind the applied copy."));
            var footer=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(5)};
            var close=Button("clockPairClose","Close");close.Click+=delegate{Close();};footer.Controls.Add(close);
            var pause=Button("clockPairPause","Pause playback");pause.Click+=delegate{Stop("Playback paused.");};footer.Controls.Add(pause);
            footer.Controls.Add(Caption("Focus loss pauses playback; choose an action to resume."));root.Controls.Add(footer,0,1);
            C<Button>("clockPairLoad").Click+=delegate{Safe(delegate{LoadCopy(false);});};C<Button>("clockPairReset").Click+=delegate{Safe(delegate{LoadCopy(true);});};
            C<Button>("clockPairPrepare").Click+=delegate{Safe(delegate{Stop(null);if(!Snapshot.TerrainApplied)Remember(Snapshot.Step());status.Text="Terrain applied; no clock frames or AI visits yet.";Sync(true);});};
            C<Button>("clockPairStep").Click+=delegate{Safe(delegate{Advance(1);});};C<Button>("clockPair32").Click+=delegate{Safe(delegate{Advance(32);});};
            C<Button>("clockPair64").Click+=delegate{Start(Target.Frame64);};C<Button>("clockPair65").Click+=delegate{Start(Target.Frame65);};C<Button>("clockPair68").Click+=delegate{Start(Target.Frame68);};
            C<Button>("clockPairOwner").Click+=delegate{Start(Target.NextOwner);};C<Button>("clockPairMove").Click+=delegate{Start(Target.Movement);};C<Button>("clockPairNav").Click+=delegate{Start(Target.Navigation);};C<Button>("clockPairEnd").Click+=delegate{Start(Target.End);};
            foreach(var choice in new[]{seed,profile,terrain})choice.SelectedIndexChanged+=delegate{if(!syncing){Stop("Edits pending; Load applies them.");Pending();}};
            actor.SelectedIndexChanged+=delegate{if(!syncing){Stop("Inspection actor changed; playback paused.");Inspect();}};
            trace.CurrentCellChanged+=delegate{if(!syncing){Stop(null);Inspect();}};timer.Tick+=delegate{StudyTick();};LoadCopy(false);
        }
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        static Label Caption(string text){return new Label{Text=text,AutoSize=true,Dock=DockStyle.Fill,Margin=new Padding(5,7,3,7)};}
        static Button Button(string name,string text){return new Button{Name=name,Text=text,AutoSize=true,MinimumSize=new Size(90,32),BackColor=SystemColors.Control,ForeColor=SystemColors.ControlText,UseVisualStyleBackColor=true};}
        static void Choice(ComboBox box,string name,object[] items,int selected,int width){box.Name=name;box.DropDownStyle=ComboBoxStyle.DropDownList;box.Width=width;box.Items.AddRange(items);box.SelectedIndex=selected;}
        void Grid(DataGridView grid,string name,string[] columns,int height)
        {
            grid.Name=name;grid.Dock=DockStyle.Fill;grid.Height=height;grid.MinimumSize=new Size(880,height);grid.ReadOnly=true;grid.AllowUserToAddRows=false;grid.AllowUserToDeleteRows=false;grid.AllowUserToResizeRows=false;grid.MultiSelect=false;
            grid.RowHeadersVisible=false;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;grid.BackgroundColor=Color.FromArgb(9,20,30);grid.EnableHeadersVisualStyles=false;
            grid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(26,51,66);grid.ColumnHeadersDefaultCellStyle.ForeColor=ForeColor;grid.DefaultCellStyle.BackColor=grid.BackgroundColor;grid.DefaultCellStyle.ForeColor=ForeColor;
            grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(44,76,98);grid.DefaultCellStyle.SelectionForeColor=ForeColor;
            foreach(string column in columns){int i=grid.Columns.Add(column,column);grid.Columns[i].SortMode=DataGridViewColumnSortMode.NotSortable;}
        }
        static object TraceValue(PracticePairedClock s,int column)
        {switch(column){case 0:return s.RecordIndex;case 1:return s.WorldFrames;case 2:return s.ActivePolls;case 3:return s.BodyClock.GameMilliseconds;case 4:return s.Clock.GameMilliseconds;case 5:return s.BodyClock.DeltaMilliseconds;case 6:return s.Clock.DeltaMilliseconds;case 7:return s.PhaseCounter;case 8:return s.PauseWord;case 9:return s.Fleet(16).Goal;default:return s.Fleet(17).Goal;}}
        void Safe(Action action){try{action();}catch(Exception exception){Stop("Study stopped: "+exception.Message);}}
        void LoadCopy(bool reset)
        {
            Stop(null);var next=reset?Snapshot.Reset():profile.SelectedIndex>=5?PracticePairedClock.CreateIntermediateDifficultyCadence(tables,programs,map,presets,(uint)seed.SelectedItem,(PracticeIntentTerrainProfile)terrain.SelectedIndex,profile.SelectedIndex-4):profile.SelectedIndex==4?PracticePairedClock.CreateDifficultyCadence(tables,programs,map,presets,(uint)seed.SelectedItem,(PracticeIntentTerrainProfile)terrain.SelectedIndex,3):profile.SelectedIndex==3?PracticePairedClock.CreateCadence(tables,programs,map,presets,(uint)seed.SelectedItem,(PracticeIntentTerrainProfile)terrain.SelectedIndex):PracticePairedClock.Create(tables,programs,map,presets,(uint)seed.SelectedItem,(PracticeIntentTerrainProfile)terrain.SelectedIndex,(PracticePairedClockProfile)profile.SelectedIndex);
            Snapshot=next;history.Clear();history.Add(next);status.Text="Prepared task-0 copy. Apply copied terrain before stepping the source clock.";Sync(true);
        }
        void Remember(PracticePairedClock next){Snapshot=next;history.Add(next);if(history.Count>192)history.RemoveAt(0);}
        void Advance(int count){Stop(null);int steps=0;while(steps<count&&Snapshot.CanStep){Remember(Snapshot.Step());steps++;}status.Text="Advanced "+steps+" source visits.";Sync(true);}
        void Pending()
        {if(Snapshot!=null)pending.Text=Snapshot.Startup.StartupSeed!=(uint)seed.SelectedItem||(int)Snapshot.Profile!=profile.SelectedIndex||(int)Snapshot.TerrainProfile!=terrain.SelectedIndex?"Edits pending — Load applies them; Reset retains the applied seed, clock and terrain.":"Controls match the applied copy. Source selection stays F14 / U20.";}
        void Sync(bool changed)
        {
            if(closing||IsDisposed||Disposing||Snapshot==null)return;Pending();var s=Snapshot;
            foreach(string name in new[]{"clockPairPrepare","clockPairStep","clockPair32"})C<Button>(name).Enabled=s.CanStep&&!IsPlaying;
            C<Button>("clockPairPrepare").Enabled&=!s.TerrainApplied;C<Button>("clockPair32").Enabled&=s.TerrainApplied&&s.WorldFrames<s.FrameLimit;
            C<Button>("clockPairStep").Text=s.WorldFrames==s.FrameLimit?"Release study heap":s.TerrainApplied?"1 source frame":"Next source visit";
            foreach(string name in new[]{"clockPair64","clockPair65","clockPair68","clockPairOwner","clockPairMove","clockPairNav","clockPairEnd"})C<Button>(name).Enabled=s.CanStep&&s.TerrainApplied&&!IsPlaying;
            C<Button>("clockPair64").Enabled&=s.WorldFrames<Milestone(Target.Frame64);C<Button>("clockPair65").Enabled&=s.WorldFrames<Milestone(Target.Frame65);C<Button>("clockPair68").Enabled&=s.WorldFrames<Milestone(Target.Frame68);C<Button>("clockPairOwner").Enabled&=s.WorldFrames<s.FrameLimit;C<Button>("clockPairMove").Enabled&=s.WorldFrames<s.FrameLimit;C<Button>("clockPairNav").Enabled&=s.WorldFrames<s.FrameLimit;C<Button>("clockPairPause").Enabled=IsPlaying;
            foreach(var pair in new[]{new[]{"clockPair64",Milestone(Target.Frame64).ToString()},new[]{"clockPair65",Milestone(Target.Frame65).ToString()},new[]{"clockPair68",Milestone(Target.Frame68).ToString()}})C<Button>(pair[0]).Text="Watch to frame "+pair[1];
            summary.Text="Applied seed "+s.Startup.StartupSeed+" · "+profile.Items[(int)s.Profile]+" · "+terrain.Items[(int)s.TerrainProfile]+"\r\nRaw difficulty "+s.Startup.Difficulty+" · copied weights "+string.Join(" / ",Array.ConvertAll(s.Startup.CopyWeights(),x=>x.ToString()))+"\r\nWorld frames "+s.WorldFrames+" /"+s.FrameLimit+" · active updates "+s.ActivePolls+" · phase "+s.PhaseBefore+" → "+s.PhaseCounter+" · pause WORD "+s.PauseWord+"\r\n"+
                "F16 "+s.Fleet(16).Position+" · goal "+s.Fleet(16).Goal+" · deadline "+s.Fleet(16).Deadline+" · nav "+s.Fleet(16).NavigationFlag+"   |   F17 "+s.Fleet(17).Position+" · goal "+s.Fleet(17).Goal+" · deadline "+s.Fleet(17).Deadline+"\r\n"+
                "Header sample/body calls "+(s.HeaderCalled?"1 / 1":"0 / 0")+" · AI/movement "+(s.DriverCalled?"advanced":"held / not called")+" · UI requests "+s.RouteUiRequests+" · live/freed leases "+s.Startup.LiveAllocations+" / "+s.Startup.FreedAllocations;
            if(changed)
            {
                syncing=true;try{trace.RowCount=history.Count;trace.CurrentCell=trace.Rows[history.Count-1].Cells[0];trace.FirstDisplayedScrollingRowIndex=Math.Max(0,history.Count-Math.Max(1,trace.DisplayedRowCount(false)));trace.Invalidate();}finally{syncing=false;}
            }
            Inspect();
        }
        void Inspect()
        {
            if(closing||IsDisposed||Disposing||Snapshot==null||history.Count==0)return;
            int row=trace.CurrentCell==null?history.Count-1:trace.CurrentCell.RowIndex;if(row<0||row>=history.Count)return;var s=history[row];
            viewed.Text="Clock table / map / details: historical frame "+s.WorldFrames+" · applied current frame "+Snapshot.WorldFrames+". Retained "+history.Count+" /192 snapshots.";
            var values=new[]{s.BeforeClock,s.BodyClock,s.Clock};for(int n=0;n<3;n++){clocks.Rows[n].Cells[1].Value=values[n].PreviousMilliseconds;clocks.Rows[n].Cells[2].Value=values[n].CurrentMilliseconds;clocks.Rows[n].Cells[3].Value=values[n].GameMilliseconds;clocks.Rows[n].Cells[4].Value=values[n].DeltaMilliseconds;}
            clocks.Rows[1].DefaultCellStyle.ForeColor=s.BodyClock.GameMilliseconds!=s.Clock.GameMilliseconds?Color.Gold:ForeColor;clocks.ClearSelection();
            chart.State=s;chart.Actor=(int)actor.SelectedItem;chart.Invalidate();var text=new StringBuilder();
            text.AppendLine("Source frame "+s.WorldFrames+" / active update "+s.ActivePolls+" / record "+s.RecordIndex+". Source selection remains F14/U20; viewed actor is an inspection choice.");
            text.AppendLine("Sample "+s.Sample+"; body game "+s.BodyClock.GameMilliseconds+" / prior delta "+s.BodyClock.DeltaMilliseconds+"; after game "+s.Clock.GameMilliseconds+" / completed delta "+s.Clock.DeltaMilliseconds+".");
            text.AppendLine("Phase "+s.PhaseBefore+" → "+s.PhaseCounter+"; pause WORD "+s.PauseWord+"; driver called "+s.DriverCalled+"; aligned owner visit "+(s.DriverCalled&&(s.PhaseCounter&31)==0)+".");
            foreach(int slot in new[]{16,17}){var f=s.Fleet(slot);text.AppendLine("F"+slot+" "+f.Position+"; task "+f.TaskKind+" / goal "+f.Goal+"; cached target "+f.Destination+"; first point "+f.FirstWaypoint+"; deadline "+f.Deadline+"; navigation "+f.NavigationFlag+"; speed WORD "+f.SpeedWord+".");}
            text.AppendLine("Both fleets share RNG "+s.World.RandomState+" and candidate/backing state. Cursor "+s.Cursor+" / cycles "+s.CompletedCycles+". Selected waypoint "+s.SelectedWaypoint+"; route UI requests "+s.RouteUiRequests+".");
            if(s.Profile==PracticePairedClockProfile.Difficulty1Cadence||s.Profile==PracticePairedClockProfile.Difficulty2Cadence)
            {
                bool one=s.Startup.Difficulty==1;
                text.AppendLine("Raw difficulty "+s.Startup.Difficulty+": original copied weights "+string.Join(" / ",Array.ConvertAll(s.Startup.CopyWeights(),x=>x.ToString()))+". Original menu names remain unverified.");
                text.AppendLine("Wait at frame 65; deadline "+(one?30905:22905)+". Clock equality at "+(one?465:265)+" is unaligned, so it does not execute an owner visit.");
                text.AppendLine("Frame "+(one?481:289)+" emits the waypoint with positions unchanged. First scheduler admission at "+(one?507:318)+" moves clear fleets or blocks F16 on the copied obstacle.");
                text.AppendLine("F16 starts navigation at "+(one?508:319)+" and first moves along the detour at "+(one?538:349)+". Only F16 navigates in these histories.");
                text.AppendLine("All four raw levels use the same prepared fleets and supplied 40 ms clock. This isolates original initializer scaling; it does not establish every difficulty policy.");
            }
            else if(s.Profile==PracticePairedClockProfile.Difficulty3Cadence)
            {
                text.AppendLine("Raw difficulty 3: the original initializer scales 32000/10000/40000 to 4000/1250/5000. The original menu labels are not yet verified.");
                text.AppendLine("First wait at frame 65: body time 14905 + 4000 = deadline 18905. The aligned visit at 161 holds before the deadline; equality at 165 is unaligned.");
                text.AppendLine("Frame 193 emits the waypoint with both positions unchanged. The scheduler first visits these fleets at 223; clear fleets move, while the copied obstacle blocks F16.");
                text.AppendLine("F16 starts navigation at 224 with deadline 25265, then first moves along its detour at 255. Raw 0 retains equality 865, emission 897 and first movement 916.");
                text.AppendLine("Only F16 navigates in these 1024-frame histories. The weights come from original data; playback and schematic views are modern inspection aids.");
            }
            else if(s.Profile==PracticePairedClockProfile.Cadence40Milliseconds)
            {
                text.AppendLine("Supplied 40 ms cadence: first wait65/deadline46905; aligned equality865 holds. A nonaligned frame after the deadline still does not emit.");
                text.AppendLine("Frame897 emits the waypoint with both positions unchanged. The two-batch scheduler first admits these fleets at916; clear fleets then move.");
                text.AppendLine("With the copied obstacle, F16 collides at916, starts navigation at917 and first moves along its detour at948. F17 moves at916 without navigation.");
                text.AppendLine("This separate profile stops at1,024 frames. These samples establish controlled clock/AI/movement ordering,not natural application pacing.");
            }
            else
            {
            text.AppendLine("A repeated sample at frame65 resets the completed current/game/delta to1 AFTER AI observes75345 and schedules deadline107345. Frame66 body still sees delta1.");
            text.AppendLine("Pause frames65..67 hold phase95 and active update64 while the header continues. Resume68 schedules111345; aligned equality100 holds and132 emits.");
            text.AppendLine("Baseline fast samples schedule108345 at65,hold equality97,and emit+enqueue at129 before movement. These are supplied1-second samples,not real application pacing.");
            text.AppendLine("Only F16's grid changes in these256-frame profiles; F17 stays active with its CD-initialized grid. CD is opaque initialization,not known traversability.");
            }
            text.AppendLine("No natural clock,busy wait,render/input/network loop,general opponent AI or complete Practice battle is established. Table/map/colors/playback/history are modern inspection aids.");details.Text=text.ToString();
        }
        int Milestone(Target target)
        {
            if(Snapshot!=null&&(Snapshot.Profile==PracticePairedClockProfile.Difficulty1Cadence||Snapshot.Profile==PracticePairedClockProfile.Difficulty2Cadence))
                return target==Target.Frame64?65:target==Target.Frame65?(Snapshot.Startup.Difficulty==1?465:265):(Snapshot.Startup.Difficulty==1?481:289);            if(Snapshot!=null&&Snapshot.Profile==PracticePairedClockProfile.Difficulty3Cadence)
                return target==Target.Frame64?65:target==Target.Frame65?165:193;
            bool cadence=Snapshot!=null&&Snapshot.Profile==PracticePairedClockProfile.Cadence40Milliseconds;
            return target==Target.Frame64?(cadence?864:64):target==Target.Frame65?(cadence?865:65):(cadence?897:68);
        }
        void Start(Target target)
        {
            Safe(delegate{Stop(null);if(!Snapshot.CanStep||!Snapshot.TerrainApplied)return;playback=target;startedFrame=Snapshot.WorldFrames;startedActor=(int)actor.SelectedItem;startedPosition=Snapshot.Fleet(startedActor).Position;startedNavigation=Snapshot.Fleet(startedActor).NavigationFlag;status.Text="Accelerated source-frame playback. Pause, focus loss, edits, history selection, Reset, Load or Close stops it.";timer.Start();Sync(false);});
        }
        internal void StudyTick()
        {
            if(closing||IsDisposed||Disposing||!IsPlaying)return;
            Safe(delegate
            {
                for(int n=0;n<8&&IsPlaying&&Snapshot.CanStep;n++)
                {
                    Remember(Snapshot.Step());var s=Snapshot;
                    bool reached=playback==Target.Frame64&&s.WorldFrames>=Milestone(Target.Frame64)||playback==Target.Frame65&&s.WorldFrames>=Milestone(Target.Frame65)||playback==Target.Frame68&&s.WorldFrames>=Milestone(Target.Frame68)||
                        playback==Target.NextOwner&&s.WorldFrames>startedFrame&&s.DriverCalled&&(s.PhaseCounter&31)==0||
                        playback==Target.Movement&&s.Fleet(startedActor).Position!=startedPosition||playback==Target.Navigation&&s.Fleet(startedActor).NavigationFlag!=startedNavigation;
                    if(reached||s.IsReleased)Stop(s.IsReleased?s.FrameLimit+"-frame cap reached; all study leases released.":"Requested source boundary reached at frame "+s.WorldFrames+".");
                }
                Sync(true);
            });
        }
        void Stop(string message){playback=Target.Stopped;if(closing||IsDisposed||Disposing)return;timer.Stop();if(message!=null)status.Text=message;if(Snapshot!=null)Sync(false);}
        internal void PauseForFocusLoss(){if(IsPlaying)Stop("Playback paused on focus loss; it will not resume automatically.");}
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else Safe(delegate{LoadCopy(false);});return true;}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);foreach(Keys key in new[]{Keys.Enter,Keys.Escape})if((GetAsyncKeyState((int)key)&0x8000)!=0)held.Add(key);}
        protected override void OnDeactivate(EventArgs e){if(!closing)PauseForFocusLoss();base.OnDeactivate(e);}
        protected override void OnFormClosing(FormClosingEventArgs e){closing=true;playback=Target.Stopped;timer.Stop();base.OnFormClosing(e);}
        protected override void Dispose(bool disposing){if(disposing){closing=true;playback=Target.Stopped;timer.Stop();timer.Dispose();}base.Dispose(disposing);}

        sealed class ClockMap:Panel
        {
            internal PracticePairedClock State;internal int Actor=16;
            readonly SolidBrush[] brushes=new SolidBrush[256];
            internal ClockMap(){DoubleBuffered=true;BackColor=Color.FromArgb(8,22,32);for(int n=0;n<256;n++)brushes[n]=new SolidBrush(n==255?Color.FromArgb(95,40,37):n==254?Color.FromArgb(28,45,58):n==205?Color.FromArgb(48,49,64):Color.FromArgb(22,70+Math.Min(n,150),100));}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);var s=State;if(s==null)return;var g=e.Graphics;var grid=s.CopyGrid(Actor);var f=s.Fleet(Actor);
                g.DrawString("World 0..630 · X → / Y ↓ · gold F16 / coral F17",Font,Brushes.WhiteSmoke,20,8);
                using(var p=new Pen(Color.FromArgb(50,76,90)))for(int n=0;n<=8;n++){g.DrawLine(p,20+n*40,40,20+n*40,360);g.DrawLine(p,20,40+n*40,340,40+n*40);}
                foreach(int slot in new[]{16,17})
                {
                    var unit=s.Fleet(slot);var brush=slot==16?Brushes.Gold:Brushes.Coral;var color=slot==16?Color.Gold:Color.Coral;
                    float x=20+unit.Position.X*.5f,y=40+unit.Position.Y*.5f;g.FillEllipse(brush,x-4,y-4,8,8);
                    if(unit.Destination.X>=0)using(var p=new Pen(color,2)){x=20+unit.Destination.X*.5f;y=40+unit.Destination.Y*.5f;g.DrawRectangle(p,x-4,y-4,8,8);}
                }
                if(s.TerrainApplied&&s.Obstacle.HasValue)using(var p=new Pen(Color.OrangeRed,2))g.DrawRectangle(p,20+s.Obstacle.Value.X*.5f-4,40+s.Obstacle.Value.Y*.5f-4,8,8);
                const int left=385,top=45,cell=38;int cx=f.Position.X/10,cy=f.Position.Y/10;
                g.DrawString("Following cost grid · F"+Actor+" · historical frame "+s.WorldFrames,Font,Brushes.WhiteSmoke,left,8);
                for(int x=-3;x<=3;x++)for(int y=-3;y<=3;y++)
                {
                    int gx=cx+x,gy=cy+y,px=left+(x+3)*cell,py=top+(y+3)*cell;int cost=gx<0||gy<0||gx>=64||gy>=64?255:grid.Cell(gx,gy);
                    g.FillRectangle(brushes[cost],px,py,cell-1,cell-1);g.DrawString(cost.ToString("X2"),Font,Brushes.WhiteSmoke,px+7,py+6);
                    if(x==0&&y==0)using(var p=new Pen(Actor==16?Color.Gold:Color.Coral,2))g.DrawRectangle(p,px+1,py+1,cell-3,cell-3);
                    if(f.FirstWaypoint.X>=0&&gx==f.FirstWaypoint.X/10&&gy==f.FirstWaypoint.Y/10)using(var p=new Pen(Color.Cyan,2))g.DrawRectangle(p,px+4,py+4,cell-9,cell-9);
                    if(s.TerrainApplied&&s.Obstacle.HasValue&&gx==s.Obstacle.Value.X/10&&gy==s.Obstacle.Value.Y/10)using(var p=new Pen(Color.OrangeRed,2)){g.DrawLine(p,px+3,py+3,px+cell-3,py+cell-3);g.DrawLine(p,px+cell-3,py+3,px+3,py+cell-3);}
                }
                g.DrawString("Circle: current position\nSquare: cached destination\nCyan: first waypoint cell\nRed: copied obstacle\n\nFF: blocked\nFE: unvisited\nCD: opaque initial byte\n\nFleet "+f.Position+"\nWaypoint "+f.FirstWaypoint+"\n\nBoth map views are\nmodern inspection aids.",Font,Brushes.WhiteSmoke,685,45);
            }
            protected override void Dispose(bool disposing){if(disposing)foreach(var brush in brushes)if(brush!=null)brush.Dispose();base.Dispose(disposing);}
        }
    }
}
