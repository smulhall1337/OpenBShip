using System;
using System.IO;
using System.Security.Cryptography;
namespace FleetLab
{
    // Original1522/independent1523/archive1524/fresh1525. This separate join
    // adds captured raw3 state2 producers65/161/257/353; older APIs stay closed.
    internal sealed class PracticeContinuingSalvoPreparation
    {
        readonly byte[] metadata,combat;
        internal PracticeContinuingSalvoPreparation(string programs)
        {
            metadata=Read(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");
            combat=Read(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");
        }
        static byte[] Read(string programs,string name,int length,string expected)
        {var b=File.ReadAllBytes(Path.Combine(programs,name));using(var h=SHA256.Create())if(b.Length!=length||BitConverter.ToString(h.ComputeHash(b)).Replace("-","")!=expected)throw new InvalidDataException("Visible preparation table identity "+name);return b;}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static void Put(byte[] b,int at,int value){BitConverter.GetBytes(value).CopyTo(b,at);}
        internal byte[] Apply(byte[] ships,byte[] fleets,byte[] task,int actor,int level,int clock,int delay,byte[] orders)
        {
            if(ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||task==null||task.Length!=312)throw new InvalidDataException("Complete visible preparation pools required.");
            if((actor!=16&&actor!=17)||level!=3||delay!=10000/(1<<level)||(I(task,0)!=0&&I(task,0)!=2&&I(task,0)!=4))throw new NotSupportedException("Only the compared visible preparation actor/level/task prefix is admitted.");
            int cursor=0,comparison=1; // Actual source entryESP-4 observed32times by1505.
            for(int member=0;member<6;member++)
            {
                uint pointer=BitConverter.ToUInt32(fleets,actor*492+16+member*4);if(pointer==0)continue;long offset=(long)pointer-0x4fc340;
                if(offset<0||offset>=402000||offset%268!=0)throw new InvalidDataException("Visible member normalized roster.");int unit=(int)(offset/268),at=unit*268,state=I(task,212+member*4);
                if(W(ships,at+12)!=actor)throw new NotSupportedException("Visible member original parent required.");
                if(state==0)
                {
                    comparison=cursor;if(cursor!=0)throw new NotSupportedException("Only the one-target original prefix is admitted.");int length=W(ships,at+14),best=0;
                    if(length<0||length>6)throw new InvalidDataException("Visible member equipment span.");
                    for(int n=0;n<length*4;n++)
                    {
                        int raw=I(ships,at+100+n*4),word=at+196+raw*2;
                        if(raw<0||raw>=41||word<0||word+2>ships.Length)throw new NotSupportedException("Raw equipment read leaves the compared full pool.");
                        // 41D150 reads this word BEFORE its dispatch filter.
                        // ID35 reads the final WORD at+266;ID36 reads the next
                        // row at+268. These words are not
                        // interpreted as that unit's ammunition. Metadata14
                        // excludes them. Preserve source full-pool read order.
                        if(W(ships,word)==0||metadata[raw]!=0xf2)continue;
                        if(unchecked((sbyte)combat[raw*13+1])>unchecked((sbyte)combat[best*13+1]))best=raw;
                    }
                    if(best!=0){Put(ships,at+84,best);Put(task,260+member*4,15);Put(task,212+member*4,1);Put(task,236+member*4,unchecked(clock+delay));cursor++;}
                    if(cursor>=1&&level>1)cursor=0;
                }
                else if(state==1){if(I(task,236+member*4)<=clock)Put(task,212+member*4,2);}
                else if(state==2)
                {
                    if((clock!=14905&&clock!=18745&&clock!=22585&&clock!=26425)||level!=3||delay!=1250||(unit!=30&&unit!=31&&unit!=33)||I(task,260+member*4)!=15)throw new NotSupportedException("Only captured request producers65/161/257/353 for original units30/31/33 is admitted.");
                    orders=PracticeOwnerRequestsCells.Apply(ships,fleets,orders,unit,15);
                    Put(task,212+member*4,W(ships,at+196)!=0?1:0); // supplied globalweapon0, one candidate
                }
                else throw new NotSupportedException("Unknown request member state.");
                if(comparison!=cursor&&level<2||cursor>=1)break;
            }
            return orders;
        }
    }
}
