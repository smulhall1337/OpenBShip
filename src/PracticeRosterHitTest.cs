using System;
namespace FleetLab
{
    internal sealed class PracticeRosterHit
    {
        internal readonly int NearX,NearY,WorldX,WorldY,FarX,FarY;
        internal readonly short Code,Index;
        internal PracticeRosterHit(int[] planes,short code,short index)
        {NearX=planes[0];NearY=planes[1];WorldX=planes[2];WorldY=planes[3];FarX=planes[4];FarY=planes[5];Code=code;Index=index;}
    }
    // Source4115B0 after source roster producer. Fixed compared camera205/65,
    // current147/98,desired27,height0,popup0,gateheight0;mode9 or diagnostic3.
    // Source WMOVE supplies wParam0;this resolver does not dispatch a click.
    internal static class PracticeRosterHitTest
    {
        static int[] Project(int px,int py)
        {
            int ox=320+(205+65)*147/-6,oy=240+(205-65)*98/6;
            float horizontal=(float)((float)(px-ox)/147.0*3.0),vertical=(float)(py-oy);var planes=new int[6];
            for(int n=0;n<3;n++){float adjusted=(float)(vertical+(n-1)*27);double v=adjusted/98.0*3.0;planes[n*2]=(int)(horizontal-v);planes[n*2+1]=(int)(horizontal+v);}return planes;
        }
        static bool Contains(byte[] b,int at,int px,int py)
        {
            int x=BitConverter.ToInt16(b,at+6),y=BitConverter.ToInt16(b,at+8),width=BitConverter.ToInt16(b,at+10),height=b[at+12];
            return px>=x&&px<x+width&&py>=y&&py<y+height;
        }
        internal static PracticeRosterHit Resolve(byte[] commands,byte[] roster,int px,int py,int mode,short previousIndex)
        {
            if(commands==null||commands.Length!=1536||roster==null||roster.Length!=4000)throw new ArgumentException("Complete96command/250roster records required.");
            if(px< -2||px>641||py< -2||py>481)throw new ArgumentOutOfRangeException("Compared bounded pixel probes only.");
            if(mode!=3&&mode!=9)throw new NotSupportedException("Only compared mode9 andcopied mode3 diagnostic.");
            if(previousIndex<0||previousIndex>=250)throw new ArgumentOutOfRangeException("Compared retained roster index.");
            int[] planes=Project(px,py);short code=(short)(planes[2]>=0&&planes[2]<640&&planes[3]>=0&&planes[3]<640?-2:-1);
            for(short n=0;n<96;n++){int at=n*16,flags=commands[at+4];if(flags==0||(flags&8)==0||(flags&16)!=0)continue;if(Contains(commands,at,px,py))return new PracticeRosterHit(planes,n,previousIndex);}
            if(px<206&&py<136||px>497&&py<175)return new PracticeRosterHit(planes,-1,previousIndex);
            if(mode!=3)for(short n=0;n<250;n++)if(roster[n*16+4]==1&&Contains(roster,n*16,px,py))return new PracticeRosterHit(planes,-4,n);
            // Source415330 reaches its prepared zero-height gate,returning0.
            // Mode9's later selected-grid rejection is conditional ondesired147;
            // compared desired27 retains the general world result above.
            return new PracticeRosterHit(planes,code,previousIndex);
        }
    }
}
