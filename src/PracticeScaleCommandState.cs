using System;
namespace FleetLab
{
 // English RIP Bs.exe397824B,SHA256 B9A8AEFD1E5CED839670DF69B47C596175F38A3C99E33E584FFDD32D2006A569.
 // Verified3191/3192/3193 and3198/3199/3200:ordered58/5C,mode0 UI,scale/camera/query.
 // Mode0 uses the same4145C0+40A900 path as compared mode1/opaque0.
 // Reuse that maintained implementation only for this verified kind1 fleet.
 // Finite supplied call sequence;no message aging,OS input or natural frame.
 internal sealed class PracticeScaleCommandPick
 {
  readonly int[] planes;
  internal readonly short Code,Index;
  internal int NearX{get{return planes[0];}}internal int NearY{get{return planes[1];}}
  internal int WorldX{get{return planes[2];}}internal int WorldY{get{return planes[3];}}
  internal int FarX{get{return planes[4];}}internal int FarY{get{return planes[5];}}
  internal PracticeScaleCommandPick(int[] p,short code,short index){planes=(int[])p.Clone();Code=code;Index=index;}
  internal int[] CopyPlanes(){return(int[])planes.Clone();}
 }
 internal sealed class PracticeScaleCommandState
 {
  struct Values{internal int Phase,ZoomCalls,Game,Option,Mode,Shadow,Opaque,GoalX,GoalY,CameraX,CameraY,ScaleX,ScaleY,Desired;internal bool Stable;internal short Hit,Index;}
  readonly Values value;readonly int centreX,centreY;readonly byte mask;readonly byte[][] pools;readonly int fleet,width;readonly PracticeUiFont font;readonly string[] labels,names;
  internal readonly PracticeScaleCommandPick Pick;
  internal int Phase{get{return value.Phase;}}internal int ZoomCalls{get{return value.ZoomCalls;}}internal bool Stable{get{return value.Stable;}}
  internal int Mode{get{return value.Mode;}}internal int ShadowMode{get{return value.Shadow;}}internal int Opaque{get{return value.Opaque;}}
  internal byte[][] CopyPools(){return FleetSelectionPools.Clone(pools);}
  internal int GameState{get{return value.Game;}}internal int Option{get{return value.Option;}}internal int GoalX{get{return value.GoalX;}}internal int GoalY{get{return value.GoalY;}}
  internal int CameraX{get{return value.CameraX;}}internal int CameraY{get{return value.CameraY;}}internal int ScaleX{get{return value.ScaleX;}}internal int ScaleY{get{return value.ScaleY;}}internal int Desired{get{return value.Desired;}}
  internal short Hit{get{return value.Hit;}}internal short Index{get{return value.Index;}}
  internal PracticeScaleCommandState(byte[][] source,int selectedFleet,int sourceWidth,PracticeUiFont sourceFont,string[] sourceLabels,string[] sourceNames,int desired,int initialScale,int option,int game,byte keyMask,int gx,int gy,short hit,short index)
  {
   FleetSelectionPools.Require(source);if(sourceFont==null||sourceLabels==null||sourceNames==null)throw new ArgumentNullException("resources");
   if(selectedFleet!=91&&selectedFleet!=92)throw new NotSupportedException("Compared fleets91/92 only.");if(sourceWidth!=420&&sourceWidth!=640)throw new NotSupportedException("Compared widths420/640 only.");
   int at=selectedFleet*492,u=(selectedFleet==91?175:179)*268,cx=selectedFleet==91?205:185,cy=selectedFleet==91?65:495;
   if(BitConverter.ToInt32(source[1],at)!=1||BitConverter.ToInt16(source[1],at+6)!=0||source[1][at+63]!=0||unchecked((sbyte)source[1][at+482])!=-1||BitConverter.ToInt16(source[1],at+12)!=cx-5||BitConverter.ToInt16(source[1],at+14)!=cy-5||BitConverter.ToUInt32(source[1],at+16)!=0x4fc340u+(uint)u||BitConverter.ToInt16(source[0],u+12)!=selectedFleet||BitConverter.ToInt16(source[2],u/268*52+8)!=-1)throw new NotSupportedException("Compared original selected local kind1/height0 fleet/member/empty order required.");
   if(desired!=9&&desired!=15&&desired!=21&&desired!=27&&desired!=33&&desired!=141&&desired!=147)throw new NotSupportedException("Seven compared initial desired values only.");
   if(option!=0&&option!=1)throw new ArgumentOutOfRangeException("option");if(game!=2&&game!=20)throw new NotSupportedException("Compared raw game states2/20 only.");if(keyMask>3)throw new ArgumentOutOfRangeException("keyMask");
   if(!((gx==cx&&gy==cy)||(gx==0&&gy==640)))throw new NotSupportedException("Compared centre/offcentre goals only.");if(hit< -4||hit>=96||index<0||index>=250)throw new ArgumentOutOfRangeException("pick");
   if(sourceLabels.Length!=96||sourceNames.Length!=13)throw new ArgumentException("Complete source labels/names required.");int id=selectedFleet==91?175:179,kind=selectedFleet==91?1:4,segments=selectedFleet==91?5:2,weapon=BitConverter.ToInt32(source[0],u+84);if(BitConverter.ToInt32(source[0],u)!=kind||BitConverter.ToInt16(source[0],u+4)!=id||BitConverter.ToInt16(source[0],u+14)!=segments||BitConverter.ToInt16(source[1],at+4)!=selectedFleet||source[1][at+468]!=0||source[1][at+485]>4||source[1][at+486]>3||!(weapon==15||selectedFleet==91&&(weapon==16||weapon==18||weapon==22)||selectedFleet==92&&weapon==23))throw new NotSupportedException("Compared selected unit,weapon andfleet task fields required.");for(int k=0;k<4;k++)if(BitConverter.ToUInt32(source[0],u+56+k*4)!=0)throw new NotSupportedException("No auxiliary references in compared selected unit.");
   int baseline=PracticeFleetWeaponChoice.Zoom(weapon);
   // Union of two verified corpora. Down/both-key cases start147/98;
   // smaller starting scales are covered only for no-key/raw58 cases.
   if(initialScale!=147&&(initialScale!=baseline||keyMask>1||desired!=baseline&&desired!=141&&desired!=147))throw new NotSupportedException("Starting scale/key combination outside compared source evidence.");
   centreX=cx;centreY=cy;mask=keyMask;fleet=selectedFleet;width=sourceWidth;font=sourceFont;labels=(string[])sourceLabels.Clone();names=(string[])sourceNames.Clone();pools=FleetSelectionPools.Clone(source);
   value=new Values{Phase=0,Mode=9,Shadow=9,Opaque=1,Game=game,Option=option,GoalX=gx,GoalY=gy,CameraX=cx,CameraY=cy,Desired=desired,ScaleX=initialScale,ScaleY=initialScale*2/3,Hit=hit,Index=index};
  }
  PracticeScaleCommandState(PracticeScaleCommandState previous,Values next,PracticeScaleCommandPick pick,byte[][] changed=null){centreX=previous.centreX;centreY=previous.centreY;mask=previous.mask;fleet=previous.fleet;width=previous.width;font=previous.font;labels=previous.labels;names=previous.names;pools=changed??previous.pools;value=next;Pick=pick;}
  internal PracticeScaleCommandState Keyboard(){
   if(Phase!=0)throw new InvalidOperationException("Keyboard follows supplied state once.");Values n=value;n.Phase=1;byte[][] changed=null;
   if((mask&1)!=0){n.GoalX=centreX;n.GoalY=centreY;n.Desired=n.Option==0?147:Math.Min(147,n.Desired+6);}
   if((mask&2)!=0){n.Desired=n.Option==0?9:Math.Max(9,n.Desired-6);if(n.Desired<27){n.Mode=n.Shadow=n.Opaque=0;n.GoalX=n.CameraX=centreX;n.GoalY=n.CameraY=centreY;changed=FleetSelectionPools.Clone(pools);int unit=fleet==91?175:179;byte[]u=new byte[268],f=new byte[492],o=new byte[52];Array.Copy(changed[0],unit*268,u,0,268);Array.Copy(changed[1],fleet*492,f,0,492);Array.Copy(changed[2],unit*52,o,0,52);var layout=PracticeWeaponCommandFlags.RefreshRoster(changed[4],changed[5],u,f,changed[0],o,1,font,labels,names,width);changed[4]=(byte[])layout.Primary.Clone();changed[5]=(byte[])layout.Secondary.Clone();changed[6]=(byte[])layout.Header.Clone();}}
   return new PracticeScaleCommandState(this,n,null,changed);
  }
  internal PracticeScaleCommandState Zoom(){if((Phase!=1&&Phase!=2)||Stable||ZoomCalls>=25)throw new InvalidOperationException("Finite zoom calls stop at first stable target call.");Values n=value;int bx=n.ScaleX,by=n.ScaleY;if(n.Option==0){n.ScaleX=n.Desired;n.ScaleY=n.Desired*2/3;}else{if(n.ScaleX>n.Desired){n.ScaleX-=6;n.ScaleY-=4;}if(n.ScaleX<n.Desired){n.ScaleX+=6;n.ScaleY+=4;}}n.ZoomCalls++;n.Phase=2;n.Stable=bx==n.ScaleX&&by==n.ScaleY&&n.ScaleX==n.Desired;return new PracticeScaleCommandState(this,n,null);}
  internal PracticeScaleCommandState Camera(){if(Phase!=2||!Stable)throw new InvalidOperationException("Camera follows this study's stable scale endpoint.");Values n=value;n.Phase=3;n.CameraX=n.GoalX;n.CameraY=n.GoalY;if(n.Mode==9&&n.Desired==147){n.GoalX=n.CameraX=centreX;n.GoalY=n.CameraY=centreY;}return new PracticeScaleCommandState(this,n,null);}
  static bool Contains(byte[]b,int at,int x,int y){int xx=BitConverter.ToInt16(b,at+6),yy=BitConverter.ToInt16(b,at+8),width=BitConverter.ToInt16(b,at+10);return x>=xx&&x<xx+width&&y>=yy&&y<yy+b[at+12];}
  internal PracticeScaleCommandState Query(byte[]roster){byte[]primary=pools[4];
   if(Phase!=3)throw new InvalidOperationException("Diagnostic query follows explicit camera call.");if(primary==null||primary.Length!=1536||roster==null||roster.Length!=4000)throw new ArgumentException("Complete source command and roster records required.");
   int sx=ScaleX,sy=ScaleY,desired=Desired,ox=320+(CameraX+CameraY)*sx/-6,oy=240+(CameraX-CameraY)*sy/6;float horizontal=(float)((float)(320-ox)/(double)sx*3.0),vertical=(float)(240-oy);int[]planes=new int[6];
   for(int n=0;n<3;n++){float adjusted=(float)(vertical+(n-1)*desired);double v=adjusted/(double)sy*3.0;planes[n*2]=(int)(horizontal-v);planes[n*2+1]=(int)(horizontal+v);}
   short code=(short)(planes[2]>=0&&planes[2]<640&&planes[3]>=0&&planes[3]<640?-2:-1),index=Index;bool found=false;
   for(short n=0;n<96;n++){int at=n*16,flags=primary[at+4];if(flags!=0&&(flags&8)!=0&&(flags&16)==0&&Contains(primary,at,320,240)){code=n;found=true;break;}}
   if(!found){for(short n=0;n<250;n++)if(roster[n*16+4]==1&&Contains(roster,n*16,320,240)){code=-4;index=n;found=true;break;}if(!found&&desired==147&&!(centreX-5<=planes[2]&&planes[2]<centreX+5&&centreY-5<=planes[3]&&planes[3]<centreY+5))code=-1;}
   var pick=new PracticeScaleCommandPick(planes,code,index);Values next=value;next.Phase=4;next.Hit=code;next.Index=index;return new PracticeScaleCommandState(this,next,pick);
  }
 }
}
