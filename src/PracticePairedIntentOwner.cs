using System;
using System.IO;

namespace FleetLab
{
    // Original1351 / independent1352R2 / fresh1354. Two actual map fleets,
    // one source RNG and candidate scratch, visited in ascending slot order.
    // This is a separate admission contract, not a wider single-fleet factory.
    internal sealed class PracticePairedIntentOwner
    {
        readonly PracticeIntentPreparationRules rules;
        readonly PracticeOwnerVisibilityRules visibility;
        internal PracticePairedIntentOwner(string programs)
        { rules = new PracticeIntentPreparationRules(programs); visibility = PracticeOwnerVisibilityRules.Load(programs); }
        static int I(byte[] b, int at) { return BitConverter.ToInt32(b, at); }
        static int W(byte[] b, int at) { return BitConverter.ToInt16(b, at); }
        static void Put(byte[] b, int at, int value) { BitConverter.GetBytes(value).CopyTo(b, at); }

        internal sealed class Visit
        {
            readonly byte[] fleets, scratch;
            internal PracticeAiSharedBacking Backing { get; private set; }
            internal uint RandomState { get; private set; }
            internal int SelectedWaypoint { get; private set; }
            internal int RouteUiRequests { get; private set; }
            internal Visit(byte[] f, PracticeAiSharedBacking b, byte[] c, uint random, int selected, int ui)
            { fleets = f; Backing = b; scratch = c; RandomState = random; SelectedWaypoint = selected; RouteUiRequests = ui; }
            internal byte[] CopyFleetPool() { return (byte[])fleets.Clone(); }
            internal byte[] CopyCandidateScratch() { return (byte[])scratch.Clone(); }
        }

