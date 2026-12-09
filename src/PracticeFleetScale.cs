using System;
namespace FleetLab
{
    // RIP411540 after the compared fourth weapon choice. Calls have no time unit.
    internal sealed class PracticeFleetScaleCall
    {
        internal readonly int ScaleX,ScaleY,Desired,Option;
        internal bool Reached{get{return ScaleX==Desired;}}
        PracticeFleetScaleCall(int sx,int sy,int desired,int option){ScaleX=sx;ScaleY=sy;Desired=desired;Option=option;}
        internal static void Require(int sx,int sy,int desired)
        {
            if((desired!=9&&desired!=15&&desired!=27)||sx<desired||sx>147||(147-sx)%6!=0||3*sy!=2*sx)
                throw new NotSupportedException("Only compared closed-weapon convergent paired scales, desired9/15/27.");
        }
        internal static PracticeFleetScaleCall Apply(int sx,int sy,int desired,int option)
        {
            Require(sx,sy,desired);if(option!=0&&option!=1)throw new NotSupportedException("Compared supplied scale option0/1 only.");
            if(option==0){sx=desired;sy=desired*2/3;}
            else{if(sx>desired){sx-=6;sy-=4;}if(sx<desired){sx+=6;sy+=4;}}
            return new PracticeFleetScaleCall(sx,sy,desired,option);
        }
    }
    internal static class PracticeFleetScaledPick
    {
        static bool Contains(byte[] b,int at,int x,int y)
        {
            int xx=BitConverter.ToInt16(b,at+6),yy=BitConverter.ToInt16(b,at+8),width=BitConverter.ToInt16(b,at+10),height=b[at+12];
            return x>=xx&&x<xx+width&&y>=yy&&y<yy+height;
        }
        internal static PracticeRosterHit Resolve(byte[] commands,byte[] roster,int px,int py,int fleet,int desired,int sx,int sy,short previous)
        {
            PracticeFleetScaleCall.Require(sx,sy,desired);
            if(commands==null||commands.Length!=1536||roster==null||roster.Length!=4000)throw new ArgumentException("Complete compared command/roster records required.");
            if(px< -2||px>641||py< -2||py>481||previous<0||previous>=250)throw new ArgumentOutOfRangeException("Compared bounded pixel and retained index.");
            if(fleet!=91&&fleet!=92)throw new NotSupportedException("Compared selected fleet91/92 only.");
            int cx=fleet==91?205:185,cy=fleet==91?65:495,ox=320+(cx+cy)*sx/-6,oy=240+(cx-cy)*sy/6;
            float horizontal=(float)((float)(px-ox)/(double)sx*3.0),vertical=(float)(py-oy);int[] planes=new int[6];
            for(int n=0;n<3;n++){float adjusted=(float)(vertical+(n-1)*desired);double v=adjusted/(double)sy*3.0;planes[n*2]=(int)(horizontal-v);planes[n*2+1]=(int)(horizontal+v);}
            short code=(short)(planes[2]>=0&&planes[2]<640&&planes[3]>=0&&planes[3]<640?-2:-1);
            for(short n=0;n<96;n++){int at=n*16,flags=commands[at+4];if(flags!=0&&(flags&8)!=0&&(flags&16)==0&&Contains(commands,at,px,py))return new PracticeRosterHit(planes,n,previous);}
            if(px<206&&py<136||px>497&&py<175)return new PracticeRosterHit(planes,-1,previous);
            for(short n=0;n<250;n++)if(roster[n*16+4]==1&&Contains(roster,n*16,px,py))return new PracticeRosterHit(planes,-4,n);
            return new PracticeRosterHit(planes,code,previous);
        }
    }
}
