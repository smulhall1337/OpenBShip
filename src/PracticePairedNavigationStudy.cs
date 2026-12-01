using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab
{
    // Manual, bounded comparison of two initialized original actors. The viewer
    // owns a copy; neither history selection nor pending edits mutate that copy.
    internal sealed class PracticePairedNavigationStudy : Form
    {
        readonly string programs;
        readonly PracticeReinforcementTables tables;
        readonly byte[] map, presets;
        readonly ComboBox seed = new ComboBox(), phase = new ComboBox(), terrain = new ComboBox(), viewed = new ComboBox();
        readonly Label pending = new Label(), summary = new Label();
        readonly TextBox details = new TextBox();
        readonly DataGridView trace = new DataGridView();
        readonly PairMap chart = new PairMap();
        readonly List<PracticePairedNavigation> history = new List<PracticePairedNavigation>();
        readonly HashSet<Keys> held = new HashSet<Keys>();
        bool syncing, closing;
        internal PracticePairedNavigation Snapshot { get; private set; }
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);

        internal PracticePairedNavigationStudy(string programs)
        {
            this.programs = programs; tables = PracticeReinforcementTables.Load(programs);
            string graphics = Path.Combine(Path.GetDirectoryName(programs), "Assets", "Graphics");
            map = File.ReadAllBytes(Path.Combine(graphics, "BSSB202.SCN"));
            presets = File.ReadAllBytes(Path.Combine(graphics, "WORLDDOM.FLT"));
            Name = "pairedNavigationStudy"; Text = "Two fleets with collision · copied original navigation";
            ClientSize = new Size(1240, 940); MinimumSize = SizeFromClientSize(new Size(960, 650));
            AutoScaleMode = AutoScaleMode.Dpi; Font = SystemFonts.MessageBoxFont;
            BackColor = Color.FromArgb(12, 25, 36); ForeColor = Color.WhiteSmoke;
            StartPosition = FormStartPosition.CenterParent; KeyPreview = true;
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); Controls.Add(root);
            var scroll = new Panel { Name = "pairNavScroll", Dock = DockStyle.Fill, AutoScroll = true }; root.Controls.Add(scroll, 0, 0);
            var content = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, MinimumSize = new Size(920, 0), Padding = new Padding(14) };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); scroll.Controls.Add(content);
            content.Controls.Add(Caption("Two initialized fleets share original owner order and movement batches; only fleet16 may navigate.\r\nSix intent visits → apply copied clear / one-obstacle terrain → 320 supplied polls → release. This is a partial Practice study."));
            var choices = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            choices.Controls.Add(Caption("Startup seed")); Combo(seed, "pairNavSeed", new object[] { 731u, 0u }, 0); choices.Controls.Add(seed);
            choices.Controls.Add(Caption("First owner phase")); Combo(phase, "pairNavPhase", new object[] { 32u }, 0); phase.Enabled=false;choices.Controls.Add(phase);choices.Controls.Add(Caption("Copied terrain"));Combo(terrain,"pairNavTerrain",new object[]{"Clear baseline","One obstacle for F16"},1);terrain.Width=180;choices.Controls.Add(terrain);
            choices.Controls.Add(Caption("Inspect actor (view only)")); Combo(viewed, "pairNavActor", new object[] { 16, 17 }, 0); choices.Controls.Add(viewed); content.Controls.Add(choices);
            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            foreach (var item in new[] { new[] { "pairNavLoad", "Load selected copy" }, new[] { "pairNavReset", "Reset applied copy" }, new[] { "pairNavPrepare", "Prepare waypoints + terrain" }, new[] { "pairNavStep", "Next source visit" }, new[] { "pairNav32", "32 normal polls" }, new[] { "pairNavFinish", "Finish + release" } }) actions.Controls.Add(Button(item[0], item[1]));
            var arrival=Button("pairNavArrival","Arrival + wait with two fleets (separate copy)...");actions.Controls.Add(arrival);
            arrival.Click+=delegate{using(var form=new PracticePairedArrivalStudy(programs)){form.ShowDialog(this);}};
            content.Controls.Add(actions); pending.Name = "pairNavPending"; pending.AutoSize = true; pending.Dock = DockStyle.Fill; pending.Padding = new Padding(4, 6, 4, 6); content.Controls.Add(pending);
            summary.Name = "pairNavSummary"; summary.AutoSize = true; summary.Dock = DockStyle.Fill; summary.MinimumSize = new Size(880, 155); summary.Padding = new Padding(8); summary.BackColor = Color.FromArgb(26, 51, 66); content.Controls.Add(summary);
            chart.Name = "pairNavMap"; chart.Dock = DockStyle.Fill; chart.Height = 355; chart.MinimumSize = new Size(880, 355); content.Controls.Add(chart);
            trace.Name = "pairNavTrace"; trace.Dock = DockStyle.Fill; trace.Height = 235; trace.MinimumSize = new Size(880, 235); trace.ReadOnly = true;
            trace.AllowUserToAddRows = false; trace.AllowUserToDeleteRows = false; trace.AllowUserToResizeRows = false; trace.MultiSelect = false;
            trace.RowHeadersVisible = false; trace.SelectionMode = DataGridViewSelectionMode.FullRowSelect; trace.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            trace.BackgroundColor = Color.FromArgb(9, 20, 30); trace.EnableHeadersVisualStyles = false;
            trace.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 51, 66); trace.ColumnHeadersDefaultCellStyle.ForeColor = ForeColor;
            trace.DefaultCellStyle.BackColor = trace.BackgroundColor; trace.DefaultCellStyle.ForeColor = ForeColor;
            trace.DefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 76, 98); trace.DefaultCellStyle.SelectionForeColor = ForeColor;
            foreach (string name in new[] { "Record", "Phase", "Poll", "Clock ms", "F16 X,Y", "Goal16", "F17 X,Y", "Goal17", "UI requests", "RNG" }) { int c = trace.Columns.Add(name, name); trace.Columns[c].SortMode = DataGridViewColumnSortMode.NotSortable; }
            content.Controls.Add(trace);
            details.Name = "pairNavDetails"; details.Multiline = true; details.ReadOnly = true; details.WordWrap = false; details.ScrollBars = ScrollBars.Both;
            details.Height = 240; details.MinimumSize = new Size(880, 240); details.Dock = DockStyle.Fill; details.BackColor = trace.BackgroundColor; details.ForeColor = ForeColor; content.Controls.Add(details);
            content.Controls.Add(Caption("Evidence: 1,316 complete original states and 2,560 nineteen-field actor observations across four controlled histories.\r\nThe original rosters and speed words 3 / 5 are retained. Other fleets, terrain, visibility and policies are prepared comparison inputs.\r\nColors, map, local zooms and history are modern inspection aids. The compared F16 obstacle is supported; other collisions, combat, arrival, natural pacing and complete Practice remain outside this study.\r\nHistory selection and actor selection affect inspection only. Source selection remains F14 / U20; Classic settings are separate."));
            var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(5) };
            var close = Button("pairNavClose", "Close"); close.Click += delegate { Close(); }; footer.Controls.Add(close); footer.Controls.Add(Caption("Manual stepping only · no background playback")); root.Controls.Add(footer, 0, 1);
            C<Button>("pairNavLoad").Click += delegate { LoadCopy(false); }; C<Button>("pairNavReset").Click += delegate { LoadCopy(true); };
            C<Button>("pairNavPrepare").Click += delegate { while (!Snapshot.TerrainApplied && Snapshot.CanStep) Remember(Snapshot.Step()); Sync(); };
            C<Button>("pairNavStep").Click += delegate { Advance(1); }; C<Button>("pairNav32").Click += delegate { Advance(Math.Min(32, 320 - Snapshot.MotionPolls)); };
            C<Button>("pairNavFinish").Click += delegate { Advance(328); };
            seed.SelectedIndexChanged += delegate { Pending(); }; phase.SelectedIndexChanged += delegate { Pending(); };terrain.SelectedIndexChanged+=delegate{Pending();};
            viewed.SelectedIndexChanged += delegate { Inspect(); }; trace.CurrentCellChanged += delegate { if (!syncing) Inspect(); }; LoadCopy(false);
        }
        T C<T>(string name) where T : Control { return (T)Controls.Find(name, true)[0]; }
        static Label Caption(string text) { return new Label { Text = text, AutoSize = true, Margin = new Padding(5, 7, 3, 7) }; }
        static Button Button(string name, string text) { return new Button { Name = name, Text = text, AutoSize = true, MinimumSize = new Size(90, 32), BackColor = SystemColors.Control, ForeColor = SystemColors.ControlText, UseVisualStyleBackColor = true }; }
        static void Combo(ComboBox box, string name, object[] values, int selected) { box.Name = name; box.Width = 85; box.DropDownStyle = ComboBoxStyle.DropDownList; box.ForeColor = SystemColors.WindowText; box.BackColor = SystemColors.Window; box.Items.AddRange(values); box.SelectedIndex = selected; }
        void LoadCopy(bool reset) { Snapshot = reset ? Snapshot.Reset() : PracticePairedNavigation.Create(tables, programs, map, presets, (uint)seed.SelectedItem, (PracticeIntentTerrainProfile)terrain.SelectedIndex); history.Clear(); history.Add(Snapshot); Sync(); }
        void Remember(PracticePairedNavigation next) { Snapshot = next; history.Add(next); if (history.Count > 329) throw new InvalidDataException("Paired trace exceeded the original 329 records."); }
        void Advance(int count) { for (int n = 0; n < count && Snapshot.CanStep; n++) Remember(Snapshot.Step()); Sync(); }
        void Pending() { if (Snapshot != null) pending.Text = Snapshot.Startup.StartupSeed != (uint)seed.SelectedItem || (int)Snapshot.TerrainProfile != terrain.SelectedIndex ? "Edits pending — Load selected copy applies them; Reset retains the applied profile." : "Controls match the applied copy."; }
        void Sync()
        {
            if (closing || IsDisposed || Disposing) return; var s = Snapshot; var a = s.Fleet(16); var b = s.Fleet(17); Pending();
            C<Button>("pairNavPrepare").Enabled = s.CanStep && !s.TerrainApplied; C<Button>("pairNavStep").Enabled = C<Button>("pairNavFinish").Enabled = s.CanStep;
            C<Button>("pairNav32").Enabled = s.CanStep && s.TerrainApplied && s.MotionPolls < 320;
            C<Button>("pairNavStep").Text = s.MotionPolls == 320 ? "Release study heap" : s.TerrainApplied ? "1 normal poll" : "Next AI intent visit";
            summary.Text = "Applied seed " + s.Startup.StartupSeed + " · first phase " + s.FirstPhase + " · record " + s.RecordIndex + " /328 · intent visits " + s.IntentVisits + " /6 · normal polls " + s.MotionPolls + " /320\r\n"
                + Line(a) + "\r\n" + Line(b) + "\r\nShared RNG " + s.World.RandomState + " · phase " + s.PhaseCounter + " · clock " + s.World.Clock + " ms · queue UI requests this visit " + s.RouteUiRequests
                + "\r\nNext batch cursor " + s.Cursor + " · cycles " + s.CompletedCycles + " · source selection F" + s.Startup.SelectedFleet + " /U" + s.Startup.SelectedUnit + " · selected waypoint " + s.SelectedWaypoint
                + "\r\nTerrain " + s.TerrainProfile + " · " + (s.TerrainApplied?"applied":"pending") + " · F16 collision 0x" + s.World.CopyFleetPool()[16*492+482].ToString("X2") + " · nav outcome " + s.NavigationOutcome + "\r\n" + (s.IsReleased ? "Released: live leases 0 / freed 16,250; retained copied bytes remain inspectable." : "Live initialized leases 16,250. Owner visits precede both movement batches; actor order 16 then 17.");
            syncing = true; try { trace.Rows.Clear(); foreach (var v in history) trace.Rows.Add(v.RecordIndex, v.PhaseCounter, v.MotionPolls, v.World.Clock, XY(v.Fleet(16).Position), v.Fleet(16).Goal, XY(v.Fleet(17).Position), v.Fleet(17).Goal, v.RouteUiRequests, v.World.RandomState); trace.CurrentCell = trace.Rows[history.Count - 1].Cells[0]; trace.FirstDisplayedScrollingRowIndex = Math.Max(0, history.Count - 8); } finally { syncing = false; } Inspect();
        }
        static string XY(Point p) { return p.X + "," + p.Y; }
        static string Line(PracticePairedFleetState f) { return "F" + f.Slot + " position " + XY(f.Position) + " · destination " + (f.Goal >= 2 ? XY(f.Destination) : "not selected") + " · waypoint " + XY(f.FirstWaypoint) + " · task " + f.TaskKind + " / goal " + f.Goal + " · speed word " + f.SpeedWord + " · nav " + f.NavigationFlag; }
        void Inspect()
        {
            if (closing || IsDisposed || Disposing || history.Count == 0) return; int row = trace.CurrentCell == null ? history.Count - 1 : trace.CurrentCell.RowIndex;
            if (row < 0 || row >= history.Count) return; var s = history[row]; chart.State = s; chart.Initial = history[0]; chart.Invalidate(); var f = s.Fleet((int)viewed.SelectedItem);
            var text = new StringBuilder(); text.AppendLine("Viewing record " + s.RecordIndex + " / applied record " + Snapshot.RecordIndex + ". View selection does not change the applied copy.");
            text.AppendLine(Line(f)); text.AppendLine("Deadline " + f.Deadline + "; heading word " + f.HeadingWord + "; intent byte " + f.IntentByte + "; target reference " + f.TargetReference + "; navigation " + f.NavigationFlag + "; table 0x" + f.TableReference.ToString("X8") + ".");
            text.AppendLine("Shared RNG " + s.World.RandomState + "; owner order F16 then F17; UI requests this visit " + s.RouteUiRequests + ".");
            text.AppendLine("Phase " + s.PhaseBefore + " → " + s.PhaseCounter + "; driver called " + s.DriverCalled + "; caller scratch 0x" + s.CallerScratch.ToString("X8") + ".");
            text.AppendLine("Source selection F14 / U20 is distinct from both moving actors. No view-only selection is written into source state.");
            text.AppendLine("First phase32; two source task pushes. Copied terrain: "+s.TerrainProfile+"; overlay "+(s.TerrainApplied?"applied":"pending")+"; obstacle "+s.Obstacle+"; navigation outcome "+s.NavigationOutcome+".");
            text.AppendLine("At poll3, F16 holds at its copied obstacle while F17 moves. F16 starts navigation at4 and emits the detour at5. Clear baseline admits both at3.");
            text.AppendLine("At320: seed731 blocked F16 250,410 / clear230,398; F17 197,272 in both. Seed0 blocked F16 260,210 / clear262,222; F17 417,190 in both.");
            text.AppendLine("1,316 full states across four histories, plus 2,560 actor observations across 1,280 world polls. These are not 2,560 distinct scenarios.");
            text.AppendLine(s.IsReleased ? "Copied heap released: live 0; original payload/link bytes retained for comparison." : "Initialized heap remains live in this copied study; Reset creates a fresh independent profile."); details.Text = text.ToString();
        }
        internal bool StudyKey(Keys key, bool down) { if (key != Keys.Enter && key != Keys.Escape) return false; if (!down) { held.Remove(key); return true; } if (!held.Add(key)) return true; if (key == Keys.Escape) Close(); else LoadCopy(false); return true; }
        protected override bool ProcessCmdKey(ref Message m, Keys key) { return StudyKey(key & Keys.KeyCode, true) || base.ProcessCmdKey(ref m, key); }
        protected override void OnKeyUp(KeyEventArgs e) { if (StudyKey(e.KeyCode, false)) e.Handled = true; base.OnKeyUp(e); }
        protected override void OnActivated(EventArgs e) { base.OnActivated(e); foreach (Keys k in new[] { Keys.Enter, Keys.Escape }) if ((GetAsyncKeyState((int)k) & 0x8000) != 0) held.Add(k); }
        protected override void OnFormClosing(FormClosingEventArgs e) { closing = true; base.OnFormClosing(e); }

        sealed class PairMap : Panel
        {
            internal PracticePairedNavigation State, Initial;
            internal PairMap() { DoubleBuffered = true; BackColor = Color.FromArgb(8, 22, 32); }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e); var s = State; if (s == null || Initial == null) return; var g = e.Graphics;
                const float left = 25, top = 35, side = 290;
                g.DrawString("World X → / Y ↓ · record " + s.RecordIndex, Font, Brushes.WhiteSmoke, 10, 5);
                using (var grid = new Pen(Color.FromArgb(34, 60, 76))) for (int n = 0; n <= 8; n++) { float d = side * n / 8; g.DrawLine(grid, left + d, top, left + d, top + side); g.DrawLine(grid, left, top + d, left + side, top + d); }
                if(s.TerrainApplied&&s.Obstacle.HasValue){var o=s.Obstacle.Value;g.FillRectangle(Brushes.Red,left+o.X*side/640-4,top+o.Y*side/640-4,8,8);g.DrawString("Copied obstacle "+XY(o),Font,Brushes.Salmon,10,335);}
                foreach (int slot in new[] { 16, 17 })
                {
                    var f = s.Fleet(slot); var origin = Initial.Fleet(slot).Position; var brush = slot == 16 ? Brushes.Gold : Brushes.Coral; var color = slot == 16 ? Color.Gold : Color.Coral;
                    float x = left + f.Position.X * side / 640, y = top + f.Position.Y * side / 640;
                    if (f.Goal >= 2) { float dx = left + f.Destination.X * side / 640, dy = top + f.Destination.Y * side / 640; using (var p = new Pen(color)) { p.DashStyle = DashStyle.Dash; g.DrawLine(p, x, y, dx, dy); p.DashStyle = DashStyle.Solid; g.DrawEllipse(p, dx - 5, dy - 5, 10, 10); } g.DrawString("F" + slot + " target " + XY(f.Destination), Font, brush, dx + 7, dy + 3); }
                    g.FillEllipse(brush, x - 5, y - 5, 10, 10); g.DrawString("F" + slot + " " + XY(f.Position), Font, brush, x + 7, y - 15);
                    // Separate local frames share the same scale; the large start
                    // separation must not obscure either fleet's small motion.
                    float cx = slot == 16 ? 460 : 740, cy = 180; const float zoom = 2.5f;
                    using (var grid = new Pen(Color.FromArgb(34, 60, 76))) for (int n = -40; n <= 40; n += 10) { g.DrawLine(grid, cx + n * zoom, cy - 100, cx + n * zoom, cy + 100); g.DrawLine(grid, cx - 100, cy + n * zoom, cx + 100, cy + n * zoom); }
                    g.DrawString("F" + slot + " local · 2.5 px / world unit", Font, brush, cx - 105, 35);
                    float zx = cx + (f.Position.X - origin.X) * zoom, zy = cy + (f.Position.Y - origin.Y) * zoom;
                    using (var p = new Pen(Color.SlateGray, 2)) g.DrawEllipse(p, cx - 5, cy - 5, 10, 10);
                    using (var p = new Pen(color, 2)) g.DrawLine(p, cx, cy, zx, zy); g.FillEllipse(brush, zx - 5, zy - 5, 10, 10);
                    g.DrawString(XY(f.Position), Font, brush, zx + 8, zy - 15);
                    g.DrawString("Start " + XY(origin) + " · speed word " + f.SpeedWord + "\nDelta " + XY(new Point(f.Position.X - origin.X, f.Position.Y - origin.Y)), Font, Brushes.WhiteSmoke, cx - 105, 295);
                }
            }
        }
    }
}