        internal Visit Advance(byte[] ships, byte[] fleets, PracticeAiSharedBacking backing,
            byte[] candidate, uint phase, int clock, uint random, int selectedWaypoint)
        {
            if (ships == null || ships.Length != 402000 || fleets == null || fleets.Length != 123000 || backing == null || candidate == null || candidate.Length != 1184)
                throw new InvalidDataException("Complete paired owner pools required.");
            bool prefix = phase == 31 || phase == 32 || phase == 64 || phase == 96 || phase == 128 || phase == 160 || phase == 192;
            if (!(prefix && (clock == 12345 || clock == 44345 || clock == 44346) || phase >= 193 && phase <= 320 && clock == 44346 + (phase - 192) * 40) || selectedWaypoint != 4 && selectedWaypoint != -1)
                throw new NotSupportedException("Only the compared paired intent visits and128 supplied motion polls are admitted.");
            for (int slot = 0; slot < 250; slot++)
            {
                int at = slot * 492; var task = backing.CopyTaskRecord(slot);
                if (I(fleets, at) != (slot == 16 || slot == 17 ? 1 : 0) || I(fleets, at + 472) != 0 || fleets[at + 482] != 255 ||
                    I(task, 304) != 0 || I(task, 204) != 0x4b47a0 + at || BitConverter.ToUInt32(task, 208) != 0x70000000u + (uint)(slot * 6432 + 16))
                    throw new NotSupportedException("Paired owner requires exactly map actors16/17 without collision or navigation.");
                foreach (int p in new[] { 464, 465, 466, 467, 480, 481, 486 })
                    if (fleets[at + p] != 0) throw new NotSupportedException("Active policy/visibility dependencies are outside the paired profile.");
            }
            for (int unit = 0; unit < 1500; unit++)
            {
                int at = unit * 268, kind = I(ships, at);
                if (kind >= 5 && kind <= 7) for (int n = 0; n < 4; n++)
                    if (I(ships, at + 56 + n * 4) != 0) throw new NotSupportedException("Paired comparison supplies dormant carrier links.");
            }
            var pre = PracticePrephaseIdle.Evaluate(fleets, backing, 0, selectedWaypoint);
            fleets = pre.CopyFleetPool(); backing = pre.Backing;
            int selected = pre.SelectedWaypoint, ui = pre.RouteUiRequests;
            var scratch = (byte[])candidate.Clone();
            if ((phase & 31) != 0) return new Visit(fleets, backing, scratch, random, selected, ui);
            fleets = visibility.Apply(fleets, -1, 0, 0, 0, 14).CopyFleetPool();
            fleets = visibility.Apply(fleets, 1, 0, 0, 0, 14).CopyFleetPool();
            foreach (int actor in new[] { 16, 17 })
            {
                int at = actor * 492; var record = backing.CopyTaskRecord(actor); int goal = I(record, 200);
                if (W(fleets, at + 4) != actor || W(fleets, at + 6) != 1 || W(fleets, at + 60) != (actor == 16 ? 3 : 5) ||
                    fleets[at + 485] != 2 || I(fleets, at + 476) != 0 || goal < 0 || goal > 4 || I(record, 0) != (goal == 0 ? 0 : 2))
                    throw new NotSupportedException("Paired comparison retains original owner1 identities, speeds, intent and task0/2 goals.");
                for (int n = W(fleets, at + 40) == -1 ? 0 : 1; n < 5; n++)
                    if (W(fleets, at + 40 + n * 2) != -1) throw new NotSupportedException("Only the compared single cached point per actor is admitted.");
                if (W(fleets, at + 40) != -1)
                {
                    if (I(record, 308) != -2 || W(fleets, at + 40) != I(record, 8) || W(fleets, at + 50) != I(record, 12))
                        throw new NotSupportedException("Paired moving route requires its original cached destination.");
                    Put(record, 200, 2);
                    BitConverter.GetBytes((short)I(record, 8)).CopyTo(fleets, at + 40);
                    BitConverter.GetBytes((short)I(record, 12)).CopyTo(fleets, at + 50);
                }
                var scan = PracticeFleetCandidates.Evaluate(ships, fleets, record, rules.Metadata, rules.Ranges, actor, 1, 1);
                if (!scan.EquipmentFound || scan.Candidates.Count != 0 || scan.RouteUiRequests != 0)
                    throw new NotSupportedException("Both paired actors require actual equipment and no admitted target.");
                fleets = scan.CopyFleetPool(); record = scan.CopyTaskRecord(); Array.Clear(record, 212, 24);
                scan.CopyScratchBytes().CopyTo(scratch, 0); Put(scratch, 176, -1);
                if (W(fleets, at + 40) == -1)
                {
                    goal = I(record, 200);
                    if (goal == 0)
                    {
                        Array.Copy(record, 0, record, 20, 180); Array.Clear(record, 0, 20);
                        Put(record, 0, 2); Put(record, 200, 1); selected = -1; ui++;
                    }
                    else if (goal == 1)
                    {
                        if (I(record, 308) != -1) throw new NotSupportedException("Only the first paired random destination is compared.");
                        random = unchecked(random * 214013u + 2531011u); int x = (int)((random >> 16) & 32767u) % 64 * 10;
                        random = unchecked(random * 214013u + 2531011u); int y = (int)((random >> 16) & 32767u) % 64 * 10;
                        Put(record, 8, x); Put(record, 12, y); Put(record, 308, -2); Put(record, 200, 2); fleets[at + 485] = 2;
                    }
                    else if (goal == 2 || goal == 3)
                    {
                        backing = backing.WithTaskRecord(actor, record);
                        var result = goal == 2 ? PracticeGoalDelay.Schedule(fleets, backing, actor, clock, 32000) : PracticeGoalDelay.EmitWhenDue(fleets, backing, actor, clock);
                        fleets = result.CopyFleetPool(); record = result.Backing.CopyTaskRecord(actor);
                    }
                    else throw new NotSupportedException("Paired profile does not admit an empty goal4 route.");
                }
                backing = backing.WithTaskRecord(actor, record);
            }
            return new Visit(fleets, backing, scratch, random, selected, ui);
        }
    }
}
