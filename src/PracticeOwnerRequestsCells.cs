using System;
using System.IO;
namespace FleetLab {
    // Original1522/independent1523. Only the observed full-visibility surface
    // branch; older public member/cell request admissions remain unchanged.
    internal static class PracticeOwnerRequestsCells {
        internal static byte[] Apply(byte[] ships,byte[] fleets,byte[] orders,int unit,int target) {
            if(ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||orders==null||orders.Length!=78000)throw new InvalidDataException("Complete request pools required.");
            if((unit!=30&&unit!=31&&unit!=33)||target!=15||BitConverter.ToInt32(fleets,target*492)!=1||fleets[target*492+467]!=3)throw new NotSupportedException("Only original first65 full-visible target15 requests are admitted.");
            int weapon=BitConverter.ToInt32(ships,unit*268+84),expected=unit==30?18:unit==31?17:15;
            if(weapon!=expected||BitConverter.ToInt16(ships,unit*268+4)!=unit)throw new NotSupportedException("Original selected member/weapon required.");
            byte[] result=(byte[])orders.Clone();
            // Full scan uses column-first pass for cells2/4, then row-first
            // pass for2/4/5/6/7. Duplicates are retained;return12 stops at slot9.
            for(int pass=0;pass<2;pass++)for(int a=0;a<10;a++)for(int b=0;b<10;b++) {
                int x=pass==0?b:a,y=pass==0?a:b,value=BitConverter.ToInt32(fleets,target*492+64+(x*10+y)*4);
                if(value!=2&&value!=4&&(pass==0||value<5||value>7))continue;
                if(BitConverter.ToInt16(ships,unit*268+196+weapon*2)==0)return result;
                var queued=PracticeFireQueue.Enqueue(ships,fleets,result,unit,weapon,target,x,y);result=queued.CopyOrderPool();if(queued.ReturnCode!=0)return result;
            }
            return result;
        }
    }
}
