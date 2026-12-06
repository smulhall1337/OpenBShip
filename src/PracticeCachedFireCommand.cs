using System;
using System.IO;

namespace FleetLab {
    internal enum PracticeCachedFireOutcome { SameOwner, LastXOccupied, EnqueueInvoked }

    internal sealed class PracticeCachedFireCommandResult {
        readonly byte[] orders;
        internal PracticeCachedFireOutcome Outcome { get; private set; }
        internal int LocalX { get; private set; }
        internal int LocalY { get; private set; }
        internal int SelectedSlot { get; private set; }
        internal int ComputedEnqueueCode { get; private set; }
        internal int AudioRequests { get; private set; }
        internal int SelectedUiRefreshRequests { get; private set; }
        internal int InvalidateRequests { get; private set; }
        internal short OpaqueUiWord { get { return 0; } }

        internal PracticeCachedFireCommandResult(byte[] orders, PracticeCachedFireOutcome outcome,
                int localX, int localY, PracticeFireQueueResult queued) {
            this.orders = (byte[])orders.Clone(); Outcome = outcome;
            LocalX = localX; LocalY = localY;
            SelectedSlot = queued == null ? -1 : queued.SelectedSlot;
            ComputedEnqueueCode = queued == null ? -1 : queued.ReturnCode;
            AudioRequests = queued == null ? 0 : 1;
            SelectedUiRefreshRequests = queued != null && queued.ClearedCoordinates ? 1 : 0;
            InvalidateRequests = queued != null && queued.ReturnCode == 1 ? 1 : 0;
        }

        internal byte[] CopyOrderPool() { return (byte[])orders.Clone(); }
    }

    // RIP B9A8...6A569: whole413100, cached mode6 ordinary branch413965..413A42,
    // using416250/4162A0/42D940. Source screen/selection admission is NOT recovered.
    // This bounded profile has local owner0, selected U175, target F60/F80 and
    // matching selector/selected equipment17 or18; network0/messageflag0. Inputs
    // come from copied seed0/core512 pools, with explicitly supplied queue cases,
    // rotation0..3 and raw world coordinates. Presentation callbacks are counted;
    // no source UI/audio, shot consumer or world update is executed here.
    internal static class PracticeCachedFireCommand {
        internal static PracticeCachedFireCommandResult Apply(byte[] ships, byte[] fleets,
                byte[] orderPool, int sourceShip, int targetFleet, int worldX, int worldY,
                int localOwner, int selector) {
            if (ships == null || ships.Length != 402000 || fleets == null || fleets.Length != 123000 ||
                    orderPool == null || orderPool.Length != 78000)
                throw new InvalidDataException("Cached firing command requires complete ship, fleet and order pools.");
            if (sourceShip != 175 || (targetFleet != 60 && targetFleet != 80) || localOwner != 0)
                throw new NotSupportedException("This cached command profile compares player0 Unit175 and targets60/80 only.");
            int sourceAt = sourceShip * 268, targetAt = targetFleet * 492, orderAt = sourceShip * 52;
            int equipment = BitConverter.ToInt32(ships, sourceAt + 84);
            if (BitConverter.ToInt16(ships, sourceAt + 4) != sourceShip ||
                    (equipment != 17 && equipment != 18) || selector != equipment)
                throw new NotSupportedException("This profile requires selected equipment/selector17 or18 and the original source identity.");
            int rotation = fleets[targetAt + 62];
            if (rotation > 3) throw new NotSupportedException("This profile compares four fleet orientations.");

            // Entry413100 resets the opaque UI word before this branch. The
            // outcome exposes that reset even when no queue request is made.
            if (BitConverter.ToInt16(fleets, targetAt + 6) == localOwner)
                return new PracticeCachedFireCommandResult(orderPool, PracticeCachedFireOutcome.SameOwner, 0, 0, null);

            // Test LAST X before changing kind/target or considering an earlier
            // hole. Calling the raw storage helper alone would lose this rule.
            if (BitConverter.ToInt16(orderPool, orderAt + 26) != -1)
                return new PracticeCachedFireCommandResult(orderPool, PracticeCachedFireOutcome.LastXOccupied, 0, 0, null);

            long offsetX = (long)worldX - BitConverter.ToInt16(fleets, targetAt + 12);
            long offsetY = (long)worldY - BitConverter.ToInt16(fleets, targetAt + 14);
            long x = rotation == 0 ? offsetX : rotation == 1 ? offsetY : rotation == 2 ? 9 - offsetX : 9 - offsetY;
            long y = rotation == 0 ? offsetY : rotation == 1 ? 9 - offsetX : rotation == 2 ? 9 - offsetY : offsetX;
            if (x < short.MinValue || x > short.MaxValue || y < short.MinValue || y > short.MaxValue)
                throw new NotSupportedException("This profile requires local coordinates within signed16 storage without truncation.");
            // Raw out-of-grid values and X=-1 are deliberately retained. This
            // branch performs no deduplication, range or ammunition admission.
            var queued = PracticeFireQueue.Enqueue(ships, fleets, orderPool, sourceShip,
                equipment, targetFleet, (int)x, (int)y);
            return new PracticeCachedFireCommandResult(queued.CopyOrderPool(),
                PracticeCachedFireOutcome.EnqueueInvoked, (int)x, (int)y, queued);
        }
    }
}
