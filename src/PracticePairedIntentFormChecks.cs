using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticePairedIntentFormChecks
    {
        static T C<T>(Form f, string name) where T : Control { return (T)f.Controls.Find(name, true)[0]; }
        static void Need(bool value, string text) { if (!value) throw new Exception(text); }
        static void Click(Form f, string name) { C<Button>(f, name).PerformClick(); Application.DoEvents(); }
        internal static void Run(Action<string, Action> check, string assets, Form owner)
        {
            string programs = Path.Combine(Path.GetDirectoryName(assets), "Programs");
            check("Paired inspector has separate entry and both original fleets first move on poll3", delegate
            {
                using (var parent = new PracticeInitializedMotionStudy(programs)) using (var f = new PracticePairedIntentStudy(programs))
                {
                    Need(parent.Controls.Find("motionPairedStudy", true).Length == 1, "Separate paired entry"); f.Show(owner); Application.DoEvents();
                    Click(f, "pairPrepare"); Need(f.Snapshot.IntentVisits == 6 && f.Snapshot.MotionPolls == 0 && f.Snapshot.Fleet(16).FirstWaypoint == new Point(250, 0) && f.Snapshot.Fleet(17).FirstWaypoint == new Point(80, 360), "Original shared RNG target assignment");
                    Click(f, "pairStep"); Click(f, "pairStep"); Need(f.Snapshot.Fleet(16).Position == new Point(230, 420) && f.Snapshot.Fleet(17).Position == new Point(230, 250), "No movement before admitted batch");
                    Click(f, "pairStep"); Need(f.Snapshot.Fleet(16).Position == new Point(230, 418) && f.Snapshot.Fleet(17).Position == new Point(227, 252), "Both first movements");
                    Need(C<Label>(f, "pairSummary").Text.Contains("speed word 5") && C<DataGridView>(f, "pairTrace").Rows.Count == 10, "Both actor feedback and bounded trace");
                }
            });
            check("Paired phase hold pending edits reset and held Enter preserve applied inputs", delegate
            {
                using (var f = new PracticePairedIntentStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); C<ComboBox>(f, "pairPhase").SelectedIndex = 0; Click(f, "pairLoad"); Click(f, "pairStep");
                    Need(f.Snapshot.Fleet(16).TaskKind == 0 && f.Snapshot.Fleet(17).TaskKind == 0 && f.Snapshot.RouteUiRequests == 0, "First unaligned phase holds both");
                    Click(f, "pairStep"); Need(f.Snapshot.RouteUiRequests == 2 && f.Snapshot.Fleet(16).TaskKind == 2 && f.Snapshot.Fleet(17).TaskKind == 2, "Two requests on aligned phase");
                    C<ComboBox>(f, "pairSeed").SelectedIndex = 1; Click(f, "pairReset"); Need(f.Snapshot.Startup.StartupSeed == 731 && f.Snapshot.FirstPhase == 31 && f.Snapshot.RecordIndex == 0 && C<Label>(f, "pairPending").Text.Contains("pending"), "Reset uses applied seed / phase");
                    f.StudyKey(Keys.Enter, false); f.StudyKey(Keys.Enter, true); Need(f.Snapshot.Startup.StartupSeed == 0, "Enter applies pending seed");
                    C<ComboBox>(f, "pairSeed").SelectedIndex = 0; f.StudyKey(Keys.Enter, true); Need(f.Snapshot.Startup.StartupSeed == 0, "Held Enter ignored"); f.StudyKey(Keys.Enter, false);
                }
            });
            check("Paired completion retains original endpoints and releases initialized heap", delegate
            {
                using (var f = new PracticePairedIntentStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); C<ComboBox>(f, "pairSeed").SelectedIndex = 1; Click(f, "pairLoad"); Click(f, "pairPrepare");
                    for (int n = 0; n < 4; n++) Click(f, "pair32"); Need(!f.Snapshot.IsReleased && f.Snapshot.MotionPolls == 128 && f.Snapshot.Fleet(16).Position == new Point(248, 208) && f.Snapshot.Fleet(17).Position == new Point(438, 190), "Paired seed0 endpoints before cleanup");
                    Click(f, "pairFinish"); Need(f.Snapshot.IsReleased && f.Snapshot.Startup.LiveAllocations == 0 && C<DataGridView>(f, "pairTrace").Rows.Count == 136, "All original records / cleanup");
                    Need(!C<Button>(f, "pairFinish").Enabled && !C<Button>(f, "pairStep").Enabled && !C<Button>(f, "pair32").Enabled, "No advance after release");
                    Click(f, "pairReset"); Need(f.Snapshot.RecordIndex == 0 && f.Snapshot.Startup.LiveAllocations == 16250, "Independent reset heap");
                }
            });
            check("Paired actor and historical inspection scroll at minimum size without changing live state", delegate
            {
                using (var f = new PracticePairedIntentStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); Click(f, "pairPrepare"); Click(f, "pair32"); var applied = f.Snapshot;
                    var grid = C<DataGridView>(f, "pairTrace"); grid.CurrentCell = grid.Rows[0].Cells[0]; C<ComboBox>(f, "pairActor").SelectedIndex = 1;
                    Need(Object.ReferenceEquals(applied, f.Snapshot) && C<TextBox>(f, "pairDetails").Text.Contains("Viewing record 0") && C<TextBox>(f, "pairDetails").Text.Contains("F17 position"), "View only history / actor");
                    f.ClientSize = new Size(960, 650); var details = C<TextBox>(f, "pairDetails"); details.Focus(); C<Panel>(f, "pairScroll").ScrollControlIntoView(details); Application.DoEvents();
                    var close = C<Button>(f, "pairClose"); Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(close.PointToScreen(Point.Empty)), close.Size)) && details.ReadOnly, "Fixed Close / readonly details");
                    grid.CurrentCell = null; Click(f, "pairClose"); Need(f.IsDisposed || !f.Visible, "Clean close with no current history cell");
                }
            });
        }
        static void Save(Form f, string output, string name) { Application.DoEvents(); using (var b = new Bitmap(f.Width, f.Height)) { f.DrawToBitmap(b, new Rectangle(Point.Empty, f.Size)); b.Save(Path.Combine(output, name + ".png"), System.Drawing.Imaging.ImageFormat.Png); } }
        internal static int SavePreviews(string assets, string output)
        {
            try
            {
                Directory.CreateDirectory(output);
                using (var f = new PracticePairedIntentStudy(Path.Combine(Path.GetDirectoryName(assets), "Programs")))
                {
                    f.ShowInTaskbar = false; f.StartPosition = FormStartPosition.Manual; f.Location = new Point(-20000, -20000); f.Show(); Application.DoEvents();
                    Save(f, output, "01-initial-pair"); Click(f, "pairPrepare"); Save(f, output, "02-both-waypoints");
                    for (int n = 0; n < 3; n++) Click(f, "pairStep"); Save(f, output, "03-first-shared-movement");
                    Click(f, "pairFinish"); Save(f, output, "04-released-pair");
                    f.ClientSize = new Size(960, 650); C<ComboBox>(f, "pairActor").SelectedIndex = 1; C<TextBox>(f, "pairDetails").Focus(); C<Panel>(f, "pairScroll").AutoScrollPosition = new Point(0, C<Panel>(f, "pairScroll").VerticalScroll.Maximum); Save(f, output, "05-minimum-inspection");
                    f.ClientSize = new Size(1240, 940); C<ComboBox>(f, "pairSeed").SelectedIndex = 1; C<ComboBox>(f, "pairPhase").SelectedIndex = 0; Click(f, "pairLoad");
                    C<Button>(f, "pairClose").Focus(); C<Panel>(f, "pairScroll").AutoScrollPosition = Point.Empty; Click(f, "pairStep"); Save(f, output, "06-seed0-phase31-hold");
                    Click(f, "pairStep"); Save(f, output, "07-two-queue-requests"); Click(f, "pairFinish"); Save(f, output, "08-seed0-endpoints"); f.Close();
                }
                return 0;
            }
            catch (Exception e) { File.WriteAllText(Path.Combine(output, "Error.txt"), e.ToString()); return 1; }
        }
    }
}
