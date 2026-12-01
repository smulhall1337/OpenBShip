using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    public enum PracticeIntentTerrainProfile { Clear, SingleCopiedObstacle }

    // Original1325R2/independent1326/fresh1328. Four supplied histories only:
    // task2, first phase32, two seeds and clear/one-cell copied terrain.
    public sealed class PracticeInitializedNavigation
    {
        public const int MaximumPolls = 320;
        readonly PracticeInitializedIntent intent;
        readonly PracticeInitializedStartup startup;
        readonly PracticeInitializedNavigationOwner owner;
        readonly PracticeFleetBatchState batch;
        readonly PracticeAiSharedBacking backing;
        readonly PracticeAiRouteGrid grid;
        readonly byte[] scratch;
        readonly Point[] trail;
        readonly uint before, after, caller;
        readonly bool driver;
        readonly Point pose, destination, waypoint;
        readonly int task, goal, deadline, navigation, collision, speed, heading, rawIntent;

        public PracticeInitializedStartup Startup { get { return startup ?? intent.Startup; } }
        public PracticeGeneratedReinforcements World { get { return Startup.World; } }
        public PracticeIntentTerrainProfile TerrainProfile { get; private set; }
        public bool TerrainApplied { get; private set; }
        public bool HasWaypoint { get { return intent.RecordIndex == 6; } }
        public int MaximumMotionPolls { get { return owner.MaximumPolls; } } public int FirstDestinationPoll { get; private set; } public int NavigationClearedPoll { get; private set; } public int FirstEmptyQueuePoll { get; private set; } public int Deadline { get { return deadline; } } public int IntentVisits { get { return intent.RecordIndex; } }
        public int MotionPolls { get; private set; }
        public int RecordIndex { get { return IntentVisits + (TerrainApplied ? 1 : 0) + MotionPolls + (IsReleased ? 1 : 0); } }
        public bool IsReleased { get { return Startup.IsReleased; } }
        public bool CanStep { get { return !IsReleased; } }
        public Point FleetPosition { get { return pose; } }
        public Point FirstWaypoint { get { return waypoint; } }
        public Point Destination { get { return destination; } }
        public Point InitialPosition { get { return trail[0]; } }
        public Point? Obstacle { get { return !HasWaypoint || TerrainProfile == PracticeIntentTerrainProfile.Clear ? (Point?)null : new Point(InitialPosition.X, InitialPosition.Y + (Destination.Y >= InitialPosition.Y ? 10 : -10)); } }
        public int TaskKind { get { return task; } }
        public int Goal { get { return goal; } }
        public int NavigationFlag { get { return navigation; } }
        public int CollisionByte { get { return collision; } }
        public int SpeedWord { get { return speed; } }
        public int HeadingWord { get { return heading; } }
        public int IntentByte { get { return rawIntent; } }
        public int SelectedWaypoint { get { return intent.SelectedWaypoint; } }
        public int Cursor { get { return batch == null ? 0 : batch.Schedule.BatchStart; } }
        public uint CompletedCycles { get { return batch == null ? 0 : batch.Schedule.CompletedCycles; } }
        public uint PhaseBefore { get { return startup == null ? intent.PhaseBefore : before; } }
        public uint PhaseCounter { get { return startup == null ? intent.PhaseCounter : after; } }
        public bool DriverCalled { get { return startup == null ? intent.DriverCalled : driver; } }
        public uint CallerScratch { get { return startup == null ? intent.CallerScratch : caller; } }
        public PracticeQueuedNavigationOutcome? NavigationOutcome { get; private set; }
        public PracticeMovementOutcome? MovementOutcome { get; private set; }

        internal static PracticeInitializedNavigation CreateArrival(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed)
        { return CreateCore(tables,programs,map,presets,seed,PracticeIntentTerrainProfile.SingleCopiedObstacle,8192); }
        public static PracticeInitializedNavigation Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,PracticeIntentTerrainProfile profile)
        { return CreateCore(tables,programs,map,presets,seed,profile,320); }
        static PracticeInitializedNavigation CreateCore(PracticeReinforcementTables tables, string programs,
            byte[] map, byte[] presets, uint seed, PracticeIntentTerrainProfile profile, int maximumPolls)
        {
            if (profile != PracticeIntentTerrainProfile.Clear && profile != PracticeIntentTerrainProfile.SingleCopiedObstacle)
                throw new NotSupportedException("Only the compared clear and single copied obstacle profiles are supported.");
            PracticeInitializedNavigationContext.Pin(map, 8890, "1355582241BD807AE2943F5A67D32BB23EA58A77A388BE8928AEA41F5E892F4F");
            PracticeInitializedNavigationContext.Pin(presets, 20137, "DB37974B1A6A343D4534EB769F5069B01457CA04DAB8AC8C7E15C103B4F588C5");
            var intent = PracticeInitializedIntent.Create(tables, programs, map, presets, seed, PracticeIntentAdmissionProfile.AdmittedOwner, 32, false);
            var cells = new byte[4096]; var rows = intent.Startup.CopyHeapRows(); Array.Copy(rows, 16 * 4096, cells, 0, 4096);
            return new PracticeInitializedNavigation(intent, null, new PracticeInitializedNavigationOwner(programs,maximumPolls), null, null,
                new PracticeAiRouteGrid(16, cells), null, profile, false, 0, new[] { intent.FleetPosition });
        }

        PracticeInitializedNavigation(PracticeInitializedIntent intent, PracticeInitializedStartup startup,
            PracticeInitializedNavigationOwner owner, PracticeFleetBatchState batch, PracticeAiSharedBacking backing,
            PracticeAiRouteGrid grid, byte[] scratch, PracticeIntentTerrainProfile profile, bool applied, int polls, Point[] trail,
            uint before = 192, uint after = 192, uint caller = 0x13579bdf, bool driver = false,
            PracticeQueuedNavigationOutcome? navOutcome = null, PracticeMovementOutcome? movementOutcome = null, PracticeInitializedNavigation prior = null)
        {
            this.intent = intent; this.startup = startup; this.owner = owner; this.batch = batch; this.backing = backing;
            this.grid = grid; this.scratch = scratch; TerrainProfile = profile; TerrainApplied = applied; MotionPolls = polls;
            this.trail = trail; this.before = before; this.after = after; this.caller = caller; this.driver = driver;
            NavigationOutcome = navOutcome; MovementOutcome = movementOutcome;
            var f = World.CopyFleetPool(); var r = World.CopyRuntimePool(); int at = 16 * 492, p = 16 * 312;
            pose = new Point(BitConverter.ToInt16(f, at + 12), BitConverter.ToInt16(f, at + 14));
            waypoint = new Point(BitConverter.ToInt16(f, at + 40), BitConverter.ToInt16(f, at + 50));
            destination = new Point(BitConverter.ToInt32(r, p + 8), BitConverter.ToInt32(r, p + 12));
            deadline=BitConverter.ToInt32(r,p+4); task = BitConverter.ToInt32(r, p); goal = BitConverter.ToInt32(r, p + 200); navigation = BitConverter.ToInt32(r, p + 304);
                        if(prior!=null)
            {
                FirstDestinationPoll=prior.FirstDestinationPoll;NavigationClearedPoll=prior.NavigationClearedPoll;FirstEmptyQueuePoll=prior.FirstEmptyQueuePoll;
                if(polls>prior.MotionPolls&&pose==destination&&task==2)
                {
                    if(FirstDestinationPoll==0)FirstDestinationPoll=polls;
                    if(NavigationClearedPoll==0&&prior.NavigationFlag==1&&navigation==0)NavigationClearedPoll=polls;
                    if(FirstEmptyQueuePoll==0&&waypoint.X==-1)FirstEmptyQueuePoll=polls;
                }
            }
            collision = f[at + 482]; speed = BitConverter.ToInt16(f, at + 60); heading = BitConverter.ToInt16(f, at + 62); rawIntent = f[at + 485];
        }

        public PracticeInitializedNavigation Reset()
        {
            var reset = intent.Reset(); var cells = new byte[4096]; Array.Copy(reset.Startup.CopyHeapRows(), 16 * 4096, cells, 0, 4096);
            return new PracticeInitializedNavigation(reset, null, owner, null, null, new PracticeAiRouteGrid(16, cells), null,
                TerrainProfile, false, 0, new[] { reset.FleetPosition });
        }

        public PracticeInitializedNavigation Step()
        {
            if (IsReleased) throw new InvalidOperationException("Navigation study heap released; reset the applied copy.");
            if (!HasWaypoint) return new PracticeInitializedNavigation(intent.Step(), null, owner, null, null, grid, null,
                TerrainProfile, false, 0, trail);
            if (!TerrainApplied)
            {
                var terrain = new byte[246000];
                if (Obstacle.HasValue)
                {
                    BitConverter.GetBytes(1).CopyTo(terrain, 0);
                    BitConverter.GetBytes((short)Obstacle.Value.X).CopyTo(terrain, 12);
                    BitConverter.GetBytes((short)Obstacle.Value.Y).CopyTo(terrain, 14);
                }
                var prepared = World.WithNavigationTerrain(terrain);
                return new PracticeInitializedNavigation(intent, Startup.AdoptNavigationWorld(prepared, grid, 11, false), owner,
                    null, null, grid, null, TerrainProfile, true, 0, trail);
            }
            if (MotionPolls == MaximumMotionPolls)
                return new PracticeInitializedNavigation(intent, Startup.AdoptNavigationWorld(World.PrepareDriverFrame(World.Clock), grid, 6, true),
                    owner, batch, backing, grid, scratch, TerrainProfile, true, MotionPolls, trail, PhaseCounter, PhaseCounter, prior:this);
            var shared = backing;
            if (shared == null)
            {
                var region = new byte[78560]; World.CopyRuntimePool().CopyTo(region, 0); intent.CopySharedTail().CopyTo(region, 78000);
                shared = new PracticeAiSharedBacking(region);
            }
            int poll = MotionPolls + 1, clock = 44346 + poll * 40; uint phase = PhaseCounter + 1;
            var visit = owner.Advance(World.CopyShipPool(), World.CopyFleetPool(), World.CopyTerrainPool(), shared, grid, CopyCandidateScratch(), phase, clock);
            shared = visit.Backing;
            var movement = new PracticeFleetBatchState(new PracticeMovementState(visit.CopyFleetPool(), World.CopyTerrainPool(),
                shared.CopyMovementAuxiliary(), 14, -1), batch == null ? new PracticeFleetScheduler(0, 0) : batch.Schedule, new byte[61500]);
            var advance = movement.AdvanceNormalPoll(); shared = shared.WithMovementAuxiliary(advance.State.Movement.CopyAuxiliary());
            var world = World.WithIntentResult(advance.State.Movement.CopyFleetPool(), shared.CopyTaskPool(), World.RandomState, (uint)clock);
            Point point = advance.State.Movement.Origin(16); var path = trail;
            if (point != trail[trail.Length - 1]) { path = new Point[trail.Length + 1]; trail.CopyTo(path, 0); path[path.Length - 1] = point; }
            PracticeMovementOutcome? outcome = null; foreach (var update in advance.FleetUpdates) if (update.Slot == 16) outcome = update.Update.Outcome;
            return new PracticeInitializedNavigation(intent, Startup.AdoptNavigationWorld(world, visit.Grid, 10, false), owner,
                advance.State, shared, visit.Grid, visit.CopyCandidateScratch(), TerrainProfile, true, poll, path,
                PhaseCounter, phase, (phase & 31) == 0 ? 1u : 0u, true, visit.NavigationOutcome, outcome, this);
        }
        public byte[] CopyOrders() { return intent.CopyOrders(); }
        public byte[] CopyCandidateScratch() { return scratch == null ? intent.CopyCandidateScratch() : (byte[])scratch.Clone(); }
        public byte[] CopySharedTail()
        {
            if (backing == null) return intent.CopySharedTail(); var region = backing.CopyRegion(); var tail = new byte[560];
            Array.Copy(region, 78000, tail, 0, 560); return tail;
        }
        public Point[] CopyTrail() { return (Point[])trail.Clone(); }
        public PracticeAiRouteGrid CopyGrid() { return new PracticeAiRouteGrid(16, grid.CopyCells()); }

        internal void WriteOriginalPacket(BinaryWriter w) { WriteOriginalPacket(w,RecordIndex); }
        // Long capture ordinals count samples, not simulation visits.
        internal void WriteOriginalPacket(BinaryWriter w,int captureIndex)
        {
            if(captureIndex<0||MaximumMotionPolls==320&&captureIndex!=RecordIndex||MaximumMotionPolls==8192&&captureIndex>=700)throw new ArgumentOutOfRangeException("captureIndex"); if(startup==null&&captureIndex!=intent.RecordIndex)throw new InvalidDataException("Prefix capture ordinal"); if (startup == null) intent.WriteOriginalPacket(w);
            else
            {
                w.Write(captureIndex); w.Write(IsReleased ? 6 : MotionPolls == 0 ? 11 : 10); Startup.WriteOriginalPacket(w);
                w.Write(PhaseBefore); w.Write(PhaseCounter); w.Write(0); w.Write(DriverCalled ? 1u : 0u); w.Write(CallerScratch);
                w.Write(0u); w.Write(0u); w.Write(CopyOrders()); w.Write(CopyCandidateScratch()); w.Write(CopySharedTail());
                w.Write(SelectedWaypoint); w.Write(1); w.Write(2); w.Write(0);
            }
            w.Write(Cursor); w.Write(CompletedCycles); w.Write(37); w.Write(0u); w.Write(MotionPolls); w.Write(40);
            w.Write(World.CopyTerrainPool());
        }
    }
}



