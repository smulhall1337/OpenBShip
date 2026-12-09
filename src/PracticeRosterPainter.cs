using System;using System.IO;using System.Collections.Generic;using System.Drawing;using System.Security.Cryptography;
namespace FleetLab
{
    internal sealed class PracticeRosterCommand
    {
        internal readonly int Fleet,X,Y,Frame;
        internal readonly string Layer;
        internal PracticeRosterCommand(int fleet,string layer,int x,int y,int frame){Fleet=fleet;Layer=layer;X=x;Y=y;Frame=frame;}
    }
    internal sealed class PracticeRosterPaint
    {
        internal readonly byte[] Roster,Latches,Sprites,Pixels;
        internal readonly PracticeRosterCommand[] Commands;
        internal readonly int DisabledMediaRequests;
        internal PracticeRosterPaint(byte[] roster,byte[] latches,byte[] sprites,byte[] pixels,PracticeRosterCommand[] commands,int requests)
        {Roster=roster;Latches=latches;Sprites=sprites;Pixels=pixels;Commands=commands;DisabledMediaRequests=requests;}
    }
    // RIP B9A8...6A569:40A5B0,owner0 prepared roster;no service/label/target branches.
    // Source media-enabled byte is0. A request below records source intent only.
    internal sealed class PracticeRosterPainter
    {
        readonly List<IndexedImage> frames;
        static readonly int[] First={0,3,4,3},Second={0,1,2,1},Both={0,3,4,3,0,1,1,1};
        internal PracticeRosterPainter(byte[] bank)
        {
            if(bank==null||bank.Length!=53972||Hash(bank)!="664CB47602ABA32690799ED67405636100284D952D07FDCA5D372D93CFECABF1")throw new InvalidDataException("Compared ICONS01.SPH bank20 required.");
            frames=Assets.Sph(bank,new Color[256]);if(frames.Count!=88||frames[87]!=null)throw new InvalidDataException("Source bank20 frame table.");
        }
        static string Hash(byte[] b){using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(b)).Replace("-","");}
        static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static void Extent(byte[] b,int size,string name){if(b==null||b.Length!=size)throw new ArgumentException("Complete "+name+" required.");}
        void Add(List<PracticeRosterCommand> commands,int fleet,string layer,int x,int y,int frame)
        {
            if(frame<0||frame>=frames.Count||frames[frame]==null)throw new NotSupportedException("Roster frame outside compared bank.");
            commands.Add(new PracticeRosterCommand(fleet,layer,x,y,frame));if(commands.Count>270)throw new InvalidDataException("Source sprite queue capacity.");
        }
        internal PracticeRosterPaint Paint(byte[] roster,byte[] latches,byte[] ships,byte[] fleets,byte[] orders,int width,int counter,byte[] background)
        { return PaintSelected(roster,latches,ships,fleets,orders,width,counter,91,background); }

        // Captures3012: selected91/92 at the two compared selection endpoints.
        internal PracticeRosterPaint PaintSelected(byte[] roster,byte[] latches,byte[] ships,byte[] fleets,byte[] orders,int width,int counter,int selectedFleet,byte[] background)
        {
            if(selectedFleet!=91&&selectedFleet!=92)throw new NotSupportedException("Only compared selected fleets91/92.");
            Extent(roster,4000,"250x16 roster");Extent(latches,250,"hover latches");Extent(ships,402000,"unit pool");Extent(fleets,123000,"fleet pool");Extent(orders,78000,"order pool");
            if((width!=420&&width!=640)||counter<0||counter>15)throw new NotSupportedException("Only compared width420/640 andcounter0..15.");Extent(background,width*480,"indexed background");
            byte[] p=(byte[])roster.Clone(),l=(byte[])latches.Clone(),pixels=(byte[])background.Clone();var commands=new List<PracticeRosterCommand>();int requests=0;
            for(int f=0;f<250;f++)
            {
                int at=f*492,ra=f*16;p[ra+4]=0; // Source zero-extends byte before comparing DWORD-1;no byte skips this.
                int kind=I(fleets,at),state=I(fleets,at+472);
                if(W(fleets,at+6)!=0||kind==0||kind==6||kind==7||kind==8||kind==2&&(f&3)!=0||state==5||state==6)continue;
                if((kind!=1&&kind!=2&&kind!=9&&kind!=11)||state!=0||W(fleets,at+40)!=-1)throw new NotSupportedException("Uncompared roster label/service/extra-target branch.");
                int status=0;
                for(int slot=0;slot<6;slot++)
                {
                    uint pointer=BitConverter.ToUInt32(fleets,at+16+slot*4);if(pointer==0)continue;long delta=(long)pointer-0x4fc340;
                    if(delta<0||delta>=ships.Length||delta%268!=0)throw new InvalidDataException("Roster member outside normalized unit pool.");int unit=(int)delta;if(I(ships,unit)==0)continue;
                    int id=W(ships,unit+4);if(id<0||id>=1500)throw new InvalidDataException("Roster member ID outside order pool.");
                    if(W(orders,id*52+8)!=-1){status=1;break;}
                }
                if(fleets[at+483]!=0)status+=2;int phase=status==0?0:status==1?First[(counter&6)>>1]*9:status==2?Second[(counter&6)>>1]*9:Both[(counter&14)>>1]*9;
                int x=W(p,ra+6),y=W(p,ra+8),frame=W(p,ra+14);
                if(W(fleets,at+4)!=selectedFleet||(counter&4)==0)Add(commands,f,"normal",x,y,frame+phase+8);
                if(fleets[at+480]!=0){if(l[f]==0)requests++;l[f]=1;Add(commands,f,"hover",x,y,frame+((counter%12)>>2)*9+53);}else l[f]=0;
                p[ra+4]=1; // Active remains1 even when selected blink omitted normal sprite.
            }
            byte[] queue=new byte[commands.Count*28];for(int n=0;n<commands.Count;n++)
            {
                var c=commands[n];int[] fields={0,c.X,c.Y,c.Frame,20,0,100};for(int k=0;k<7;k++)BitConverter.GetBytes(fields[k]).CopyTo(queue,n*28+k*4);
                IndexedImage image=frames[c.Frame]; // Source mode0 ignores stored SPH origins;mode3 is a separate path.
                for(int sy=Math.Max(0,-c.Y);sy<Math.Min(image.Height,480-c.Y);sy++)for(int sx=Math.Max(0,-c.X);sx<Math.Min(image.Width,width-c.X);sx++)
                {int from=sy*image.Width+sx;if(image.Visible[from]&&image.Pixels[from]!=0)pixels[(c.Y+sy)*width+c.X+sx]=image.Pixels[from];}
            }
            return new PracticeRosterPaint(p,l,queue,pixels,commands.ToArray(),requests);
        }
    }
}
