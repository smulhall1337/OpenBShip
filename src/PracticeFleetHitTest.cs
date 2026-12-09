using System;
namespace FleetLab
{
    // RIP4115B0 after compared selection and source-order drawing. Popup1,
    // current147/98,selected height0,zero-height gate,owner0,target91/92.
    // Mode9 supplies desired27;mode1 desired147. No click dispatch here.
    internal static class PracticeFleetHitTest
    {
        static int[] Project(int px,int py,int cx,int cy,int desired)
        {
            int ox=320+(cx+cy)*147/-6,oy=240+(cx-cy)*98/6;
            float horizontal=(float)((float)(px-ox)/147.0*3.0),vertical=(float)(py-oy);var planes=new int[6];
            for(int n=0;n<3;n++){float adjusted=(float)(vertical+(n-1)*desired);double v=adjusted/98.0*3.0;planes[n*2]=(int)(horizontal-v);planes[n*2+1]=(int)(horizontal+v);}return planes;
        }
        static bool Contains(byte[] b,int at,int x,int y)
        {
            int xx=BitConverter.ToInt16(b,at+6),yy=BitConverter.ToInt16(b,at+8),width=BitConverter.ToInt16(b,at+10),height=b[at+12];
            return x>=xx&&x<xx+width&&y>=yy&&y<yy+height;
        }
        internal static PracticeRosterHit Resolve(byte[] commands,byte[] roster,int px,int py,int selectedFleet,int mode,short previousIndex)
        {
            if(commands==null||commands.Length!=1536||roster==null||roster.Length!=4000)
                throw new ArgumentException("Complete96command/250roster records required.");
            if(px< -2||px>641||py< -2||py>481)throw new ArgumentOutOfRangeException("Compared bounded source-pixel probes only.");
            if((mode!=1&&mode!=9)||(selectedFleet!=91&&selectedFleet!=92))
                throw new NotSupportedException("Only compared selected91/92,mode9/desired27 ormode1/desired147.");
            if(previousIndex<0||previousIndex>=250)throw new ArgumentOutOfRangeException("Compared retained roster index.");
            int fx=selectedFleet==91?200:180,fy=selectedFleet==91?60:490,desired=mode==9?27:147;
            int[] planes=Project(px,py,fx+5,fy+5,desired);
            short code=(short)(planes[2]>=0&&planes[2]<640&&planes[3]>=0&&planes[3]<640?-2:-1);
            for(short n=0;n<96;n++){int at=n*16,flags=commands[at+4];if(flags!=0&&(flags&16)==0&&Contains(commands,at,px,py))return new PracticeRosterHit(planes,n,previousIndex);}
            if(px<206&&py<136||px>497&&py<175)return new PracticeRosterHit(planes,-1,previousIndex);
            for(short n=0;n<250;n++)if(roster[n*16+4]==1&&Contains(roster,n*16,px,py))return new PracticeRosterHit(planes,-4,n);
            // Source415330 has no area with supplied height0. Both modes then
            // reach411925. Only desired147 rejects outside the selected cell.
            if(desired==147&&!(planes[2]>=fx&&planes[2]<fx+10&&planes[3]>=fy&&planes[3]<fy+10))code=-1;
            return new PracticeRosterHit(planes,code,previousIndex);
        }
        internal static PracticeRosterHit ResolveClosedWeapon(byte[] commands,byte[] roster,int px,int py,int selectedFleet,int desired,short previousIndex)
        {
            if(commands==null||commands.Length!=1536||roster==null||roster.Length!=4000)
                throw new ArgumentException("Complete96command/250roster records required.");
            if(px< -2||px>641||py< -2||py>481)throw new ArgumentOutOfRangeException("Compared bounded source-pixel probes only.");
            if((desired!=9&&desired!=15&&desired!=27)||(selectedFleet!=91&&selectedFleet!=92))
                throw new NotSupportedException("Only compared selected91/92,closedpopupmode9/desired9/15/27.");
            if(previousIndex<0||previousIndex>=250)throw new ArgumentOutOfRangeException("Compared retained roster index.");
            int fx=selectedFleet==91?200:180,fy=selectedFleet==91?60:490;
            int[] planes=Project(px,py,fx+5,fy+5,desired);
            short code=(short)(planes[2]>=0&&planes[2]<640&&planes[3]>=0&&planes[3]<640?-2:-1);
            for(short n=0;n<96;n++){int at=n*16,flags=commands[at+4];if(flags!=0&&(flags&8)!=0&&(flags&16)==0&&Contains(commands,at,px,py))return new PracticeRosterHit(planes,n,previousIndex);}
            if(px<206&&py<136||px>497&&py<175)return new PracticeRosterHit(planes,-1,previousIndex);
            for(short n=0;n<250;n++)if(roster[n*16+4]==1&&Contains(roster,n*16,px,py))return new PracticeRosterHit(planes,-4,n);
            // Source415330 has no area with supplied height0. Both modes then
            // reach411925. Only desired147 rejects outside the selected cell.
            if(desired==147&&!(planes[2]>=fx&&planes[2]<fx+10&&planes[3]>=fy&&planes[3]<fy+10))code=-1;
            return new PracticeRosterHit(planes,code,previousIndex);
        }
    }
}
