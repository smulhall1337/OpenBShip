using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace FleetLab
{
    // A finite viewer of supplied original key-message histories. Study controls
    // never inject OS input or become messages in the compared source history.
    internal sealed class PracticeKeyHistoryStudy : Form
    {
        readonly PracticeKeyHistoryModel model;
        readonly FlowLayoutPanel actions = new FlowLayoutPanel();
        readonly Label status = new Label();
        readonly TextBox keys = new TextBox(), details = new TextBox();
        readonly HistoryCanvas canvas = new HistoryCanvas();
        readonly List<PracticeKeyHistorySnapshot> visits = new List<PracticeKeyHistorySnapshot>();
        readonly HashSet<Keys> held = new HashSet<Keys>();
        readonly Font mono = new Font(FontFamily.GenericMonospace, 9f);
        bool closing, syncing, fontDisposed;
        internal PracticeKeyHistorySnapshot State { get; private set; }
        internal PracticeKeyMessageState DisplayedState { get { var phases = State.CopyPhases(); return phases.Length == 0 ? State.State : phases[Math.Min(ViewedPhase, phases.Length - 1)].State; } }
        internal int LoadedScenario { get; private set; }
        internal int ViewedPhase { get; private set; }
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);

        internal PracticeKeyHistoryStudy(PracticeKeyHistoryModel source)
        {
            if (source == null) throw new ArgumentNullException("source");
            model = source; Name = "keyHistoryStudy"; Text = "Keyboard histories - copied event and held state";
            Font = SystemFonts.MessageBoxFont; AutoScaleMode = AutoScaleMode.Dpi; KeyPreview = true;
            ClientSize = new Size(1140, 820); MinimumSize = SizeFromClientSize(new Size(1000, 700));
            StartPosition = FormStartPosition.CenterParent; BackColor = Color.FromArgb(10, 24, 34); ForeColor = Color.WhiteSmoke;
            status.Name = "keyHistoryStatus"; status.Dock = DockStyle.Top; status.Height = 140; status.Padding = new Padding(12, 8, 8, 4);
            var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8), FlowDirection = FlowDirection.RightToLeft };
            var close = Button("keyHistoryClose", "Close study"); close.Width = 120; close.Click += delegate { Close(); }; footer.Controls.Add(close);
            var notes = Button("keyHistoryDetailsJump", "Source details"); notes.Width = 150; notes.Click += delegate { Reveal(details); }; footer.Controls.Add(notes);
            var top = Button("keyHistoryActionsJump", "Actions"); top.Width = 110; top.Click += delegate { if (closing) return; actions.AutoScrollPosition = Point.Empty; C<Button>("keyHistoryReset").Focus(); }; footer.Controls.Add(top);
            var split = new SplitContainer { Dock = DockStyle.Fill, Size = new Size(1140, 632), FixedPanel = FixedPanel.Panel2, SplitterDistance = 744, SplitterWidth = 7, Panel1MinSize = 480, Panel2MinSize = 360 };
            Controls.Add(split); Controls.Add(status); Controls.Add(footer);
            canvas.Name = "keyHistoryCanvas"; canvas.Dock = DockStyle.Fill; split.Panel1.Controls.Add(canvas);
            actions.Name = "keyHistoryControls"; actions.Dock = DockStyle.Fill; actions.AutoScroll = true; actions.WrapContents = false; actions.FlowDirection = FlowDirection.TopDown; actions.Padding = new Padding(8); split.Panel2.Controls.Add(actions);
            Add(new Label { Text = "A separate copied history. Choose a plan, then Load. Enter advances this study; it does not send an original key message.", Height = 56 });
            var next = Button("keyHistoryNext", "One supplied visit"); next.Height = 42; next.Click += delegate { Advance(); }; Add(next);
            var finish = Button("keyHistoryComplete", "Complete remaining visits"); finish.Click += delegate { Complete(); }; Add(finish);
            var reset = Button("keyHistoryReset", "Reset loaded history"); reset.Click += delegate { ResetStudy(); }; Add(reset);
            Add(new Label { Text = "Supplied message history", Height = 22 });
            var plan = new ComboBox { Name = "keyHistoryScenario", DropDownStyle = ComboBoxStyle.DropDownList };
            for (int n = 0; n < 9; n++) plan.Items.Add(n + ": " + PracticeKeyHistoryModel.Name(n)); plan.SelectedIndex = 1; Add(plan);
            var load = Button("keyHistoryLoad", "Load selected history"); load.Click += delegate { LoadSelected(); }; Add(load);
            Add(new Label { Text = "Pending choices do not alter the loaded history. Reset restores the loaded choice. Visits have no established time unit.", Height = 54 });
            Add(new Label { Text = "Inspect a phase of the last visit (read only)", Height = 22 });
            var phase = new ComboBox { Name = "keyHistoryPhase", DropDownStyle = ComboBoxStyle.DropDownList };
            phase.SelectedIndexChanged += delegate { if (closing || syncing || State == null) return; ViewedPhase = Math.Max(0, phase.SelectedIndex); SyncView(); }; Add(phase);
            keys.Name = "keyHistoryKeys"; keys.Multiline = true; keys.ReadOnly = true; keys.Font = mono; keys.Height = 140; keys.ScrollBars = ScrollBars.Horizontal; keys.WordWrap = false; keys.BackColor = Color.FromArgb(12, 30, 42); keys.ForeColor = ForeColor; Add(keys);
            details.Name = "keyHistoryDetails"; details.Multiline = true; details.ReadOnly = true; details.ScrollBars = ScrollBars.Vertical; details.Height = 340; details.BackColor = keys.BackColor; details.ForeColor = ForeColor; Add(details); Add(new Panel { Height = 24 });
            split.Panel2.Resize += delegate { Fit(); }; FormClosing += delegate { closing = true; held.Clear(); }; Deactivate += delegate { held.Clear(); };
            Fit(); LoadSelected();
        }
        static Button Button(string name, string text)
        {
            var b = new Button { Name = name, Text = text, Height = 33, Width = 330, BackColor = Color.FromArgb(28, 57, 75), ForeColor = Color.WhiteSmoke, UseVisualStyleBackColor = false };
            b.EnabledChanged += delegate { b.BackColor = b.Enabled ? Color.FromArgb(28, 57, 75) : Color.FromArgb(230, 235, 239); }; return b;
        }
        void Add(Control c) { c.Width = 330; c.Margin = new Padding(0, 0, 0, 6); actions.Controls.Add(c); }
        T C<T>(string n) where T : Control { return (T)Controls.Find(n, true)[0]; }
        void Fit() { if (closing || IsDisposed || Disposing) return; foreach (Control c in actions.Controls) c.Width = Math.Max(310, actions.ClientSize.Width - 30); }
        void Reveal(Control c)
        {
            if (closing || IsDisposed || Disposing) return; actions.ScrollControlIntoView(c); c.Focus();
            if (c == details) { details.Select(0, 0); details.ScrollToCaret(); }
            int overflow = c.Bottom - actions.ClientSize.Height + actions.Padding.Bottom;
            if (overflow > 0) actions.AutoScrollPosition = new Point(0, -actions.AutoScrollPosition.Y + overflow);
        }
        internal void LoadSelected()
        {
            if (closing || IsDisposed || Disposing) return; LoadedScenario = C<ComboBox>("keyHistoryScenario").SelectedIndex;
            State = model.Create(LoadedScenario); visits.Clear(); Sync(); actions.AutoScrollPosition = Point.Empty; C<Button>("keyHistoryNext").Focus();
        }
        internal void ResetStudy()
        {
            if (closing || IsDisposed || Disposing || State == null) return; C<ComboBox>("keyHistoryScenario").SelectedIndex = LoadedScenario;
            State = model.Reset(State); visits.Clear(); Sync(); actions.AutoScrollPosition = Point.Empty; C<Button>("keyHistoryNext").Focus();
        }
        internal void Advance()
        {
            if (closing || IsDisposed || Disposing || State == null || !State.CanAdvance) return;
            State = model.Advance(State); visits.Add(State); Sync();
        }
        internal void Complete()
        {
            if (closing || IsDisposed || Disposing || State == null) return;
            int bound = PracticeKeyHistoryModel.Length(LoadedScenario);
            for (int n = 0; n < bound && State.CanAdvance; n++) Advance();
            if (State.CanAdvance) throw new InvalidOperationException("History exceeded its declared finite length.");
        }
        void Sync()
        {
            if (closing || IsDisposed || Disposing) return; syncing = true;
            try
            {
                var p = C<ComboBox>("keyHistoryPhase"); p.Items.Clear(); var phases = State.CopyPhases();
                if (phases.Length == 0) p.Items.Add("Waiting: before the first supplied visit");
                else foreach (var phase in phases) p.Items.Add(phase.Name);
                p.Enabled = phases.Length != 0; p.SelectedIndex = p.Items.Count - 1; ViewedPhase = p.SelectedIndex;
                C<Button>("keyHistoryNext").Enabled = C<Button>("keyHistoryComplete").Enabled = State.CanAdvance;
            }
            finally { syncing = false; }
            SyncView();
        }
        void SyncView()
        {
            if (closing || IsDisposed || Disposing || State == null) return;
            var phases = State.CopyPhases(); var shown = phases.Length == 0 ? State.State : phases[Math.Min(ViewedPhase, phases.Length - 1)].State;
            string phaseName = phases.Length == 0 ? "Waiting" : phases[Math.Min(ViewedPhase, phases.Length - 1)].Name;
            var b = model.Baseline;
            status.Text = "Separate keyboard history | Fleet " + b.Fleet + " / Unit " + b.Unit + " / weapon " + b.Weapon + " | scales " + b.ScaleX + " / " + b.ScaleY +
                "\r\nLoaded: " + PracticeKeyHistoryModel.Name(LoadedScenario) + " | visits " + State.Visits + " / " + PracticeKeyHistoryModel.Length(LoadedScenario) + " | source state " + shown.GameState +
                "\r\nViewing " + phaseName + " | goal " + shown.GoalX + "," + shown.GoalY + " | camera " + shown.CameraX + "," + shown.CameraY +
                "\r\nSource pick " + shown.Hit + " / retained index " + shown.RosterIndex + " | parent world and ammunition stay held." +
                "\r\nEnter: one supplied visit. Escape: close. No OS input, sound or movie is played.";
            var k = new StringBuilder("Raw key    Cache   Held\r\n");
            foreach (int key in new[] { 0x25, 0x27, 0x26, 0x28 }) k.Append("0x").Append(key.ToString("X2")).Append("          ").Append(shown.Cache(key)).Append("      ").Append(shown.Held(key)).Append("\r\n");
            k.Append("Cache is an event; held is separate."); keys.Text = k.ToString();
            var text = new StringBuilder();
            text.AppendLine(State.Visits == 0 ? "No source messages applied yet." : "Last supplied visit: " + PracticeKeyHistoryModel.Messages(LoadedScenario, State.Visits - 1));
            text.AppendLine("\r\nKeydown sets cache 2. A fresh press sets held 1; repeat leaves held unchanged. Keyup clears held but leaves the cached event. The aging visit decrements signed-positive cache bytes once. Cache 2 becomes 1, then 0 without a new keydown. A recent event can still act after release; a held flag can outlive cached movement.");
            text.AppendLine("\r\nKeyboard direction step is 5 when desired zoom is at least 27 and 10 below 27. Mouse-edge panning uses 2 and 10. Each branch clamps goals 0..640 before the next branch; raw game state 20 suppresses the keyboard movement branch.");
            text.AppendLine("\r\nThe last-visit phase selector only inspects retained states: Supplied, each Message, Age, Keyboard, Camera and Pick. Inspecting a phase does not advance or reset the history. A pick remains the previous result until the next diagnostic query.");
            if (shown.Pick != null) text.AppendLine("\r\nLast completed query planes: near " + shown.Pick.NearX + "," + shown.Pick.NearY + "; middle " + shown.Pick.WorldX + "," + shown.Pick.WorldY + "; far " + shown.Pick.FarX + "," + shown.Pick.FarY + ".");
            text.AppendLine("\r\nOriginal boundaries: Wnd 401040 -> keydown 4245E0 / keyup 424640; cache-aging loop 401443..40145F (the verified 28-byte loop is delimited with one RET in the owned experiment); entire cached-keyboard function 4224F0..422B92; explicit camera 408C30; diagnostic picker 4115B0. Seventeen other tested cached-key bytes stay zero. Only the supplied direction histories are supported.");
            text.AppendLine("\r\nThe original whole-frame picker at 410EA5 precedes input. This post-camera query is diagnostic. OS scheduling, physical repeat/focus behavior, arbitrary keyboard commands, the original world renderer and a natural complete frame are outside this study. Visits have no established time unit. Native experiment clock/RNG sentinels are not copied into the parent simulation.");
            text.AppendLine("\r\nDiagram, colours and visit list are modern inspection aids. Gold is the initial supplied goal, cyan is the selected-fleet centre, green is the displayed camera and magenta is the last completed query when inside the plot. They do not reproduce the original world scene. Parent selection, zoom and history stay unchanged.");
            details.Text = text.ToString(); details.Select(0, 0); canvas.Set(b, visits.ToArray(), State, shown);
        }
        internal bool StudyKey(Keys key, bool down)
        {
            if (key != Keys.Enter && key != Keys.Escape) return false;
            if (closing || IsDisposed || Disposing) return true;
            if (!down) { held.Remove(key); return true; }
            if (held.Add(key)) { if (key == Keys.Escape) Close(); else Advance(); } return true;
        }
        internal void SynchronizeHeldKeys(bool enter, bool escape)
        { if (closing || IsDisposed || Disposing) return; if (enter) held.Add(Keys.Enter); else held.Remove(Keys.Enter); if (escape) held.Add(Keys.Escape); else held.Remove(Keys.Escape); }
        protected override bool ProcessCmdKey(ref Message m, Keys key) { if (StudyKey(key & Keys.KeyCode, true)) return true; return base.ProcessCmdKey(ref m, key); }
        protected override void OnKeyUp(KeyEventArgs e) { if (StudyKey(e.KeyCode, false)) e.Handled = true; base.OnKeyUp(e); }
        protected override void OnActivated(EventArgs e) { base.OnActivated(e); if (!closing) SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter) & 0x8000) != 0, (GetAsyncKeyState((int)Keys.Escape) & 0x8000) != 0); }
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing && !fontDisposed) { fontDisposed = true; mono.Dispose(); } }

        sealed class HistoryCanvas : Control
        {
            int initialX, initialY; PracticeFleetSelectionSnapshot baseline; PracticeKeyHistorySnapshot[] visits; PracticeKeyMessageState shown;
            internal HistoryCanvas() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.FromArgb(8, 18, 27); }
            internal void Set(PracticeFleetSelectionSnapshot b, PracticeKeyHistorySnapshot[] v, PracticeKeyHistorySnapshot h, PracticeKeyMessageState s) { baseline = b; visits = (PracticeKeyHistorySnapshot[])v.Clone(); shown = s; var initial = h.Owner.Create(h.Scenario).State; initialX = initial.GoalX; initialY = initial.GoalY; Invalidate(); }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e); if (baseline == null) return; var g = e.Graphics;
                g.DrawString("Modern world-coordinate diagram (not original scene)", Font, Brushes.WhiteSmoke, 12, 12);
                float size = Math.Max(100, Math.Min(Width - 78, Height - 250)), left = 45, top = 42, scale = size / 640;
                for (int n = 0; n <= 4; n++) { float p = n * 160 * scale; g.DrawLine(Pens.DarkSlateGray, left + p, top, left + p, top + size); g.DrawLine(Pens.DarkSlateGray, left, top + p, left + size, top + p); g.DrawString((n * 160).ToString(), Font, Brushes.LightSteelBlue, left + p - 8, top + size + 5); g.DrawString((n * 160).ToString(), Font, Brushes.LightSteelBlue, 8, top + p - 6); }
                g.DrawRectangle(Pens.SlateGray, left, top, size, size);
                g.DrawEllipse(Pens.Cyan, left + baseline.CameraX * scale - 8, top + baseline.CameraY * scale - 8, 16, 16);
                g.DrawRectangle(Pens.Gold, left + initialX * scale - 6, top + initialY * scale - 6, 12, 12);
                g.FillEllipse(Brushes.Lime, left + shown.CameraX * scale - 5, top + shown.CameraY * scale - 5, 10, 10);
                if (shown.Pick != null && shown.Pick.WorldX >= 0 && shown.Pick.WorldX <= 640 && shown.Pick.WorldY >= 0 && shown.Pick.WorldY <= 640) { float x = left + shown.Pick.WorldX * scale, y = top + shown.Pick.WorldY * scale; g.DrawLine(Pens.Magenta, x - 7, y, x + 7, y); g.DrawLine(Pens.Magenta, x, y - 7, x, y + 7); }
                float yText = top + size + 30; g.DrawString("Cyan: centre | Gold: initial goal | Green: displayed camera\nMagenta: last completed source query", Font, Brushes.LightSteelBlue, 12, yText); yText += 38;
                g.DrawString("Completed visits — cache / held for raw key 0x25", Font, Brushes.WhiteSmoke, 12, yText); yText += 20;
                if (visits.Length == 0) g.DrawString("Waiting for the first supplied visit.", Font, Brushes.LightSteelBlue, 12, yText);
                for (int n = 0; n < visits.Length; n++) { var s = visits[n].State; g.DrawString((n + 1) + ":  " + s.Cache(0x25) + " / " + s.Held(0x25) + "    goal " + s.GoalX + "," + s.GoalY + "    camera " + s.CameraX + "," + s.CameraY, Font, Brushes.LightSteelBlue, 12, yText); yText += 16; }
            }
        }
    }
}
