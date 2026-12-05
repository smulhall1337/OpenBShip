using System;
using System.IO;
using System.Security.Cryptography;

namespace FleetLab
{
    // Separate admission, shared algorithms. Public task11 entry points retain
    // their existing profile; original1325R2/1326/1328 establish only this new
    // initialized task2 context, not arbitrary tasks or source worlds.
    internal enum PracticeNavigationProfile { LegacyTask11, InitializedTask2, PairedInitializedTask2, ClockedPairedTask2, CadencedPairedTask2, DifficultyPairedTask2, DifficultyOnePairedTask2, DifficultyTwoPairedTask2, Scenario205Task2, Scenario205LateTask2 }

    internal static class PracticeInitializedNavigationContext
    {
        internal static void Validate(PracticeAiRouteGrid grid, byte[] fleets,
            PracticeAiSharedBacking backing, int clock, int maximumPolls = 320)
        {
            if (grid == null || backing == null) throw new ArgumentNullException("grid/backing");
            if (fleets == null || fleets.Length != 123000) throw new InvalidDataException("Complete fleet pool required.");
            if(maximumPolls!=320&&maximumPolls!=8192)throw new NotSupportedException("Only the compared320/8192-poll initialized spans are admitted."); int at = 16 * 492;
            var task = backing.CopyTaskRecord(16);
            int nav = BitConverter.ToInt32(task, 304);
            if (grid.TaskSlot != 16 || BitConverter.ToInt32(fleets, at) != 1 ||
                BitConverter.ToInt16(fleets, at + 4) != 16 || BitConverter.ToInt16(fleets, at + 6) != 1 ||
                BitConverter.ToInt32(task, 0) != 2 || BitConverter.ToInt32(task, 308) != -2 ||
                BitConverter.ToUInt32(task, 204) != 0x4b47a0u + (uint)at ||
                BitConverter.ToUInt32(task, 208) != grid.NormalizedTableReference ||
                (nav != 0 && nav != 1) || BitConverter.ToInt16(fleets, at + 60) != 3 || fleets[at + 485] != 2 ||
                (fleets[at + 482] != 254 && fleets[at + 482] != 255) ||
                clock < 44386 || clock > 44346+maximumPolls*40 || (clock - 44346) % 40 != 0)
                throw new NotSupportedException("Initialized navigation requires the compared actor16/task2/owner1/speed3/intent2 and supplied compared clock span.");
        }

