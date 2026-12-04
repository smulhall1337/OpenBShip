using System;
using System.IO;
using System.Collections.Generic;
namespace FleetLab
{
 internal static class PracticeScenarioWaitChecks
 {
  static void Need(bool value,string message){if(!value)throw new InvalidDataException(message);}
  static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
  static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
  static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}catch(ArgumentException){return true;}}
  internal static void Run(Action<string,Action> check,string assets)
  {
   string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
   var starts=new List<PracticeScenarioCallerState>();var beforeAI=new List<PracticeScenarioCallerState>();var ends=new List<PracticeScenarioCallerState>();
   check("Fourth-cycle and fifth-AI continuation matches2304 new whole buffers128 caller records24 producer pools and source scheduler/random history",delegate{
    int index=0,producer=0,pools=0;
    foreach(uint seed in PracticeScenarioResources.Seeds){
     var start=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,seed).WithStartupRate()).AdvanceTo(95).CompleteFourthDecision();starts.Add(start);var state=start;
     while(state.CanAdvanceFourthCycle)state=state.AdvanceFourthCycle();beforeAI.Add(state);Need(state.Current.World.Visit==127&&state.CanCompleteFifthDecision,"Precise pre-C60 boundary");
     var old=state.Current.World;var decision=PracticeScenarioOwnerEngine.Fifth(state.WorldState.Startup,old);byte[] shared=old.CopyRegion("Shared");decision.Runtime.CopyTo(shared,0);
     foreach(string name in new[]{"Fleets","Ships","Runtime","Shared","Candidates","PrimaryOrders"}){
      byte[] b=name=="Fleets"?decision.Fleets:name=="Ships"?decision.Ships:name=="Runtime"?decision.Runtime:name=="Shared"?shared:name=="Candidates"?decision.Candidates:decision.Orders;
      string[] row=PracticeScenarioWaitGoldens.Producer[producer++].Split(',');Need(row[0]==seed.ToString()&&row[1]==name&&row[2]==b.Length.ToString()&&row[3]==Hash(b),"Native C60 producer "+seed+"/"+name);
     }
     state=state.CompleteFifthDecision();ends.Add(state);
     for(int visit=97;visit<=128;visit++){
      var record=state.History[visit];var world=record.World;string[] group=PracticeScenarioWaitGoldens.Pools[index].Split(',');string[] ids=group[2].Split('|');Need(group[0]==seed.ToString()&&group[1]==visit.ToString()&&ids.Length==18,"Wholepool case identity");
      for(int p=0;p<18;p++){
       string name=PracticeScenarioCycleGoldens.Pools[p];string[] row=PracticeScenarioWaitGoldens.Catalog[int.Parse(ids[p])].Split(',');byte[] b=world.CopyRegion(name);Need(row[0]==name&&row[1]==b.Length.ToString()&&row[2]==Hash(b),"Native whole pool "+seed+"/"+visit+"/"+name);pools++;
      }
      string[] clocks=PracticeScenarioWaitGoldens.Clocks[index].Split(',');Need(clocks[0]==seed.ToString()&&clocks[1]==visit.ToString(),"Caller case identity");
      Need(clocks[2]==record.Sample.ToString()&&clocks[3]==record.Body.PreviousMilliseconds.ToString()&&clocks[4]==record.Body.CurrentMilliseconds.ToString()&&clocks[5]==record.Body.GameMilliseconds.ToString()&&clocks[6]==record.Body.DeltaMilliseconds.ToString(),"Source BeginFrame clocks");
      Need(clocks[7]==record.Completed.PreviousMilliseconds.ToString()&&clocks[8]==record.Completed.CurrentMilliseconds.ToString()&&clocks[9]==record.Completed.GameMilliseconds.ToString()&&clocks[10]==record.Completed.DeltaMilliseconds.ToString(),"Source CompleteFrame clocks");
      string[] frame=PracticeScenarioWaitGoldens.Frames[index++].Split(',');Need(frame[2]==world.Clock.ToString()&&frame[3]==world.Phase.ToString()&&frame[4]==world.Cursor.ToString()&&frame[5]==world.Cycles.ToString()&&frame[6]==world.Random.ToString(),"Source scalar profile");
      uint rng=state.History[visit-1].World.Random;int draws=0;while(rng!=world.Random&&draws<100){rng=unchecked(rng*214013+2531011);draws++;}Need(draws.ToString()==frame[7]&&world.RouteCallbacks.ToString()==frame[16],"Source shared random draws and route requests");
      Need(world.FlightFrame.RemainingCells.ToString()==frame[8]&&world.FlightFrame.ActiveTimed.ToString()==frame[9]&&world.FlightFrame.Effects.ToString()==frame[10],"Source queue/timed/effect counts");
     }
    }Need(index==128&&pools==2304&&producer==24,"Four32core histories, not2304gameplay scenarios");
   });
   check("Fifth AI makes178 waits ready with82 neutral due resets and96 retained deadlines while preserving targets and the pending projectile",delegate{
    Need(ends.Count==4,"Compared histories");int changes=0,resets=0,retained=0;
    foreach(string line in PracticeScenarioWaitGoldens.Members){
     string[] v=line.Split(',');int n=Array.IndexOf(PracticeScenarioResources.Seeds,uint.Parse(v[0])),actor=int.Parse(v[2]),m=int.Parse(v[3]),at=actor*312;
     byte[] before=beforeAI[n].Current.World.CopyRegion("Runtime"),after=ends[n].Current.World.CopyRegion("Runtime");
     Need(v[1]=="128"&&v[4]=="1"&&v[5]=="2"&&I(before,at+212+m*4)==1&&I(after,at+212+m*4)==2,"Native1->2 transition");
     Need(I(before,at+236+m*4).ToString()==v[6]&&I(after,at+236+m*4).ToString()==v[7],"Original due fields match");
     if(v[6]!=v[7]){Need(BitConverter.ToInt16(ends[n].Current.World.CopyRegion("Fleets"),actor*492+6)==-1&&v[7]=="2","Source neutral-owner due override");resets++;}else retained++;
     Need(BitConverter.ToUInt32(before,at+260+m*4).ToString("X8")==v[8]&&BitConverter.ToUInt32(after,at+260+m*4).ToString("X8")==v[9]&&v[8]==v[9],"Member target retained");changes++;
    }Need(changes==178&&resets==82&&retained==96,"178 ready waits:82 source neutral due overrides,96 retained deadlines");
    foreach(var state in ends){var world=state.Current.World;Need(world.FlightFrame.Created==0&&world.FlightFrame.Expired==0&&world.FlightFrame.Effects==0,"No invented launch/expiry/effect atC60");}
    var positive=ends[3].Current.World;Need(positive.Clock==818466&&positive.Random==3201802801&&positive.FlightFrame.RemainingCells==9&&positive.FlightFrame.ActiveTimed==1,"Positive controlled endpoint");
    Need(I(positive.CopyRegion("PrimaryOrders"),323*52+4)==819906&&BitConverter.ToUInt32(positive.CopyRegion("Timed"),24)==827906&&BitConverter.ToInt16(positive.CopyRegion("Ships"),323*268+232)==29,"Firing and projectile timers remain future");
   });
   check("Additional caller history preserves every prior record by identity and reset discards all later applied cores while retaining the timing profile",delegate{
    Need(ends.Count==4,"Compared histories");for(int n=0;n<4;n++){
     Need(starts[n].History.Count==97&&beforeAI[n].History.Count==128&&ends[n].History.Count==129,"Independent immutable history lengths");
     for(int visit=0;visit<=96;visit++)Need(Object.ReferenceEquals(starts[n].History[visit],ends[n].History[visit]),"Earlier96 records retained");
     Need(ends[n].Current.Before==beforeAI[n].Current.Completed&&ends[n].Current.Body.DeltaMilliseconds==40,"Actual prior completion supplies duration");
     var reset=ends[n].Reset();Need(reset.Current.World.Visit==0&&reset.History.Count==1&&reset.WorldState.TimingScale==1000&&reset.Seed==ends[n].Seed,"Reset retained applied seed/profile only");
    }
   });
   check("Fourth-cycle and fifth-AI factories reject early late zero-profile and repeated boundaries while old95/96 APIs retain their limits",delegate{
    Need(ends.Count==4,"Compared histories");var start=starts[3];var before=beforeAI[3];var end=ends[3];
    Need(Reject(delegate{start.CompleteFifthDecision();})&&Reject(delegate{before.AdvanceFourthCycle();})&&Reject(delegate{end.CompleteFifthDecision();})&&Reject(delegate{end.AdvanceFourthCycle();}),"Precise finite actions only");
    Need(Reject(delegate{start.AdvanceTo(127);})&&Reject(delegate{end.WorldState.AdvanceTo(127);})&&Reject(delegate{end.WorldState.CompleteFourthDecision();}),"Legacy boundaries unchanged");
    Need(Reject(delegate{PracticeScenarioOwnerEngine.Fifth(start.WorldState.Startup,start.Current.World);}),"Direct owner factory checks source phase/cursor/cycle");
    var zero=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,0)).AdvanceTo(95);Need(!zero.CanAdvanceFourthCycle&&!zero.CanCompleteFifthDecision&&Reject(delegate{zero.AdvanceFourthCycle();}),"Zero-scale later continuation remains unavailable");
   });
  }
 }
}
