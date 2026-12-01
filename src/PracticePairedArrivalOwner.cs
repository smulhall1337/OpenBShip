using System;
using System.IO;

namespace FleetLab
{
    // Closed original1387/independent1388 profile. Both actors keep separate
    // grids, but source slot order, backing and candidate scratch are shared.
    internal sealed class PracticePairedArrivalOwner
    {
        readonly PracticeIntentPreparationRules rules;
        readonly PracticeOwnerVisibilityRules visibility;

        internal PracticePairedArrivalOwner(string programs)
        {
            rules = new PracticeIntentPreparationRules(programs);
            visibility = PracticeOwnerVisibilityRules.Load(programs);
        }

        static int I(byte[] bytes, int at) { return BitConverter.ToInt32(bytes, at); }
        static int W(byte[] bytes, int at) { return BitConverter.ToInt16(bytes, at); }
        static void Put(byte[] bytes, int at, int value) { BitConverter.GetBytes(value).CopyTo(bytes, at); }
        static void Word(byte[] bytes, int at, int value) { BitConverter.GetBytes(unchecked((short)value)).CopyTo(bytes, at); }

        internal sealed class Visit
        {
            readonly byte[] fleets, scratch;
            internal PracticeAiSharedBacking Backing { get; private set; }
            internal PracticeAiRouteGrid FirstGrid { get; private set; }
            internal PracticeAiRouteGrid SecondGrid { get; private set; }
            internal Visit(byte[] fleets, PracticeAiSharedBacking backing,
                PracticeAiRouteGrid first, PracticeAiRouteGrid second, byte[] scratch)
            { this.fleets = fleets; Backing = backing; FirstGrid = first; SecondGrid = second; this.scratch = scratch; }
            internal byte[] CopyFleetPool() { return (byte[])fleets.Clone(); }
            internal byte[] CopyCandidateScratch() { return (byte[])scratch.Clone(); }
        }

        internal Visit Advance(byte[] ships, byte[] fleets, byte[] terrain, PracticeAiSharedBacking backing,
            PracticeAiRouteGrid first, PracticeAiRouteGrid second, byte[] scratch, uint phase, int clock)
        {
            if (ships == null || ships.Length != 402000 || terrain == null || terrain.Length != 246000 ||
                scratch == null || scratch.Length != 1184)
                throw new InvalidDataException("Complete copied ships, terrain and candidate scratch required.");
            if (phase < 193 || phase > 8384 || clock != 44346 + (phase - 192) * 40)
                throw new NotSupportedException("Only the compared paired8192 phase/clock sequence is admitted.");
            PracticeInitializedNavigationContext.ValidatePaired(first, fleets, backing, clock, 8192);
            PracticeInitializedNavigationContext.ValidatePaired(second, fleets, backing, clock, 8192);
            if (first.TaskSlot != 16 || second.TaskSlot != 17)
                throw new NotSupportedException("Paired grids must retain ascending actor identities.");
            for (int slot = 0; slot < 250; slot++)
            {
                int at = slot * 492; var task = backing.CopyTaskRecord(slot);
                if (I(fleets, at) != (slot == 16 || slot == 17 ? 1 : 0) || I(fleets, at + 472) != 0 ||
                    I(task, 204) != 0x4b47a0 + at || BitConverter.ToUInt32(task, 208) != 0x70000010u + (uint)(slot * 6432) ||
                    (slot != 16 && slot != 17 && (I(task, 304) != 0 || fleets[at + 482] != 255)))
                    throw new NotSupportedException("Paired arrival excludes unrelated active fleets, links, policy and navigation.");
                foreach (int offset in new[] { 464, 465, 466, 467, 480, 481, 486 })
                    if (fleets[at + offset] != 0) throw new NotSupportedException("Uncompared policy or visibility dependency.");
            }
            for (int unit = 0; unit < 1500; unit++)
            {
                int at = unit * 268, kind = I(ships, at);
                if (kind >= 5 && kind <= 7)
                    for (int link = 0; link < 4; link++)
                        if (I(ships, at + 56 + link * 4) != 0)
                            throw new NotSupportedException("Paired arrival excludes active carrier links.");
            }

            // The full source prephase is ascending. A result from actor16
            // must reach actor17's callback and the following owner visit.
            for (int slot = 0; slot < 250; slot++)
            {
                if ((slot == 16 || slot == 17) && (I(backing.CopyTaskRecord(slot), 304) != 0 || fleets[slot * 492 + 482] != 255))
                {
                    var nav = PracticeQueuedNavigation.EvaluateForPairedArrival(slot == 16 ? first : second, fleets, terrain, backing, clock);
                    fleets = nav.CopyFleetPool(); backing = nav.Backing;
                    if (slot == 16) first = nav.Grid; else second = nav.Grid;
                }
                else backing = PracticeNavigationGate.Evaluate(fleets, backing, slot).Backing;
            }
            var candidate = (byte[])scratch.Clone();
            if ((phase & 31) != 0) return new Visit(fleets, backing, first, second, candidate);
            fleets = visibility.Apply(fleets, -1, 0, 0, 0, 14).CopyFleetPool();
            fleets = visibility.Apply(fleets, 1, 0, 0, 0, 14).CopyFleetPool();
            foreach (int slot in new[] { 16, 17 })
            {
                int at = slot * 492; var record = backing.CopyTaskRecord(slot);
                if (W(fleets, at + 40) != -1 && I(record, 304) == 0 && I(fleets, at + 476) != 2)
                {
                    int count = 0; while (count < 5 && W(fleets, at + 40 + count * 2) != -1) count++;
                    Put(record, 200, 2);
                    // RIP41C6E9..41C708 rewrites the LAST occupied point.
                    Word(fleets, at + 40 + (count - 1) * 2, I(record, 8));
                    Word(fleets, at + 50 + (count - 1) * 2, I(record, 12));
                }
                var scan = PracticeFleetCandidates.Evaluate(ships, fleets, record, rules.Metadata, rules.Ranges, slot, 1, 1);
                if (!scan.EquipmentFound || scan.Candidates.Count != 0 || scan.RouteUiRequests != 0)
                    throw new NotSupportedException("Paired arrival requires the compared equipped actors without admitted targets.");
                fleets = scan.CopyFleetPool(); record = scan.CopyTaskRecord(); Array.Clear(record, 212, 24);
                backing = backing.WithTaskRecord(slot, record); scan.CopyScratchBytes().CopyTo(candidate, 0); Put(candidate, 176, -1);
                if (W(fleets, at + 40) == -1)
                {
                    int goal = I(record, 200);
                    if (goal == 2 && I(record, 304) == 1)
                    {
                        var route = PracticeGoalRoute.BuildForInitializedIntent(slot == 16 ? first : second,
                            fleets, terrain, backing, clock, false, 8192, PracticeNavigationProfile.PairedInitializedTask2);
                        backing = route.Backing; if (slot == 16) first = route.Grid; else second = route.Grid;
                    }
                    else if (goal == 2 || goal == 3)
                    {
                        var delay = goal == 2 ? PracticeGoalDelay.Schedule(fleets, backing, slot, clock, 32000)
                            : PracticeGoalDelay.EmitWhenDue(fleets, backing, slot, clock);
                        fleets = delay.CopyFleetPool(); backing = delay.Backing;
                    }
                    else if (goal == 4)
                    { Word(fleets, at + 40, I(record, 8)); Word(fleets, at + 50, I(record, 12)); }
                    else throw new NotSupportedException("Only carried task2/goals2..4 were compared.");
                }
            }
            return new Visit(fleets, backing, first, second, candidate);
        }
    }
}
