using System;
namespace FleetLab {
    // RIP B9A8...6A569:408680/408C30 and one flag1 visit to411540.
    // Valid selected records and counted/no-op4012D0/414380 are prerequisites.
    internal sealed class PracticeMode6Camera {
        internal readonly int CameraX,CameraY,TargetX,TargetY,ScaleX,ScaleY;
        internal readonly int CursorRequests,UiRequests;
        internal const int Mode=6,Zoom=147;
        PracticeMode6Camera(int x,int y,int tx,int ty,int sx,int sy,int input,int ui) {
            CameraX=x;CameraY=y;TargetX=tx;TargetY=ty;ScaleX=sx;ScaleY=sy;
            CursorRequests=input;UiRequests=ui;
        }
        internal static PracticeMode6Camera Enter(int oldMode,int sx,int sy,int tx,int ty,int secondaryX,int secondaryY) {
            if(oldMode!=0&&oldMode!=3&&oldMode!=5&&oldMode!=6&&oldMode!=7)
                throw new NotSupportedException("Only compared prior view contexts.");
            if(sx<=0||sx>147||sy<=0||3*sy!=2*sx)
                throw new NotSupportedException("Only positive compared paired-scale lattice.");
            // Context6 centers the secondary record;context5 takes another
            // branch. The target-camera fields retain their supplied values.
            return new PracticeMode6Camera(secondaryX+5,secondaryY+5,tx,ty,sx,sy,oldMode==6?1:2,1);
        }
        internal PracticeMode6Camera EaseOnce() {
            int sx=ScaleX,sy=ScaleY;
            if(sx>Zoom){sx-=6;sy-=4;}
            if(sx<Zoom){sx+=6;sy+=4;}
            return new PracticeMode6Camera(CameraX,CameraY,TargetX,TargetY,sx,sy,CursorRequests,UiRequests);
        }
    }
    internal struct PracticeWorldPoint {
        internal readonly int X,Y;
        internal PracticeWorldPoint(int x,int y){X=x;Y=y;}
    }
    internal static class PracticeMode6Projection {
        // Empty96/250hover-record profile only;source screen dead corners
        // precede the target-grid branch411983. Populated UI is unsupported.
        internal static short EmptyHoverEvent(int px,int py,PracticeWorldPoint world,int targetX,int targetY) {
            if(targetX!=390||targetY!=380)throw new NotSupportedException("Compared target80 origin only.");
            bool deadCorner=px<206&&py<136||px>497&&py<175;
            bool insideWorld=world.X>=0&&world.X<640&&world.Y>=0&&world.Y<640;
            bool insideTarget=world.X>=targetX&&world.X<targetX+10&&world.Y>=targetY&&world.Y<targetY+10;
            return (short)(!deadCorner&&insideWorld&&insideTarget?-2:-1);
        }
        // Source4115B0 mode6,viewport640x480. Integer origin division truncates
        // toward zero. Only the horizontal intermediate is stored as float32.
        internal static PracticeWorldPoint Pick(int px,int py,int cx,int cy,int sx,int sy) {
            if(px<0||px>=640||py<0||py>=480||sx<=0||sx>147||sy<=0||sy>98)
                throw new ArgumentOutOfRangeException("Compared viewport/positive scale profile.");
            int ox=320+(cx+cy)*sx/-6,oy=240+(cx-cy)*sy/6;
            float horizontal=(float)((px-ox)/(double)sx*3.0);
            double vertical=(py-oy)/(double)sy*3.0;
            return new PracticeWorldPoint((int)(horizontal-vertical),(int)(horizontal+vertical));
        }
    }
}
