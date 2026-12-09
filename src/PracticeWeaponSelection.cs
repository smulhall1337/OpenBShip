using System;
using System.IO;
using System.Collections.Generic;

namespace FleetLab
{
    // RIP B9A8...6A569: 41266F weapon-row branch,408680 modes1/9,
    // 414380 refreshes,408C30 camera and409D80 desired zoom. Capture2929.
    // One supplied press+held visit only; no release, next frame or drawing.
    internal sealed class PracticeWeaponSelection
    {
        readonly byte[] ships,fleets,orders,timed,primary,secondary,header;
        internal readonly short Hit,Opaque;
        internal readonly int Weapon,Mode,CachedWeapon,ShadowMode,CursorRequests;
        internal readonly int GoalX,GoalY,CameraX,CameraY,DesiredZoom,PixelX,PixelY;
        internal const int ScaleX=147,ScaleY=98,AuxiliaryFleet=-1;
        internal const uint Clock=854826,Random=0xbadc0ffe;
        internal readonly bool Admitted;
        internal readonly PracticeCommandLayout Mode1Layout,Mode9Layout;
        internal int UiRefreshRequests { get { return Admitted?2:0; } }
        internal int UiWeapon { get { return 18; } }
        internal int Popup { get { return 0; } }
        internal uint PreviousMask { get { return 1; } }

        PracticeWeaponSelection(byte[] sourceShips,byte[] sourceFleets,byte[] sourceOrders,byte[] sourceTimed,
            byte[] p,byte[] s,byte[] h,int weapon,bool popup,short opaque,
            PracticeUiFont font,string[] commands,string[] names)
        {
            if(sourceShips==null||sourceShips.Length!=402000||sourceFleets==null||sourceFleets.Length!=123000||
                sourceOrders==null||sourceOrders.Length!=78000||sourceTimed==null||sourceTimed.Length!=21440||
                p==null||p.Length!=1536||s==null||s.Length!=880||h==null||h.Length!=8||font==null)
                throw new ArgumentException("Complete compared pools, UI records and registered font required.");
            Parameter(weapon);
            if(opaque!=0&&opaque!=1)throw new NotSupportedException("Only supplied opaque WORD0/1.");
            int u=175*268,f=91*492;
            if(BitConverter.ToInt32(sourceShips,u)!=1||BitConverter.ToInt16(sourceShips,u+4)!=175||
                BitConverter.ToInt16(sourceShips,u+12)!=91||BitConverter.ToInt16(sourceShips,u+14)!=5||
                BitConverter.ToInt32(sourceShips,u+84)!=18||BitConverter.ToInt32(sourceFleets,f)!=1||
                BitConverter.ToInt16(sourceFleets,f+6)!=0||unchecked((sbyte)sourceFleets[f+482])!=-1)
                throw new NotSupportedException("Only compared live selected U175/F91/weapon18/local owner0/contact-1.");
            for(int n=0;n<4;n++)if(BitConverter.ToUInt32(sourceShips,u+56+n*4)!=0)
                throw new NotSupportedException("Compared unit has no auxiliary fleet references.");
            int fx=BitConverter.ToInt16(sourceFleets,f+12),fy=BitConverter.ToInt16(sourceFleets,f+14);
            if(!((fx==200&&fy==60)||(fx==370&&fy==380)))
                throw new NotSupportedException("Only supplied original or nearby selected fleet origin.");
            ships=(byte[])sourceShips.Clone();fleets=(byte[])sourceFleets.Clone();orders=(byte[])sourceOrders.Clone();timed=(byte[])sourceTimed.Clone();
            primary=(byte[])p.Clone();secondary=(byte[])s.Clone();header=(byte[])h.Clone();Opaque=opaque;
            int row=weapon+24,at=row*16;
            PixelX=BitConverter.ToInt16(p,at+6)+BitConverter.ToInt16(p,at+10)/2;
            PixelY=BitConverter.ToInt16(p,at+8)+p[at+12]/2;
            if(PixelX>=504)throw new NotSupportedException("Compared row center must avoid the source radar branch.");
            Hit=PracticeCommandHitTest.Resolve(p,PixelX,PixelY,popup,2).Code;
            bool stock=BitConverter.ToInt16(ships,u+196+weapon*2)!=0;
            Admitted=popup&&stock;
            if(Hit!=(Admitted?row:-1))throw new NotSupportedException("Supplied metadata/popup/stock must match the compared row admission.");
            Weapon=18;Mode=6;CachedWeapon=18;ShadowMode=0;GoalX=CameraX=395;GoalY=CameraY=385;DesiredZoom=147;
            if(!Admitted)return;
            byte[] unit=new byte[268],fleet=new byte[492],order=new byte[52];
            Array.Copy(ships,u,unit,0,268);Array.Copy(fleets,f,fleet,0,492);Array.Copy(orders,175*52,order,0,52);
            // Both source refreshes occur before the weapon DWORD changes.
            Mode1Layout=PracticeWeaponCommandFlags.Refresh(primary,secondary,unit,fleet,ships,order,1,opaque,font,commands,names);
            Mode9Layout=PracticeWeaponCommandFlags.Refresh(Mode1Layout.Primary,Mode1Layout.Secondary,unit,fleet,ships,order,9,opaque,font,commands,names);
            primary=(byte[])Mode9Layout.Primary.Clone();secondary=(byte[])Mode9Layout.Secondary.Clone();header=(byte[])Mode9Layout.Header.Clone();
            Weapon=CachedWeapon=weapon;Mode=ShadowMode=9;CursorRequests=1;
            BitConverter.GetBytes(weapon).CopyTo(ships,u+84);
            GoalX=CameraX=fx+5;GoalY=CameraY=fy+5;DesiredZoom=Zoom(weapon);
        }
        internal static PracticeWeaponSelection Apply(byte[] ships,byte[] fleets,byte[] orders,byte[] timed,
            byte[] primary,byte[] secondary,byte[] header,int weapon,bool popup,short opaque,
            PracticeUiFont font,string[] commands,string[] names)
        {return new PracticeWeaponSelection(ships,fleets,orders,timed,primary,secondary,header,weapon,popup,opaque,font,commands,names);}
        // Signed WORDs from44D6A0 in the pinned executable; no inferred weapon units.
        internal static int Parameter(int weapon)
        {switch(weapon){case 15:return 30;case 16:return 50;case 18:return 60;case 22:return 375;default:throw new NotSupportedException("Only compared weapon15/16/18/22.");}}
        internal static int Zoom(int weapon)
        {
            int needed=Parameter(weapon)*2+10,desired=147,raw=294;
            if(needed>=13)while(true){if(raw<=18)return 9;raw-=12;desired-=6;if(640/(raw/6)>needed)break;}
            return desired;
        }
        internal byte[] Copy(string name)
        {switch(name){case "Ships":return(byte[])ships.Clone();case "Fleets":return(byte[])fleets.Clone();case "PrimaryOrders":return(byte[])orders.Clone();case "Timed":return(byte[])timed.Clone();case "Primary":return(byte[])primary.Clone();case "Secondary":return(byte[])secondary.Clone();case "Layout":return(byte[])header.Clone();default:throw new ArgumentException("Choose a compared pool/UI block.");}}
    }

