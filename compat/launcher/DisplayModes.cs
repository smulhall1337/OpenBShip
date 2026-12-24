using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace OpenBShip
{
    public sealed class DisplayModes
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        internal struct Mode
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Device;
            public ushort SpecVersion, DriverVersion, Size, DriverExtra;
            public uint Fields;
            public int X, Y;
            public uint Orientation, FixedOutput;
            public short Color, Duplex, YResolution, TTOption, Collate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Form;
            public ushort LogPixels;
            public uint BitsPerPixel, Width, Height, Flags, Frequency;
            public uint ICMMethod, ICMIntent, MediaType, DitherType, Reserved1, Reserved2, PanningWidth, PanningHeight;

            public bool SameAs(Mode other) =>
                Width == other.Width && Height == other.Height && BitsPerPixel == other.BitsPerPixel &&
                Frequency == other.Frequency && X == other.X && Y == other.Y &&
                Orientation == other.Orientation && FixedOutput == other.FixedOutput && Flags == other.Flags;

            public override string ToString() => $"{Width}x{Height}x{BitsPerPixel}@{Frequency} ({X},{Y}, orientation {Orientation})";
        }

        internal interface IDisplay
        {
            IEnumerable<string> AttachedDisplays();
            bool Read(string device, out Mode mode);
            int Change(string device, Mode mode);
        }

        private sealed class WindowsDisplay : IDisplay
        {
            private const uint AttachedToDesktop = 1;
            private const int CurrentSettings = -1;

            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
            private struct Device
            {
                public uint Size;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
                public uint Flags;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
            }

            [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            private static extern bool EnumDisplayDevicesW(string device, uint index, ref Device display, uint flags);
            [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            private static extern bool EnumDisplaySettingsW(string device, int number, ref Mode mode);
            [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            private static extern int ChangeDisplaySettingsExW(string device, ref Mode mode, IntPtr window, uint flags, IntPtr parameter);

            public IEnumerable<string> AttachedDisplays()
            {
                for (uint index = 0; ; index++)
                {
                    var device = new Device { Size = (uint)Marshal.SizeOf<Device>() };
                    if (!EnumDisplayDevicesW(null, index, ref device, 0))
                        yield break;
                    if ((device.Flags & AttachedToDesktop) != 0)
                        yield return device.Name;
                }
            }

            public bool Read(string device, out Mode mode)
            {
                mode = new Mode { Size = (ushort)Marshal.SizeOf<Mode>() };
                return EnumDisplaySettingsW(device, CurrentSettings, ref mode);
            }

            // Apply dynamically without writing to the display profile.
            public int Change(string device, Mode mode) =>
                ChangeDisplaySettingsExW(device, ref mode, IntPtr.Zero, 0, IntPtr.Zero);
        }

        public sealed class Restoration
        {
            public bool Success { get; internal set; } = true;
            public List<string> Lines { get; } = new List<string>();
        }

        private readonly IDisplay display;
        private readonly Dictionary<string, Mode> before = new Dictionary<string, Mode>();

        private DisplayModes(IDisplay display)
        {
            this.display = display;
            foreach (string device in display.AttachedDisplays())
            {
                if (!display.Read(device, out Mode mode))
                    throw new InvalidOperationException($"Could not capture the mode for {device}.");
                before.Add(device, mode);
            }
            if (before.Count == 0)
                throw new InvalidOperationException("No active displays were found.");
        }

        public static DisplayModes Capture() => new DisplayModes(new WindowsDisplay());
        internal static DisplayModes Capture(IDisplay display) => new DisplayModes(display);

        public Restoration Restore()
        {
            var result = new Restoration();
            var changes = new Dictionary<string, string>();
            foreach (var screen in before)
            {
                if (display.Read(screen.Key, out Mode left) && !left.SameAs(screen.Value))
                {
                    int status = display.Change(screen.Key, screen.Value);
                    changes.Add(screen.Key, $", left at {left}" + (status == 0 ? "" : $", restore returned {status}"));
                }
            }

            // Verify after all changes, as changing one mode can affect another screen.
            foreach (var screen in before)
            {
                changes.TryGetValue(screen.Key, out string change);
                string line = $"{screen.Key} {screen.Value}{change}";
                if (!display.Read(screen.Key, out Mode current))
                {
                    result.Success = false;
                    line += ", could not read the final mode";
                }
                else if (!current.SameAs(screen.Value))
                {
                    result.Success = false;
                    line += $", still at {current}";
                }
                else if (change != null)
                    line += $", restored to {current}";
                result.Lines.Add(line);
            }
            return result;
        }
    }
}
