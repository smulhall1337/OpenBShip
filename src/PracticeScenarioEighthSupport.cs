using System;using System.IO;
namespace FleetLab
{
 // Pinned B9A8...6A569:41C440/41C690/4158C0. Only privateCC0/224 andCE0/256;each factory has its own phase fence.
 // Public193 stops223. These new branches require whole-state comparison.
 internal sealed partial class PracticeScenarioOwnerEngine
 {
  static void EighthAircraftSupport(string programs,byte[] ships,byte[] fleets,byte[] runtime,byte[] orders,int actor,ref int waypoint,ref int ui)
  {
   int at=actor*492,task=actor*312;if(I(fleets,at)!=1||I(runtime,task+200)!=4)return;
   for(int member=0;member<6;member++){
    int unit=Unit(fleets,actor,member);if(unit<0)continue;int kind=I(ships,unit*268);if(kind!=5&&kind!=6&&kind!=7)continue;
    int child=-1;for(int link=0;link<4;link++){uint reference=BitConverter.ToUInt32(ships,unit*268+56+link*4);if(reference==0)continue;long delta=(long)reference-0x4b47a0;Require(delta>=0&&delta<123000&&delta%492==0,"Eighth child reference");child=(int)(delta/492);break;}if(child<0)continue;
    int childAt=child*492,childKind=I(fleets,childAt);if((childKind==3||childKind==4)&&I(fleets,childAt+472)!=1)continue;
    if(childKind!=6&&childKind!=7)continue;
    Require(childKind==6&&(child==145||child==149||child==153)&&I(runtime,task)==2,"Only observed CC0 stored helicopter support from task2");
    var activated=PracticeAircraftTransitions.ApplyOffscreen(PracticeAircraftTables.Load(programs),PracticeUnitCatalog.Load(programs),ships,fleets,orders,child,2,91,waypoint,0);
    activated.CopyShipPool().CopyTo(ships,0);activated.CopyFleetPool().CopyTo(fleets,0);activated.CopyPrimaryOrders().CopyTo(orders,0);waypoint=activated.SelectedWaypoint;ui+=activated.Invalidations;
    Push(fleets,runtime,child,7,ref waypoint,ref ui);Put(fleets,childAt+472,9);
    int parent=W(fleets,childAt+8);Require(parent>=0&&parent<1500,"Eighth associated unit");int home=W(ships,parent*268+12);Require(home==actor,"Eighth support home matches calling actor");
    int x=W(fleets,home*492+12)/10*10,y=W(fleets,home*492+14)/10*10;int[,] points={{x-40,y+40},{x-40,y-40},{x+40,y-40},{x+40,y+40},{x,y}};
    for(int n=0;n<5;n++){Word(fleets,childAt+40+n*2,ClampEighth(points[n,0]));Word(fleets,childAt+50+n*2,ClampEighth(points[n,1]));}Put(runtime,child*312+200,2);
   }
  }
  static int ClampEighth(int v){return v<0?0:v>=640?630:v;}
  static void EighthQueuedIntent(byte[] fleets,byte[] runtime,int actor)
  {
   int at=actor*492,task=actor*312;if(W(fleets,at+40)==-1||I(runtime,task+304)!=0||I(fleets,at+476)==2)return;
   Require(I(runtime,task)==2&&I(runtime,task+308)==-2,"Only retained random-destination task2/-2 queue update atCC0");
   //41DA70's -2 sentinel returns BEFORE any RNG draw;41D9B0 sets goal2.
   Put(runtime,task+200,2);int count=0;while(count<5&&W(fleets,at+40+count*2)!=-1)count++;Require(count>0,"Eighth nonempty point count");
   Word(fleets,at+40+(count-1)*2,I(runtime,task+8));Word(fleets,at+50+(count-1)*2,I(runtime,task+12));
  }
 }
}
