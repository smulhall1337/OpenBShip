using System;
using System.IO;

namespace FleetLab
{
    // RIP B9A8...6A569:411A4C/411AE4..411B38 and411AC4->408680(1).
    // Captures3000/3006: bounded first press and same-fleet second press.
    // Mouse delivery, picker and caller edges remain separate evidence.
    internal sealed class PracticeFleetSelection
    {
        readonly byte[][] pools;
        internal readonly int Fleet, Unit, MemberSlot, UnitKind, Segments;
        internal readonly int GoalX, GoalY, CameraX, CameraY, Mode, DesiredZoom;
        internal readonly PracticeCommandLayout Layout;
        internal int ShadowMode { get { return Mode; } }
        internal const int Popup=1, Weapon=15, ScaleX=147, ScaleY=98;
        internal const int CursorRequests=0, AudioRequests=0;

        PracticeFleetSelection(byte[][] input,byte[] roster,int target,int width,bool fleetOrders,
            PracticeUiFont font,string[] commands,string[] names)
        {
            FleetSelectionPools.Require(input);
            if(roster==null||roster.Length!=4000||font==null)
                throw new ArgumentException("Complete roster and registered font required.");
            if((width!=420&&width!=640)||(target!=91&&target!=92)||roster[target*16+4]!=1)
                throw new NotSupportedException("Only active compared fleets91/92 and widths420/640.");
            byte[] ships=input[0],fleets=input[1];int f=target*492;
            MemberSlot=fleets[f+468];
            if(BitConverter.ToInt32(fleets,f)!=1||BitConverter.ToInt16(fleets,f+4)!=target||
                BitConverter.ToInt16(fleets,f+6)!=0||unchecked((sbyte)fleets[f+482])!=-1||MemberSlot>=6)
                throw new NotSupportedException("Compared owner0/kind1/contact-1 and valid active slot required.");
            long offset=(long)BitConverter.ToUInt32(fleets,f+16+MemberSlot*4)-0x4fc340;
            if(offset<0||offset>=402000||offset%268!=0)
                throw new InvalidDataException("Stored member is outside the normalized unit pool.");
            Fleet=target;Unit=(int)offset/268;int u=(int)offset;
            UnitKind=BitConverter.ToInt32(ships,u);Segments=BitConverter.ToInt16(ships,u+14);
            if(Unit!=(target==91?175:179)||UnitKind!=(target==91?1:4)||Segments!=(target==91?5:2)||
                BitConverter.ToInt16(ships,u+4)!=Unit||BitConverter.ToInt16(ships,u+12)!=target||
                BitConverter.ToInt32(ships,u+84)!=15||BitConverter.ToInt16(input[2],Unit*52+8)!=-1)
                throw new NotSupportedException("Only compared U175/F91 or U179/F92, weapon15 and empty order.");
            for(int n=0;n<4;n++)if(BitConverter.ToUInt32(ships,u+56+n*4)!=0)
                throw new NotSupportedException("Auxiliary references are outside the compared selection.");
            int x=BitConverter.ToInt16(fleets,f+12),y=BitConverter.ToInt16(fleets,f+14);
            if(x!=(target==91?200:180)||y!=(target==91?60:490))
                throw new NotSupportedException("Only compared original fleet origins.");
            GoalX=CameraX=x+5;GoalY=CameraY=y+5;Mode=fleetOrders?1:9;DesiredZoom=fleetOrders?147:27;
            pools=FleetSelectionPools.Clone(input);
            byte[] unit=new byte[268],fleet=new byte[492],order=new byte[52];
            Array.Copy(ships,u,unit,0,268);Array.Copy(fleets,f,fleet,0,492);Array.Copy(input[2],Unit*52,order,0,52);
            Layout=PracticeWeaponCommandFlags.RefreshRoster(input[4],input[5],unit,fleet,ships,order,Mode,font,commands,names,width);
            if(!fleetOrders)
            {
                // First press refreshes/layouts, then opens popup1 and lays out
                // again. The second call preserves inactive record geometry.
                Layout=PracticeCommandLayout.BuildWeaponTransition(Layout.Primary,Layout.Secondary,
                    commands,names,fleet[484],font,PracticeCommandBounds.Profile(width==640?0:1));
            }
            pools[4]=(byte[])Layout.Primary.Clone();pools[5]=(byte[])Layout.Secondary.Clone();pools[6]=(byte[])Layout.Header.Clone();
        }

        internal static PracticeFleetSelection Apply(byte[][] input,byte[] roster,int target,int width,bool fleetOrders,
            PracticeUiFont font,string[] commands,string[] names)
        {return new PracticeFleetSelection(input,roster,target,width,fleetOrders,font,commands,names);}
        internal byte[] Copy(string name){return FleetSelectionPools.Copy(pools,name);}
        internal byte[][] CopyPools(){return FleetSelectionPools.Clone(pools);}
    }

    internal static class FleetSelectionPools
    {
        internal static readonly string[] Names={"Ships","Fleets","PrimaryOrders","Timed","Primary","Secondary","Layout"};
        internal static void Require(byte[][] input)
        {
            int[] sizes={402000,123000,78000,21440,1536,880,8};
            if(input==null||input.Length!=7)throw new ArgumentException("Seven complete world/UI regions required.");
            for(int n=0;n<7;n++)if(input[n]==null||input[n].Length!=sizes[n])
                throw new ArgumentException("Exact copied pool/UI boundaries required.");
        }
        internal static byte[][] Clone(byte[][] input)
        {Require(input);var result=new byte[7][];for(int n=0;n<7;n++)result[n]=(byte[])input[n].Clone();return result;}
        internal static byte[] Copy(byte[][] input,string name)
        {int n=Array.IndexOf(Names,name);if(n<0)throw new ArgumentException("Choose a compared world/UI region.");return(byte[])input[n].Clone();}
    }
}
