using System;using System.IO;using System.Collections.Generic;
namespace FleetLab
{
 // RIP B9A8...6A569 whole41D640: two finite owner visits.
 // Factories construct the admitted context; callers cannot relax first-visit guards.
 // Four BSSB205 histories only; no member-state2 firing or natural frame caller.
 internal sealed partial class PracticeScenarioOwnerEngine
 {
  enum OwnerStage { First, SecondAligned, ThirdAligned, FourthAligned, FifthAligned, SixthAligned, SeventhAligned, EighthAligned, NinthAligned, TenthAligned, EleventhAligned, TwelfthAligned, ThirteenthAligned, FourteenthAligned, FifteenthAligned, SixteenthAligned, SeventeenthAligned, EighteenthAligned, NineteenthAligned }
  internal readonly byte[] Ships,Fleets,Runtime,Orders,Candidates;
  internal readonly uint Random;internal readonly int Waypoint,RouteUi,MemberVisits,GoalEmissions,ServiceDestinations;internal int RequestAttempts;
  PracticeScenarioOwnerEngine(byte[] s,byte[] f,byte[] r,byte[] o,byte[] c,uint rng,int w,int ui,int m,int e,int d)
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
 static void PopContact(byte[] f,byte[] r,int actor){int task=actor*312;Array.Copy(r,task+20,r,task,180);Array.Clear(r,task+180,20);Word(f,actor*492+40,-1);Put(r,task+308,-1);Put(r,task+200,0);Put(r,task+16,1);}
 static List<int> Contacts(byte[] f,int actor,int owner,byte[] candidates){var list=new List<int>();int at=actor*492;for(int n=249;n>=0;n--){int p=n*492,k=I(f,p);if(W(f,p+6)==owner||k==0||k>=6&&k<=8)continue;int distance=Math.Max(Math.Abs(W(f,at+12)-W(f,p+12)),Math.Abs(W(f,at+14)-W(f,p+14)));if(distance>f[at+466])continue;
  //41BF21..6C leavesCL=1 for an active nonstored target, even when the kind lookup does not match.
  list.Add(n);if(k==2)n-=3;}for(int n=0;n<list.Count;n++)Put(candidates,176+n*4,list[n]);Put(candidates,176+list.Count*4,-1);return list;}
 static void Dispatch(byte[] ships,byte[] fleets,byte[] runtime,byte[] candidates,byte[] policy,int actor,OwnerStage stage,ref int waypoint,ref int ui,byte[] orders,string programs){int at=actor*492,task=actor*312;if(stage==OwnerStage.First)Require(I(runtime,task)==0&&I(runtime,task+200)==0,"Initial first-owner task and goal only");Require(I(runtime,task+200)>=0&&I(runtime,task+200)<=4&&(W(fleets,at+40)==-1||(stage==OwnerStage.EighthAligned||stage==OwnerStage.NinthAligned||stage==OwnerStage.TenthAligned||stage==OwnerStage.EleventhAligned||stage==OwnerStage.TwelfthAligned||stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned))&&fleets[at+482]==255,"Compared owner dispatcher empty-route profile");int active=0;for(int m=0;m<6;m++){int u=Unit(fleets,actor,m);if(u<0)continue;int k=I(ships,u*268);if(k!=5&&k!=6&&k!=7)continue;for(int link=0;link<4;link++){uint p=BitConverter.ToUInt32(ships,u*268+56+link*4);if(p==0)continue;long off=(long)p-0x4b47a0;Require(off>=0&&off<123000&&off%492==0,"Linkedchildbound");if(I(fleets,(int)off+472)==1)active++;}}Require(active<=1,"No task3 attachment trigger");
  if(fleets[at+480]!=0&&I(runtime,task)!=10){var list=Contacts(fleets,actor,1,candidates);while(list.Count>0){int k=I(fleets,list[0]*492);Require(k>=0&&k<26,"Literal scenario policy cellspan");if(I(policy,k*4)==0)break;list.RemoveAt(0);for(int n=0;n<list.Count;n++)Put(candidates,176+n*4,list[n]);Put(candidates,176+list.Count*4,-1);}if(list.Count>0){if((stage==OwnerStage.EleventhAligned||(stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned)&&actor==80&&I(runtime,task)==11&&W(fleets,91*492+12)==370&&W(fleets,91*492+14)==380)&&I(fleets,at)==11){if(I(runtime,task)!=6)Push(fleets,runtime,actor,5,ref waypoint,ref ui);}else{Require(I(fleets,at)==1,"Reached unsupported contact actor="+actor+" kind="+I(fleets,at)+" task="+I(runtime,task)+" stage="+stage);Push(fleets,runtime,actor,4,ref waypoint,ref ui);}
    //41E120 uses the ACTOR roster at41E174, not each scanned friendly roster. No reached eligible linked child here.
    for(int m=0;m<6;m++){int u=Unit(fleets,actor,m);if(u<0)continue;int k=I(ships,u*268);if(k!=20&&k!=5&&k!=6&&k!=7)continue;for(int n=0;n<4;n++)Require(I(ships,u*268+56+n*4)==0,"Contact air-support activation outside compared owner profile");}
   }}
  if((stage==OwnerStage.EighthAligned||stage==OwnerStage.NinthAligned||stage==OwnerStage.TenthAligned||stage==OwnerStage.EleventhAligned||stage==OwnerStage.TwelfthAligned||stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned))EighthAircraftSupport(programs,ships,fleets,runtime,orders,actor,ref waypoint,ref ui);Require((stage==OwnerStage.EighthAligned||stage==OwnerStage.NinthAligned||stage==OwnerStage.TenthAligned||stage==OwnerStage.EleventhAligned||stage==OwnerStage.TwelfthAligned||stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned)||!(I(fleets,at)==1&&I(runtime,task+200)==4),"No attachment-order continuation");if(I(runtime,task)==4){var again=Contacts(fleets,actor,1,candidates);if(stage==OwnerStage.First)Require(again.Count>0,"No popped contact task in the first-visit profile");else if(again.Count==0)PopContact(fleets,runtime,actor);}if((stage==OwnerStage.EighthAligned||stage==OwnerStage.NinthAligned||stage==OwnerStage.TenthAligned||stage==OwnerStage.EleventhAligned||stage==OwnerStage.TwelfthAligned||stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned))EighthQueuedIntent(fleets,runtime,actor);Require(W(fleets,at+40)==-1||(stage==OwnerStage.EighthAligned||stage==OwnerStage.NinthAligned||stage==OwnerStage.TenthAligned||stage==OwnerStage.EleventhAligned||stage==OwnerStage.TwelfthAligned||stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned),"No existing route in compared dispatcher");
 }

