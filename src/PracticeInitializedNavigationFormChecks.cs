using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticeInitializedNavigationFormChecks
    {
        static T C<T>(Form f, string n) where T : Control { return (T)f.Controls.Find(n, true)[0]; }
        static void Need(bool value, string message) { if (!value) throw new Exception(message); }
        static void Click(Form f, string n) { C<Button>(f, n).PerformClick(); Application.DoEvents(); }
        internal static void Run(Action<string, Action> check, string assets, Form owner)
        {
            string programs = Path.Combine(Path.GetDirectoryName(assets), "Programs");
            check("Initialized collision study entry and exact blocked bootstrap visits are inspectable", delegate
            {
                using (var parent = new PracticeInitializedMotionStudy(programs)) using (var f = new PracticeInitializedNavigationStudy(programs))
                {
                    Need(parent.Controls.Find("motionNavigationStudy", true).Length == 1, "Discoverable motion parent entry");
                    f.Show(owner); Application.DoEvents(); Need(f.Snapshot.RecordIndex == 0 && C<DataGridView>(f, "navTrace").VirtualMode, "Initial virtual inspection");
                    Click(f, "navPrepare"); Need(f.Snapshot.RecordIndex == 7 && f.Snapshot.MotionPolls == 0 && f.Snapshot.Obstacle == new Point(230, 410), "Prepared original prefix and copied terrain");
                    for (int n = 0; n < 3; n++) Click(f, "navStep"); Need(f.Snapshot.CollisionByte == 254 && f.Snapshot.FleetPosition == new Point(230, 420), "Blocked source move");
                    Click(f, "navStep"); Need(f.Snapshot.NavigationFlag == 1 && f.Snapshot.FirstWaypoint == f.Snapshot.FleetPosition, "Bootstrap source point");
                    Click(f, "navStep"); Need(f.Snapshot.FirstWaypoint == new Point(240, 420) && f.Snapshot.TaskKind == 2, "Recovered detour preserves task");
                    C<DataGridView>(f, "navTrace").CurrentCell = C<DataGridView>(f, "navTrace").Rows[10].Cells[0];
                    Need(C<TextBox>(f, "navDetails").Text.Contains("history poll 3 / current applied poll 5"), "Historical collision inspection does not replace current state");
                }
            });
            check("Initialized navigation seed terrain pending reset and Enter edges retain applied copy", delegate
            {
                using (var f = new PracticeInitializedNavigationStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); Click(f, "navPrepare"); Click(f, "nav32");
                    C<ComboBox>(f, "navSeed").SelectedIndex = 1; C<ComboBox>(f, "navTerrain").SelectedIndex = 0;
                    Need(f.Snapshot.Startup.StartupSeed == 731 && f.Snapshot.TerrainProfile == PracticeIntentTerrainProfile.SingleCopiedObstacle && C<Label>(f, "navPending").Text.Contains("pending"), "Edits pending");
                    Click(f, "navReset"); Need(f.Snapshot.MotionPolls == 0 && !f.Snapshot.TerrainApplied && f.Snapshot.Startup.StartupSeed == 731 && f.Snapshot.TerrainProfile == PracticeIntentTerrainProfile.SingleCopiedObstacle, "Reset keeps applied profile");
                    f.StudyKey(Keys.Enter, false); f.StudyKey(Keys.Enter, true); Need(f.Snapshot.Startup.StartupSeed == 0 && f.Snapshot.TerrainProfile == PracticeIntentTerrainProfile.Clear, "Enter applies choices");
                    C<ComboBox>(f, "navSeed").SelectedIndex = 0; f.StudyKey(Keys.Enter, true); Need(f.Snapshot.Startup.StartupSeed == 0, "Held Enter ignored"); f.StudyKey(Keys.Enter, false);
                }
            });
            check("Initialized navigation finish bounds history release and baseline comparison", delegate
            {
                using (var f = new PracticeInitializedNavigationStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); Click(f, "navFinish"); Need(f.Snapshot.MotionPolls == 320 && f.Snapshot.FleetPosition == new Point(250, 410) && f.Snapshot.FirstWaypoint == new Point(250, 400) && f.Snapshot.IsReleased && f.Snapshot.Startup.LiveAllocations == 0, "Original obstacle endpoint and release");
                    Need(C<DataGridView>(f, "navTrace").Rows.Count == 192 && !C<Button>(f, "navStep").Enabled && !C<Button>(f, "navFinish").Enabled, "Bounded completed controls");
                    C<ComboBox>(f, "navTerrain").SelectedIndex = 0; Click(f, "navLoad"); Click(f, "navFinish"); Need(f.Snapshot.FleetPosition == new Point(230, 398) && f.Snapshot.Goal == 2 && f.Snapshot.NavigationFlag == 0, "Compared clear baseline endpoint");
                }
            });
            check("Initialized navigation minimum scrolling runtime view and close remain usable", delegate
            {
                using (var f = new PracticeInitializedNavigationStudy(programs))
                {
                    f.Show(owner); Application.DoEvents(); Click(f, "navPrepare"); Click(f, "navChange"); Need(f.Snapshot.MotionPolls == 3 && f.Snapshot.CollisionByte == 254, "Next change reaches collision");
                    f.ClientSize = new Size(960, 650); C<NumericUpDown>(f, "navRuntime").Value = 14; var details = C<TextBox>(f, "navDetails"); details.Focus(); C<Panel>(f, "navScroll").ScrollControlIntoView(details); Application.DoEvents();
                    Need(details.ReadOnly && details.Text.Contains("Runtime fleet 14") && C<Panel>(f, "navScroll").VerticalScroll.Visible, "Scrolled runtime inspection");
                    var close = C<Button>(f, "navClose"); Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(close.PointToScreen(Point.Empty)), close.Size)), "Fixed Close inside client");
                    C<DataGridView>(f, "navTrace").CurrentCell = null; Click(f, "navClose"); Need(f.IsDisposed || !f.Visible, "Clean close with cleared selection");
                }
            });
        }
        static void Save(Form f, string output, string name) { Application.DoEvents(); using (var b = new Bitmap(f.Width, f.Height)) { f.DrawToBitmap(b, new Rectangle(Point.Empty, f.Size)); b.Save(Path.Combine(output, name + ".png"), System.Drawing.Imaging.ImageFormat.Png); } }
        internal static int SavePreviews(string assets, string output)
        {
            try
            {
                Directory.CreateDirectory(output);
                using (var f = new PracticeInitializedNavigationStudy(Path.Combine(Path.GetDirectoryName(assets), "Programs")))
                {
                    f.ShowInTaskbar = false; f.StartPosition = FormStartPosition.Manual; f.Location = new Point(-20000, -20000); f.Show(); Application.DoEvents(); Save(f, output, "01-prepared");
                    Click(f, "navPrepare"); Save(f, output, "02-waypoint-and-obstacle"); Click(f, "navChange"); Save(f, output, "03-blocked-first-move"); Click(f, "navStep"); Save(f, output, "04-route-bootstrap"); Click(f, "navStep"); Save(f, output, "05-first-detour-point");
                    for (int n = 0; n < 4; n++) Click(f, "nav32"); Save(f, output, "06-detour-travel"); Click(f, "navFinish"); Save(f, output, "07-released-detour");
                    f.ClientSize = new Size(960, 650); C<NumericUpDown>(f, "navRuntime").Value = 14; C<TextBox>(f, "navDetails").Focus(); C<Panel>(f, "navScroll").AutoScrollPosition = new Point(0, C<Panel>(f, "navScroll").VerticalScroll.Maximum); Save(f, output, "08-minimum-runtime14");
                    f.ClientSize = new Size(1240, 940); C<ComboBox>(f, "navSeed").SelectedIndex = 1; Click(f, "navLoad"); Click(f, "navFinish"); C<Button>(f, "navClose").Focus(); C<Panel>(f, "navScroll").AutoScrollPosition = Point.Empty; f.PerformLayout(); Save(f, output, "09-seed0-detour");
                    C<ComboBox>(f, "navTerrain").SelectedIndex = 0; Click(f, "navLoad"); Click(f, "navFinish"); Save(f, output, "10-clear-baseline"); f.Close();
                }
                return 0;
            }
            catch (Exception e) { File.WriteAllText(Path.Combine(output, "Error.txt"), e.ToString()); return 1; }
        }
    }
}
