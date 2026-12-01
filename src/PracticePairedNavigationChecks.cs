using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Security.Cryptography;

namespace FleetLab
{
    internal static class PracticePairedNavigationChecks
    {
        static void Need(bool b, string message) { if (!b) throw new InvalidDataException(message); }
        static string Hash(byte[] b) { using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(b)).Replace("-", ""); }
        static string Digest(PracticePairedNavigation s) { using (var m = new MemoryStream()) { using (var w = new BinaryWriter(m)) { s.WriteOriginalPacket(w); w.Flush(); Need(m.Length == 2034956, "Complete paired terrain packet"); return Hash(m.ToArray()); } } }
        const string Header = "Poll,Clock,Cursor,Cycles,SelectedFlag,X,Y,Heading,Speed,Intent,WaypointX,WaypointY,Task,Goal,Navigation,Notifications,Phase,Deadline,Random";
        static string Scalar(PracticePairedNavigation s, int actor)
        {
            var f = s.Fleet(actor); return string.Join(",", new[] { s.MotionPolls.ToString(), s.World.Clock.ToString(), s.Cursor.ToString(), s.CompletedCycles.ToString(), "37", f.Position.X.ToString(), f.Position.Y.ToString(), f.HeadingWord.ToString(), f.SpeedWord.ToString(), f.IntentByte.ToString(), f.FirstWaypoint.X.ToString(), f.FirstWaypoint.Y.ToString(), f.TaskKind.ToString(), f.Goal.ToString(), f.NavigationFlag.ToString(), "0", s.PhaseCounter.ToString(), unchecked((uint)f.Deadline).ToString(), s.World.RandomState.ToString() });
        }
        internal static void Run(Action<string, Action> check, string assets)
        {
            string programs = Path.Combine(Path.GetDirectoryName(assets), "Programs"); var tables = PracticeReinforcementTables.Load(programs);
            var map = File.ReadAllBytes(Path.Combine(assets, "Graphics", "BSSB202.SCN")); var presets = File.ReadAllBytes(Path.Combine(assets, "Graphics", "WORLDDOM.FLT"));
            Func<uint, PracticeIntentTerrainProfile, PracticePairedNavigation> create = delegate(uint seed, PracticeIntentTerrainProfile profile) { return PracticePairedNavigation.Create(tables, programs, map, presets, seed, profile); };
            check("Paired navigation matches1316 complete original states and2560 nineteen-field actor observations", delegate
            {
                int packets = 0, context = 0, scalars = 0;
                foreach (uint seed in new[] { 731u, 0u }) foreach (var profile in new[] { PracticeIntentTerrainProfile.Clear, PracticeIntentTerrainProfile.SingleCopiedObstacle })
                {
                    var s = create(seed, profile); var a = new StringBuilder(Header + "\r\n"); var b = new StringBuilder(Header + "\r\n");
                    while (true)
                    {
                        var row = PairedNavigation1369Goldens.Packets[packets++].Split(',');
                        Need(int.Parse(row[0]) == s.Startup.CorpusProfile && int.Parse(row[1]) == (int)profile && int.Parse(row[2]) == s.RecordIndex && int.Parse(row[4]) == s.MotionPolls, "Original paired navigation context/order");
                        Need(row[5] == Digest(s), "Complete original paired navigation state " + seed + "/" + profile + "/" + s.RecordIndex);
                        if (s.IsReleased) break; s = s.Step();
                        if (s.MotionPolls > 0 && !s.IsReleased) { a.Append(Scalar(s, 16)).Append("\r\n"); b.Append(Scalar(s, 17)).Append("\r\n"); scalars += 2; }
                    }
                    Need(Hash(Encoding.UTF8.GetBytes(a.ToString())) == PairedNavigation1369Goldens.Scalars[context++] && Hash(Encoding.UTF8.GetBytes(b.ToString())) == PairedNavigation1369Goldens.Scalars[context++], "Both complete actor histories");
                    Need(s.RecordIndex == 328 && s.MotionPolls == 320 && s.PhaseCounter == 512 && s.World.Clock == 57146 && s.Startup.LiveAllocations == 0 && s.Startup.FreedAllocations == 16250, "Original paired navigation lifecycle");
                }
                Need(packets == 1316 && context == 8 && scalars == 2560, "Four contexts / 1280 world polls");
            });
            check("Actor16 collision and route begin while actor17 moves through the same original batches", delegate
            {
                var s = create(731, PracticeIntentTerrainProfile.SingleCopiedObstacle); while (!s.TerrainApplied) s = s.Step();
                Need(s.Obstacle == new Point(230, 410) && s.RecordIndex == 7 && s.Fleet(17).FirstWaypoint == new Point(80, 360), "Explicit copied overlay after paired prefix");
                s = s.Step().Step().Step(); Need(s.Fleet(16).Position == new Point(230, 420) && s.World.CopyFleetPool()[16 * 492 + 482] == 254 && s.Fleet(17).Position == new Point(227, 252), "Blocked actor16 / admitted actor17 on poll3");
                s = s.Step(); Need(s.Fleet(16).NavigationFlag == 1 && s.Fleet(17).NavigationFlag == 0, "Only actor16 route starts on poll4");
                s = s.Step(); Need(s.Fleet(16).FirstWaypoint == new Point(240, 420) && s.Fleet(16).TaskKind == 2 && s.SelectedWaypoint == -1, "Original detour point / task2 retained");
            });
            check("Paired clear and obstacle histories preserve actor17 endpoints shared RNG and distinct actor16 paths", delegate
            {
                foreach (uint seed in new[] { 731u, 0u })
                {
                    var clear = create(seed, PracticeIntentTerrainProfile.Clear); var blocked = create(seed, PracticeIntentTerrainProfile.SingleCopiedObstacle);
                    while (clear.MotionPolls < 320) clear = clear.Step(); while (blocked.MotionPolls < 320) blocked = blocked.Step();
                    Need(clear.Fleet(17).Position == blocked.Fleet(17).Position && blocked.Fleet(17).Position == (seed == 731 ? new Point(197, 272) : new Point(417, 190)), "Independent original actor17 endpoint");
                    Need(clear.Fleet(16).Position == (seed == 731 ? new Point(230, 398) : new Point(262, 222)) && blocked.Fleet(16).Position == (seed == 731 ? new Point(250, 410) : new Point(260, 210)), "Original paired actor16 baseline / detour endpoints");
                    Need(clear.World.RandomState == blocked.World.RandomState && clear.Fleet(16).NavigationFlag == 0 && blocked.Fleet(16).NavigationFlag == 1 && blocked.Fleet(17).NavigationFlag == 0 && blocked.Fleet(17).SpeedWord == 5, "Shared random / navigation isolation");
                }
            });
            check("Paired navigation owns terrain grid and heap exports resets completely and preserves earlier bounded APIs", delegate
            {
                var s = create(0, PracticeIntentTerrainProfile.SingleCopiedObstacle); string initial = Digest(s); for (int n = 0; n < 20; n++) s = s.Step(); string before = Digest(s);
                s.CopyGrid().CopyCells()[0] ^= 1; s.CopyOrders()[0] ^= 1; s.CopyCandidateScratch()[0] ^= 1; s.CopySharedTail()[0] ^= 1; s.Startup.CopyHeapRows()[0] ^= 1; s.World.CopyTerrainPool()[0] ^= 1;
                Need(Digest(s) == before && Digest(s.Reset()) == initial, "Immutable exports and applied reset");
                int rejected = 0; foreach (Action action in new Action[] { delegate { create(1, PracticeIntentTerrainProfile.Clear); }, delegate { create(731, (PracticeIntentTerrainProfile)2); }, delegate { s.Fleet(18); } }) try { action(); } catch (NotSupportedException) { rejected++; } catch (ArgumentOutOfRangeException) { rejected++; }
                Need(rejected == 3 && PracticePairedIntent.MaximumPolls == 128 && PracticeInitializedNavigation.MaximumPolls == 320, "Earlier contracts retain their limits");
                while (!s.IsReleased) s = s.Step(); bool stopped = false; try { s.Step(); } catch (InvalidOperationException) { stopped = true; } Need(stopped, "No update after released heap");
            });
        }
    }
}
