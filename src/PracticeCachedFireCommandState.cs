using System;
using System.IO;

namespace FleetLab {
    internal sealed class PracticeCachedFireCommandState {
        readonly byte[] originalShips, originalFleets, originalOrders, ships, fleets, beforeOrders;
        internal readonly PracticeScenarioCallerState Parent;
        internal int TargetFleet { get; private set; }
        internal int Weapon { get; private set; }
        internal int Ammo { get; private set; }
        internal int Rotation { get; private set; }
        internal int OffsetX { get; private set; }
        internal int OffsetY { get; private set; }
        internal int QueueProfile { get; private set; }
        internal bool OriginalInput { get { return QueueProfile == 9; } }
        internal bool Executed { get { return Result != null; } }
        internal PracticeCachedFireCommandResult Result { get; private set; }
        internal int WorldX { get { return BitConverter.ToInt16(fleets, TargetFleet * 492 + 12) + OffsetX; } }
        internal int WorldY { get { return BitConverter.ToInt16(fleets, TargetFleet * 492 + 14) + OffsetY; } }

        internal static readonly string[] QueueNames = {
            "Empty (supplied)", "Nine occupied", "Full ten", "First hole / last occupied",
            "Weapon change / three occupied", "Target change / three occupied",
            "Existing raw4,7", "Weapon change / full ten", "Empty first / opaque old target"
        };
        internal static readonly int[,] Offsets = { {4,7}, {0,0}, {9,9}, {-1,9}, {12,-3} };

        internal static PracticeCachedFireCommandState Load(string programs) {
            var parent = PracticeScenarioAfterImpactState.Load(programs, 0).AdvanceTo(512).Caller;
            return new PracticeCachedFireCommandState(parent);
        }
        internal PracticeCachedFireCommandState(PracticeScenarioCallerState parent) {
            if (parent == null || parent.Seed != 0 || parent.Current.World.Visit != 512 || parent.History.Count != 513)
                throw new NotSupportedException("Cached command study requires the compared seed0/core512 endpoint.");
            Parent = parent; originalShips = parent.Current.World.CopyRegion("Ships");
            originalFleets = parent.Current.World.CopyRegion("Fleets"); originalOrders = parent.Current.World.CopyRegion("PrimaryOrders");
            if (PracticeScenarioResources.Hash(originalShips) != "6FD592FA9A524EF1188D997265F473C1C1146723E3CF26CB38F1AD102EF51F04" ||
                PracticeScenarioResources.Hash(originalFleets) != "DB4EFA660419985E6078B12F3DFC94738881CA82AB86814F2392974238500001" ||
                PracticeScenarioResources.Hash(originalOrders) != "E77BEF0CB88F786C9A79F30434BC94F104227D4305C353EC75FD31A8DF76B937")
                throw new InvalidDataException("Cached command base differs from the independent original512 input.");
            ships = (byte[])originalShips.Clone(); fleets = (byte[])originalFleets.Clone(); beforeOrders = (byte[])originalOrders.Clone();
            TargetFleet = 80; Weapon = 18; Ammo = 30; Rotation = 0; OffsetX = 4; OffsetY = 7; QueueProfile = 9;
        }
        PracticeCachedFireCommandState(PracticeCachedFireCommandState original, int target, int weapon, int ammo, int rotation, int offset, int profile) {
            if ((target != 60 && target != 80) || (weapon != 17 && weapon != 18) || (ammo != 0 && ammo != 7) ||
                    rotation < 0 || rotation > 3 || offset < 0 || offset > 4 || profile < 0 || profile > 8)
                throw new NotSupportedException("Choose one of the original-compared supplied command contexts.");
            Parent = original.Parent; originalShips = original.originalShips; originalFleets = original.originalFleets; originalOrders = original.originalOrders;
            ships = (byte[])originalShips.Clone(); fleets = (byte[])originalFleets.Clone(); beforeOrders = (byte[])originalOrders.Clone();
            TargetFleet = target; Weapon = weapon; Ammo = ammo; Rotation = rotation; OffsetX = Offsets[offset,0]; OffsetY = Offsets[offset,1]; QueueProfile = profile;
            int at = 175 * 52, previous = profile == 5 ? (target == 80 ? 60 : 80) : target;
            BitConverter.GetBytes(weapon).CopyTo(ships,175*268+84); Word(ships,175*268+196+weapon*2,ammo); fleets[target*492+62]=(byte)rotation;
            BitConverter.GetBytes(profile==4||profile==7?(weapon==18?17:18):weapon).CopyTo(beforeOrders,at);
            BitConverter.GetBytes(profile==8?0xdeadbeefu:(uint)(0x4b47a0+previous*492)).CopyTo(beforeOrders,at+48);
            for(int n=0;n<10;n++) {
                int x=(profile==1&&n<9||profile==2||profile==3&&n>0||profile==7||(profile==4||profile==5)&&n<3)?n:-1;
                if(profile==6&&n==0)x=4;
                Word(beforeOrders,at+8+n*2,x);Word(beforeOrders,at+28+n*2,profile==6&&n==0?7:20+n);
            }
        }
        static void Word(byte[] b,int at,int value) { BitConverter.GetBytes(unchecked((short)value)).CopyTo(b,at); }
        internal PracticeCachedFireCommandState Prepare(int target,int weapon,int ammo,int rotation,int offset,int profile) {
            return new PracticeCachedFireCommandState(this,target,weapon,ammo,rotation,offset,profile);
        }
        internal PracticeCachedFireCommandState Original() { return new PracticeCachedFireCommandState(Parent); }
        internal PracticeCachedFireCommandState Reset() {
            var n=(PracticeCachedFireCommandState)MemberwiseClone();n.Result=null;return n;
        }
        internal PracticeCachedFireCommandState Apply() {
            if(Executed)throw new InvalidOperationException("This one cached command is complete; reset or load another input.");
            var n=(PracticeCachedFireCommandState)MemberwiseClone();
            n.Result=PracticeCachedFireCommand.Apply(ships,fleets,beforeOrders,175,TargetFleet,WorldX,WorldY,0,Weapon);return n;
        }
        internal byte[] CopyShips() { return (byte[])ships.Clone(); }
        internal byte[] CopyFleets() { return (byte[])fleets.Clone(); }
        internal byte[] CopyOrders(bool input) { return input||Result==null?(byte[])beforeOrders.Clone():Result.CopyOrderPool(); }
    }
}
