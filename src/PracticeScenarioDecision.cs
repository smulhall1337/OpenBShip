using System;using System.IO;using System.Collections.Generic;
namespace FleetLab
{
 // RIP B9A8...6A569 whole41D640, first default raw-owner-control1 visit.
 // Four ordinary205 histories only: no later decision, movement or firing.
 internal sealed class PracticeScenarioDecision
 {
  internal readonly byte[] Ships,Fleets,Runtime,Orders,Candidates;
  internal readonly uint Random;internal readonly int Waypoint,RouteUi,MemberVisits,GoalEmissions,ServiceDestinations;
  PracticeScenarioDecision(byte[] s,byte[] f,byte[] r,byte[] o,byte[] c,uint rng,int w,int ui,int m,int e,int d)
  {Ships=s;Fleets=f;Runtime=r;Orders=o;Candidates=c;Random=rng;Waypoint=w;RouteUi=ui;MemberVisits=m;GoalEmissions=e;ServiceDestinations=d;}
  static void Require(bool value,string text){if(!value)throw new NotSupportedException(text);}
  static int I(byte[] b,int n){return BitConverter.ToInt32(b,n);}static int W(byte[] b,int n){return BitConverter.ToInt16(b,n);}
  static void Put(byte[] b,int n,int v){BitConverter.GetBytes(v).CopyTo(b,n);}static void Word(byte[] b,int n,int v){BitConverter.GetBytes((short)v).CopyTo(b,n);}
  static byte[] Task(byte[] b,int slot){var t=new byte[312];Array.Copy(b,slot*312,t,0,312);return t;}
  // The first-visit leaf calls read/write records only. The extra tail is an
  // adapter for that API, never a recovered movement allocation or source tail.
  static PracticeAiSharedBacking Back(byte[] b){var x=new byte[78560];b.CopyTo(x,0);return new PracticeAiSharedBacking(x);}
 static int Unit(byte[] fleets,int actor,int member){uint p=BitConverter.ToUInt32(fleets,actor*492+16+member*4);if(p==0)return -1;long n=(long)p-0x4fc340;Require(n>=0&&n<402000&&n%268==0,"Rosterbound");return (int)(n/268);}
 static void Push(byte[] f,byte[] r,int actor,int kind,ref int waypoint,ref int ui){int task=actor*312;if(I(r,task)!=kind){Array.Copy(r,task,r,task+20,180);Array.Clear(r,task,20);Put(r,task,kind);for(int n=0;n<5;n++)Word(f,actor*492+40+n*2,-1);waypoint=-1;ui++;}Put(r,task+200,1);}
 static List<int> Contacts(byte[] f,int actor,int owner,byte[] candidates){var list=new List<int>();int at=actor*492;for(int n=249;n>=0;n--){int p=n*492,k=I(f,p);if(W(f,p+6)==owner||k==0||k>=6&&k<=8)continue;int distance=Math.Max(Math.Abs(W(f,at+12)-W(f,p+12)),Math.Abs(W(f,at+14)-W(f,p+14)));if(distance>f[at+466])continue;
  //41BF21..6C leavesCL=1 for an active nonstored target, even when the kind lookup does not match.
  list.Add(n);if(k==2)n-=3;}for(int n=0;n<list.Count;n++)Put(candidates,176+n*4,list[n]);Put(candidates,176+list.Count*4,-1);return list;}
 static void FirstOwnerDispatch(byte[] ships,byte[] fleets,byte[] runtime,byte[] candidates,byte[] policy,int actor,ref int waypoint,ref int ui){int at=actor*492,task=actor*312;Require(I(runtime,task)==0&&I(runtime,task+200)==0&&W(fleets,at+40)==-1&&fleets[at+482]==255,"Initial firstowner dispatcher profile");int active=0;for(int m=0;m<6;m++){int u=Unit(fleets,actor,m);if(u<0)continue;int k=I(ships,u*268);if(k!=5&&k!=6&&k!=7)continue;for(int link=0;link<4;link++){uint p=BitConverter.ToUInt32(ships,u*268+56+link*4);if(p==0)continue;long off=(long)p-0x4b47a0;Require(off>=0&&off<123000&&off%492==0,"Linkedchildbound");if(I(fleets,(int)off+472)==1)active++;}}Require(active<=1,"No task3 attachment trigger");
  if(fleets[at+480]!=0){var list=Contacts(fleets,actor,1,candidates);while(list.Count>0){int k=I(fleets,list[0]*492);Require(k>=0&&k<26,"Literal scenario policy cellspan");if(I(policy,k*4)==0)break;list.RemoveAt(0);for(int n=0;n<list.Count;n++)Put(candidates,176+n*4,list[n]);Put(candidates,176+list.Count*4,-1);}if(list.Count>0){Require(I(fleets,at)==1,"Reached admitted contact dispatcher kind1 only");Push(fleets,runtime,actor,4,ref waypoint,ref ui);
    //41E120 uses the ACTOR roster at41E174, not each scanned friendly roster. No reached eligible linked child here.
    for(int m=0;m<6;m++){int u=Unit(fleets,actor,m);if(u<0)continue;int k=I(ships,u*268);if(k!=20&&k!=5&&k!=6&&k!=7)continue;for(int n=0;n<4;n++)Require(I(ships,u*268+56+n*4)==0,"Contact air-support activation outsidefirst-passprofile");}
   }}
  Require(!(I(fleets,at)==1&&I(runtime,task+200)==4),"No attachment-order continuation");if(I(runtime,task)==4){var again=Contacts(fleets,actor,1,candidates);Require(again.Count>0,"No popped contact task inthisprofile");}Require(W(fleets,at+40)==-1,"No waypoint planning ininitialdispatcher");
 }

