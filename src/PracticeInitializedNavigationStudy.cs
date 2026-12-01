using System;
using System.IO;
using System.Drawing;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticeInitializedNavigationStudy : Form
    {
        const int HistoryLimit = 192;
        readonly string programs;
        readonly PracticeReinforcementTables tables;
        readonly byte[] map, presets;
        readonly ComboBox seed = new ComboBox(), terrain = new ComboBox();
        readonly Label pending = new Label(), summary = new Label(), status = new Label(), retained = new Label();
        readonly DataGridView trace = new DataGridView();
        readonly NumericUpDown viewed = new NumericUpDown();
        readonly TextBox details = new TextBox();
        readonly RouteChart chart = new RouteChart();
        readonly List<PracticeInitializedNavigation> history = new List<PracticeInitializedNavigation>();
        readonly HashSet<Keys> held = new HashSet<Keys>();
        enum PlayTarget { Stopped, Destination, EmptyQueue, Boundary, End }
        readonly bool longMode; readonly Timer timer=new Timer{Interval=15}; PlayTarget playback;
        internal bool IsPlaying { get { return playback!=PlayTarget.Stopped; } }
        bool syncing, closing;
        internal PracticeInitializedNavigation Snapshot { get; private set; }
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);

        internal PracticeInitializedNavigationStudy(string programs):this(programs,false){} internal PracticeInitializedNavigationStudy(string programs,bool longMode)
        {
            this.longMode=longMode; this.programs = programs; tables = PracticeReinforcementTables.Load(programs);
            string graphics = Path.Combine(Path.GetDirectoryName(programs), "Assets", "Graphics");
            map = File.ReadAllBytes(Path.Combine(graphics, "BSSB202.SCN")); presets = File.ReadAllBytes(Path.Combine(graphics, "WORLDDOM.FLT"));
            Name = "initializedNavigationStudy"; Text = longMode ? "Detour arrival and wait · bounded initialized navigation" : "Initialized collision and route · copied terrain study";
            ClientSize = new Size(1240, 940); MinimumSize = SizeFromClientSize(new Size(960, 650)); AutoScaleMode = AutoScaleMode.Dpi;
            Font = SystemFonts.MessageBoxFont; BackColor = Color.FromArgb(12, 25, 36); ForeColor = Color.WhiteSmoke; StartPosition = FormStartPosition.CenterParent; KeyPreview = true;
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); Controls.Add(root);
            var scroll = new Panel { Name = "navScroll", Dock = DockStyle.Fill, AutoScroll = true }; root.Controls.Add(scroll, 0, 0);
            var content = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, MinimumSize = new Size(920, 0), Padding = new Padding(14) };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); scroll.Controls.Add(content);
            content.Controls.Add(Caption("Recovered startup → task 2 → collision → route grid → detour. Separate copied profile; " + (longMode ? "8,192" : "320") + " motion polls.\r\nOne optional terrain record is inserted after the unchanged intent prefix. Original map files remain intact. No complete Practice mission."));
            var choices = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            choices.Controls.Add(Caption("Startup seed")); seed.Name = "navSeed"; seed.Width = 85; seed.DropDownStyle = ComboBoxStyle.DropDownList; seed.Items.AddRange(new object[] { 731u, 0u }); seed.SelectedIndex = 0; choices.Controls.Add(seed);
            choices.Controls.Add(Caption("Copied terrain")); terrain.Name = "navTerrain"; terrain.Width = 250; terrain.DropDownStyle = ComboBoxStyle.DropDownList; terrain.Items.AddRange(new object[] { "Clear baseline", "One synthetic kind-1 obstacle" }); terrain.SelectedIndex = 1; terrain.Enabled=!longMode; choices.Controls.Add(terrain); content.Controls.Add(choices);
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            foreach (var p in new[] { new[] { "navLoad", "Load selected copy" }, new[] { "navReset", "Reset applied copy" }, new[] { "navPrepare", "Prepare waypoint + terrain" }, new[] { "navStep", "Next source visit" }, new[] { "nav32", "32 polls" }, new[] { "navChange", "Next change (up to 128)" }, new[] { "navFinish", "Finish + release" } }) actions.Controls.Add(Button(p[0], p[1]));
            if(longMode){foreach(Control b in actions.Controls)if(b.Name=="navFinish")b.Visible=false;foreach(var p in new[]{new[]{"navPlayDestination","Play to destination position"},new[]{"navPlayQueue","Play to empty queue"},new[]{"navPlayBoundary","Play to next wait boundary"},new[]{"navPlayEnd","Play to cap + release"}})actions.Controls.Add(Button(p[0],p[1]));}
            content.Controls.Add(actions);
            pending.Name = "navPending"; pending.AutoSize = true; pending.Dock = DockStyle.Fill; content.Controls.Add(pending);
            status.Name = "navStatus"; status.AutoSize = true; status.Dock = DockStyle.Fill; status.Padding = new Padding(4); content.Controls.Add(status);
            summary.Name = "navSummary"; summary.AutoSize = true; summary.Dock = DockStyle.Fill; summary.MinimumSize = new Size(880, longMode?165:128); summary.Padding = new Padding(8); summary.BackColor = Color.FromArgb(26, 51, 66); content.Controls.Add(summary);
            chart.Name = "navChart"; chart.Dock = DockStyle.Fill; chart.Height = 385; chart.MinimumSize = new Size(880, 385); content.Controls.Add(chart);
            trace.Name = "navTrace"; trace.Dock = DockStyle.Fill; trace.Height = 240; trace.MinimumSize = new Size(880, 240); trace.ReadOnly = true; trace.VirtualMode = true; trace.AllowUserToAddRows = false; trace.AllowUserToDeleteRows = false; trace.AllowUserToResizeRows = false; trace.MultiSelect = false; trace.RowHeadersVisible = false; trace.SelectionMode = DataGridViewSelectionMode.FullRowSelect; trace.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; trace.BackgroundColor = Color.FromArgb(9, 20, 30); trace.EnableHeadersVisualStyles = false; trace.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 51, 66); trace.ColumnHeadersDefaultCellStyle.ForeColor = ForeColor; trace.DefaultCellStyle.BackColor = trace.BackgroundColor; trace.DefaultCellStyle.ForeColor = ForeColor; trace.DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 76, 98); trace.DefaultCellStyle.SelectionForeColor = ForeColor;
            foreach (string name in new[] { "Visit", "Poll", "Clock ms", "X", "Y", "Goal", "Nav", "Collision", "WP X", "WP Y", "Cursor", "Cycles", "Live" }) { int c = trace.Columns.Add(name, name); trace.Columns[c].MinimumWidth = 60; trace.Columns[c].SortMode = DataGridViewColumnSortMode.NotSortable; }
            trace.CellValueNeeded += delegate(object sender, DataGridViewCellValueEventArgs e) { if (e.RowIndex >= 0 && e.RowIndex < history.Count) e.Value = TraceValue(history[e.RowIndex], e.ColumnIndex); }; content.Controls.Add(trace);
            retained.Name = "navRetained"; retained.AutoSize = true; retained.Dock = DockStyle.Fill; content.Controls.Add(retained);
            var inspect = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill }; inspect.Controls.Add(Caption("Runtime fleet (view only)")); viewed.Name = "navRuntime"; viewed.Minimum = 0; viewed.Maximum = 249; viewed.Value = 16; viewed.Width = 90; inspect.Controls.Add(viewed); content.Controls.Add(inspect);
            details.Name = "navDetails"; details.Multiline = true; details.ReadOnly = true; details.WordWrap = false; details.ScrollBars = ScrollBars.Both; details.Height = 250; details.MinimumSize = new Size(880, 250); details.Dock = DockStyle.Fill; details.BackColor = Color.FromArgb(9, 20, 30); details.ForeColor = ForeColor; content.Controls.Add(details);
            content.Controls.Add(Caption((longMode?"Two long source histories: 1,094 sampled complete states and 16,384 scalar visits match.":"Four controlled source histories: 1,316 complete states and 1,280 scalar visits match.")+"\r\nCost-grid colors, history, trail and controls are modern inspection aids. Source X runs right and Y down.\r\nThe clock advances by a supplied 40 ms per poll; these controls do not establish natural game pacing.\r\nOther obstacles, active fleets, new target search, combat and complete Practice missions remain outside this study."));
            var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(5) }; var close = Button("navClose", "Close"); footer.Controls.Add(close); if(longMode){var pause=Button("navPause","Pause playback");pause.Click+=delegate{StopPlayback("Playback paused.");};footer.Controls.Add(pause);} footer.Controls.Add(Caption(longMode?"Accelerated study playback; focus loss pauses it.":"Manual stepping only; no playback runs in the background.")); root.Controls.Add(footer, 0, 1);
            close.Click += delegate { Close(); }; C<Button>("navLoad").Click += delegate { Safe(delegate { LoadCopy(false); }); }; C<Button>("navReset").Click += delegate { Safe(delegate { LoadCopy(true); }); }; C<Button>("navPrepare").Click += delegate { Safe(Prepare); };
            C<Button>("navStep").Click += delegate { Safe(delegate { Advance(1, false); }); }; C<Button>("nav32").Click += delegate { Safe(delegate { Advance(Math.Min(32, Snapshot.MaximumMotionPolls - Snapshot.MotionPolls), false); }); }; C<Button>("navChange").Click += delegate { Safe(delegate { Advance(128, true); }); }; C<Button>("navFinish").Click += delegate { Safe(delegate { while (Snapshot.CanStep) Remember(Snapshot.Step()); status.Text = "320-poll cap reached; study heap released."; Sync(true); }); };
            seed.SelectedIndexChanged += delegate { Pending(); }; terrain.SelectedIndexChanged += delegate { Pending(); }; viewed.ValueChanged += delegate { Inspect(); }; trace.CurrentCellChanged += delegate { if (!syncing) Inspect(); };
            if(longMode){C<Button>("navPlayDestination").Click+=delegate{StartPlayback(PlayTarget.Destination);};C<Button>("navPlayQueue").Click+=delegate{StartPlayback(PlayTarget.EmptyQueue);};C<Button>("navPlayBoundary").Click+=delegate{StartPlayback(PlayTarget.Boundary);};C<Button>("navPlayEnd").Click+=delegate{StartPlayback(PlayTarget.End);};}timer.Tick+=delegate{StudyTick();}; LoadCopy(false);
        }
        T C<T>(string n) where T : Control { return (T)Controls.Find(n, true)[0]; }
        static Label Caption(string text) { return new Label { Text = text, AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(5, 7, 3, 7) }; }
        static Button Button(string name, string text) { return new Button { Name = name, Text = text, AutoSize = true, MinimumSize = new Size(90, 32), BackColor = SystemColors.Control, ForeColor = SystemColors.ControlText, UseVisualStyleBackColor = true }; }
        static object TraceValue(PracticeInitializedNavigation s, int c) { switch (c) { case 0: return s.RecordIndex; case 1: return s.MotionPolls; case 2: return s.World.Clock; case 3: return s.FleetPosition.X; case 4: return s.FleetPosition.Y; case 5: return s.Goal; case 6: return s.NavigationFlag; case 7: return s.CollisionByte.ToString("X2"); case 8: return s.FirstWaypoint.X; case 9: return s.FirstWaypoint.Y; case 10: return s.Cursor; case 11: return s.CompletedCycles; default: return s.Startup.LiveAllocations; } }
        void Safe(Action action) { try { action(); } catch (Exception e) { StopPlayback("Study stopped: " + e.Message); } }
        void LoadCopy(bool reset) { StopPlayback(null); Snapshot = reset ? Snapshot.Reset() : longMode ? PracticeInitializedNavigation.CreateArrival(tables,programs,map,presets,(uint)seed.SelectedItem) : PracticeInitializedNavigation.Create(tables, programs, map, presets, (uint)seed.SelectedItem, (PracticeIntentTerrainProfile)terrain.SelectedIndex); history.Clear(); history.Add(Snapshot); status.Text = "Prepared. Changes to seed or terrain apply only with Load selected copy."; Sync(true); }
        void Remember(PracticeInitializedNavigation next) { Snapshot = next; history.Add(next); if (history.Count > HistoryLimit) history.RemoveAt(0); }
        void Prepare() { StopPlayback(null); while (!Snapshot.TerrainApplied && Snapshot.CanStep) Remember(Snapshot.Step()); status.Text = "Intent prefix and copied terrain prepared; no movement polls skipped."; Sync(true); }
        static bool Changed(PracticeInitializedNavigation a, PracticeInitializedNavigation b) { return a.FleetPosition != b.FleetPosition || a.FirstWaypoint != b.FirstWaypoint || a.NavigationFlag != b.NavigationFlag || a.CollisionByte != b.CollisionByte || a.Goal != b.Goal || b.IsReleased; }
        void Advance(int count, bool untilChange) { StopPlayback(null); int done = 0; bool changed = false; while (done < count && Snapshot.CanStep) { var before = Snapshot; Remember(Snapshot.Step()); done++; changed = Changed(before, Snapshot); if (untilChange && changed) break; } status.Text = "Advanced " + done + " source visits." + (untilChange && !changed ? " No observed boundary in this batch." : ""); Sync(true); }
        void Pending() { if (Snapshot != null) pending.Text = Snapshot.Startup.StartupSeed != (uint)seed.SelectedItem || (int)Snapshot.TerrainProfile != terrain.SelectedIndex ? "Seed / terrain edit pending — Load selected copy applies it." : "Controls match the applied copy."; }
        void Sync(bool changed)
        {
            if (closing || IsDisposed || Disposing) return; Pending(); var s = Snapshot;
            foreach (string name in new[] { "navPrepare", "navStep", "nav32", "navChange", "navFinish" }) C<Button>(name).Enabled = s.CanStep&&!IsPlaying;
            C<Button>("navPrepare").Enabled &= !s.TerrainApplied; C<Button>("nav32").Enabled &= s.TerrainApplied && s.MotionPolls < s.MaximumMotionPolls; C<Button>("navChange").Enabled &= s.TerrainApplied; C<Button>("navStep").Text = s.MotionPolls == s.MaximumMotionPolls ? "Release study heap" : s.TerrainApplied ? "1 normal poll" : "Next source visit";
            summary.Text = "Applied seed " + s.Startup.StartupSeed + " · " + s.TerrainProfile + " · intent visits " + s.IntentVisits + "/6 · terrain " + (s.TerrainApplied ? "applied" : "pending preparation") + "\r\nFleet 16 " + s.FleetPosition + " · cached destination " + s.Destination + " · waypoint " + s.FirstWaypoint + "\r\nMotion polls " + s.MotionPolls + "/"+s.MaximumMotionPolls+" · supplied clock " + s.World.Clock + " ms · phase " + s.PhaseCounter + " · cursor " + s.Cursor + " / cycles " + s.CompletedCycles + "\r\nTask " + s.TaskKind + " / goal " + s.Goal + " · navigation " + s.NavigationFlag + " · collision byte 0x" + s.CollisionByte.ToString("X2") + " (FE terrain / FF clear) · live leases " + s.Startup.LiveAllocations + "\r\n" + (s.IsReleased ? "Released; all 16,250 leases freed. Copied bytes remain inspectable." : "Source selection F14 / U20; actor F16. No task11 substitution. Original terrain files remain intact.");
            if(longMode){summary.Text+="\r\nDerived poll witnesses: position "+(s.FirstDestinationPoll==0?"not reached":s.FirstDestinationPoll.ToString())+" · navigation cleared "+(s.NavigationClearedPoll==0?"not yet":s.NavigationClearedPoll.ToString())+" · first empty queue "+(s.FirstEmptyQueuePoll==0?"not yet":s.FirstEmptyQueuePoll.ToString())+" · deadline "+s.Deadline;SyncPlaybackActions();}
            if (changed) { syncing = true; try { trace.RowCount = history.Count; trace.CurrentCell = trace.Rows[history.Count - 1].Cells[0]; trace.FirstDisplayedScrollingRowIndex = Math.Max(0, history.Count - Math.Max(1, trace.DisplayedRowCount(false))); trace.Invalidate(); } finally { syncing = false; } }
            retained.Text = "Retained " + history.Count + " of at most 192 inspection states. Earlier rows are dropped. Selecting a row does not change the applied copy."; Inspect();
        }
        void Inspect()
        {
            if (closing || IsDisposed || Disposing || Snapshot == null || history.Count == 0) return; int row = trace.CurrentCell == null ? history.Count - 1 : trace.CurrentCell.RowIndex; if (row < 0 || row >= history.Count) return;
            var s = history[row]; chart.State = s; chart.Invalidate(); int slot = (int)viewed.Value, p = slot * 312; var r = s.World.CopyRuntimePool(); var text = new StringBuilder();
            text.AppendLine("Viewing history poll " + s.MotionPolls + " / current applied poll " + Snapshot.MotionPolls + ". Selection is an inspection aid.");
            text.AppendLine("Fleet16 " + s.FleetPosition + "; first waypoint " + s.FirstWaypoint + "; cached destination " + s.Destination + ".");
            text.AppendLine("Copied obstacle: " + (s.Obstacle.HasValue ? s.Obstacle.Value.ToString() + (s.TerrainApplied ? " applied" : " not yet applied") : s.TerrainProfile == PracticeIntentTerrainProfile.Clear ? "none (clear baseline)" : "awaiting cached destination") + ".");
            text.AppendLine("Task " + s.TaskKind + "; goal " + s.Goal + "; navigation " + s.NavigationFlag + "; collision 0x" + s.CollisionByte.ToString("X2") + "; prephase outcome " + (s.NavigationOutcome.HasValue ? s.NavigationOutcome.ToString() : "idle") + ".");
            text.AppendLine("Movement outcome " + (s.MovementOutcome.HasValue ? s.MovementOutcome.ToString() : "actor not visited") + "; speed WORD " + s.SpeedWord + "; heading WORD " + s.HeadingWord + "; intent byte " + s.IntentByte + ".");
            text.AppendLine("Runtime fleet " + slot + ": task " + BitConverter.ToInt32(r, p) + "; link 0x" + BitConverter.ToUInt32(r, p + 204).ToString("X8") + "; table 0x" + BitConverter.ToUInt32(r, p + 208).ToString("X8") + "; flag +284 0x" + r[p + 284].ToString("X2") + "; navigation +304 " + BitConverter.ToInt32(r, p + 304) + ".");
            text.AppendLine("Only actor16's 64 × 64 X-major byte grid may change; all other initialized rows and normalized table identities remain preserved.");
            text.AppendLine("Source phase " + s.PhaseBefore + " → " + s.PhaseCounter + "; RNG " + s.World.RandomState + "; live / freed leases " + s.Startup.LiveAllocations + " / " + s.Startup.FreedAllocations + ".");
            text.AppendLine("This supplied one-obstacle comparison does not establish natural map navigation, other collision kinds, target planning or a complete Practice mission."); if(longMode){text.AppendLine("Derived poll witnesses — position:"+s.FirstDestinationPoll+", navigation clear:"+s.NavigationClearedPoll+", first empty queue:"+s.FirstEmptyQueuePoll+". Zero means not observed yet.");text.AppendLine("Clock "+s.World.Clock+"; deadline "+s.Deadline+". Goal3 holds at equality; a strictly later aligned owner visit emits the cached point.");} details.Text = text.ToString();
        }
        static bool WaitBoundary(PracticeInitializedNavigation before,PracticeInitializedNavigation next)
        {return before.Goal!=next.Goal||before.Deadline!=next.Deadline||next.Goal==3&&next.World.Clock==(uint)next.Deadline||next.IsReleased;}
        void SyncPlaybackActions()
        {
            if(!longMode||Snapshot==null||closing||IsDisposed||Disposing)return;
            foreach(string name in new[]{"navPlayDestination","navPlayQueue","navPlayBoundary","navPlayEnd"})C<Button>(name).Enabled=Snapshot.CanStep&&!IsPlaying;
            C<Button>("navPlayDestination").Enabled&=Snapshot.FirstDestinationPoll==0;C<Button>("navPlayQueue").Enabled&=Snapshot.FirstEmptyQueuePoll==0;C<Button>("navPause").Enabled=IsPlaying;
        }
        void StartPlayback(PlayTarget target)
        {
            Safe(delegate{StopPlayback(null);if(!longMode||!Snapshot.CanStep)return;if(target==PlayTarget.Destination&&Snapshot.FirstDestinationPoll!=0||target==PlayTarget.EmptyQueue&&Snapshot.FirstEmptyQueuePoll!=0){status.Text="That boundary is already recorded; Reset starts another comparison.";return;}playback=target;status.Text="Accelerated study playback. Pause, focus loss, Load, Reset or Close stops it.";timer.Start();Sync(false);});
        }
        internal void StudyTick()
        {
            if(closing||IsDisposed||Disposing||!IsPlaying)return;
            Safe(delegate{for(int n=0;n<8&&IsPlaying&&Snapshot.CanStep;n++){var before=Snapshot;Remember(Snapshot.Step());if(playback==PlayTarget.Destination&&Snapshot.FirstDestinationPoll!=0||playback==PlayTarget.EmptyQueue&&Snapshot.FirstEmptyQueuePoll!=0||playback==PlayTarget.Boundary&&WaitBoundary(before,Snapshot)||Snapshot.IsReleased)StopPlayback(Snapshot.IsReleased?"8,192-poll cap reached; study heap released.":"Requested source boundary reached at poll "+Snapshot.MotionPolls+".");}Sync(true);});
        }
        void StopPlayback(string message)
        {
            playback=PlayTarget.Stopped;if(closing||IsDisposed||Disposing)return;timer.Stop();if(message!=null)status.Text=message;if(Snapshot!=null)Sync(false);
        }
        internal void PauseForFocusLoss(){if(IsPlaying)StopPlayback("Playback paused on focus loss; it will not resume automatically.");}
        internal bool StudyKey(Keys key, bool down) { if (key != Keys.Enter && key != Keys.Escape) return false; if (!down) { held.Remove(key); return true; } if (!held.Add(key)) return true; if (key == Keys.Escape) Close(); else Safe(delegate { LoadCopy(false); }); return true; }
        protected override bool ProcessCmdKey(ref Message m, Keys key) { if (StudyKey(key & Keys.KeyCode, true)) return true; return base.ProcessCmdKey(ref m, key); }
        protected override void OnKeyUp(KeyEventArgs e) { if (StudyKey(e.KeyCode, false)) e.Handled = true; base.OnKeyUp(e); }
        protected override void OnActivated(EventArgs e) { base.OnActivated(e); foreach (Keys key in new[] { Keys.Enter, Keys.Escape }) if ((GetAsyncKeyState((int)key) & 0x8000) != 0) held.Add(key); }
        protected override void OnDeactivate(EventArgs e){if(!closing)PauseForFocusLoss();base.OnDeactivate(e);} protected override void OnFormClosing(FormClosingEventArgs e) { closing = true;playback=PlayTarget.Stopped;timer.Stop(); base.OnFormClosing(e); } protected override void Dispose(bool disposing){if(disposing){closing=true;playback=PlayTarget.Stopped;timer.Stop();timer.Dispose();}base.Dispose(disposing);}

        sealed class RouteChart : Panel
        {
            internal PracticeInitializedNavigation State;
            readonly SolidBrush[] cellBrushes=new SolidBrush[256]; internal RouteChart() { DoubleBuffered = true; BackColor = Color.FromArgb(8, 22, 32); for(int n=0;n<256;n++)cellBrushes[n]=new SolidBrush(CellColor(n)); } protected override void Dispose(bool disposing){if(disposing)foreach(var brush in cellBrushes)if(brush!=null)brush.Dispose();base.Dispose(disposing);}
            static Color CellColor(int value) { return value == 255 ? Color.FromArgb(95, 40, 37) : value == 254 ? Color.FromArgb(28, 45, 58) : value == 205 ? Color.FromArgb(48, 49, 64) : Color.FromArgb(22, 70 + Math.Min(value, 150), 100); }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e); var s = State; if (s == null) return; var g = e.Graphics; var grid = s.CopyGrid(); const int left = 20, top = 35, size = 5, lx = 385, ly = 55, local = 40;
                g.DrawString("Actor16 source cost grid · X → / Y ↓", Font, Brushes.WhiteSmoke, left, 8);
                for (int x = 0; x < 64; x++) for (int y = 0; y < 64; y++) g.FillRectangle(cellBrushes[grid.Cell(x,y)], left + x * size, top + y * size, size, size);
                using (var p = new Pen(Color.FromArgb(80, 105, 120))) g.DrawRectangle(p, left, top, 320, 320);
                var path = s.CopyTrail(); using (var p = new Pen(Color.Gold, 2)) for (int n = 1; n < path.Length; n++) g.DrawLine(p, left + path[n - 1].X / 2f, top + path[n - 1].Y / 2f, left + path[n].X / 2f, top + path[n].Y / 2f);
                if (s.TerrainApplied && s.Obstacle.HasValue) using (var p = new Pen(Color.OrangeRed, 2)) g.DrawRectangle(p, left + s.Obstacle.Value.X / 2f - 3, top + s.Obstacle.Value.Y / 2f - 3, 7, 7);
                g.FillEllipse(Brushes.Gold, left + s.FleetPosition.X / 2f - 3, top + s.FleetPosition.Y / 2f - 3, 7, 7);
                int cx = s.FleetPosition.X / 10, cy = s.FleetPosition.Y / 10;
                g.DrawString("Local grid · costs in hex · historical poll " + s.MotionPolls, Font, Brushes.WhiteSmoke, lx, 8);
                for (int x = -3; x <= 3; x++) for (int y = -3; y <= 3; y++)
                {
                    int gx = cx + x, gy = cy + y, px = lx + (x + 3) * local, py = ly + (y + 3) * local;
                    int value = gx < 0 || gy < 0 || gx >= 64 || gy >= 64 ? 255 : grid.Cell(gx, gy);
                    g.FillRectangle(cellBrushes[value], px, py, local - 1, local - 1);
                    g.DrawString(value.ToString("X2"), Font, Brushes.WhiteSmoke, px + 7, py + 5);
                    if (x == 0 && y == 0) using (var p = new Pen(Color.Gold, 2)) g.DrawRectangle(p, px + 1, py + 1, local - 3, local - 3);
                    if (s.FirstWaypoint.X >= 0 && gx == s.FirstWaypoint.X / 10 && gy == s.FirstWaypoint.Y / 10) using (var p = new Pen(Color.Cyan, 2)) g.DrawRectangle(p, px + 4, py + 4, local - 9, local - 9);
                    if (s.TerrainApplied && s.Obstacle.HasValue && gx == s.Obstacle.Value.X / 10 && gy == s.Obstacle.Value.Y / 10) using (var p = new Pen(Color.OrangeRed, 2)) { g.DrawLine(p, px + 3, py + 3, px + local - 3, py + local - 3); g.DrawLine(p, px + local - 3, py + 3, px + 3, py + local - 3); }
                }
                g.DrawString("Gold: fleet cell / recorded trail\nCyan: first waypoint cell\nRed cross: copied obstacle\nFF: blocked · FE: unvisited\nCD: untouched initialized byte\n\nLocal center cell " + cx + ", " + cy + "\nFleet " + s.FleetPosition + "\nWaypoint " + s.FirstWaypoint + "\n\nColors and cell outlines\nare modern inspection aids.", Font, Brushes.WhiteSmoke, 690, 65);
                g.DrawString("CD is opaque initialized data before route construction; it is not a recovered traversability value.", Font, Brushes.WhiteSmoke, 20, 365);
            }
        }
    }
}



