using System;
using System.IO;
using System.Drawing;
using System.Security.Cryptography;

namespace FleetLab
{
    public sealed class PracticePairedFleetState
    {
        public int Slot { get; private set; }
        public Point Position { get; private set; }
        public Point Destination { get; private set; }
        public Point FirstWaypoint { get; private set; }
        public int TaskKind { get; private set; }
        public int Goal { get; private set; }
        public int Deadline { get; private set; }
        public int SpeedWord { get; private set; }
        public int HeadingWord { get; private set; }
        public int IntentByte { get; private set; }
        public int TargetReference { get; private set; }
        public int NavigationFlag { get; private set; }
        public uint TableReference { get; private set; }
        internal PracticePairedFleetState(int slot, byte[] fleets, byte[] records)
        {
            Slot = slot; int at = slot * 492, p = slot * 312;
            Position = new Point(BitConverter.ToInt16(fleets, at + 12), BitConverter.ToInt16(fleets, at + 14));
            Destination = new Point(BitConverter.ToInt32(records, p + 8), BitConverter.ToInt32(records, p + 12));
            FirstWaypoint = new Point(BitConverter.ToInt16(fleets, at + 40), BitConverter.ToInt16(fleets, at + 50));
            TaskKind = BitConverter.ToInt32(records, p); Goal = BitConverter.ToInt32(records, p + 200);
            Deadline = BitConverter.ToInt32(records, p + 4); SpeedWord = BitConverter.ToInt16(fleets, at + 60);
            HeadingWord = BitConverter.ToInt16(fleets, at + 62); IntentByte = fleets[at + 485];
            TargetReference = BitConverter.ToInt32(records, p + 308); NavigationFlag = BitConverter.ToInt32(records, p + 304);
            TableReference = BitConverter.ToUInt32(records, p + 208);
        }
    }

    // Actual initialized fleets16/17 share source owner order and RNG. Four
    // controlled128-poll profiles, original1351/independent1352R2/fresh1354.
    public sealed class PracticePairedIntent
    {
        public const int MaximumPolls = 128;
        readonly PracticeReinforcementTables tables;
        readonly string programs;
        readonly byte[] map, presets, orders, scratch, initialTail;
        readonly PracticePairedIntentOwner owner;
        readonly PracticeAiSharedBacking backing;
        readonly PracticeFleetBatchState batch;
        readonly PracticePairedFleetState fleet16, fleet17;
        public PracticeInitializedStartup Startup { get; private set; }
        public PracticeGeneratedReinforcements World { get { return Startup.World; } }
        public uint FirstPhase { get; private set; }
        public uint PhaseBefore { get; private set; }
        public uint PhaseCounter { get; private set; }
        public uint CallerScratch { get; private set; }
        public int IntentVisits { get; private set; }
        public int MotionPolls { get; private set; }
        public int RecordIndex { get { return IntentVisits + MotionPolls + (IsReleased ? 1 : 0); } }
        public int SelectedWaypoint { get; private set; }
        public int RouteUiRequests { get; private set; }
        public int Cursor { get { return batch == null ? 0 : batch.Schedule.BatchStart; } }
        public uint CompletedCycles { get { return batch == null ? 0 : batch.Schedule.CompletedCycles; } }
        public bool DriverCalled { get; private set; }
        public bool HasWaypoints { get { return IntentVisits == 6; } }
        public bool IsReleased { get { return Startup.IsReleased; } }
        public bool CanStep { get { return !IsReleased; } }

