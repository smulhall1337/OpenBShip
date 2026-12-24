using System;
using System.Collections.Generic;

namespace OpenBShip
{
    public static class DisplayModesTest
    {
        private sealed class FakeDisplay : DisplayModes.IDisplay
        {
            public readonly Dictionary<string, DisplayModes.Mode> Modes = new Dictionary<string, DisplayModes.Mode>();
            public readonly List<string> Writes = new List<string>();
            public bool FailChange, ReportSuccessWithoutChanging;
            public IEnumerable<string> AttachedDisplays() => Modes.Keys;
            public bool Read(string device, out DisplayModes.Mode mode) => Modes.TryGetValue(device, out mode);
            public int Change(string device, DisplayModes.Mode mode)
            {
                Writes.Add(device);
                if (FailChange)
                    return -2;
                if (!ReportSuccessWithoutChanging)
                    Modes[device] = mode;
                return 0;
            }
        }

        private static void Check(bool condition, string failure)
        {
            if (!condition)
                throw new InvalidOperationException(failure);
        }

        public static int Run()
        {
            var adapter = new FakeDisplay();
            var primary = new DisplayModes.Mode { Width = 1920, Height = 1080, BitsPerPixel = 32, Frequency = 60 };
            var secondary = new DisplayModes.Mode { X = 1920, Width = 1080, Height = 1920, BitsPerPixel = 32, Frequency = 120, Orientation = 1 };
            adapter.Modes["Primary"] = primary;
            adapter.Modes["Secondary"] = secondary;
            var saved = DisplayModes.Capture(adapter);

            var clean = saved.Restore();
            Check(clean.Success && clean.Lines.Count == 2 && adapter.Writes.Count == 0, "A clean exit should leave both screens alone.");

            adapter.Modes["Primary"] = new DisplayModes.Mode { Width = 640, Height = 480, BitsPerPixel = 8, Frequency = 60 };
            var moved = secondary;
            moved.X = 640;
            adapter.Modes["Secondary"] = moved;
            var restored = saved.Restore();
            Check(restored.Success && adapter.Writes.Count == 2 && adapter.Modes["Primary"].SameAs(primary) &&
                  adapter.Modes["Secondary"].SameAs(secondary), "Both changed screens should be restored.");

            adapter.Modes["Primary"] = default;
            adapter.FailChange = true;
            var rejected = saved.Restore();
            Check(!rejected.Success && rejected.Lines[0].Contains("returned -2"), "A rejected mode must be reported.");

            adapter.FailChange = false;
            adapter.ReportSuccessWithoutChanging = true;
            Check(!saved.Restore().Success, "A successful call must still be checked against the actual mode.");

            adapter.Modes.Remove("Secondary");
            Check(saved.Restore().Lines[1].Contains("could not read"), "A disappeared screen must be reported.");

            try { DisplayModes.Capture(new FakeDisplay()); }
            catch (InvalidOperationException) { return 6; }
            throw new InvalidOperationException("An empty display snapshot must prevent launch.");
        }
    }
}