  internal static PracticeScenarioOwnerEngine First(PracticeScenarioStartup startup,PracticeGeneratedReinforcements convoys)
  {
   if(startup==null||convoys==null||convoys.PendingEvents!=0||convoys.Visits!=24)throw new InvalidOperationException("Finish exactly eight convoy boundaries before the first decision.");
   
   byte[] ships=convoys.CopyShipPool(),fleets=convoys.CopyFleetPool(),runtime=convoys.CopyRuntimePool(),orders=startup.CopyRegion("PrimaryOrders");
   byte[] candidates=new byte[1184];for(int n=1168;n<candidates.Length;n++)candidates[n]=0xa7;
   int clock=checked((int)convoys.Clock),waypoint=0;uint random=convoys.RandomState;
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.First,null,null);
  }
  internal static PracticeScenarioOwnerEngine Second(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=31||before.Phase!=0x13579bff||before.Cursor!=4||before.Cycles!=1||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before second aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.SecondAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Third(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=63||before.Phase!=0x13579c1f||before.Cursor!=8||before.Cycles!=2||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before third aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.ThirdAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Fourth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=95||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579c3f||before.Cursor!=12||before.Cycles!=3||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before fourth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.FourthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Fifth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=127||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579c5f||before.Cursor!=16||before.Cycles!=4||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before fifth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.FifthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Sixth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=159||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579c7f||before.Cursor!=20||before.Cycles!=5||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before sixth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.SixthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Seventh(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=191||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579c9f||before.Cursor!=24||before.Cycles!=6||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before seventh aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.SeventhAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Eighth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=223||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579cbf||before.Cursor!=28||before.Cycles!=7||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before eighth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.EighthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Ninth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=255||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579cdf||before.Cursor!=32||before.Cycles!=8||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before ninth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.NinthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Tenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=287||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579cff||before.Cursor!=36||before.Cycles!=9||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before tenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.TenthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Eleventh(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=319||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579d1f||before.Cursor!=40||before.Cycles!=10||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before eleventh aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.EleventhAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Twelfth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=351||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579d3f||before.Cursor!=44||before.Cycles!=11||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before twelfth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.TwelfthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Thirteenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=383||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579d5f||before.Cursor!=48||before.Cycles!=12||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before thirteenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.ThirteenthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Fourteenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=415||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579d7f||before.Cursor!=52||before.Cycles!=13||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before fourteenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.FourteenthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Fifteenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=447||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579d9f||before.Cursor!=56||before.Cycles!=14||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before fifteenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.FifteenthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Sixteenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=479||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579dbf||before.Cursor!=60||before.Cycles!=15||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before sixteenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.SixteenthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Seventeenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=511||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579ddf||before.Cursor!=64||before.Cycles!=16||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before seventeenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.SeventeenthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Eighteenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=543||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579dff||before.Cursor!=68||before.Cycles!=17||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before eighteenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.EighteenthAligned,before.CopyRegion("Terrain"),participants);
  }
  internal static PracticeScenarioOwnerEngine Nineteenth(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
  {
   if(startup==null||before==null||before.Visit!=575||before.FlightFrame==null||before.FlightFrame.TimingScale!=1000||before.Phase!=0x13579e1f||before.Cursor!=72||before.Cycles!=18||before.SelectedFleet!=91||before.SelectedUnit!=175||before.Waypoint!=-1)throw new NotSupportedException("Only compared first-cycle boundary before nineteenth aligned owner pass");
   string programs=startup.Programs;byte[] participants=before.CopyRegion("Participants");
   byte[] ships=before.CopyRegion("Ships"),fleets=before.CopyRegion("Fleets"),runtime=before.CopyRegion("Runtime"),orders=before.CopyRegion("PrimaryOrders"),candidates=before.CopyRegion("Candidates");
   int clock=checked((int)before.Clock+40),waypoint=before.Waypoint;uint random=before.Random;
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,0,0,0,0,91).CopyFleetPool();runtime=PracticePrephaseNavigation.Evaluate(fleets,new PracticeAiSharedBacking(before.CopyRegion("Shared"))).Backing.CopyTaskPool();
   return Run(startup,ships,fleets,runtime,orders,candidates,clock,waypoint,random,OwnerStage.NineteenthAligned,before.CopyRegion("Terrain"),participants);
  }
  static PracticeScenarioOwnerEngine Run(PracticeScenarioStartup startup,byte[] ships,byte[] fleets,byte[] runtime,byte[] orders,byte[] candidates,int clock,int waypoint,uint random,OwnerStage stage,byte[] terrain,byte[] participants)
  {
   string programs=startup.Programs;var scene=startup.Scene;byte[] policy=PracticeScenarioResources.Policy(programs);
   for(int n=0;n<250;n++)Require(fleets[n*492+486]==0&&fleets[n*492+482]==255&&(I(runtime,n*312+304)==0||(stage==OwnerStage.EighthAligned||stage==OwnerStage.NinthAligned||stage==OwnerStage.TenthAligned||stage==OwnerStage.EleventhAligned||stage==OwnerStage.TwelfthAligned||stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned)&&((n==96||n==98||n==100)||(stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned)&&(n==97||n==99||(stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned)&&n==164))&&I(runtime,n*312+304)==1)&&I(fleets,n*492+472)!=5&&I(fleets,n*492+472)!=6,"Naturally idle whole41FCC0 inputs");
   fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,-1,0,0,0,91).CopyFleetPool();var plan=PracticeScenarioPlanner.Apply(programs,scene,ships,fleets,runtime,orders,random,clock,waypoint);ships=plan.Ships;fleets=plan.Fleets;runtime=plan.Runtime;orders=plan.Orders;random=plan.Random;int routeUi=0,members=0,emits=0,service=0,attempts=0;
   foreach(int owner in new[]{-1,1}){if(owner==1)fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(fleets,1,0,0,0,91).CopyFleetPool();for(int actor=0;actor<250;actor++){
    int at=actor*492;if(W(fleets,at+6)!=owner||I(fleets,at)==0)continue;if(owner==1)Dispatch(ships,fleets,runtime,candidates,policy,actor,stage,ref waypoint,ref routeUi,orders,programs);
    //41C750 returns immediately forowner-1;whole41D2B0 still runs.
    var requests=stage==OwnerStage.NineteenthAligned?FleetMemberRequestSink.Scenario205E20(orders,random,0x13579e20):stage==OwnerStage.EighteenthAligned?FleetMemberRequestSink.Scenario205E00(orders,random,0x13579e00):stage==OwnerStage.FifteenthAligned?FleetMemberRequestSink.Scenario205DA0(orders,random,0x13579da0):stage==OwnerStage.SixteenthAligned?FleetMemberRequestSink.Scenario205DC0(orders,random,0x13579dc0):stage==OwnerStage.ThirteenthAligned?FleetMemberRequestSink.Scenario205D60(orders,random,0x13579d60):stage==OwnerStage.TwelfthAligned?FleetMemberRequestSink.Scenario205D40(orders,random,0x13579d40):stage==OwnerStage.TenthAligned?FleetMemberRequestSink.Scenario205D00(orders,random,0x13579d00):stage==OwnerStage.NinthAligned?FleetMemberRequestSink.Scenario205CE0(orders,random,0x13579ce0):stage==OwnerStage.SixthAligned?FleetMemberRequestSink.Scenario205C80(orders,random,0x13579c80):stage==OwnerStage.ThirdAligned?FleetMemberRequestSink.Scenario205(orders,random,0x13579c20):null;var prep=stage==OwnerStage.NineteenthAligned?PracticeFleetMemberPreparation.ScenarioNineteenthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579e20,requests):stage==OwnerStage.EighteenthAligned?PracticeFleetMemberPreparation.ScenarioEighteenthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579e00,requests):stage==OwnerStage.SeventeenthAligned?PracticeFleetMemberPreparation.ScenarioSeventeenthWaitVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579de0):stage==OwnerStage.FourteenthAligned?PracticeFleetMemberPreparation.ScenarioFourteenthWaitVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579d80):stage==OwnerStage.FifteenthAligned?PracticeFleetMemberPreparation.ScenarioFifteenthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579da0,requests):stage==OwnerStage.SixteenthAligned?PracticeFleetMemberPreparation.ScenarioSixteenthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579dc0,requests):stage==OwnerStage.ThirteenthAligned?PracticeFleetMemberPreparation.ScenarioThirteenthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579d60,requests):stage==OwnerStage.EleventhAligned?PracticeFleetMemberPreparation.ScenarioEleventhWaitVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579d20):stage==OwnerStage.TwelfthAligned?PracticeFleetMemberPreparation.ScenarioTwelfthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579d40,requests):stage==OwnerStage.TenthAligned?PracticeFleetMemberPreparation.ScenarioTenthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579d00,requests):stage==OwnerStage.NinthAligned?PracticeFleetMemberPreparation.ScenarioNinthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579ce0,requests):(stage==OwnerStage.EighthAligned||stage==OwnerStage.NinthAligned||stage==OwnerStage.TenthAligned||stage==OwnerStage.EleventhAligned||stage==OwnerStage.TwelfthAligned||stage==OwnerStage.ThirteenthAligned||stage==OwnerStage.FourteenthAligned||stage==OwnerStage.FifteenthAligned||stage==OwnerStage.SixteenthAligned||stage==OwnerStage.SeventeenthAligned||stage==OwnerStage.EighteenthAligned||stage==OwnerStage.NineteenthAligned)?PracticeFleetMemberPreparation.ScenarioEighthWaitVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579cc0):stage==OwnerStage.SeventhAligned?PracticeFleetMemberPreparation.ScenarioSeventhWaitVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579ca0):stage==OwnerStage.SixthAligned?PracticeFleetMemberPreparation.ScenarioSixthRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579c80,requests):stage==OwnerStage.FifthAligned?PracticeFleetMemberPreparation.ScenarioFifthWaitVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579c60):stage==OwnerStage.FourthAligned?PracticeFleetMemberPreparation.ScenarioFourthWaitVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579c40):stage==OwnerStage.ThirdAligned?PracticeFleetMemberPreparation.ScenarioRequestVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579c20,requests):stage==OwnerStage.First?PracticeFleetMemberPreparation.ScenarioFirstVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint):PracticeFleetMemberPreparation.ScenarioContinuedVisit(programs,ships,fleets,Task(runtime,actor),actor,clock,waypoint,owner==-1?0:I(participants,owner*44),0x13579c00);ships=prep.CopyShipPool();fleets=prep.CopyFleetPool();prep.CopyTaskRecord().CopyTo(runtime,actor*312);prep.CopyScratchBytes().CopyTo(candidates,0);byte[] list=prep.CopyRawList();Array.Copy(list,0,candidates,176,(prep.Candidates.Count+1)*4);routeUi+=prep.RouteUiRequests;if(prep.RouteUiRequests>0)waypoint=prep.SelectedWaypoint;members++;if(requests!=null){orders=requests.Orders;random=requests.Random;attempts+=requests.ScenarioAttempts;}
    if(owner==1&&I(fleets,at)==8){var air=PracticeAircraftTransitions.ApplyOffscreen(PracticeAircraftTables.Load(programs),PracticeUnitCatalog.Load(programs),ships,fleets,orders,actor,1,91,waypoint,0);ships=air.CopyShipPool();fleets=air.CopyFleetPool();orders=air.CopyPrimaryOrders();routeUi+=air.Invalidations;waypoint=air.SelectedWaypoint;}
    if(W(fleets,at+40)==-1){int goal=I(runtime,actor*312+200),kind=I(fleets,at);
     if(goal==0){bool push13=(kind==1||kind==9),push2=(kind==3||kind==4||kind==5);if(push13||push2){int newKind=push13&&owner==-1?13:2;Push(fleets,runtime,actor,newKind,ref waypoint,ref routeUi);}}
     else if(goal==1&&I(runtime,actor*312)==4){Require(owner==1,"CPU contact task4 only");var contacts=Contacts(fleets,actor,owner,candidates);Require(contacts.Count>0,"Contact goalselection");int target=contacts[0];Put(runtime,actor*312+308,target);Put(runtime,actor*312+8,W(fleets,target*492+12)/10*10);Put(runtime,actor*312+12,W(fleets,target*492+14)/10*10);fleets[at+485]=3;Put(runtime,actor*312+200,2);}
     else if(stage!=OwnerStage.First&&goal==1&&I(runtime,actor*312)==2){Require(I(runtime,actor*312+308)==-1,"Unassigned random task2 destination only");Require(I(policy,8)!=0,"Mode5 policy4487CC must select the compared random fallback");var choose=new NativeRandom(random);bool accepted=false;int x=0,y=0;
      for(int attempt=0;attempt<4096;attempt++){x=choose.Next()%64*10;y=choose.Next()%64*10;bool blocked=false;for(int f=0;f<250;f++)if(I(fleets,f*492)==2&&W(fleets,f*492+12)==x&&W(fleets,f*492+14)==y){blocked=true;break;}for(int t=0;t<500;t++)if(I(terrain,t*492)==1&&W(terrain,t*492+12)==x&&W(terrain,t*492+14)==y){blocked=true;break;}if(!blocked){accepted=true;break;}}
      Require(accepted,"Bounded original random-destination retry limit");Put(runtime,actor*312+8,x);Put(runtime,actor*312+12,y);random=choose.State;Put(runtime,actor*312+308,-2);Put(runtime,actor*312+200,2);fleets[at+485]=2;}
     else if(goal==1){Require(I(runtime,actor*312)==11,"Other admitted goal1 is service11");var dest=PracticeServiceDestination.EvaluateScenario(ships,fleets,Back(runtime),actor,owner);fleets=dest.CopyFleetPool();runtime=dest.Backing.CopyTaskPool();Put(runtime,actor*312+200,2);service++;}
     else if(stage!=OwnerStage.First&&goal==2){var delay=PracticeGoalDelay.Schedule(fleets,Back(runtime),actor,clock,startup.Ai.CopyWeights()[0]);fleets=delay.CopyFleetPool();runtime=delay.Backing.CopyTaskPool();}
     else if(goal==3){var emit=PracticeGoalDelay.EmitWhenDue(fleets,Back(runtime),actor,clock);fleets=emit.CopyFleetPool();runtime=emit.Backing.CopyTaskPool();if(emit.Outcome==PracticeGoalDelayOutcome.WaypointEmitted)emits++;}
     else throw new NotSupportedException("Scenario owner reached unsupported goal "+goal);
    }
    if(I(fleets,at)==2)actor+=3;
   }}

   var result=new PracticeScenarioOwnerEngine(ships,fleets,runtime,orders,candidates,random,waypoint,routeUi,members,emits,service);result.RequestAttempts=attempts;return result;
  }
 }
}
