using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    internal sealed class PracticePairedArrivalWitness
    {
        internal int Collision { get; private set; }
        internal int NavigationStart { get; private set; }
        internal int PositionArrival { get; private set; }
        internal int NavigationClear { get; private set; }
        internal int EmptyQueue { get; private set; }
        internal int Wait { get; private set; }
        internal int Deadline { get; private set; }
        internal int Equality { get; private set; }
        internal int Emission { get; private set; }
        internal PracticePairedArrivalWitness() { }
        internal PracticePairedArrivalWitness(PracticePairedArrivalWitness previous, PracticePairedFleetState before,
            PracticePairedFleetState after, Point destination, int collision, int poll, uint clock)
        {
            Collision = previous.Collision; NavigationStart = previous.NavigationStart; PositionArrival = previous.PositionArrival;
            NavigationClear = previous.NavigationClear; EmptyQueue = previous.EmptyQueue; Wait = previous.Wait;
            Deadline = previous.Deadline; Equality = previous.Equality; Emission = previous.Emission;
            if (Collision == 0 && collision == 254) Collision = poll;
            if (NavigationStart == 0 && before.NavigationFlag == 0 && after.NavigationFlag == 1) NavigationStart = poll;
            if (PositionArrival == 0 && after.Position == destination) PositionArrival = poll;
            if (NavigationStart != 0 && NavigationClear == 0 && before.NavigationFlag == 1 && after.NavigationFlag == 0) NavigationClear = poll;
            if (PositionArrival != 0 && EmptyQueue == 0 && after.FirstWaypoint.X == -1) EmptyQueue = poll;
            if (PositionArrival != 0 && Wait == 0 && after.Goal == 3) { Wait = poll; Deadline = after.Deadline; }
            if (Wait != 0 && Equality == 0 && after.Goal == 3 && clock == unchecked((uint)Deadline)) Equality = poll;
            if (Wait != 0 && Emission == 0 && after.Goal == 4 && poll > Wait) Emission = poll;
        }
    }

    // Original1387 / independent1388 / archived1389 / fresh1390. This internal
    // profile has TWO grids and8192 supplied polls; earlier public APIs stay bounded.
    internal sealed class PracticePairedArrival
    {
        internal const int MaximumPolls = 8192;
        readonly PracticePairedIntent intent;
        readonly PracticeInitializedStartup startup;
        readonly PracticePairedArrivalOwner owner;
        readonly PracticeFleetBatchState batch;
        readonly PracticeAiSharedBacking backing;
        readonly PracticeAiRouteGrid first, second;
        readonly byte[] scratch;
        readonly uint before, after, caller;
        readonly bool driver;
        readonly PracticePairedFleetState fleet16, fleet17;
        readonly PracticePairedArrivalWitness witness16, witness17;

        internal PracticeInitializedStartup Startup { get { return startup ?? intent.Startup; } }
        internal PracticeGeneratedReinforcements World { get { return Startup.World; } }
        internal bool TerrainApplied { get; private set; }
        internal bool HasWaypoints { get { return intent.HasWaypoints; } }
        internal int IntentVisits { get { return intent.IntentVisits; } }
        internal int MotionPolls { get; private set; }
        internal int RecordIndex { get { return IntentVisits + (TerrainApplied ? 1 : 0) + MotionPolls + (IsReleased ? 1 : 0); } }
        internal bool IsReleased { get { return Startup.IsReleased; } }
        internal bool CanStep { get { return !IsReleased; } }
        internal int SelectedWaypoint { get { return intent.SelectedWaypoint; } }
        internal int Cursor { get { return batch == null ? 0 : batch.Schedule.BatchStart; } }
        internal uint CompletedCycles { get { return batch == null ? 0 : batch.Schedule.CompletedCycles; } }
        internal uint PhaseBefore { get { return startup == null ? intent.PhaseBefore : before; } }
        internal uint PhaseCounter { get { return startup == null ? intent.PhaseCounter : after; } }
        internal uint CallerScratch { get { return startup == null ? intent.CallerScratch : caller; } }
        internal bool DriverCalled { get { return startup == null ? intent.DriverCalled : driver; } }
        internal Point? Obstacle
        {
            get
            {
                if (!HasWaypoints) return null;
                var f = intent.Fleet(16); return new Point(f.Position.X, f.Position.Y + (f.Destination.Y >= f.Position.Y ? 10 : -10));
            }
        }

        internal static PracticePairedArrival Create(PracticeReinforcementTables tables, string programs,
            byte[] map, byte[] presets, uint seed)
        {
            var intent = PracticePairedIntent.Create(tables, programs, map, presets, seed, 32);
            var rows = intent.Startup.CopyHeapRows(); var a = new byte[4096]; var b = new byte[4096];
            Array.Copy(rows, 16 * 4096, a, 0, 4096); Array.Copy(rows, 17 * 4096, b, 0, 4096);
            return new PracticePairedArrival(intent, null, new PracticePairedArrivalOwner(programs), null, null,
                new PracticeAiRouteGrid(16, a), new PracticeAiRouteGrid(17, b), null, false, 0);
        }

        PracticePairedArrival(PracticePairedIntent intent, PracticeInitializedStartup startup, PracticePairedArrivalOwner owner,
            PracticeFleetBatchState batch, PracticeAiSharedBacking backing, PracticeAiRouteGrid first, PracticeAiRouteGrid second,
            byte[] scratch, bool applied, int polls, uint before = 192, uint after = 192, uint caller = 0x13579bdf,
            bool driver = false, PracticePairedArrival previous = null)
        {
            this.intent = intent; this.startup = startup; this.owner = owner; this.batch = batch; this.backing = backing;
            this.first = first; this.second = second; this.scratch = scratch; TerrainApplied = applied; MotionPolls = polls;
            this.before = before; this.after = after; this.caller = caller; this.driver = driver;
            var fleets = World.CopyFleetPool(); var records = World.CopyRuntimePool();
            fleet16 = new PracticePairedFleetState(16, fleets, records); fleet17 = new PracticePairedFleetState(17, fleets, records);
            witness16 = previous == null ? new PracticePairedArrivalWitness() : previous.witness16;
            witness17 = previous == null ? new PracticePairedArrivalWitness() : previous.witness17;
            if (previous != null && polls > previous.MotionPolls)
            {
                witness16 = new PracticePairedArrivalWitness(previous.witness16, previous.fleet16, fleet16,
                    intent.Fleet(16).Destination, fleets[16 * 492 + 482], polls, World.Clock);
                witness17 = new PracticePairedArrivalWitness(previous.witness17, previous.fleet17, fleet17,
                    intent.Fleet(17).Destination, fleets[17 * 492 + 482], polls, World.Clock);
            }
        }

        internal PracticePairedFleetState Fleet(int slot)
        { if (slot == 16) return fleet16; if (slot == 17) return fleet17; throw new ArgumentOutOfRangeException("slot"); }
        internal PracticePairedArrivalWitness Witness(int slot)
        { if (slot == 16) return witness16; if (slot == 17) return witness17; throw new ArgumentOutOfRangeException("slot"); }
        internal PracticeAiRouteGrid CopyGrid(int slot)
        {
            var grid = slot == 16 ? first : slot == 17 ? second : null;
            if (grid == null) throw new ArgumentOutOfRangeException("slot");
            return new PracticeAiRouteGrid(slot, grid.CopyCells());
        }
        internal PracticePairedArrival Reset()
        {
            var reset = intent.Reset(); var rows = reset.Startup.CopyHeapRows(); var a = new byte[4096]; var b = new byte[4096];
            Array.Copy(rows, 16 * 4096, a, 0, 4096); Array.Copy(rows, 17 * 4096, b, 0, 4096);
            return new PracticePairedArrival(reset, null, owner, null, null, new PracticeAiRouteGrid(16, a), new PracticeAiRouteGrid(17, b), null, false, 0);
        }
        internal PracticePairedArrival Step()
        {
            if (IsReleased) throw new InvalidOperationException("Paired arrival heap released; reset the applied copy.");
            if (!HasWaypoints) return new PracticePairedArrival(intent.Step(), null, owner, null, null, first, second, null, false, 0);
            if (!TerrainApplied)
            {
                var terrain = new byte[246000]; BitConverter.GetBytes(1).CopyTo(terrain, 0);
                BitConverter.GetBytes((short)Obstacle.Value.X).CopyTo(terrain, 12); BitConverter.GetBytes((short)Obstacle.Value.Y).CopyTo(terrain, 14);
                return new PracticePairedArrival(intent, Startup.AdoptPairedArrivalWorld(World.WithNavigationTerrain(terrain), first, second, 11, false),
                    owner, null, null, first, second, null, true, 0);
            }
            if (MotionPolls == MaximumPolls)
                return new PracticePairedArrival(intent, Startup.AdoptPairedArrivalWorld(World.PrepareDriverFrame(World.Clock), first, second, 6, true),
                    owner, batch, backing, first, second, scratch, true, MotionPolls, PhaseCounter, PhaseCounter, 0x13579bdf, false, this);
            var shared = backing;
            if (shared == null)
            { var bytes = new byte[78560]; World.CopyRuntimePool().CopyTo(bytes, 0); intent.CopySharedTail().CopyTo(bytes, 78000); shared = new PracticeAiSharedBacking(bytes); }
            int poll = MotionPolls + 1, clock = 44346 + poll * 40; uint phase = PhaseCounter + 1;
            var visit = owner.Advance(World.CopyShipPool(), World.CopyFleetPool(), World.CopyTerrainPool(), shared,
                first, second, CopyCandidateScratch(), phase, clock);
            shared = visit.Backing;
            var current = new PracticeFleetBatchState(new PracticeMovementState(visit.CopyFleetPool(), World.CopyTerrainPool(),
                shared.CopyMovementAuxiliary(), 14, -1), batch == null ? new PracticeFleetScheduler(0, 0) : batch.Schedule, new byte[61500]);
            var moved = current.AdvanceNormalPoll(); shared = shared.WithMovementAuxiliary(moved.State.Movement.CopyAuxiliary());
            var world = World.WithIntentResult(moved.State.Movement.CopyFleetPool(), shared.CopyTaskPool(), World.RandomState, (uint)clock);
            return new PracticePairedArrival(intent, Startup.AdoptPairedArrivalWorld(world, visit.FirstGrid, visit.SecondGrid, 10, false), owner,
                moved.State, shared, visit.FirstGrid, visit.SecondGrid, visit.CopyCandidateScratch(), true, poll, PhaseCounter, phase,
                (phase & 31) == 0 ? 1u : 0u, true, this);
        }

        internal byte[] CopyOrders() { return intent.CopyOrders(); }
        internal byte[] CopyCandidateScratch() { return scratch == null ? intent.CopyCandidateScratch() : (byte[])scratch.Clone(); }
        internal byte[] CopySharedTail()
        { if (backing == null) return intent.CopySharedTail(); var bytes = backing.CopyRegion(); var tail = new byte[560]; Array.Copy(bytes, 78000, tail, 0, 560); return tail; }

        // Capture ordinals are sparse packet indices, NOT simulation records.
        internal void WriteOriginalPacket(BinaryWriter writer, int captureOrdinal)
        {
            int samples = Startup.StartupSeed == 731 ? 646 : 617;
            if (captureOrdinal < 0 || captureOrdinal >= samples || captureOrdinal > RecordIndex)
                throw new ArgumentOutOfRangeException("captureOrdinal");
            if (startup == null)
            {
                if (captureOrdinal != IntentVisits) throw new ArgumentOutOfRangeException("captureOrdinal");
                intent.WriteOriginalPacket(writer);
            }
            else
            {
                writer.Write(captureOrdinal); writer.Write(IsReleased ? 6 : MotionPolls == 0 ? 11 : 10); Startup.WriteOriginalPacket(writer);
                writer.Write(PhaseBefore); writer.Write(PhaseCounter); writer.Write(0); writer.Write(DriverCalled ? 1u : 0u); writer.Write(CallerScratch);
                writer.Write(0u); writer.Write(0u); writer.Write(CopyOrders()); writer.Write(CopyCandidateScratch()); writer.Write(CopySharedTail());
                writer.Write(SelectedWaypoint); writer.Write(1); writer.Write(2); writer.Write(0);
                writer.Write(Cursor); writer.Write(CompletedCycles); writer.Write(37); writer.Write(0u); writer.Write(MotionPolls); writer.Write(40);
            }
            writer.Write(World.CopyTerrainPool());
        }
    }
}
