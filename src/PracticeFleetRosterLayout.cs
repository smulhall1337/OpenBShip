using System;using System.IO;
namespace FleetLab
{
    // RIP B9A8...6A569:40A240..40A586. True record base459EA0;
    // 250 records,16 bytes. Flags/padding retain source byte meanings.
    internal static class PracticeFleetRosterLayout
    {
        static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static int S(int value){return unchecked((short)value);}
        static void Put(byte[] b,int at,int value){BitConverter.GetBytes(unchecked((short)value)).CopyTo(b,at);}
        static int Member(byte[] fleets,int f,int n)
        {
            uint p=BitConverter.ToUInt32(fleets,f*492+16+n*4);if(p==0)return -1;long offset=(long)p-0x4fc340;
            if(offset<0||offset>=402000||offset%268!=0)throw new InvalidDataException("Roster member outside normalized unit pool.");return(int)offset/268;
        }
        internal static byte[] Build(byte[] original,byte[] ships,byte[] fleets,byte[] frameData,int rawCount,int viewportWidth)
        {
            if(original==null||original.Length!=4000||ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||frameData==null||frameData.Length!=48)
                throw new ArgumentException("Complete250x16 roster, unit/fleet pools and12DWORD frame table required.");
            if(rawCount< -1||rawCount>4||(viewportWidth!=420&&viewportWidth!=640))throw new NotSupportedException("Only compared rawcount-1..4 andwidth420/640.");
            byte[] p=(byte[])original.Clone();int? x=null,y=null;
            for(int owner=0;owner<rawCount;owner++)
            {
                int nextX=10,rightY=418,leftY=422;
                for(int f=0;f<250;f++)
                {
                    int at=f*16,fa=f*492;p[at+4]=0;if(W(fleets,fa+6)!=owner)continue;
                    int kind=I(fleets,fa);if(kind<0||kind>=12)throw new InvalidDataException("Roster kind outside supplied frame table.");
                    int frame=I(frameData,kind*4);Put(p,at+10,65);p[at+12]=19;Put(p,at+14,frame);
                    if(kind==1||kind==9)
                    {
                        bool aircraft=false;
                        for(int n=0;n<6;n++){int u=Member(fleets,f,n);if(u<0)continue;int type=I(ships,u*268);if(type>=5&&type<=7)Put(p,at+14,frame+7);if(type>=14&&type<=17){aircraft=true;break;}}
                        Put(p,at+10,64);
                        if(aircraft){x=S(viewportWidth-74);y=rightY;rightY=S(rightY-20);Put(p,at+14,frame+8);}
                        else{x=10;y=leftY;leftY=S(leftY-20);}
                    }
                    else if(kind==2)
                    {
                        if((f&3)!=0)p[at+4]=255;
                        else{x=nextX;y=S(leftY+20);nextX=S(nextX+66);}
                    }
                    else if(kind==3||kind==4||kind==6||kind==7)
                    {
                        Put(p,at+10,25);int home=W(fleets,fa+8);if(home<0||home>=1500)throw new InvalidDataException("Roster home unit outside pool.");int parent=W(ships,home*268+12);if(parent<0||parent>=250)throw new InvalidDataException("Roster home parent outside fleet pool.");
                        x=S(W(fleets,fa+10)*25+74);y=W(p,parent*16+8);
                        if(I(fleets,parent*492)==2){x=nextX;nextX=S(nextX+26);}
                        else for(int n=0;n<6;n++){int u=Member(fleets,parent,n);if(u<0)continue;int type=I(ships,u*268);if(type>=5&&type<=7){if(W(ships,u*268+4)!=home)x=S(x.Value+100);break;}}
                    }
                    else x=-1;
                    if(x!= -1){if(!x.HasValue||!y.HasValue)throw new NotSupportedException("Reached unresolved initial source register state.");Put(p,at+6,x.Value);Put(p,at+8,y.Value);}
                }
                for(int f=0;f<250;f++)
                {
                    int at=f*16,fa=f*492;if(W(fleets,fa+6)!=owner)continue;int kind=I(fleets,fa);
                    if(kind==5||kind==8){x=nextX;y=442;nextX=S(nextX+43);Put(p,at+10,65);p[at+12]=19;}
                    else if(kind==11){x=S(viewportWidth-fleets[fa+484]*25-10);y=437;Put(p,at+10,25);p[at+12]=19;}
                    else x=-1;
                    if(x!= -1){Put(p,at+6,x.Value);Put(p,at+8,y.Value);}
                }
            }
            return p;
        }
    }
}
