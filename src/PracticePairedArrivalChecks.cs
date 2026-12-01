using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace FleetLab
{
    internal static class PracticePairedArrivalChecks
    {
        static void Need(bool condition, string message) { if (!condition) throw new InvalidDataException(message); }
        static string Hash(byte[] bytes) { using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", ""); }
        internal static string Digest(PracticePairedArrival state, int ordinal)
        {
            using (var memory = new MemoryStream())
            {
                using (var writer = new BinaryWriter(memory, Encoding.UTF8, true)) state.WriteOriginalPacket(writer, ordinal);
                Need(memory.Length == 2034956, "Complete original paired-arrival packet extent"); return Hash(memory.ToArray());
            }
        }
        const string Header = "Poll,Clock,Cursor,Cycles,SelectedFlag,X,Y,Heading,Speed,Intent,WaypointX,WaypointY,Task,Goal,Navigation,Notifications,Phase,Deadline,Random";
        static string Scalar(PracticePairedArrival state, int actor)
        {
            var f = state.Fleet(actor);
            return string.Join(",", new[] { state.MotionPolls.ToString(), state.World.Clock.ToString(), state.Cursor.ToString(), state.CompletedCycles.ToString(),
                "37", f.Position.X.ToString(), f.Position.Y.ToString(), f.HeadingWord.ToString(), f.SpeedWord.ToString(), f.IntentByte.ToString(),
                f.FirstWaypoint.X.ToString(), f.FirstWaypoint.Y.ToString(), f.TaskKind.ToString(), f.Goal.ToString(), f.NavigationFlag.ToString(), "0",
                state.PhaseCounter.ToString(), unchecked((uint)f.Deadline).ToString(), state.World.RandomState.ToString() });
        }

        internal static void Run(Action<string, Action> check, string assets)
        {
            string programs = Path.Combine(Path.GetDirectoryName(assets), "Programs");
            var tables = PracticeReinforcementTables.Load(programs);
            var map = File.ReadAllBytes(Path.Combine(assets, "Graphics", "BSSB202.SCN"));
            var presets = File.ReadAllBytes(Path.Combine(assets, "Graphics", "WORLDDOM.FLT"));
            Func<uint, PracticePairedArrival> create = delegate(uint seed) { return PracticePairedArrival.Create(tables, programs, map, presets, seed); };
            var endings = new Dictionary<uint, PracticePairedArrival>();
            check("Paired arrival matches1263 complete original samples and32768 actor observations across two8192-poll histories", delegate
            {
                int packet = 0, scalar = 0, context = 0;
                foreach (uint seed in new[] { 731u, 0u })
                {
                    var state = create(seed); int ordinal = 0;
                    Action sample = delegate
                    {
                        var expected = PairedArrival1407Goldens.Packets[packet++].Split(',');
                        Need(int.Parse(expected[0]) == state.Startup.CorpusProfile && expected[1] == "1" &&
                            int.Parse(expected[2]) == ordinal && int.Parse(expected[4]) == state.MotionPolls,
                            "Original profile/capture ordinal/poll order");
                        Need(expected[5] == Digest(state, ordinal), "Original complete paired state seed" + seed + "/capture" + ordinal + "/poll" + state.MotionPolls);
                        ordinal++;
                    };
                    sample(); while (!state.TerrainApplied) { state = state.Step(); sample(); }
                    var first = new StringBuilder(Header + "\r\n"); var second = new StringBuilder(Header + "\r\n");
                    while (state.MotionPolls < PracticePairedArrival.MaximumPolls)
                    {
                        state = state.Step(); first.Append(Scalar(state, 16)).Append("\r\n"); second.Append(Scalar(state, 17)).Append("\r\n"); scalar += 2;
                        var next = PairedArrival1407Goldens.Packets[packet].Split(',');
                        if (next[3] == "10" && int.Parse(next[4]) == state.MotionPolls) sample();
                    }
                    Need(Hash(Encoding.UTF8.GetBytes(first.ToString())) == PairedArrival1407Goldens.Scalars[context++] &&
                        Hash(Encoding.UTF8.GetBytes(second.ToString())) == PairedArrival1407Goldens.Scalars[context++], "Both complete original19-field histories");
                    state = state.Step(); sample(); endings.Add(seed, state);
                    Need(state.RecordIndex == 8200 && state.PhaseCounter == 8384 && state.World.Clock == 372026 && state.Cursor == 16 &&
                        state.CompletedCycles == 260 && state.Startup.LiveAllocations == 0 && state.Startup.FreedAllocations == 16250,
                        "Original paired endpoint and heap lifecycle");
                    bool stopped = false; try { state.Step(); } catch (InvalidOperationException) { stopped = true; } Need(stopped, "No update after release");
                }
                Need(packet == 1263 && scalar == 32768 && context == 4, "Exact sampled-state/actor-observation counts,not32768full states");
            });
            check("Both actors retain distinct original collision navigation arrival queue wait equality and emission witnesses", delegate
            {
                Need(endings.Count == 2, "Both independently compared histories required");
                // Original-only export1389. Columns:collision/nav/position/navclear/empty/wait/deadline/equality/emission.
                int[][] expected = { new[] {3,4,6775,6776,6838,6848,350266,7648,7680}, new[] {0,0,1546,0,1546,1568,139066,2368,2400},
                    new[] {3,4,4728,4729,4791,4800,268346,5600,5632}, new[] {2082,2083,2617,2618,2680,2688,183866,3488,3520} };
                int index = 0;
                foreach (uint seed in new[] { 731u, 0u }) foreach (int actor in new[] { 16, 17 })
                {
                    var w = endings[seed].Witness(actor); var e = expected[index++];
                    Need(w.Collision == e[0] && w.NavigationStart == e[1] && w.PositionArrival == e[2] && w.NavigationClear == e[3] &&
                        w.EmptyQueue == e[4] && w.Wait == e[5] && w.Deadline == e[6] && w.Equality == e[7] && w.Emission == e[8],
                        "Original per-actor witnesses seed" + seed + "/actor" + actor);
                }
                Need(endings[0].CopyGrid(17).Cell(25,20) != 205 && endings[731].CopyGrid(17).Cell(25,20) == 205,
                    "Actor17 grid changes only in the independently compared seed0 long route");
            });
            check("Paired arrival snapshots own both grids heap backing and exports and reset the applied profile", delegate
            {
                var state = create(0); string initial = Digest(state, 0); for (int visit = 0; visit < 140; visit++) state = state.Step();
                string before = Digest(state, 128);
                state.CopyGrid(16).CopyCells()[0] ^= 1; state.CopyGrid(17).CopyCells()[0] ^= 1;
                state.CopyOrders()[0] ^= 1; state.CopyCandidateScratch()[0] ^= 1; state.CopySharedTail()[0] ^= 1;
                state.Startup.CopyHeapRows()[17 * 4096] ^= 1; state.World.CopyTerrainPool()[0] ^= 1;
                Need(Digest(state, 128) == before, "Export mutation cannot alter either grid or the full snapshot");
                var reset = state.Reset(); Need(reset.Startup.StartupSeed == 0 && !reset.TerrainApplied && reset.MotionPolls == 0 &&
                    reset.Witness(16).PositionArrival == 0 && reset.Witness(17).NavigationStart == 0 && Digest(reset, 0) == initial,
                    "Applied long-pair reset restores initial state and clears derived witnesses");
            });
            check("Long two-grid admission stays separate from public paired128 paired320 and single-fleet APIs", delegate
            {
                int rejected = 0; var state = create(731);
                foreach (Action invalid in new Action[] { delegate { create(1); }, delegate { state.Fleet(18); }, delegate { state.CopyGrid(18); },
                    delegate { state.Witness(15); }, delegate { Digest(state, -1); }, delegate { Digest(state, 646); } })
                    try { invalid(); } catch (NotSupportedException) { rejected++; } catch (ArgumentOutOfRangeException) { rejected++; }
                var shortState = PracticePairedNavigation.Create(tables, programs, map, presets, 731, PracticeIntentTerrainProfile.SingleCopiedObstacle);
                while (!shortState.IsReleased) shortState = shortState.Step();
                Need(rejected == 6 && shortState.MotionPolls == 320 && shortState.Reset().MotionPolls == 0 &&
                    PracticePairedIntent.MaximumPolls == 128 && PracticeInitializedNavigation.MaximumPolls == 320,
                    "Earlier public bounds and reset remain intact");
                while (!state.TerrainApplied) state = state.Step();
                var region = new byte[78560]; state.World.CopyRuntimePool().CopyTo(region,0); state.CopySharedTail().CopyTo(region,78000);
                bool singleRejected = false;
                try { PracticeQueuedNavigation.EvaluateForInitializedIntent(state.CopyGrid(17), state.World.CopyFleetPool(),
                    state.World.CopyTerrainPool(), new PracticeAiSharedBacking(region), 44386, 8192); }
                catch (NotSupportedException) { singleRejected = true; }
                Need(singleRejected, "Existing single-fleet initialized leaf still rejects actor17");
            });
        }
    }
}
