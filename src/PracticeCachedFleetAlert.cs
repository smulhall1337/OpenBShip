using System;
using System.IO;
namespace FleetLab
{
 // RIP42254C..42265B: actual kind1/closed-weapon/local contexts only.
 // Each admitted key writes fleet485 then invokes the recovered full414380
 // metadata refresh. It can replace stale selected-weapon flags after a choice.
 // This is not an AI alert-response implementation or a drawing/frame loop.
 internal sealed class PracticeCachedFleetAlert
 {
  readonly byte[][] pools;
  internal readonly int Fleet,Mask,GameState;
  internal readonly byte Before,After;
  internal PracticeCachedFleetAlert(byte[][] source,int fleet,int mask,int rawGameState,int width,PracticeUiFont font,string[] labels,string[] names)
  {
   FleetSelectionPools.Require(source);
   if(font==null||labels==null||names==null)throw new ArgumentNullException("resources");
   if(fleet!=91&&fleet!=92)throw new NotSupportedException("Compared selected fleets91/92 only.");
   if(mask<0||mask>15)throw new ArgumentOutOfRangeException("mask");
   if(rawGameState!=2&&rawGameState!=20)throw new NotSupportedException("Compared raw states2/20 only.");
   if(width!=420&&width!=640)throw new NotSupportedException("Compared widths420/640 only.");
   int at=fleet*492,unit=fleet==91?175:179;
   if(BitConverter.ToInt32(source[1],at)!=1||BitConverter.ToInt16(source[1],at+4)!=fleet||BitConverter.ToInt16(source[1],at+6)!=0||source[1][at+468]!=0||BitConverter.ToUInt32(source[1],at+16)!=0x4fc340u+(uint)(unit*268))
    throw new NotSupportedException("Compared kind1/local selected member required;kind9 is not established here.");
   pools=FleetSelectionPools.Clone(source);Fleet=fleet;Mask=mask;GameState=rawGameState;Before=After=pools[1][at+485];
   if(rawGameState==20)return;
   byte[] unitRecord=new byte[268],orderRecord=new byte[52];Array.Copy(pools[0],unit*268,unitRecord,0,268);Array.Copy(pools[2],unit*52,orderRecord,0,52);
   for(int n=0;n<4;n++)if((mask&(1<<n))!=0){
    After=(byte)(n+1);pools[1][at+485]=After;byte[] fleetRecord=new byte[492];Array.Copy(pools[1],at,fleetRecord,0,492);
    var layout=PracticeWeaponCommandFlags.RefreshFleetWeaponChoice(pools[4],pools[5],unitRecord,fleetRecord,pools[0],orderRecord,font,labels,names,width);
    pools[4]=(byte[])layout.Primary.Clone();pools[5]=(byte[])layout.Secondary.Clone();pools[6]=(byte[])layout.Header.Clone();
   }
  }
  internal byte[] CopyFleets(){return(byte[])pools[1].Clone();}
  internal byte[][] CopyPools(){return FleetSelectionPools.Clone(pools);}
 }
}
