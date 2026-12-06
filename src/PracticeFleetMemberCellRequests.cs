namespace FleetLab {
using System;
using System.IO;
using System.Collections.Generic;

using FleetLab;
internal sealed class FleetMemberCellRequests
{
    byte[] ships,fleets,orders;int weapon,randomCalls,sourceUnit=30,targetFleet=14;uint random;bool originalEquipment;
    static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}static void I(byte[] b,int at,int v){BitConverter.GetBytes(v).CopyTo(b,at);}static void W(byte[] b,int at,int v){BitConverter.GetBytes((short)v).CopyTo(b,at);}
    static void Need(bool ok,string text){if(!ok)throw new InvalidDataException(text);}
    int Random10(){if(++randomCalls>100000)throw new InvalidDataException("Cell selector unsupported random-search budget");random=unchecked(random*214013u+2531011u);return (int)((random>>16)&32767)%10;}
    int Cell(int x,int y){return I(fleets,targetFleet*492+64+(x*10+y)*4);}
    int Fire(int x,int y)
    {
        if(W(ships,sourceUnit*268+196+weapon*2)==0)return 1;
        var result=PracticeFireQueue.Enqueue(ships,fleets,orders,sourceUnit,weapon,targetFleet,x,y);orders=result.CopyOrderPool();return weapon==19||originalEquipment&&weapon==22?1:result.ReturnCode;
    }
    bool Neighbors(int[] grid,int x,int y,bool includeThree)
    {
        int at=x*10+y;
        if(y>0&&(grid[at-1]==0||includeThree&&grid[at-1]==3)){if(Fire(x,y-1)!=0)return true;grid[at-1]=8;}
        if(y<9&&(grid[at+1]==0||includeThree&&grid[at+1]==3)){if(Fire(x,y+1)!=0)return true;grid[at+1]=8;}
        return false;
    }
    void PartialScan(bool midpoints)
    {
        var grid=new int[100];
        for(int x=0;x<10;x++)for(int y=0;y<10;y++)
        {
            int value=Cell(x,y),at=x*10+y;
            if(!midpoints)grid[at]=value==0||value==2||value==4?0:value;
            else if(value!=2)grid[at]=value;
            else
            {
                grid[at]=0;
                for(int member=0;member<6;member++)
                {
                    uint p=BitConverter.ToUInt32(fleets,targetFleet*492+16+member*4);if(p==0)continue;long offset=(long)p-0x4fc340;Need(offset>=0&&offset<402000&&offset%268==0,"Cell selector target roster");int unit=(int)(offset/268);
                    if(I(ships,unit*268)==0||W(ships,unit*268+8)!=x)continue;
                    // Source resets on each matching-row unit: later roster
                    // entries can overwrite an earlier midpoint match.
                    grid[at]=0;if(W(ships,unit*268+10)+W(ships,unit*268+14)/2==y)grid[at]=2;
                }
            }
        }
        // Original selectors traverse columns first; X selects the source row.
        for(int y=0;y<10;y++)for(int x=0;x<10;x++)
        {
            int at=x*10+y,value=grid[at];
            if(value==2||value==4||value==5||value==6||value==7)
            {if(Fire(x,y)!=0)return;grid[at]=8;if(Neighbors(grid,x,y,!midpoints))return;}
            else if(value==8&&Neighbors(grid,x,y,!midpoints))return;
        }
        if(midpoints)return;
        Need(Array.IndexOf(grid,0)>=0,"Cell selector no-zero random-search input is unsupported");
        for(;;){int x=Random10(),y=Random10();if(grid[x*10+y]!=0)continue;if(Fire(x,y)!=0)return;}
    }
    void FullScan()
    {
        for(int y=0;y<10;y++)for(int x=0;x<10;x++)if(Cell(x,y)==2||Cell(x,y)==4)if(Fire(x,y)!=0)return;
        // Fallback visits rows first and retains duplicates from the first pass.
        for(int x=0;x<10;x++)for(int y=0;y<10;y++){int value=Cell(x,y);if(value==2||value==4||value==5||value==6||value==7)if(Fire(x,y)!=0)return;}
    }
    void Run(int visibility){Need(I(fleets,targetFleet*492)==1,"Cell selector compound target branch is not admitted");RunNonCompound(visibility);}
    void RunNonCompound(int visibility){if(visibility==1)PartialScan(false);else if(visibility==2)PartialScan(true);else if(visibility==3)FullScan();else throw new InvalidDataException("Cell selector visibility");}
    // RIP41C7A0 uses the common queue for F2-kind27 (dispatch byteF2,
    // not the F3 forced-return byte). Only the reached D00 helicopter profile.
    internal static byte[] ApplyScenario205D00(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,uint phase,out uint randomAfter)
    {
        Need(phase==0x13579d00&&ships!=null&&ships.Length==402000&&fleets!=null&&fleets.Length==123000&&orders!=null&&orders.Length==78000,"Only full D00request pools");
        Need(source>=0&&source<1500&&target>=0&&target<250&&W(ships,source*268+4)==source&&W(fleets,target*492+4)==target,"D00request identities");
        int parent=W(ships,source*268+12),kind=I(fleets,target*492),weapon=I(ships,source*268+84);
        Need(I(ships,source*268)==10&&weapon==27&&(parent==145||parent==149||parent==153)&&I(fleets,parent*492)==3&&I(fleets,parent*492+472)==9&&I(fleets,parent*492+476)==2,"Only observed activepatrol helicopter F227");
        Need(kind==1||kind==11,"D00 noncompound targets only");
        var state=new FleetMemberCellRequests{ships=ships,fleets=fleets,orders=orders,sourceUnit=source,targetFleet=target,weapon=weapon,random=seed,originalEquipment=true};
        int visibility=fleets[target*492+467];Need(visibility>=0&&visibility<=3,"D00visibility");if(visibility!=0)state.RunNonCompound(visibility);randomAfter=state.random;return state.orders;
    }
    internal static byte[] ApplyScenario205D60(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,uint phase,out uint randomAfter)
    {
        Need(phase==0x13579d60&&ships!=null&&ships.Length==402000&&fleets!=null&&fleets.Length==123000&&orders!=null&&orders.Length==78000,"Only full D60request pools");
        Need(source>=0&&source<1500&&target>=0&&target<250&&W(ships,source*268+4)==source&&W(fleets,target*492+4)==target,"D60request identities");
        int parent=W(ships,source*268+12),kind=I(fleets,target*492),weapon=I(ships,source*268+84);
        Need(I(ships,source*268)==10&&weapon==27&&(parent==145||parent==149||parent==153)&&I(fleets,parent*492)==3&&I(fleets,parent*492+472)==9&&I(fleets,parent*492+476)==2,"Only observed activepatrol helicopter F227");
        Need(kind==1||kind==11,"D60 noncompound targets only");
        var state=new FleetMemberCellRequests{ships=ships,fleets=fleets,orders=orders,sourceUnit=source,targetFleet=target,weapon=weapon,random=seed,originalEquipment=true};
        int visibility=fleets[target*492+467];Need(visibility>=0&&visibility<=3,"D60visibility");if(visibility!=0)state.RunNonCompound(visibility);randomAfter=state.random;return state.orders;
    }
    internal static byte[] ApplyScenario205E20(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,uint phase,out uint randomAfter) {
        Need(phase==0x13579e20&&ships!=null&&ships.Length==402000&&fleets!=null&&fleets.Length==123000&&orders!=null&&orders.Length==78000&&source>=0&&source<1500&&target>=0&&target<250&&W(ships,source*268+4)==source&&W(fleets,target*492+4)==target,"Compared next AI E20 complete pools/identity/phase");
        int kind=I(fleets,target*492),weapon=I(ships,source*268+84);
        if(weapon==27){
            Need(ships.Length==402000&&fleets.Length==123000&&orders.Length==78000&&source>=0&&source<1500&&target>=0&&target<250&&W(ships,source*268+4)==source&&W(fleets,target*492+4)==target,"E20 helicopter request pools/identities");
            int parent=W(ships,source*268+12);
            Need(I(ships,source*268)==10&&(parent==145||parent==149||parent==153)&&I(fleets,parent*492)==3&&I(fleets,parent*492+472)==9&&I(fleets,parent*492+476)==2&&(kind==1||kind==11),"E20 helicopter request context");
            var state=new FleetMemberCellRequests{ships=ships,fleets=fleets,orders=orders,sourceUnit=source,targetFleet=target,weapon=weapon,random=seed,originalEquipment=true};
            int visibility=fleets[target*492+467];Need(visibility>=0&&visibility<=3,"E20 helicopter visibility");if(visibility!=0)state.RunNonCompound(visibility);randomAfter=state.random;return state.orders;
        }
        Need((kind==1||kind==11)&&(weapon==15||weapon==17||weapon==18||weapon==25||weapon==26),"E20 unsupportedrequest source="+source+" target="+target+" kind="+kind+" weapon="+weapon+" parent="+W(ships,source*268+12));
        return ApplyScenario205(ships,fleets,orders,source,target,seed,out randomAfter);
    }
    internal static byte[] ApplyScenario205E00(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,uint phase,out uint randomAfter)
    {
        Need(phase==0x13579e00,"Compared aligned player E00 request phase");
        return ApplyScenario205(ships,fleets,orders,source,target,seed,out randomAfter);
    }
    internal static byte[] ApplyScenario205DC0(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,uint phase,out uint randomAfter)
    {
        Need(phase==0x13579dc0&&ships!=null&&ships.Length==402000&&fleets!=null&&fleets.Length==123000&&orders!=null&&orders.Length==78000,"Only full DC0request pools");
        Need(source>=0&&source<1500&&target>=0&&target<250&&W(ships,source*268+4)==source&&W(fleets,target*492+4)==target,"DC0request identities");
        int parent=W(ships,source*268+12),kind=I(fleets,target*492),weapon=I(ships,source*268+84);
        Need(I(ships,source*268)==10&&weapon==27&&(parent==145||parent==149||parent==153)&&I(fleets,parent*492)==3&&I(fleets,parent*492+472)==9&&I(fleets,parent*492+476)==2,"Only observed activepatrol helicopter F227");
        Need(kind==1||kind==11,"DC0 noncompound targets only");
        var state=new FleetMemberCellRequests{ships=ships,fleets=fleets,orders=orders,sourceUnit=source,targetFleet=target,weapon=weapon,random=seed,originalEquipment=true};
        int visibility=fleets[target*492+467];Need(visibility>=0&&visibility<=3,"DC0visibility");if(visibility!=0)state.RunNonCompound(visibility);randomAfter=state.random;return state.orders;
    }
    // RIP41D080 returns at41D09B on visibility0 before a target-kind selector.
    // The separate DA0 profile reaches seven weapon15 requests toward active
    // helicopter145, under the requesting owner view. Compound selection is unsupported.
    internal static byte[] ApplyScenario205DA0(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,uint phase,out uint randomAfter)
    {
        Need(phase==0x13579da0&&ships!=null&&ships.Length==402000&&fleets!=null&&fleets.Length==123000&&orders!=null&&orders.Length==78000,"Complete DA0 request pools");
        Need(source>=0&&source<1500&&target>=0&&target<250&&W(ships,source*268+4)==source&&W(fleets,target*492+4)==target,"DA0 identities");
        int kind=I(fleets,target*492);
        if(kind==1||kind==11)return ApplyScenario205(ships,fleets,orders,source,target,seed,out randomAfter);
        Need(target==145&&kind==3&&I(fleets,target*492+472)==9&&I(fleets,target*492+476)==2&&I(ships,source*268+84)==15&&Array.IndexOf(new[]{305,307,311,315,317,324,328},source)>=0,"Only observed145/weapon15 DA0 profile; unit="+source+" kind="+kind+" visibility="+fleets[target*492+467]+" state="+I(fleets,target*492+472)+" mode="+I(fleets,target*492+476));
        // 41D080 dispatches on visibility in the current owner's pass. The
        // three selector entries41CCA1/41CE1B/41CFC8 special-case only kind2;
        // kind3 uses the existing noncompound kernel. A later final view can
        // have a different visibility byte and must not replace this input.
        var state=new FleetMemberCellRequests{ships=ships,fleets=fleets,orders=orders,sourceUnit=source,targetFleet=target,weapon=15,random=seed,originalEquipment=true};
        int visibility=fleets[target*492+467];Need(visibility>=0&&visibility<=3,"DA0 request-time visibility");if(visibility!=0)state.RunNonCompound(visibility);randomAfter=state.random;return state.orders;
    }
    internal static byte[] ApplyScenario205(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,out uint randomAfter)
    {
        Need(ships!=null&&ships.Length==402000&&fleets!=null&&fleets.Length==123000&&orders!=null&&orders.Length==78000,"Complete scenario request pools");
        Need(source>=0&&source<1500&&target>=0&&target<250&&W(ships,source*268+4)==source&&W(fleets,target*492+4)==target,"Scenario request identities");
        int kind=I(fleets,target*492),weapon=I(ships,source*268+84);
        Need(kind==1||kind==11,"Only compared noncompound surface/installation targets");
        Need(weapon==15||weapon==17||weapon==18||weapon==25||weapon==26,"Compared scenario F2 weapon fields only");
        var state=new FleetMemberCellRequests{ships=ships,fleets=fleets,orders=orders,sourceUnit=source,targetFleet=target,weapon=weapon,random=seed,originalEquipment=true};
        int visibility=fleets[target*492+467];Need(visibility>=0&&visibility<=3,"Compared scenario visibility");if(visibility!=0)state.RunNonCompound(visibility);randomAfter=state.random;return state.orders;
    }
    internal static byte[] Apply(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,out uint randomAfter)
    {return Apply(ships,fleets,orders,source,target,seed,out randomAfter,false);}
    internal static byte[] Apply(byte[] ships,byte[] fleets,byte[] orders,int source,int target,uint seed,out uint randomAfter,bool originalEquipment)
    {
        Need((source==30||source==31)&&(target==14||target==15),"Cell selector admitted cell source/target");
        var state=new FleetMemberCellRequests{ships=ships,fleets=fleets,orders=orders,sourceUnit=source,targetFleet=target,weapon=I(ships,source*268+84),random=seed,originalEquipment=originalEquipment};
        // Original601 separately admits the actual17/18 F2 and22 F3 fields.
        // The earlier supplied14/19 fixtures keep their existing boundary.
        Need(originalEquipment?(state.weapon==17||state.weapon==18||state.weapon==22):(state.weapon==14||state.weapon==19),"Cell selector selected weapon fixture");state.Run(fleets[target*492+467]);randomAfter=state.random;return state.orders;
    }
}

}

