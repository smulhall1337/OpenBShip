using System;
namespace FleetLab
{
    // RIP410F4E..fence411118, then an explicit408C30 camera call. The cached
    // keyboard call between them and button dispatch/rendering are excluded.
    // Post-camera picking is a diagnostic query:410EA5 picks BEFORE input in
    // the complete original frame, which is not executed here.
    internal sealed class PracticeFleetPanStep
    {
        internal readonly int GoalX,GoalY,CameraX,CameraY,BeforeX,BeforeY,PixelX,PixelY,Mask,PreviousMask,Step,Desired;
        internal readonly PracticeRosterHit Pick;
        static int Clamp(int value){return Math.Min(640,Math.Max(0,value));}
        internal static int[] Goal(int profile,int fleet)
        {
            if(profile<0||profile>4)throw new ArgumentOutOfRangeException("profile");if(fleet!=91&&fleet!=92)throw new NotSupportedException("Compared fleets91/92 only.");
            return new[]{new[]{fleet==91?205:185,fleet==91?65:495},new[]{0,0},new[]{640,640},new[]{0,640},new[]{640,0}}[profile];
        }
        internal static int[] Pixel(int profile)
        {
            if(profile<0||profile>=14)throw new ArgumentOutOfRangeException("profile");
            return new[]{new[]{320,240},new[]{9,240},new[]{10,240},new[]{630,240},new[]{631,240},new[]{320,9},new[]{320,10},new[]{320,470},new[]{320,471},new[]{465,9},new[]{466,9},new[]{9,9},new[]{631,471},new[]{9,471}}[profile];
        }
        PracticeFleetPanStep(byte[] primary,byte[] roster,int fleet,int width,int weapon,int goalProfile,int pixelProfile,int mask,short previous)
        {
            if(width!=420&&width!=640)throw new NotSupportedException("Compared source widths420/640 only.");
            if(!(fleet==91&&(weapon==15||weapon==16||weapon==18||weapon==22)||fleet==92&&(weapon==15||weapon==23)))throw new NotSupportedException("Compared stocked ship matrix only.");
            if(mask<0||mask>3)throw new ArgumentOutOfRangeException("mask");int[] goal=Goal(goalProfile,fleet),pixel=Pixel(pixelProfile);int x=goal[0],y=goal[1];BeforeX=x;BeforeY=y;PixelX=pixel[0];PixelY=pixel[1];Mask=PreviousMask=mask;Desired=PracticeFleetWeaponChoice.Zoom(weapon);Step=Desired>=27?2:10;
            if((mask&2)==0)
            {
                if(PixelX>630){x=Clamp(x+Step);y=Clamp(y+Step);}
                if(PixelX<10){x=Clamp(x-Step);y=Clamp(y-Step);}
                if(PixelY<10&&PixelX<466){x=Clamp(x+Step);y=Clamp(y-Step);}
                if(PixelY>470){x=Clamp(x-Step);y=Clamp(y+Step);}
            }
            GoalX=CameraX=x;GoalY=CameraY=y;Pick=PracticeFleetCameraPick.Resolve(primary,roster,PixelX,PixelY,fleet,Desired,Desired,Desired*2/3,CameraX,CameraY,previous);
        }
        internal static PracticeFleetPanStep Apply(byte[] primary,byte[] roster,int fleet,int width,int weapon,int goalProfile,int pixelProfile,int mask,short previous)
        {return new PracticeFleetPanStep(primary,roster,fleet,width,weapon,goalProfile,pixelProfile,mask,previous);}
    }
    internal static class PracticeFleetCameraPick
    {
        static bool Contains(byte[] b,int at,int x,int y)
        {int xx=BitConverter.ToInt16(b,at+6),yy=BitConverter.ToInt16(b,at+8),w=BitConverter.ToInt16(b,at+10),h=b[at+12];return x>=xx&&x<xx+w&&y>=yy&&y<yy+h;}
        internal static PracticeRosterHit Resolve(byte[] commands,byte[] roster,int px,int py,int fleet,int desired,int sx,int sy,int cx,int cy,short previous)
        {
            PracticeFleetScaleCall.Require(sx,sy,desired);if(sx!=desired||sy!=desired*2/3)throw new NotSupportedException("Compared settled scales only.");
            if(commands==null||commands.Length!=1536||roster==null||roster.Length!=4000)throw new ArgumentException("Complete compared command/roster records required.");
            if(px< -2||px>641||py< -2||py>481||previous<0||previous>=250||cx<0||cx>640||cy<0||cy>640)throw new ArgumentOutOfRangeException("Compared pixel/camera/index bounds.");
            if(fleet!=91&&fleet!=92)throw new NotSupportedException("Compared selected fleet91/92 only.");
            int ox=320+(cx+cy)*sx/-6,oy=240+(cx-cy)*sy/6;float h=(float)((float)(px-ox)/(double)sx*3.0),v=(float)(py-oy);var planes=new int[6];
            for(int n=0;n<3;n++){float adjusted=(float)(v+(n-1)*desired);double z=adjusted/(double)sy*3.0;planes[n*2]=(int)(h-z);planes[n*2+1]=(int)(h+z);}
            short code=(short)(planes[2]>=0&&planes[2]<640&&planes[3]>=0&&planes[3]<640?-2:-1);
            for(short n=0;n<96;n++){int at=n*16,flags=commands[at+4];if(flags!=0&&(flags&8)!=0&&(flags&16)==0&&Contains(commands,at,px,py))return new PracticeRosterHit(planes,n,previous);}
            if(px<206&&py<136||px>497&&py<175)return new PracticeRosterHit(planes,-1,previous);
            for(short n=0;n<250;n++)if(roster[n*16+4]==1&&Contains(roster,n*16,px,py))return new PracticeRosterHit(planes,-4,n);
            return new PracticeRosterHit(planes,code,previous);
        }
    }
}
