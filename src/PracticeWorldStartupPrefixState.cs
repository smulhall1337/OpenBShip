using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace FleetLab
{
    internal sealed class StartupScalarSetting
    {
        internal uint Address { get; private set; }
        internal int Bytes { get; private set; }
        internal uint Value { get; private set; }
        internal StartupScalarSetting(uint address, int bytes, uint value)
        { Address = address; Bytes = bytes; Value = value; }
    }

    // RIP B9A8...A569, source42B947..42B951: reset, then initialize.
    // Whole leaves42B5A0 and42B780; original2063 / independent2064.
    // This comparison ends BEFORE the game-state/resource-loading branch.
    internal sealed class PracticeWorldStartupPrefixState
    {
        readonly PracticeWorldResetState pools;
        readonly ReadOnlyCollection<StartupScalarSetting> settings;
        internal uint GameMilliseconds { get; private set; }
        internal uint ClockSample { get; private set; }
        internal uint RandomState { get { return ClockSample; } }
        internal uint PhaseCounter { get; private set; }
        internal int GameState { get; private set; } // 4E3868
        internal int ViewContext { get; private set; } // 4FB3D8; distinct field
        internal int NetworkCount { get; private set; }
        internal bool UseBackupName { get; private set; }
        internal int Owner { get { return NetworkCount == 0 ? 0 : NetworkCount - 1; } }
        internal int LocalOwner { get { return Owner; } }
        internal string FileName { get { return UseBackupName ? "BSSB202.SCN" : "BSSB201.SCN"; } }
        internal int SelectedFleet { get { return 0; } }
        internal int SecondarySelection { get { return 0; } }
        internal int SelectedUnit { get { return 0; } }
        internal int CameraX { get { return 320; } }
        internal int CameraY { get { return 320; } }
        internal int ScaleX { get { return 9; } }
        internal int ScaleY { get { return 6; } }
        internal int TargetZoom { get { return 9; } }
        internal bool AnimateZoom { get { return true; } }
        internal bool IsReadyForSimulation { get { return false; } }
        internal string BoundaryDescription { get { return "Awaiting original resource loader 402D40"; } }
        internal ReadOnlyCollection<StartupScalarSetting> OriginalScalarSettings { get { return settings; } }

        internal static PracticeWorldStartupPrefixState CreateComparison(
            IDictionary<string, byte[]> inputPools, uint gameMilliseconds,
            int networkCount, bool useBackupName, uint clockSample,
            uint phaseCounter, int gameState, int viewContext)
        {
            if (networkCount < 0 || networkCount > 4)
                throw new NotSupportedException("Compared network counts are 0 through 4.");
            if ((gameState != 5 && gameState != 2) || viewContext != 7)
                throw new NotSupportedException("This prefix comparison admits original game states 2 or 5 with a distinct view context 7.");
            return new PracticeWorldStartupPrefixState(inputPools, gameMilliseconds,
                networkCount, useBackupName, clockSample, phaseCounter, gameState, viewContext);
        }

        PracticeWorldStartupPrefixState(IDictionary<string, byte[]> inputPools,
            uint gameMilliseconds, int networkCount, bool useBackupName,
            uint clockSample, uint phaseCounter, int gameState, int viewContext)
        {
            // Reuse the independently recovered reset. Do not clear whole records:
            // owner, world coordinates, health and ammunition include retained bytes.
            pools = new PracticeWorldResetState(inputPools).Apply(gameMilliseconds);
            GameMilliseconds = gameMilliseconds;
            ClockSample = clockSample;
            PhaseCounter = phaseCounter;
            NetworkCount = networkCount;
            UseBackupName = useBackupName;
            GameState = gameState;
            ViewContext = viewContext;

            // Exact original width/address labels preserve fields whose broader
            // UI meaning is unresolved. Known camera values also have typed views.
            uint[,] source = {
                {0x4FBDEC,4,320},{0x4E4244,4,320},{0x4E42D8,4,320},{0x4E42D4,4,320},
                {0x4F73C4,4,320},{0x4F73C0,4,320},{0x4E4250,1,0},{0x55E804,2,0},
                {0x4D2874,4,9},{0x4E42E4,4,9},{0x4FBE00,2,0},{0x4FB3D4,2,0},
                {0x4B4230,1,0},{0x4B46F8,2,0},{0x4B42F8,4,0},{0x4B3BF0,2,0},
                {0x4E3878,4,1},{0x4E42E8,4,6},{0x4E42F4,4,605},{0x55E810,2,0},
                {0x4FB6E4,4,1},{0x4AA7F8,4,0},{0x4E42F8,4,197},{0x4E42F0,4,20},
                {0x4FB6E8,4,141},{0x4B42A0,1,0},{0x4D2820,1,0}
            };
            var list = new List<StartupScalarSetting>();
            for (int n = 0; n < source.GetLength(0); n++)
                list.Add(new StartupScalarSetting(source[n,0], (int)source[n,1], source[n,2]));
            settings = list.AsReadOnly();
        }

        internal byte[] CopyRegion(string name) { return pools.CopyRegion(name); }

        internal void AdvanceBeyondResourceBoundary()
        {
            throw new NotSupportedException(
                "Resource loading (402D40 and its callees) is outside this prefix. No simulation step was performed.");
        }
    }
}
