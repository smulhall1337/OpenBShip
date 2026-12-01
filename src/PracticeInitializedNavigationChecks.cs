using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Security.Cryptography;

namespace FleetLab
{
    internal static class PracticeInitializedNavigationChecks
    {
        static void Need(bool value, string message) { if (!value) throw new InvalidDataException(message); }
        static string Hash(byte[] bytes) { using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-", ""); }
        internal static string Digest(PracticeInitializedNavigation s)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new BinaryWriter(stream, Encoding.UTF8, true)) s.WriteOriginalPacket(writer);
                Need(stream.Length == 2034956, "Complete initialized navigation packet extent"); return Hash(stream.ToArray());
            }
        }
        static string Scalar(PracticeInitializedNavigation s)
        {
            return string.Join(",", new[] { s.MotionPolls.ToString(), s.World.Clock.ToString(), s.Cursor.ToString(), s.CompletedCycles.ToString(), "37",
                s.FleetPosition.X.ToString(), s.FleetPosition.Y.ToString(), s.HeadingWord.ToString(), s.SpeedWord.ToString(), s.IntentByte.ToString(),
                s.FirstWaypoint.X.ToString(), s.FirstWaypoint.Y.ToString(), s.TaskKind.ToString(), s.Goal.ToString(), s.NavigationFlag.ToString(), "0" });
        }
        internal static void Run(Action<string, Action> check, string assets)
        {
            string programs = Path.Combine(Path.GetDirectoryName(assets), "Programs"); var tables = PracticeReinforcementTables.Load(programs);
            var map = File.ReadAllBytes(Path.Combine(assets, "Graphics", "BSSB202.SCN"));
            var presets = File.ReadAllBytes(Path.Combine(assets, "Graphics", "WORLDDOM.FLT"));
            Func<uint, PracticeIntentTerrainProfile, PracticeInitializedNavigation> create = delegate(uint seed, PracticeIntentTerrainProfile profile)
            { return PracticeInitializedNavigation.Create(tables, programs, map, presets, seed, profile); };
            check("Initialized task2 navigation matches1316 original complete states and1280 scalar visits", delegate
            {
                int packet = 0, context = 0, scalars = 0;
                foreach (uint seed in new[] { 731u, 0u }) foreach (var profile in new[] { PracticeIntentTerrainProfile.Clear, PracticeIntentTerrainProfile.SingleCopiedObstacle })
                {
                    var s = create(seed, profile);
                    using (var stream = new MemoryStream())
                    {
                        using (var writer = new StreamWriter(stream, new UTF8Encoding(false), 4096, true))
                        {
                            writer.NewLine = "\r\n"; writer.WriteLine("Poll,Clock,Cursor,Cycles,SelectedFlag,X,Y,Heading,Speed,Intent,WaypointX,WaypointY,Task,Goal,Navigation,Notifications");
                            while (true)
                            {
                                var row = NavigationIntent1329Goldens.Packets[packet++].Split(',');
                                Need(int.Parse(row[0]) == s.Startup.CorpusProfile && int.Parse(row[1]) == (int)profile && int.Parse(row[2]) == s.RecordIndex && int.Parse(row[4]) == s.MotionPolls, "Original navigation profile/frame/poll");
                                Need(row[5] == Digest(s), "Original initialized navigation packet seed" + seed + "/profile" + profile + "/frame" + s.RecordIndex);
                                if (s.IsReleased) break;
                                s = s.Step();
                                if (s.MotionPolls != 0 && !s.IsReleased) { writer.WriteLine(Scalar(s)); scalars++; }
                            }
                        }
                        Need(Hash(stream.ToArray()) == NavigationIntent1329Goldens.Scalars[context++], "Whole original sixteen-field scalar history");
                    }
                    Need(s.RecordIndex == 328 && s.World.Clock == 57146 && s.PhaseCounter == 512 && s.Cursor == 40 && s.CompletedCycles == 10 && s.Startup.LiveAllocations == 0 && s.Startup.FreedAllocations == 16250, "Source endpoint and cleanup");
                }
                Need(packet == 1316 && scalars == 1280 && context == 4, "Entire four-history corpus");
            });
            check("Initialized collision holds movement then builds grid and emits recovered detour", delegate
            {
                var s = create(731, PracticeIntentTerrainProfile.SingleCopiedObstacle);
                while (!s.TerrainApplied) s = s.Step(); Need(s.Obstacle == new Point(230, 410) && s.TaskKind == 2 && s.Startup.SelectedFleet == 14 && s.Startup.SelectedUnit == 20, "Copied obstacle and actual source identity");
                for (int n = 0; n < 3; n++) s = s.Step();
                Need(s.MotionPolls == 3 && s.FleetPosition == new Point(230, 420) && s.CollisionByte == 254 && s.NavigationFlag == 0, "Original blocked first move");
                s = s.Step(); Need(s.NavigationFlag == 1 && s.CollisionByte == 255 && s.FirstWaypoint == s.FleetPosition && s.NavigationOutcome == PracticeQueuedNavigationOutcome.Started, "Original navigation bootstrap");
                s = s.Step(); Need(s.FirstWaypoint == new Point(240, 420) && s.TaskKind == 2 && s.Goal == 4, "Original detour neighbor without task conversion");
                while (s.MotionPolls < 320) s = s.Step(); Need(s.FleetPosition == new Point(250, 410) && s.FirstWaypoint == new Point(250, 400) && s.NavigationFlag == 1, "Original final detour segment");
            });
            check("Initialized route updates only actor heap rows and preserves independent exports", delegate
            {
                var s = create(0, PracticeIntentTerrainProfile.SingleCopiedObstacle); while (!s.TerrainApplied) s = s.Step(); var before = s;
                var rows = before.Startup.CopyHeapRows(); var tablesBefore = Hash(before.Startup.CopyHeapTables()); string original = Digest(before);
                for (int n = 0; n < 5; n++) s = s.Step(); var after = s.Startup.CopyHeapRows(); int changes = 0;
                for (int n = 0; n < rows.Length; n++) if (rows[n] != after[n]) { Need(n >= 16 * 4096 && n < 17 * 4096, "Only actor16 route rows change"); changes++; }
                Need(changes > 0 && tablesBefore == Hash(s.Startup.CopyHeapTables()) && original == Digest(before), "Immutable initial heap and preserved normalized tables");
                string digest = Digest(s); s.CopyGrid().CopyCells()[0] ^= 1; s.CopyOrders()[0] ^= 1; s.CopyCandidateScratch()[0] ^= 1; s.CopySharedTail()[0] ^= 1; s.CopyTrail()[0] = Point.Empty; s.World.CopyTerrainPool()[0] ^= 1; s.Startup.CopyHeapRows()[0] ^= 1;
                Need(Digest(s) == digest && s.InitialPosition == new Point(240, 200), "Defensive copied exports");
            });
            check("Initialized navigation remains closed and legacy task11 entry rejects task2", delegate
            {
                int rejected = 0; var changed = (byte[])map.Clone(); changed[0] ^= 1;
                foreach (Action a in new Action[] { delegate { create(1, PracticeIntentTerrainProfile.Clear); }, delegate { create(731, (PracticeIntentTerrainProfile)2); }, delegate { PracticeInitializedNavigation.Create(tables, programs, changed, presets, 731, PracticeIntentTerrainProfile.Clear); } })
                    try { a(); } catch (NotSupportedException) { rejected++; }
                var s = create(731, PracticeIntentTerrainProfile.SingleCopiedObstacle); string initial = Digest(s); while (s.MotionPolls < 4) s = s.Step();
                var bytes = new byte[78560]; s.World.CopyRuntimePool().CopyTo(bytes, 0); s.CopySharedTail().CopyTo(bytes, 78000); var shared = new PracticeAiSharedBacking(bytes);
                try { PracticeGoalRoute.Build(s.CopyGrid(), s.World.CopyFleetPool(), s.World.CopyTerrainPool(), shared, (int)s.World.Clock, 32000, 2); } catch (NotSupportedException) { rejected++; }
                Need(rejected == 4, "Unsupported inputs and public legacy task guard retained");
                while (!s.IsReleased) s = s.Step(); Need(Digest(s.Reset()) == initial && !s.Reset().TerrainApplied && s.Reset().CopyTrail().Length == 1, "Complete reset after cleanup");
                bool stopped = false; try { s.Step(); } catch (InvalidOperationException) { stopped = true; } Need(stopped, "No post-release advancement");
            });
        }
    }
}
