using System;
using System.IO;

namespace FleetLab
{
    // Supported RIP B9A8...A569: whole4141A0, context5 branch only.
    // Table4142C4[4] ->4142AE: byte[selected+468] -> DWORD5C3344.
    // Original2020 positive numeric sweep and2026 frame join; independent
    // readers2021/2027 and fresh proofs2025/2029. The cache remains separate
    // from the existing complete-world packet format.
    internal static class PracticeSelectedRecordCache
    {
        internal const int FleetBytes = 492;
        internal const int FleetCount = 250;
        internal const int SourceByteOffset = 468;

        internal static int NextValue(byte[] fleetPool, int selectedFleet, int viewContext)
        {
            // Explicit modern boundary validation. The original dereferences
            // a native pointer; malformed pointers do not have recovered semantics.
            if (fleetPool == null || fleetPool.Length != FleetBytes * FleetCount)
                throw new InvalidDataException("Selected-record cache requires all 250 fleet records.");
            if (selectedFleet < 0 || selectedFleet >= FleetCount)
                throw new ArgumentOutOfRangeException("selectedFleet");
            if (viewContext != 5)
                throw new NotSupportedException("Only the independently compared context-5 cache path is admitted.");

            // Byte is unsigned. Reading an Int32 or sign-extending SByte
            // would disagree with the original MOV CL/MOV [cache],ECX path.
            return fleetPool[selectedFleet * FleetBytes + SourceByteOffset];
        }
    }
}
