using System;using System.IO;
namespace FleetLab
{
    // Pinned41266F: the compared prior mode is1,so only408680(9) refreshes.
    // UI refresh/layout precedes the selected-weapon DWORD change. No shot.
    internal sealed class PracticeFleetWeaponChoice
    {
        readonly byte[][] pools;
        internal readonly PracticeCommandLayout Layout;
        internal readonly int Fleet,Unit,Weapon,DesiredZoom,CameraX,CameraY,PixelX,PixelY;
        internal readonly PracticeRosterHit Release;
        internal const int Mode=9,Opaque=1,Popup=0,CursorRequests=0,AudioRequests=0;
        internal static int Parameter(int weapon)
        {
            switch(weapon){case 15:return 30;case 16:return 50;case 18:return 60;case 22:return 375;case 23:return 100;default:throw new NotSupportedException("Only compared stocked ship weapons15/16/18/22/23.");}
        }
        internal static int Zoom(int weapon)
        {
            int needed=Parameter(weapon)*2+10,desired=147,raw=294;
            if(needed>=13)while(true){if(raw<=18)return 9;raw-=12;desired-=6;if(640/(raw/6)>needed)break;}return desired;
        }
        PracticeFleetWeaponChoice(byte[][] input,byte[] roster,int target,int width,int weapon,PracticeUiFont font,string[] commands,string[] names)
        {
            FleetSelectionPools.Require(input);
            if(roster==null||roster.Length!=4000||font==null)throw new ArgumentException("Complete roster/font required.");
            if((target!=91&&target!=92)||(width!=420&&width!=640))throw new NotSupportedException("Only compared fleets91/92,widths420/640.");
            bool supported=target==91&&(weapon==15||weapon==16||weapon==18||weapon==22)||target==92&&(weapon==15||weapon==23);
            if(!supported)throw new NotSupportedException("Weapon outside this ship's compared supplied matrix.");
            Fleet=target;Unit=target==91?175:179;Weapon=weapon;int u=Unit*268,f=target*492,row=weapon+24,at=row*16;
            if(BitConverter.ToInt32(input[0],u)!=(target==91?1:4)||BitConverter.ToInt16(input[0],u+4)!=Unit||BitConverter.ToInt16(input[0],u+12)!=Fleet||BitConverter.ToInt16(input[0],u+14)!=(target==91?5:2)||BitConverter.ToInt32(input[0],u+84)!=15||BitConverter.ToInt32(input[1],f)!=1||BitConverter.ToInt16(input[1],f+4)!=Fleet||BitConverter.ToInt16(input[1],f+6)!=0||unchecked((sbyte)input[1][f+482])!=-1||input[1][f+468]!=0||BitConverter.ToUInt32(input[1],f+16)!=(uint)(0x4fc340+u)||BitConverter.ToInt16(input[2],Unit*52+8)!=-1||input[5][5*40]!=1||input[5][18*40]!=1||(input[4][at+4]&1)==0||(input[4][at+4]&16)!=0||BitConverter.ToInt16(input[0],u+196+weapon*2)<=0)
                throw new NotSupportedException("Compared ship controls,selected weapon15,owner0,empty order andpositive stock required.");
            for(int n=0;n<4;n++)if(BitConverter.ToUInt32(input[0],u+56+n*4)!=0)throw new NotSupportedException("No auxiliary references in compared ship.");
            int fx=BitConverter.ToInt16(input[1],f+12),fy=BitConverter.ToInt16(input[1],f+14);
            if(fx!=(target==91?200:180)||fy!=(target==91?60:490))throw new NotSupportedException("Only original compared fleet origins.");
            PixelX=BitConverter.ToInt16(input[4],at+6)+BitConverter.ToInt16(input[4],at+10)/2;PixelY=BitConverter.ToInt16(input[4],at+8)+input[4][at+12]/2;
            if(PracticeFleetHitTest.Resolve(input[4],roster,PixelX,PixelY,target,1,(short)target).Code!=row)throw new NotSupportedException("Actual stocked row centre must match its command.");
            pools=FleetSelectionPools.Clone(input);byte[] unit=new byte[268],fleet=new byte[492],order=new byte[52];Array.Copy(pools[0],u,unit,0,268);Array.Copy(pools[1],f,fleet,0,492);Array.Copy(pools[2],Unit*52,order,0,52);
            Layout=PracticeWeaponCommandFlags.RefreshFleetWeaponChoice(pools[4],pools[5],unit,fleet,pools[0],order,font,commands,names,width);
            pools[4]=(byte[])Layout.Primary.Clone();pools[5]=(byte[])Layout.Secondary.Clone();pools[6]=(byte[])Layout.Header.Clone();
            // Both this layout and selected flags still reflect the old weapon15.
            BitConverter.GetBytes(weapon).CopyTo(pools[0],u+84);DesiredZoom=Zoom(weapon);CameraX=fx+5;CameraY=fy+5;
            Release=PracticeFleetHitTest.ResolveClosedWeapon(pools[4],roster,PixelX,PixelY,target,DesiredZoom,(short)target);
        }
        internal static PracticeFleetWeaponChoice Apply(byte[][] input,byte[] roster,int target,int width,int weapon,PracticeUiFont font,string[] commands,string[] names)
        {return new PracticeFleetWeaponChoice(input,roster,target,width,weapon,font,commands,names);}
        internal byte[] Copy(string name){return FleetSelectionPools.Copy(pools,name);}
        internal byte[][] CopyPools(){return FleetSelectionPools.Clone(pools);}
    }
}