        // Original1387/independent1388/fresh1390. Separate internal admission;
        // the single-fleet and public paired320 contracts keep their guards.
        internal static void ValidatePaired(PracticeAiRouteGrid grid, byte[] fleets,
            PracticeAiSharedBacking backing, int clock, int maximumPolls)
        {
            if (grid == null || backing == null) throw new ArgumentNullException("grid/backing");
            if (fleets == null || fleets.Length != 123000) throw new InvalidDataException("Complete fleet pool required.");
            if (maximumPolls != 8192 || (grid.TaskSlot != 16 && grid.TaskSlot != 17))
                throw new NotSupportedException("Paired arrival admits only the compared8192-poll actors16/17.");
            int slot = grid.TaskSlot, at = slot * 492;
            var task = backing.CopyTaskRecord(slot); int nav = BitConverter.ToInt32(task, 304);
            if (BitConverter.ToInt32(fleets, at) != 1 || BitConverter.ToInt16(fleets, at + 4) != slot ||
                BitConverter.ToInt16(fleets, at + 6) != 1 || BitConverter.ToInt32(task, 0) != 2 ||
                BitConverter.ToInt32(task, 308) != -2 || BitConverter.ToUInt32(task, 204) != 0x4b47a0u + (uint)at ||
                BitConverter.ToUInt32(task, 208) != grid.NormalizedTableReference || (nav != 0 && nav != 1) ||
                BitConverter.ToInt16(fleets, at + 60) != (slot == 16 ? 3 : 5) || fleets[at + 485] != 2 ||
                (fleets[at + 482] != 254 && fleets[at + 482] != 255) ||
                clock < 44386 || clock > 44346 + maximumPolls * 40 || (clock - 44346) % 40 != 0)
                throw new NotSupportedException("Paired arrival retains original task2/owner1/roster speed/intent2 and supplied clock.");
        }
        // Original1422 / independent1423 / fresh1425:256 supplied clock frames.
        // Only actor16 navigates in these profiles; actor17 remains active but
        // its collision byte and initialized grid retain their earlier values.
        internal static void ValidateClockedPair(PracticeAiRouteGrid grid, byte[] fleets,
            PracticeAiSharedBacking backing, int clock, int maximumFrames)
        {
            if (maximumFrames != 256) throw new NotSupportedException("Only the compared256-frame clock span is admitted.");
            if (grid == null || backing == null) throw new ArgumentNullException("grid/backing");
            if (fleets == null || fleets.Length != 123000) throw new InvalidDataException("Complete fleet pool required.");
            int at = 16 * 492; var task = backing.CopyTaskRecord(16); int nav = BitConverter.ToInt32(task,304);
            if (grid.TaskSlot != 16 || BitConverter.ToInt32(fleets,at) != 1 || BitConverter.ToInt16(fleets,at+4) != 16 ||
                BitConverter.ToInt16(fleets,at+6) != 1 || BitConverter.ToInt16(fleets,at+60) != 3 || fleets[at+485] != 2 ||
                BitConverter.ToInt32(task,0) != 2 || BitConverter.ToInt32(task,308) != -2 ||
                BitConverter.ToUInt32(task,204) != 0x4b47a0u+(uint)at || BitConverter.ToUInt32(task,208) != grid.NormalizedTableReference ||
                (nav != 0 && nav != 1) || (fleets[at+482] != 254 && fleets[at+482] != 255) ||
                clock < 12345 || clock > 267345 || (clock-12345)%1000 != 0)
                throw new NotSupportedException("Clocked navigation retains compared actor16/task2/owner1 and supplied body samples.");
        }
        // Separate original1440 four1024-frame histories;old256 admission unchanged.
        internal static void ValidateCadencedPair(PracticeAiRouteGrid grid, byte[] fleets,
            PracticeAiSharedBacking backing, int clock, int maximumFrames)
        {
            if (maximumFrames != 1024) throw new NotSupportedException("Only the compared1024-frame clock span is admitted.");
            if (grid == null || backing == null) throw new ArgumentNullException("grid/backing");
            if (fleets == null || fleets.Length != 123000) throw new InvalidDataException("Complete fleet pool required.");
            int at = 16 * 492; var task = backing.CopyTaskRecord(16); int nav = BitConverter.ToInt32(task,304);
            if (grid.TaskSlot != 16 || BitConverter.ToInt32(fleets,at) != 1 || BitConverter.ToInt16(fleets,at+4) != 16 ||
                BitConverter.ToInt16(fleets,at+6) != 1 || BitConverter.ToInt16(fleets,at+60) != 3 || fleets[at+485] != 2 ||
                BitConverter.ToInt32(task,0) != 2 || BitConverter.ToInt32(task,308) != -2 ||
                BitConverter.ToUInt32(task,204) != 0x4b47a0u+(uint)at || BitConverter.ToUInt32(task,208) != grid.NormalizedTableReference ||
                (nav != 0 && nav != 1) || (fleets[at+482] != 254 && fleets[at+482] != 255) ||
                clock < 12345 || clock > 53265 || (clock-12345)%40 != 0)
                throw new NotSupportedException("40ms cadence navigation retains compared actor16/task2/owner1 and supplied body samples.");
        }
        // Same compared geometry/clock span;the separate caller selects4000
        // rather than32000. No prior admission is relaxed by this wrapper.
        internal static int DelayFor(PracticeNavigationProfile profile)
        {return profile==PracticeNavigationProfile.DifficultyOnePairedTask2?16000:profile==PracticeNavigationProfile.DifficultyTwoPairedTask2?8000:profile==PracticeNavigationProfile.DifficultyPairedTask2?4000:32000;}
        internal static void ValidateIntermediateDifficultyPair(PracticeAiRouteGrid grid,byte[] fleets,PracticeAiSharedBacking backing,int clock,int maximumFrames)
        {ValidateCadencedPair(grid,fleets,backing,clock,maximumFrames);}        internal static void ValidateDifficultyPair(PracticeAiRouteGrid grid,byte[] fleets,PracticeAiSharedBacking backing,int clock,int maximumFrames)
        {ValidateCadencedPair(grid,fleets,backing,clock,maximumFrames);}
        internal static void Pin(byte[] bytes, int length, string expected)
        {
            if (bytes == null) throw new ArgumentNullException("map/presets");
            using (var hash = SHA256.Create())
                if (bytes.Length != length || BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", "") != expected)
                    throw new NotSupportedException("Initialized navigation requires the compared BSSB202 and WORLDDOM files.");
        }
    }
}