        public static PracticePairedIntent Create(PracticeReinforcementTables tables, string programs,
            byte[] map, byte[] presets, uint seed, uint firstPhase)
        {
            return CreatePrepared(tables,programs,map,presets,seed,firstPhase,0);
        }
        internal static PracticePairedIntent CreateDifficultyFixture(PracticeReinforcementTables tables,string programs,
            byte[] map,byte[] presets,uint seed,int rawDifficulty)
        {
            if(rawDifficulty!=3)throw new NotSupportedException("Only separately compared rawdifficulty3 is admitted.");
            return CreatePrepared(tables,programs,map,presets,seed,32,3);
        }
        internal static PracticePairedIntent CreateIntermediateDifficultyFixture(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,int rawDifficulty)
        {
            if(rawDifficulty!=1&&rawDifficulty!=2)throw new NotSupportedException("Only separately compared raw difficulty 1/2 is admitted.");
            return CreatePrepared(tables,programs,map,presets,seed,32,rawDifficulty);
        }        static PracticePairedIntent CreatePrepared(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,uint firstPhase,int rawDifficulty)
        {
            if (tables == null || programs == null) throw new ArgumentNullException("tables/programs");
            if (seed != 731 && seed != 0 || firstPhase != 31 && firstPhase != 32)
                throw new NotSupportedException("Paired comparison supports seeds731/0 and first phases31/32 only.");
            Pin(map, 8890, "1355582241BD807AE2943F5A67D32BB23EA58A77A388BE8928AEA41F5E892F4F");
            Pin(presets, 20137, "DB37974B1A6A343D4534EB769F5069B01457CA04DAB8AC8C7E15C103B4F588C5");
            int profile = (seed == 731 ? 0 : 8) + 6 + (firstPhase == 31 ? 0 : 1);
            var startup = rawDifficulty==0?PracticeInitializedStartup.CreateIntentFixture(tables, programs, map, presets, seed, profile):rawDifficulty==3?PracticeInitializedStartup.CreateDifficultyIntentFixture(tables,programs,map,presets,seed,profile,rawDifficulty):PracticeInitializedStartup.CreateIntermediateDifficultyIntentFixture(tables,programs,map,presets,seed,profile,rawDifficulty);
            var players = startup.CopyParticipants(); BitConverter.GetBytes(2).CopyTo(players, 44); BitConverter.GetBytes(0).CopyTo(players, 52);
            startup = startup.AdoptIntentWorld(startup.World.PreparePairedIntentFixture(), 9, false, players);
            var orders = new byte[78000]; for (int n = 0; n < orders.Length; n++) orders[n] = (byte)(n * 17 + 3);
            for (int n = 0; n < 1500; n++) Array.Clear(orders, n * 52 + 48, 4);
            var scratch = new byte[1184]; for (int n = 0; n < scratch.Length; n++) scratch[n] = 0xa7;
            for (int n = 0; n < 248; n++) BitConverter.GetBytes(0x51a00000 + n).CopyTo(scratch, 176 + n * 4);
            var tail = new byte[560]; for (int n = 0; n < 16; n++) tail[n] = 0xa7;
            return new PracticePairedIntent(tables, programs, (byte[])map.Clone(), (byte[])presets.Clone(), orders, scratch, tail,
                new PracticePairedIntentOwner(programs), startup, null, null, firstPhase, 0, 0, firstPhase - 1, firstPhase - 1, false, 0x13579bdf, 4, 0);
        }
        static void Pin(byte[] b, int size, string expected)
        { if (b == null) throw new ArgumentNullException("map/presets"); using (var h = SHA256.Create()) if (b.Length != size || BitConverter.ToString(h.ComputeHash(b)).Replace("-", "") != expected) throw new NotSupportedException("Paired comparison requires the supported BSSB202/WORLDDOM inputs."); }

