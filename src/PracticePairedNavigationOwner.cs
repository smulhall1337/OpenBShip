using System;
using System.IO;

namespace FleetLab
{
    internal sealed class PracticePairedNavigationOwner
    {
        readonly PracticeIntentPreparationRules rules;
        readonly PracticeOwnerVisibilityRules visibility;
        internal int MaximumPolls { get; private set; } internal PracticePairedNavigationOwner(string programs, int maximumPolls = 320)
        {
            if(maximumPolls!=320)throw new NotSupportedException("Only compared initialized spans320/8192 are supported."); MaximumPolls=maximumPolls; rules = new PracticeIntentPreparationRules(programs);
            visibility = PracticeOwnerVisibilityRules.Load(programs);
        }
        static int I(byte[] b, int p) { return BitConverter.ToInt32(b, p); }
        static int W(byte[] b, int p) { return BitConverter.ToInt16(b, p); }
        internal sealed class Visit
        {
            readonly byte[] fleets, scratch;
            internal PracticeAiSharedBacking Backing { get; private set; }
            internal PracticeAiRouteGrid Grid { get; private set; }
            internal PracticeQueuedNavigationOutcome? NavigationOutcome { get; private set; }
            internal Visit(byte[] f, PracticeAiSharedBacking b, PracticeAiRouteGrid g, byte[] c, PracticeQueuedNavigationOutcome? outcome)
            { fleets = f; Backing = b; Grid = g; scratch = c; NavigationOutcome = outcome; }
            internal byte[] CopyFleetPool() { return (byte[])fleets.Clone(); }
            internal byte[] CopyCandidateScratch() { return (byte[])scratch.Clone(); }
        }

