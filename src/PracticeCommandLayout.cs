using System;
using System.Collections.Generic;

namespace FleetLab
{
    internal sealed class PracticeCommandBounds
    {
        internal readonly int Width,Height,RawFb6E8,RawE42F8,RawE42F4;
        PracticeCommandBounds(int width,int height,int raw)
        {Width=width;Height=height;RawFb6E8=raw;RawE42F8=0;RawE42F4=480;}
        internal static PracticeCommandBounds Profile(int index)
        {
            switch(index)
            {
                case 0:return new PracticeCommandBounds(640,480,0);
                case 1:return new PracticeCommandBounds(420,480,0);
                case 2:return new PracticeCommandBounds(640,360,0);
                case 3:return new PracticeCommandBounds(640,480,400);
                default:throw new ArgumentOutOfRangeException("Only four compared raw-bound profiles.");
            }
        }
    }

    // RIP40A900..40AE7E,mode6 with compared active U175/F91 selection.
    // The WORD coordinates remain source pixels. No viewport scaling occurs.
    internal sealed class PracticeCommandLayout
    {
        internal readonly byte[] Primary,Secondary,Header;
        internal readonly IDictionary<int,string> DerivedCaptions;
        internal readonly int Height,Width,X,Y;

        PracticeCommandLayout(byte[] p,byte[] s,byte[] header,IDictionary<int,string> text,
            int height,int width,int x,int y)
        {Primary=p;Secondary=s;Header=header;DerivedCaptions=text;Height=height;Width=width;X=x;Y=y;}

        static int Word(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static void Put(byte[] b,int at,int value)
        {BitConverter.GetBytes(checked((short)value)).CopyTo(b,at);}

        internal static PracticeCommandLayout Build(byte[] primary,byte[] secondary,
            string[] commands,string[] unitNames,byte fleetNumber,PracticeUiFont font,
            PracticeCommandBounds bounds)
        { return BuildCore(primary,secondary,commands,unitNames,fleetNumber,font,bounds,false,1); }

        internal static PracticeCommandLayout BuildWeaponTransition(byte[] primary,byte[] secondary,
            string[] commands,string[] unitNames,byte fleetNumber,PracticeUiFont font,PracticeCommandBounds bounds)
        { return BuildCore(primary,secondary,commands,unitNames,fleetNumber,font,bounds,true,1); }

        internal static PracticeCommandLayout BuildFleetUnitControls(byte[] primary,byte[] secondary,string[] commands,string[] names,byte number,PracticeUiFont font,PracticeCommandBounds bounds,int kind)
        {
            if(kind!=1&&kind!=4)throw new NotSupportedException("Only compared unit kinds1/4.");
            return BuildCore(primary,secondary,commands,names,number,font,bounds,true,kind);
        }

        static PracticeCommandLayout BuildCore(byte[] primary,byte[] secondary,
            string[] commands,string[] unitNames,byte fleetNumber,PracticeUiFont font,PracticeCommandBounds bounds,bool weaponTransition,int unitKind)
        {
            if(primary==null || primary.Length!=1536 || secondary==null || secondary.Length!=880 ||
                commands==null || commands.Length!=96 || unitNames==null || unitNames.Length!=13 ||
                font==null || bounds==null)
                throw new ArgumentException("Exact source command/label tables and explicit font/bounds required.");
            byte[] p=(byte[])primary.Clone(),s=(byte[])secondary.Clone();
            var captions=new SortedDictionary<int,string>();
            for(int j=0;j<22;j++)if(s[j*40]!=0)
            {
                string template=PracticeCommandResources.ReadText(s,j*40+10,30);
                if(j==5 && template=="FLEET %d, %s")
                    captions.Add(j,"FLEET "+fleetNumber+", "+unitNames[unitKind]);
                else if(weaponTransition && j==0 && template=="FLEET %d:")
                    captions.Add(j,"FLEET "+fleetNumber+":");
                else if((j==10 || j==18 || weaponTransition&&(j==7||j==16||j==17||j==20)) && template.IndexOf('%')<0)
                    captions.Add(j,template);
                else throw new NotSupportedException("Active caption outside compared mode6 branch.");
            }
            int width=0,label=0;
            for(int i=0;i<96;i++)
            {
                while(label<22 && Word(s,label*40+8)==i)
                {
                    if(s[label*40]!=0)width=Math.Max(width,font.Measure(captions[label],5));
                    label++;
                }
                int flags=p[i*16+4];
                if((flags&1)!=0 && (flags&8)==0 && !(i>=73 && i<=84))
                {
                    int measured=font.Measure(commands[i],5)+16;
                    if((flags&128)!=0)measured+=font.Measure("000",5);
                    if((flags&32)!=0)measured+=font.Measure("000%",5);
                    width=Math.Max(width,measured);
                }
            }
            if(width>short.MaxValue)throw new NotSupportedException("Comparison excludes WORD width overflow.");
            int x=420,y=340;
            if(x+width>bounds.Width-14)x=bounds.Width-width-14;
            // In this compared mode6 branch the initial Y is340,so the source
            // special branch for Y<175 is unreachable. Other contexts fail at
            // the caller rather than borrowing this mode's placement.
            if(bounds.RawFb6E8+bounds.RawE42F8+10>y && x+width>bounds.RawE42F4-22)
                x=bounds.RawE42F4-22-width;

            int startY=y;label=0;var placedLabels=new List<int>();var placedCommands=new List<int>();
            for(int i=0;i<96;i++)
            {
                while(label<22 && Word(s,label*40+8)==i)
                {
                    if(s[label*40]!=0)
                    {Put(s,label*40+2,x);Put(s,label*40+4,y);Put(s,label*40+6,width);y+=16;placedLabels.Add(label);}
                    label++;
                }
                int flags=p[i*16+4];
                if(flags!=0 && (flags&8)==0)
                {Put(p,i*16+6,x);Put(p,i*16+8,y);Put(p,i*16+10,width);y+=11;placedCommands.Add(i);}
            }
            int height=y-startY;
            if(y>=bounds.Height-11)
            {
                int shift=bounds.Height-y-11;
                foreach(int i in placedCommands)Put(p,i*16+8,Word(p,i*16+8)+shift);
                foreach(int j in placedLabels)Put(s,j*40+4,Word(s,j*40+4)+shift);
                startY+=shift;
            }
            byte[] header=new byte[8];Put(header,0,height);Put(header,2,width);Put(header,4,x);Put(header,6,startY);
            return new PracticeCommandLayout(p,s,header,captions,height,width,x,startY);
        }
    }
}
