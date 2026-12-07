using System;

namespace FleetLab
{
    internal struct PracticeCommandHit
    {
        internal readonly int WorldX,WorldY;
        internal readonly short Code;
        internal PracticeCommandHit(int x,int y,short code){WorldX=x;WorldY=y;Code=code;}
    }

    // Source4115B0,mode6 with camera395/385 and empty250hover records.
    // Pre-render2855 and post-render2870 comparisons cover the supplied records.
    internal static class PracticeCommandHitTest
    {
        static readonly int[] scaleX={9,15,147},scaleY={6,10,98};
        internal static int ScaleX(int index){CheckScale(index);return scaleX[index];}
        internal static int ScaleY(int index){CheckScale(index);return scaleY[index];}
        static void CheckScale(int index)
        {if(index<0 || index>=3)throw new ArgumentOutOfRangeException("Only three compared scale pairs.");}

        internal static PracticeCommandHit Resolve(byte[] commands,int px,int py,bool popupVisible,int scale)
        {
            if(commands==null || commands.Length!=1536)
                throw new ArgumentException("True 96x16 command records required.");
            CheckScale(scale);
            PracticeWorldPoint world=PracticeMode6Projection.Pick(px,py,395,385,scaleX[scale],scaleY[scale]);
            for(short i=0;i<96;i++)
            {
                int at=i*16,flags=commands[at+4];
                // The original tests nonzero,not bit0. Bit8 remains eligible
                // while the popup is hidden. Bit16 always suppresses picking.
                if(flags==0 || (!popupVisible && (flags&8)==0) || (flags&16)!=0)continue;
                int x=BitConverter.ToInt16(commands,at+6),y=BitConverter.ToInt16(commands,at+8);
                int width=BitConverter.ToInt16(commands,at+10),height=commands[at+12];
                if(px>=x && px<x+width && py>=y && py<y+height)
                    return new PracticeCommandHit(world.X,world.Y,i);
            }
            // For mode6,source415330 returns0. The later250-entry hover branch
            // is empty in this fixture;the fixed target80 admission follows.
            return new PracticeCommandHit(world.X,world.Y,
                PracticeMode6Projection.EmptyHoverEvent(px,py,world,390,380));
        }
    }
}