        // Whole source prephase + aligned owner. Task2, the initialized heap
        // and selected fleet14 remain intact. The original middle mode5 entry
        // is a compared no-op; the caller performs two movement batches next.
        internal Visit Advance(byte[] ships, byte[] fleets, byte[] terrain,
            PracticeAiSharedBacking backing, PracticeAiRouteGrid grid, byte[] scratch, uint phase, int clock)
        {
            if (ships == null || ships.Length != 402000 || terrain == null || terrain.Length != 246000 || scratch == null || scratch.Length != 1184)
                throw new InvalidDataException("Complete copied ships, terrain and candidate scratch required.");
            if (phase < 193 || phase > 192+MaximumPolls || clock != 44346 + (phase - 192) * 40)
                throw new NotSupportedException("Only the compared initialized phase/clock sequence is admitted.");
            PracticeInitializedNavigationContext.Validate(grid, fleets, backing, clock, MaximumPolls);
            for (int slot = 0; slot < 250; slot++)
            {
                int at = slot * 492; var task = backing.CopyTaskRecord(slot);
                if (I(fleets, at) != (slot == 16 || slot == 17 ? 1 : 0) || I(fleets, at + 472) != 0 ||
                    I(task, 204) != 0x4b47a0 + at || BitConverter.ToUInt32(task, 208) != 0x70000000u + (uint)(slot * 6432 + 16) ||
                    slot != 16 && (I(task, 304) != 0 || fleets[at + 482] != 255))
                    throw new NotSupportedException("Paired navigation retains only initialized actors16/17 and excludes unrelated active fleets, links, policy and navigation.");
                foreach (int p in new[] { 464, 465, 466, 467, 480, 481, 486 })
                    if (fleets[at + p] != 0) throw new NotSupportedException("Uncompared policy/visibility dependency.");
            }
            for (int unit = 0; unit < 1500; unit++)
            {
                int at = unit * 268, kind = I(ships, at);
                if (kind >= 5 && kind <= 7)
                    for (int n = 0; n < 4; n++) if (I(ships, at + 56 + n * 4) != 0)
                        throw new NotSupportedException("Initialized navigation excludes active carrier links.");
            }
            if(W(fleets,17*492+4)!=17||W(fleets,17*492+6)!=1||W(fleets,17*492+60)!=5||fleets[17*492+485]!=2||I(backing.CopyTaskRecord(17),0)!=2||I(backing.CopyTaskRecord(17),308)!=-2)throw new NotSupportedException("Paired navigation retains original actor17 owner1/speed5/intent2/task2/cachedpoint.");
            int actor = 16 * 492;
            PracticeQueuedNavigationOutcome? outcome = null;
            if (I(backing.CopyTaskRecord(16), 304) == 0 && fleets[actor + 482] == 255)
            {
                var pre = PracticePrephaseIdle.Evaluate(fleets, backing, 0, -1);
                fleets = pre.CopyFleetPool(); backing = pre.Backing;
            }
            else
            {
                var nav = PracticeQueuedNavigation.EvaluateForInitializedIntent(grid, fleets, terrain, backing, clock, MaximumPolls);
                fleets = nav.CopyFleetPool(); backing = nav.Backing; grid = nav.Grid; outcome = nav.Outcome;
            }
            var candidate = (byte[])scratch.Clone();
            if ((phase & 31) != 0) return new Visit(fleets, backing, grid, candidate, outcome);
            fleets = visibility.Apply(fleets, -1, 0, 0, 0, 14).CopyFleetPool();
            fleets = visibility.Apply(fleets, 1, 0, 0, 0, 14).CopyFleetPool();
            foreach(int slot in new[]{16,17})
            {
            actor=slot*492;
            var record = backing.CopyTaskRecord(slot);
            bool nonempty = W(fleets, actor + 40) != -1;
            if (nonempty && I(record, 304) == 0 && I(fleets, actor + 476) != 2)
            {
                int count=0;while(count<5&&W(fleets,actor+40+count*2)!=-1)count++;if(count==0)throw new InvalidDataException("Nonempty source queue required."); // 41C6E9..41C708 rewrites LAST occupied point.
                BitConverter.GetBytes(2).CopyTo(record, 200);
                BitConverter.GetBytes((short)I(record, 8)).CopyTo(fleets, actor + 40 + (count-1)*2);
                BitConverter.GetBytes((short)I(record, 12)).CopyTo(fleets, actor + 50 + (count-1)*2);
            }
            var scan = PracticeFleetCandidates.Evaluate(ships, fleets, record, rules.Metadata, rules.Ranges, slot, 1, 1);
            if (!scan.EquipmentFound || scan.Candidates.Count != 0 || scan.RouteUiRequests != 0)
                throw new NotSupportedException("Initialized owner requires the compared equipped actor without an admitted target.");
            fleets = scan.CopyFleetPool(); record = scan.CopyTaskRecord(); Array.Clear(record, 212, 24);
            backing = backing.WithTaskRecord(slot, record); scan.CopyScratchBytes().CopyTo(candidate, 0);
            BitConverter.GetBytes(-1).CopyTo(candidate, 176);
            if (W(fleets, actor + 40) == -1)
            {
                int goal = I(record, 200);
                if (goal == 2 && I(record, 304) == 1 && slot == 16)
                {
                    var route = PracticeGoalRoute.BuildForInitializedIntent(grid, fleets, terrain, backing, clock, false, MaximumPolls);
                    backing = route.Backing; grid = route.Grid;
                }
                else if (goal == 2)
                {
                    var delay = PracticeGoalDelay.Schedule(fleets, backing, slot, clock, 32000);
                    fleets = delay.CopyFleetPool(); backing = delay.Backing;
                }
                else if (goal == 3)
                {
                    var emit = PracticeGoalDelay.EmitWhenDue(fleets, backing, slot, clock);
                    fleets = emit.CopyFleetPool(); backing = emit.Backing;
                }
                else if (goal == 4)
                {
                    BitConverter.GetBytes((short)I(record, 8)).CopyTo(fleets, actor + 40);
                    BitConverter.GetBytes((short)I(record, 12)).CopyTo(fleets, actor + 50);
                }
                else throw new NotSupportedException("Only carried task2/goals2..4 were compared.");
            }
            }
            return new Visit(fleets, backing, grid, candidate, outcome);
        }
    }
}