        PracticePairedIntent(PracticeReinforcementTables tables, string programs, byte[] map, byte[] presets,
            byte[] orders, byte[] scratch, byte[] tail, PracticePairedIntentOwner owner, PracticeInitializedStartup startup,
            PracticeAiSharedBacking backing, PracticeFleetBatchState batch, uint first, int visits, int polls,
            uint before, uint after, bool driver, uint caller, int selected, int ui)
        {
            this.tables = tables; this.programs = programs; this.map = map; this.presets = presets; this.orders = orders;
            this.scratch = scratch; initialTail = tail; this.owner = owner; Startup = startup; this.backing = backing; this.batch = batch;
            FirstPhase = first; IntentVisits = visits; MotionPolls = polls; PhaseBefore = before; PhaseCounter = after;
            DriverCalled = driver; CallerScratch = caller; SelectedWaypoint = selected; RouteUiRequests = ui;
            var f = World.CopyFleetPool(); var r = World.CopyRuntimePool(); fleet16 = new PracticePairedFleetState(16, f, r); fleet17 = new PracticePairedFleetState(17, f, r);
        }
        public PracticePairedFleetState Fleet(int actor)
        { if (actor == 16) return fleet16; if (actor == 17) return fleet17; throw new ArgumentOutOfRangeException("actor", "Only the two compared actors16/17 are exposed."); }
        public PracticePairedIntent Reset() { return Startup.Difficulty==0?Create(tables, programs, map, presets, Startup.StartupSeed, FirstPhase):Startup.Difficulty==3?CreateDifficultyFixture(tables,programs,map,presets,Startup.StartupSeed,Startup.Difficulty):CreateIntermediateDifficultyFixture(tables,programs,map,presets,Startup.StartupSeed,Startup.Difficulty); }
        public PracticePairedIntent Step()
        {
            if(Startup.Difficulty!=0)throw new NotSupportedException("Rawdifficulty3 uses the separate clocked pair composition,not the128-poll profile.");
            if (IsReleased) throw new InvalidOperationException("Paired study heap released; reset the applied copy.");
            var shared = backing;
            if (shared == null) { var bytes = new byte[78560]; World.CopyRuntimePool().CopyTo(bytes, 0); initialTail.CopyTo(bytes, 78000); shared = new PracticeAiSharedBacking(bytes); }
            if (MotionPolls == MaximumPolls)
                return Next(Startup.AdoptIntentWorld(World.PrepareDriverFrame(World.Clock), 6, true, Startup.CopyParticipants()), shared, batch, scratch,
                    IntentVisits, MotionPolls, PhaseCounter, PhaseCounter, false, 0x13579bdf, SelectedWaypoint, 0);
            int visits = IntentVisits, polls = MotionPolls, clock; uint phase, before;
            if (!HasWaypoints) { visits++; phase = visits == 1 ? FirstPhase : (uint)(visits * 32); before = visits == 1 ? PhaseCounter : phase - 1; clock = visits <= 4 ? 12345 : visits == 5 ? 44345 : 44346; }
            else { polls++; phase = (uint)(192 + polls); before = PhaseCounter; clock = 44346 + polls * 40; }
            var visit = owner.Advance(World.CopyShipPool(), World.CopyFleetPool(), shared, scratch, phase, clock, World.RandomState, SelectedWaypoint);
            shared = visit.Backing; var fleets = visit.CopyFleetPool(); var nextBatch = batch;
            if (HasWaypoints)
            {
                var current = new PracticeFleetBatchState(new PracticeMovementState(fleets, World.CopyTerrainPool(), shared.CopyMovementAuxiliary(), 14, visit.SelectedWaypoint), batch == null ? new PracticeFleetScheduler(0, 0) : batch.Schedule, new byte[61500]);
                var advance = current.AdvanceNormalPoll(); nextBatch = advance.State; fleets = advance.State.Movement.CopyFleetPool(); shared = shared.WithMovementAuxiliary(advance.State.Movement.CopyAuxiliary());
            }
            var world = World.WithIntentResult(fleets, shared.CopyTaskPool(), visit.RandomState, (uint)clock);
            return Next(Startup.AdoptIntentWorld(world, HasWaypoints ? 10 : 7, false, Startup.CopyParticipants()), shared, nextBatch, visit.CopyCandidateScratch(),
                visits, polls, before, phase, true, (phase & 31) != 0 ? 0u : visit.RouteUiRequests > 0 ? 0x41d98cu : 1u, visit.SelectedWaypoint, visit.RouteUiRequests);
        }
        PracticePairedIntent Next(PracticeInitializedStartup startup, PracticeAiSharedBacking shared, PracticeFleetBatchState nextBatch,
            byte[] candidate, int visits, int polls, uint before, uint after, bool driver, uint caller, int selected, int ui)
        { return new PracticePairedIntent(tables, programs, map, presets, orders, candidate, initialTail, owner, startup, shared, nextBatch, FirstPhase, visits, polls, before, after, driver, caller, selected, ui); }
        public byte[] CopyOrders() { return (byte[])orders.Clone(); }
        public byte[] CopyCandidateScratch() { return (byte[])scratch.Clone(); }
        public byte[] CopySharedTail()
        { if (backing == null) return (byte[])initialTail.Clone(); var bytes = backing.CopyRegion(); var tail = new byte[560]; Array.Copy(bytes, 78000, tail, 0, 560); return tail; }
        internal void WriteOriginalPacket(BinaryWriter w)
        {
            w.Write(RecordIndex); w.Write(IsReleased ? 6 : RecordIndex == 0 ? 9 : MotionPolls == 0 ? 7 : 10); Startup.WriteOriginalPacket(w);
            w.Write(PhaseBefore); w.Write(PhaseCounter); w.Write(0); w.Write(DriverCalled ? 1u : 0u); w.Write(CallerScratch);
            w.Write((uint)RouteUiRequests); w.Write(0u); w.Write(orders); w.Write(scratch); w.Write(CopySharedTail()); w.Write(SelectedWaypoint); w.Write(1); w.Write(2); w.Write(0);
            w.Write(Cursor); w.Write(CompletedCycles); w.Write(37); w.Write(0u); w.Write(MotionPolls); w.Write(40);
        }
    }
}