  internal static PracticeScenarioDecision Apply(PracticeScenarioStartup startup,PracticeGeneratedReinforcements convoys)
  {
   if(startup==null||convoys==null||convoys.PendingEvents!=0||convoys.Visits!=24)throw new InvalidOperationException("Finish exactly eight convoy boundaries before the first decision.");
   string programs=startup.Programs;var scene=startup.Scene;byte[] policy=PracticeScenarioResources.Policy(programs);
   byte[] ships=convoys.CopyShipPool(),fleets=convoys.CopyFleetPool(),runtime=convoys.CopyRuntimePool(),orders=startup.CopyRegion("PrimaryOrders");
   byte[] candidates=new byte[1184];for(int n=1168;n<candidates.Length;n++)candidates[n]=0xa7;
   int clock=checked((int)convoys.Clock),waypoint=0;uint random=convoys.RandomState;
   for(int n=0;n<250;n++)Require(fleets[n*492+486]==0&&fleets[n*492+482]==255&&I(runtime,n*312+304)==0&&I(fleets,n*492+472)!=5&&I(fleets,n*492+472)!=6,"Naturally idle whole41FCC0 inputs");
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,-1,0,0,0,91).CopyFleetPool();var plan=PracticeScenarioPlanner.Apply(programs,scene,ships,fleets,runtime,orders,random,clock,waypoint);ships=plan.Ships;fleets=plan.Fleets;runtime=plan.Runtime;orders=plan.Orders;random=plan.Random;int routeUi=0,members=0,emits=0,service=0;
   foreach(int owner in new[]{-1,1}){if(owner==1)fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,1,0,0,0,91).CopyFleetPool();for(int actor=0;actor<250;actor++){
    int at=actor*492;if(W(fleets,at+6)!=owner||I(fleets,at)==0)continue;if(owner==1)FirstOwnerDispatch(ships,fleets,runtime,candidates,policy,actor,ref waypoint,ref routeUi);
    //41C750 returns immediately forowner-1;whole41D2B0 still runs.
    var prep=PracticeFleetMemberPreparation.ScenarioFirstVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint);ships=prep.CopyShipPool();fleets=prep.CopyFleetPool();prep.CopyTaskRecord().CopyTo(runtime,actor*312);prep.CopyScratchBytes().CopyTo(candidates,0);byte[] list=prep.CopyRawList();Array.Copy(list,0,candidates,176,(prep.Candidates.Count+1)*4);routeUi+=prep.RouteUiRequests;if(prep.RouteUiRequests>0)waypoint=prep.SelectedWaypoint;members++;
    if(owner==1&&I(fleets,at)==8){var air=PracticeAircraftTransitions.ApplyOffscreen(PracticeAircraftTables.Load(programs),PracticeUnitCatalog.Load(programs),ships,fleets,orders,actor,1,91,waypoint,0);ships=air.CopyShipPool();fleets=air.CopyFleetPool();orders=air.CopyPrimaryOrders();routeUi+=air.Invalidations;waypoint=air.SelectedWaypoint;}
    if(W(fleets,at+40)==-1){int goal=I(runtime,actor*312+200),kind=I(fleets,at);
     if(goal==0){bool push13=(kind==1||kind==9),push2=(kind==3||kind==4||kind==5);if(push13||push2){int task=actor*312,newKind=push13&&owner==-1?13:2;if(I(runtime,task)!=newKind){Array.Copy(runtime,task,runtime,task+20,180);Array.Clear(runtime,task,20);Put(runtime,task,newKind);for(int n=0;n<5;n++)Word(fleets,at+40+n*2,-1);waypoint=-1;routeUi++;}Put(runtime,task+200,1);}}
     else if(goal==1&&I(runtime,actor*312)==4){Require(owner==1,"CPU contact task4 only");var contacts=Contacts(fleets,actor,owner,candidates);Require(contacts.Count>0,"Contact goalselection");int target=contacts[0];Put(runtime,actor*312+308,target);Put(runtime,actor*312+8,W(fleets,target*492+12)/10*10);Put(runtime,actor*312+12,W(fleets,target*492+14)/10*10);fleets[at+485]=3;Put(runtime,actor*312+200,2);}
     else if(goal==1){Require(I(runtime,actor*312)==11,"Otherfirst goal1 isservice11");var dest=PracticeServiceDestination.EvaluateScenario(ships,fleets,Back(runtime),actor,owner);fleets=dest.CopyFleetPool();runtime=dest.Backing.CopyTaskPool();Put(runtime,actor*312+200,2);service++;}
     else if(goal==3){var emit=PracticeGoalDelay.EmitWhenDue(fleets,Back(runtime),actor,clock);fleets=emit.CopyFleetPool();runtime=emit.Backing.CopyTaskPool();if(emit.Outcome==PracticeGoalDelayOutcome.WaypointEmitted)emits++;}
     else throw new NotSupportedException("First neutraldriver reachedunmodelled goal"+goal);
    }
    if(I(fleets,at)==2)actor+=3;
   }}

   return new PracticeScenarioDecision(ships,fleets,runtime,orders,candidates,random,waypoint,routeUi,members,emits,service);
  }
 }
}
