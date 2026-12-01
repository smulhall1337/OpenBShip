using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticePairedNavigationFormChecks
    {
        static T C<T>(Form f, string n) where T : Control { return (T)f.Controls.Find(n, true)[0]; }
        static void Need(bool b, string text) { if (!b) throw new Exception(text); }
        static void Click(Form f, string n) { C<Button>(f, n).PerformClick(); Application.DoEvents(); }
        internal static void Run(Action<string, Action> check, string assets, Form owner)
        {
            string programs = Path.Combine(Path.GetDirectoryName(assets), "Programs");
            check("Paired collision inspector prepares explicit terrain then blocks16 while17 moves", delegate
            {
                using (var parent = new PracticePairedIntentStudy(programs)) using (var f = new PracticePairedNavigationStudy(programs))
                {
                    Need(parent.Controls.Find("pairNavigationStudy", true).Length == 1, "Discoverable separate paired collision entry"); f.Show(owner); Application.DoEvents();
                    Need(!C<ComboBox>(f, "pairNavPhase").Enabled && (uint)C<ComboBox>(f, "pairNavPhase").SelectedItem == 32, "Closed original first phase32");
                    Click(f, "pairNavPrepare"); Need(f.Snapshot.RecordIndex == 7 && f.Snapshot.TerrainApplied && f.Snapshot.MotionPolls == 0 && f.Snapshot.Obstacle == new Point(230, 410), "Six intent visits then explicit overlay");
                    for (int n = 0; n < 3; n++) Click(f, "pairNavStep"); Need(f.Snapshot.Fleet(16).Position == new Point(230, 420) && f.Snapshot.Fleet(17).Position == new Point(227, 252) && C<Label>(f, "pairNavSummary").Text.Contains("collision 0xFE"), "Both actor feedback on collision poll");
                }
            });
            check("Paired collision inspector exposes navigation start and detour while preserving task2", delegate
            {
                using (var f = new PracticePairedNavigationStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); Click(f, "pairNavPrepare"); for (int n = 0; n < 4; n++) Click(f, "pairNavStep");
                    Need(f.Snapshot.Fleet(16).NavigationFlag == 1 && f.Snapshot.Fleet(17).NavigationFlag == 0, "Only actor16 navigation");
                    Click(f, "pairNavStep"); Need(f.Snapshot.Fleet(16).FirstWaypoint == new Point(240, 420) && f.Snapshot.Fleet(16).TaskKind == 2, "Original route emission");
                    var applied = f.Snapshot; C<ComboBox>(f, "pairNavActor").SelectedIndex = 1; C<DataGridView>(f, "pairNavTrace").CurrentCell = C<DataGridView>(f, "pairNavTrace").Rows[0].Cells[0];
                    Need(Object.ReferenceEquals(applied, f.Snapshot) && C<TextBox>(f, "pairNavDetails").Text.Contains("F17 position") && C<TextBox>(f, "pairNavDetails").Text.Contains("Viewing record 0"), "View-only actor/history");
                }
            });
            check("Paired collision pending terrain seed reset and held Enter retain applied context", delegate
            {
                using (var f = new PracticePairedNavigationStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); Click(f, "pairNavPrepare"); C<ComboBox>(f, "pairNavTerrain").SelectedIndex = 0; C<ComboBox>(f, "pairNavSeed").SelectedIndex = 1;
                    Click(f, "pairNavReset"); Need(f.Snapshot.Startup.StartupSeed == 731 && f.Snapshot.TerrainProfile == PracticeIntentTerrainProfile.SingleCopiedObstacle && f.Snapshot.RecordIndex == 0 && C<Label>(f, "pairNavPending").Text.Contains("pending"), "Reset retains applied overlay and seed");
                    f.StudyKey(Keys.Enter, false); f.StudyKey(Keys.Enter, true); Need(f.Snapshot.Startup.StartupSeed == 0 && f.Snapshot.TerrainProfile == PracticeIntentTerrainProfile.Clear, "Enter loads pending profile");
                    C<ComboBox>(f, "pairNavTerrain").SelectedIndex = 1; f.StudyKey(Keys.Enter, true); Need(f.Snapshot.TerrainProfile == PracticeIntentTerrainProfile.Clear, "Held Enter ignored"); f.StudyKey(Keys.Enter, false);
                }
            });
            check("Paired collision completes both actors releases heap and keeps Close visible at minimum size", delegate
            {
                using (var f = new PracticePairedNavigationStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); C<ComboBox>(f, "pairNavSeed").SelectedIndex = 1; Click(f, "pairNavLoad"); Click(f, "pairNavFinish");
                    Need(f.Snapshot.MotionPolls == 320 && f.Snapshot.IsReleased && f.Snapshot.Startup.LiveAllocations == 0 && f.Snapshot.Fleet(16).Position == new Point(260, 210) && f.Snapshot.Fleet(17).Position == new Point(417, 190), "Original seed0 blocked endpoints and cleanup");
                    Need(C<DataGridView>(f, "pairNavTrace").Rows.Count == 329 && !C<Button>(f, "pairNavFinish").Enabled && !C<Button>(f, "pairNav32").Enabled, "Bounded complete history / no post-release advance");
                    f.ClientSize = new Size(960, 650); C<ComboBox>(f, "pairNavActor").SelectedIndex = 1; var details = C<TextBox>(f, "pairNavDetails"); details.Focus(); C<Panel>(f, "pairNavScroll").ScrollControlIntoView(details); Application.DoEvents();
                    var close = C<Button>(f, "pairNavClose"); Need(details.ReadOnly && f.ClientRectangle.Contains(new Rectangle(f.PointToClient(close.PointToScreen(Point.Empty)), close.Size)), "Scrollable readonly details / fixed Close");
                    C<DataGridView>(f, "pairNavTrace").CurrentCell = null; Click(f, "pairNavClose"); Need(f.IsDisposed || !f.Visible, "Clean close without current row");
                }
            });
        }
        static void Save(Form f, string output, string name) { Application.DoEvents(); using (var b = new Bitmap(f.Width, f.Height)) { f.DrawToBitmap(b, new Rectangle(Point.Empty, f.Size)); b.Save(Path.Combine(output, name + ".png"), System.Drawing.Imaging.ImageFormat.Png); } }
        internal static int SavePreviews(string assets, string output)
        {
            try
            {
                Directory.CreateDirectory(output);
                using (var f = new PracticePairedNavigationStudy(Path.Combine(Path.GetDirectoryName(assets), "Programs")))
                {
                    f.ShowInTaskbar = false; f.StartPosition = FormStartPosition.Manual; f.Location = new Point(-20000, -20000); f.Show(); Application.DoEvents();
                    Save(f, output, "01-initial-pair"); Click(f, "pairNavPrepare"); Save(f, output, "02-copied-obstacle");
                    for (int n = 0; n < 3; n++) Click(f, "pairNavStep"); Save(f, output, "03-collision-actor17-moving");
                    Click(f, "pairNavStep"); Click(f, "pairNavStep"); Save(f, output, "04-detour-point"); Click(f, "pairNavFinish"); Save(f, output, "05-blocked-endpoints");
                    f.ClientSize = new Size(960, 650); C<ComboBox>(f, "pairNavActor").SelectedIndex = 1; C<TextBox>(f, "pairNavDetails").Focus(); C<Panel>(f, "pairNavScroll").AutoScrollPosition = new Point(0, C<Panel>(f, "pairNavScroll").VerticalScroll.Maximum); Save(f, output, "06-minimum-actor17");
                    f.ClientSize = new Size(1240, 940); C<ComboBox>(f, "pairNavTerrain").SelectedIndex = 0; Click(f, "pairNavLoad"); Click(f, "pairNavFinish"); C<Button>(f, "pairNavClose").Focus(); C<Panel>(f, "pairNavScroll").AutoScrollPosition = Point.Empty; Save(f, output, "07-clear-baseline-endpoints");
                    C<ComboBox>(f, "pairNavSeed").SelectedIndex = 1; C<ComboBox>(f, "pairNavTerrain").SelectedIndex = 1; Click(f, "pairNavLoad"); Click(f, "pairNavFinish"); Save(f, output, "08-seed0-blocked-endpoints"); f.Close();
                }
                return 0;
            }
            catch (Exception e) { File.WriteAllText(Path.Combine(output, "Error.txt"), e.ToString()); return 1; }
        }
    }
}