    internal static class PracticeWeaponCommandFlags
    {
        static void Flag(byte[] p,int address,byte value){p[address-0x44aae0]=value;}
        static void Caption(byte[] s,int address){s[address-0x44c350]=1;}
        internal static PracticeCommandLayout Refresh(byte[] primary,byte[] secondary,byte[] unit,byte[] fleet,
            byte[] ships,byte[] order,int mode,short opaque,PracticeUiFont font,string[] commands,string[] names)
        {
            return RefreshCore(primary,secondary,unit,fleet,ships,order,mode,opaque,font,commands,names,640,false);
        }
        internal static PracticeCommandLayout RefreshRoster(byte[] primary,byte[] secondary,byte[] unit,byte[] fleet,
            byte[] ships,byte[] order,int mode,PracticeUiFont font,string[] commands,string[] names,int width)
        {
            if(width!=420&&width!=640)throw new NotSupportedException("Compared roster widths420/640 only.");
            return RefreshCore(primary,secondary,unit,fleet,ships,order,mode,0,font,commands,names,width,true);
        }
        internal static PracticeCommandLayout RefreshFleetUnitControls(byte[] p,byte[] s,byte[] unit,byte[] fleet,byte[] ships,byte[] order,PracticeUiFont font,string[] commands,string[] names,int width)
        {
            if(width!=420&&width!=640)throw new NotSupportedException("Compared widths420/640 only.");
            return RefreshCore(p,s,unit,fleet,ships,order,1,1,font,commands,names,width,true);
        }
        internal static PracticeCommandLayout RefreshFleetWeaponChoice(byte[] p,byte[] s,byte[] unit,byte[] fleet,byte[] ships,byte[] order,PracticeUiFont font,string[] commands,string[] names,int width)
        {
            if(width!=420&&width!=640)throw new NotSupportedException("Compared widths420/640 only.");
            return RefreshCore(p,s,unit,fleet,ships,order,9,1,font,commands,names,width,true);
        }
        static PracticeCommandLayout RefreshCore(byte[] primary,byte[] secondary,byte[] unit,byte[] fleet,
            byte[] ships,byte[] order,int mode,short opaque,PracticeUiFont font,string[] commands,string[] names,int width,bool rosterUnit)
        {
            if((mode!=1&&mode!=9)||(opaque!=0&&opaque!=1)||fleet==null||fleet.Length!=492||
                BitConverter.ToInt32(fleet,0)!=1||unchecked((sbyte)fleet[482])!=-1)
                throw new NotSupportedException("Only compared mode1/9,kind1/contact-1 refresh.");
            byte[] empty=(byte[])order.Clone();BitConverter.GetBytes((short)-1).CopyTo(empty,8);
            var baseline=rosterUnit?PracticeCommandFlags.BuildRosterUnit(primary,secondary,unit,empty):PracticeCommandFlags.Build(primary,secondary,unit,empty,0);
            byte[] p=(byte[])baseline.Primary.Clone(),s=(byte[])baseline.Secondary.Clone();
            if(mode==1&&opaque==0)
            {
                for(int n=0;n<96;n++)p[n*16+4]=0;
                for(int n=0;n<22;n++)s[n*40]=0;
                Flag(p,0x44b014,9);Flag(p,0x44af84,9);Flag(p,0x44b004,9);
                Flag(p,0x44b0b4,1);Flag(p,0x44b0d4,1);
                bool special=false;
                for(int n=0;n<6;n++)
                {
                    uint reference=BitConverter.ToUInt32(fleet,16+n*4);if(reference==0)continue;
                    long offset=(long)reference-0x4fc340;
                    if(offset<0||offset>=402000||offset%268!=0)throw new InvalidDataException("Fleet member reference outside normalized pool.");
                    int type=BitConverter.ToInt32(ships,(int)offset);if(type>=14&&type<=18)special=true;
                }
                if(!special)Flag(p,0x44aae4,1);
                int state=BitConverter.ToInt32(fleet,472);
                if(state!=1&&state!=3)Flag(p,0x44aaf4,1);
                if(BitConverter.ToInt16(fleet,40)!=-1&&state!=3)Flag(p,0x44ab04,1);
                if(state==1)Flag(p,0x44ab04,0);
                foreach(int a in new[]{0x44aed4,0x44aee4,0x44aef4,0x44af04})Flag(p,a,0x41);
                Caption(s,0x44c5d0);
                if(fleet[485]>4||fleet[486]>3)throw new NotSupportedException("Compared fleet task flag indices only.");
                if(fleet[485]!=0)Flag(p,0x44aec4+fleet[485]*16,3);
                Caption(s,0x44c5f8);Flag(p,0x44af14,3);
                foreach(int a in new[]{0x44af24,0x44af34,0x44af44})Flag(p,a,0x41);
                if(fleet[486]!=0){Flag(p,0x44af14,0x41);Flag(p,0x44af14+fleet[486]*16,7);}
                foreach(int a in new[]{0x44c350,0x44c468,0x44c670})Caption(s,a);
            }
            else
            {
                // The compared kind1/contact-1 gates return1. No auxiliary refs
                // means414DD0 adds no rows or global pointer changes.
                Flag(p,0x44ab14,0);Flag(p,0x44b0c4,0);Flag(p,0x44b004,9);
                if(BitConverter.ToInt16(order,8)!=-1)
                {
                    if(BitConverter.ToInt32(order,0)!=18)throw new NotSupportedException("Only compared pending18 order.");
                    p[42*16+4]=0x87;
                }
                if(mode==9){s[5*40]=0;s[18*40]=0;}
            }
            return rosterUnit&&opaque==1?PracticeCommandLayout.BuildFleetUnitControls(p,s,commands,names,fleet[484],font,PracticeCommandBounds.Profile(width==640?0:1),BitConverter.ToInt32(unit,0)):PracticeCommandLayout.BuildWeaponTransition(p,s,commands,names,fleet[484],font,PracticeCommandBounds.Profile(width==640?0:1));
        }
    }
}
