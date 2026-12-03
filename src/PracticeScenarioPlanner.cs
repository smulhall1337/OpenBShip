using System;using System.IO;using System.Collections.Generic;
namespace FleetLab {
 internal sealed class PracticeScenarioPlanner {
  internal byte[] Ships,Fleets,Runtime,Orders;internal uint Random;internal int Waypoint;
  static int I(byte[] b,int n){return BitConverter.ToInt32(b,n);}static int W(byte[] b,int n){return BitConverter.ToInt16(b,n);}static void Put(byte[] b,int n,int v){BitConverter.GetBytes(v).CopyTo(b,n);}
  static int Ref(uint value,uint origin,int stride,int count){uint delta=unchecked(value-origin);if(delta>=(uint)(stride*count)||delta%(uint)stride!=0)throw new InvalidDataException("Normalized planner reference");return (int)(delta/(uint)stride);}
  internal static PracticeScenarioPlanner Apply(string programs,Scenario scene,byte[] ships,byte[] fleets,byte[] runtime,byte[] orders,uint random,int clock,int waypoint)
  {
   if(scene==null||ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||runtime==null||runtime.Length!=78000||orders==null||orders.Length!=78000)throw new InvalidDataException("Complete compared planner inputs required");if(clock<12345||clock>2000000||waypoint< -1||waypoint>4)throw new NotSupportedException("Compared nonwrapping planner context only");
   var r=new PracticeScenarioPlanner{Ships=(byte[])ships.Clone(),Fleets=(byte[])fleets.Clone(),Runtime=(byte[])runtime.Clone(),Orders=(byte[])orders.Clone(),Random=random,Waypoint=waypoint};var rng=new NativeRandom(random);
   for(int fleet=0;fleet<250;fleet++){
    int at=fleet*492,task=fleet*312,kind=I(r.Fleets,at),owner=W(r.Fleets,at+6);
    if(owner==-1){if(kind!=1&&kind!=9)continue;int x=W(r.Fleets,at+12)/10,y=W(r.Fleets,at+14)/10;if(x<0||x>=64||y<0||y>=64)throw new InvalidDataException("Compared neutral map coordinates");if(scene.At(x,y).Kind!=8){Put(r.Runtime,task+200,2);Put(r.Runtime,task+8,x*10);Put(r.Runtime,task+12,y*10);continue;}bool found=false;int[,] delta={{-1,0},{0,-1},{1,0},{0,1}};for(int n=0;n<4096;n++){int d=rng.Next()%4,nx=x+delta[d,0],ny=y+delta[d,1];if(nx<0||nx>=64||ny<0||ny>=64)continue;int cell=scene.At(nx,ny).Kind;if(cell!=5&&cell!=6&&cell!=8)continue;Put(r.Runtime,task,13);Put(r.Runtime,task+8,nx*10);Put(r.Runtime,task+12,ny*10);Put(r.Runtime,task+200,3);found=true;break;}if(!found)throw new NotSupportedException("Bounded neutral retry limit");continue;}
    if(kind==0||kind==2||kind==11)continue;int wx=W(r.Fleets,at+12),wy=W(r.Fleets,at+14);if(wx<0||wx>=640||wy<0||wy>=640)continue;if(scene.At(wx/10,wy/10).Kind!=8)continue;
    // Whole41BB70 filters sourceGLOBALownerpass=-1,not convoy owner.
    int home=-1,best=650;for(int n=0;n<250;n++){int p=n*492;if(I(r.Fleets,p)!=2||W(r.Fleets,p+6)!=-1)continue;int distance=Math.Max(Math.Abs(wx-W(r.Fleets,p+12)),Math.Abs(wy-W(r.Fleets,p+14)));if(distance<best){best=distance;home=n;}}
    if(home<0)continue;int parent=-1;for(int n=home&~3;n<(home&~3)+4&&parent<0;n++)for(int m=0;m<6;m++){uint reference=BitConverter.ToUInt32(r.Fleets,n*492+16+m*4);if(reference==0)continue;int unit=Ref(reference,0x4fc340,268,1500);if(I(r.Ships,unit*268)==20){parent=unit;break;}}
    if(parent<0)continue;int child=-1;for(int link=0;link<4;link++){uint reference=BitConverter.ToUInt32(r.Ships,parent*268+56+link*4);if(reference==0)continue;int f=Ref(reference,0x4b47a0,492,250),k=I(r.Fleets,f*492);if(k==4)break;if(k==7){child=f;break;}}
    if(child<0)continue;throw new NotSupportedException("A positive aircraft lane is outside the four ordinary first-decision histories.");
   }
   r.Random=rng.State;return r;
  }
 }
}