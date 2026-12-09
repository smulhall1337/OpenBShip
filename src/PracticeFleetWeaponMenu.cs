using System;using System.IO;
namespace FleetLab
{
    // Pinned RIP411D3F/408680(1)/414429. Compared FireWeapons command0,
    // kind1 fleet, member175/179. No weapon choice or projectile launch.
    internal sealed class PracticeFleetWeaponMenu
    {
        readonly byte[][] pools;
        internal readonly PracticeCommandLayout Layout;
        internal readonly int Fleet,Unit,Kind,PixelX,PixelY,ReleaseHit;
        internal const int Mode=1,Opaque=1,Popup=1,DesiredZoom=147;
        PracticeFleetWeaponMenu(byte[][] input,byte[] roster,int target,int width,
            PracticeUiFont font,string[] commands,string[] names)
        {
            FleetSelectionPools.Require(input);
            if(roster==null||roster.Length!=4000||font==null)throw new ArgumentException("Complete roster/font required.");
            if((target!=91&&target!=92)||(width!=420&&width!=640))throw new NotSupportedException("Only compared targets91/92,widths420/640.");
            Fleet=target;Unit=target==91?175:179;Kind=target==91?1:4;
            int u=Unit*268,f=Fleet*492;
            if(BitConverter.ToInt32(input[0],u)!=Kind||BitConverter.ToInt16(input[0],u+4)!=Unit||
                BitConverter.ToInt16(input[0],u+12)!=Fleet||BitConverter.ToInt16(input[0],u+14)!=(target==91?5:2)||
                BitConverter.ToInt32(input[0],u+84)!=15||BitConverter.ToInt32(input[1],f)!=1||
                BitConverter.ToInt16(input[1],f+4)!=Fleet||BitConverter.ToInt16(input[1],f+6)!=0||
                input[1][f+468]!=0||BitConverter.ToUInt32(input[1],f+16)!=(uint)(0x4fc340+u)||unchecked((sbyte)input[1][f+482])!=-1||
                BitConverter.ToInt16(input[2],Unit*52+8)!=-1||input[4][4]!=1||input[5][0]!=1)
                throw new NotSupportedException("Compared selected member,owner0,weapon15,empty order andfleet menu required.");
            if(BitConverter.ToInt16(input[1],f+12)!=(target==91?200:180)||BitConverter.ToInt16(input[1],f+14)!=(target==91?60:490))
                throw new NotSupportedException("Only compared original fleet origins.");
            for(int n=0;n<4;n++)if(BitConverter.ToUInt32(input[0],u+56+n*4)!=0)throw new NotSupportedException("Compared unit has no auxiliary refs.");
            PixelX=BitConverter.ToInt16(input[4],6)+BitConverter.ToInt16(input[4],10)/2;
            PixelY=BitConverter.ToInt16(input[4],8)+input[4][12]/2;
            if(PracticeFleetHitTest.Resolve(input[4],roster,PixelX,PixelY,target,1,(short)target).Code!=0)
                throw new NotSupportedException("Actual FireWeapons command0 centre must pick0.");
            pools=FleetSelectionPools.Clone(input);byte[] unit=new byte[268],fleet=new byte[492],order=new byte[52];
            Array.Copy(pools[0],u,unit,0,268);Array.Copy(pools[1],f,fleet,0,492);Array.Copy(pools[2],Unit*52,order,0,52);
            Layout=PracticeWeaponCommandFlags.RefreshFleetUnitControls(pools[4],pools[5],unit,fleet,pools[0],order,font,commands,names,width);
            pools[4]=(byte[])Layout.Primary.Clone();pools[5]=(byte[])Layout.Secondary.Clone();pools[6]=(byte[])Layout.Header.Clone();
            ReleaseHit=PracticeFleetHitTest.Resolve(pools[4],roster,PixelX,PixelY,target,1,(short)target).Code;
        }
        internal static PracticeFleetWeaponMenu Apply(byte[][] input,byte[] roster,int target,int width,PracticeUiFont font,string[] commands,string[] names)
        {return new PracticeFleetWeaponMenu(input,roster,target,width,font,commands,names);}
        internal byte[][] CopyPools(){return FleetSelectionPools.Clone(pools);}
        internal byte[] Copy(string name){return FleetSelectionPools.Copy(pools,name);}
    }
}
