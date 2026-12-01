using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    // Separate four-profile contract: original1365 / independent1366 /
    // archived1367 / fresh1368. The earlier paired128 API remains unchanged.
    public sealed class PracticePairedNavigation
    {
        public const int MaximumPolls = 320;
        readonly PracticePairedIntent intent;
        readonly PracticeInitializedStartup startup;
        readonly PracticePairedNavigationOwner owner;
        readonly PracticeFleetBatchState batch;
        readonly PracticeAiSharedBacking backing;
        readonly PracticeAiRouteGrid grid;
        readonly byte[] scratch;
        readonly uint before, after, caller;
        readonly bool driver;
        readonly PracticePairedFleetState fleet16, fleet17;
        public PracticeInitializedStartup Startup { get { return startup ?? intent.Startup; } }
        public PracticeGeneratedReinforcements World { get { return Startup.World; } }
        public PracticeIntentTerrainProfile TerrainProfile { get; private set; }
        public bool TerrainApplied { get; private set; }
        public bool HasWaypoints { get { return intent.HasWaypoints; } }
        public uint FirstPhase { get { return 32; } }
        public int IntentVisits { get { return intent.IntentVisits; } }
        public int MotionPolls { get; private set; }
        public int RecordIndex { get { return IntentVisits + (TerrainApplied ? 1 : 0) + MotionPolls + (IsReleased ? 1 : 0); } }
        public bool IsReleased { get { return Startup.IsReleased; } }
        public bool CanStep { get { return !IsReleased; } }
        public int SelectedWaypoint { get { return intent.SelectedWaypoint; } }
        public int RouteUiRequests { get { return startup == null ? intent.RouteUiRequests : 0; } }
        public int Cursor { get { return batch == null ? 0 : batch.Schedule.BatchStart; } }
        public uint CompletedCycles { get { return batch == null ? 0 : batch.Schedule.CompletedCycles; } }
        public uint PhaseBefore { get { return startup == null ? intent.PhaseBefore : before; } }
        public uint PhaseCounter { get { return startup == null ? intent.PhaseCounter : after; } }
        public uint CallerScratch { get { return startup == null ? intent.CallerScratch : caller; } }
        public bool DriverCalled { get { return startup == null ? intent.DriverCalled : driver; } }
        public PracticeQueuedNavigationOutcome? NavigationOutcome { get; private set; }
        public Point? Obstacle
        {
            get
            {
                if (!HasWaypoints || TerrainProfile == PracticeIntentTerrainProfile.Clear) return null;
                var f = intent.Fleet(16); return new Point(f.Position.X, f.Position.Y + (f.Destination.Y >= f.Position.Y ? 10 : -10));
            }
        }
        public static PracticePairedNavigation Create(PracticeReinforcementTables tables, string programs,
            byte[] map, byte[] presets, uint seed, PracticeIntentTerrainProfile profile)
        {
            if (profile != PracticeIntentTerrainProfile.Clear && profile != PracticeIntentTerrainProfile.SingleCopiedObstacle)
                throw new NotSupportedException("Paired navigation supports only the compared clear and one copied obstacle profiles.");
            var intent = PracticePairedIntent.Create(tables, programs, map, presets, seed, 32);
            var cells = new byte[4096]; Array.Copy(intent.Startup.CopyHeapRows(), 16 * 4096, cells, 0, 4096);
            return new PracticePairedNavigation(intent, null, new PracticePairedNavigationOwner(programs), null, null,
                new PracticeAiRouteGrid(16, cells), null, profile, false, 0);
        }
        PracticePairedNavigation(PracticePairedIntent intent, PracticeInitializedStartup startup,
            PracticePairedNavigationOwner owner, PracticeFleetBatchState batch, PracticeAiSharedBacking backing,
            PracticeAiRouteGrid grid, byte[] scratch, PracticeIntentTerrainProfile profile, bool applied, int polls,
            uint before = 192, uint after = 192, uint caller = 0x13579bdf, bool driver = false,
            PracticeQueuedNavigationOutcome? outcome = null)
        {
            this.intent = intent; this.startup = startup; this.owner = owner; this.batch = batch; this.backing = backing;
            this.grid = grid; this.scratch = scratch; TerrainProfile = profile; TerrainApplied = applied; MotionPolls = polls;
            this.before = before; this.after = after; this.caller = caller; this.driver = driver; NavigationOutcome = outcome;
            var f = World.CopyFleetPool(); var r = World.CopyRuntimePool();
            fleet16 = new PracticePairedFleetState(16, f, r); fleet17 = new PracticePairedFleetState(17, f, r);
        }
        public PracticePairedFleetState Fleet(int slot)
        { if (slot == 16) return fleet16; if (slot == 17) return fleet17; throw new ArgumentOutOfRangeException("slot"); }
        public PracticePairedNavigation Reset()
        {
            var reset = intent.Reset(); var cells = new byte[4096]; Array.Copy(reset.Startup.CopyHeapRows(), 16 * 4096, cells, 0, 4096);
            return new PracticePairedNavigation(reset, null, owner, null, null, new PracticeAiRouteGrid(16, cells), null, TerrainProfile, false, 0);
        }
        public PracticePairedNavigation Step()
        {
            if (IsReleased) throw new InvalidOperationException("Paired navigation heap released; reset the applied copy.");
            if (!HasWaypoints) return new PracticePairedNavigation(intent.Step(), null, owner, null, null, grid, null, TerrainProfile, false, 0);
            if (!TerrainApplied)
            {
                var terrain = new byte[246000];
                if (Obstacle.HasValue)
                {
                    BitConverter.GetBytes(1).CopyTo(terrain, 0); BitConverter.GetBytes((short)Obstacle.Value.X).CopyTo(terrain, 12);
                    BitConverter.GetBytes((short)Obstacle.Value.Y).CopyTo(terrain, 14);
                }
                return new PracticePairedNavigation(intent, Startup.AdoptNavigationWorld(World.WithNavigationTerrain(terrain), grid, 11, false),
                    owner, null, null, grid, null, TerrainProfile, true, 0);
            }
            if (MotionPolls == MaximumPolls)
                return new PracticePairedNavigation(intent, Startup.AdoptNavigationWorld(World.PrepareDriverFrame(World.Clock), grid, 6, true),
                    owner, batch, backing, grid, scratch, TerrainProfile, true, MotionPolls, PhaseCounter, PhaseCounter);
            var shared = backing;
            if (shared == null) { var bytes = new byte[78560]; World.CopyRuntimePool().CopyTo(bytes, 0); intent.CopySharedTail().CopyTo(bytes, 78000); shared = new PracticeAiSharedBacking(bytes); }
            int poll = MotionPolls + 1, clock = 44346 + poll * 40; uint phase = PhaseCounter + 1;
            var visit = owner.Advance(World.CopyShipPool(), World.CopyFleetPool(), World.CopyTerrainPool(), shared, grid, CopyCandidateScratch(), phase, clock);
            shared = visit.Backing;
            var current = new PracticeFleetBatchState(new PracticeMovementState(visit.CopyFleetPool(), World.CopyTerrainPool(), shared.CopyMovementAuxiliary(), 14, -1),
                batch == null ? new PracticeFleetScheduler(0, 0) : batch.Schedule, new byte[61500]);
            var moved = current.AdvanceNormalPoll(); shared = shared.WithMovementAuxiliary(moved.State.Movement.CopyAuxiliary());
            var world = World.WithIntentResult(moved.State.Movement.CopyFleetPool(), shared.CopyTaskPool(), World.RandomState, (uint)clock);
            return new PracticePairedNavigation(intent, Startup.AdoptNavigationWorld(world, visit.Grid, 10, false), owner, moved.State,
                shared, visit.Grid, visit.CopyCandidateScratch(), TerrainProfile, true, poll, PhaseCounter, phase,
                (phase & 31) == 0 ? 1u : 0u, true, visit.NavigationOutcome);
        }
        public byte[] CopyOrders() { return intent.CopyOrders(); }
        public byte[] CopyCandidateScratch() { return scratch == null ? intent.CopyCandidateScratch() : (byte[])scratch.Clone(); }
        public byte[] CopySharedTail() { if (backing == null) return intent.CopySharedTail(); var bytes = backing.CopyRegion(); var tail = new byte[560]; Array.Copy(bytes, 78000, tail, 0, 560); return tail; }
        public PracticeAiRouteGrid CopyGrid() { return new PracticeAiRouteGrid(16, grid.CopyCells()); }
        internal void WriteOriginalPacket(BinaryWriter w)
        {
            if (startup == null) intent.WriteOriginalPacket(w);
            else
            {
                w.Write(RecordIndex); w.Write(IsReleased ? 6 : MotionPolls == 0 ? 11 : 10); Startup.WriteOriginalPacket(w);
                w.Write(PhaseBefore); w.Write(PhaseCounter); w.Write(0); w.Write(DriverCalled ? 1u : 0u); w.Write(CallerScratch);
                w.Write(0u); w.Write(0u); w.Write(CopyOrders()); w.Write(CopyCandidateScratch()); w.Write(CopySharedTail());
                w.Write(SelectedWaypoint); w.Write(1); w.Write(2); w.Write(0);
                w.Write(Cursor); w.Write(CompletedCycles); w.Write(37); w.Write(0u); w.Write(MotionPolls); w.Write(40);
            }
            w.Write(World.CopyTerrainPool());
        }
    }
}
