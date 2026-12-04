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
  internal static PracticeScenarioDecision Apply(PracticeScenarioStartup startup,PracticeGeneratedReinforcements convoys)
  {
   var result=PracticeScenarioOwnerEngine.First(startup,convoys);
   return new PracticeScenarioDecision(result.Ships,result.Fleets,result.Runtime,result.Orders,result.Candidates,result.Random,result.Waypoint,result.RouteUi,result.MemberVisits,result.GoalEmissions,result.ServiceDestinations);
  }
 }
}
