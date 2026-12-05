using System;
using System.IO;
namespace FleetLab
{
    // RIP B9A8...6A569: original2599/reader2600, seed143514006/core455.
    // 416DD0 -> 417990 -> 417E20 -> 41A220. This entry admits only the reached
    // nonlethal map25 segment; other map units and lethal callbacks stay guarded.
    internal static class PracticeScenarioMapSegment
    {
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        internal static PracticeSegmentDamageResult Apply(PracticeUnitCatalog units,byte[] ships,byte[] fleets,byte[] participants,int victim,int x,int y,int weapon,int attacker)
        {
            if(units==null||ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||participants==null||participants.Length!=176)throw new InvalidDataException("Complete scenario map damage pools required.");
            int at=144*268;
            if(victim!=144||x!=1||y!=5||weapon!=18||attacker!=-1||I(ships,at)!=25||W(ships,at+4)!=144||W(ships,at+6)!=0||W(ships,at+8)!=1||W(ships,at+10)!=4||W(ships,at+12)!=60||W(ships,at+14)!=2||W(ships,at+16)!=2||I(fleets,60*492)!=11||W(fleets,60*492+4)!=60||I(fleets,60*492+64+(x*10+y)*4)!=2||I(ships,at+76)!=0||I(ships,at+80)!=0||ships[at+88]!=0||ships[at+89]!=0)throw new NotSupportedException("Only observed nonlethal map25 unit144/local1,5/weapon18 segment.");
            for(int n=0;n<8;n++)if(I(ships,at+100+n*4)!=(n==0||n==4?1:0))throw new NotSupportedException("Only the observed two single-equipment installation rows.");
            // Existing segment API exposes a score-field view whose owner DWORD
            // starts at0. Actual full participant records start at4AA740;41A220
            // addresses4AA750 +44*owner, so only the four +16 fields are adapted.
            // Initial diagnostic fill is preserved rather than replaced by0.
            byte[] view=new byte[176];
            for(int owner=0;owner<4;owner++)Array.Copy(participants,owner*44+16,view,owner*44,4);
            var damage=PracticeSegmentDamage.ApplyCore(units,ships,fleets,view,victim,x,y,weapon,attacker,null,false,true);
            byte[] scores=(byte[])participants.Clone(),result=damage.CopyScoreRegion();
            for(int owner=0;owner<4;owner++)Array.Copy(result,owner*44,scores,owner*44+16,4);
            return new PracticeSegmentDamageResult(damage.CopyShipPool(),damage.CopyFleetPool(),scores,damage.RemovedEquipment,damage.LostHullSegment,damage.Points);
        }
    }
}
