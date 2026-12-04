using System;
using System.IO;
using System.Collections.Generic;
namespace FleetLab
{
 internal static class PracticeScenarioComparedChecks
 {
  static void Need(bool value,string message){if(!value)throw new InvalidDataException(message);}
  static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
  static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
  static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}}
  internal static void Run(Action<string,Action> check,string assets)
  {
   string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
   byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
   var starts=new List<PracticeScenarioCallerState>();var ends=new List<PracticeScenarioCallerState>();
   check("Bounded compared runner matches all11952 independent whole pools and660 caller headers through165 across the same four controlled histories",delegate{
    int rowIndex=0,clockIndex=0,count=0;
    foreach(uint seed in PracticeScenarioResources.Seeds){
     var start=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,seed).WithStartupRate());starts.Add(start);
     var end=start.AdvanceComparedTo(165);ends.Add(end);
     foreach(var record in end.History){
      var world=record.World;string[] row=PracticeScenarioComparedGoldens.Rows[rowIndex++].Split(',');string[] ids=row[2].Split('|');
      Need(row[0]==seed.ToString()&&row[1]==world.Visit.ToString()&&ids.Length==18,"Independent complete-pool case identity");
      for(int p=0;p<18;p++){string[] expected=PracticeScenarioComparedGoldens.Catalog[int.Parse(ids[p])].Split(',');string name=PracticeScenarioCycleGoldens.Pools[p];byte[] bytes=world.CopyRegion(name);Need(expected[0]==name&&expected[1]==bytes.Length.ToString()&&expected[2]==Hash(bytes),"Native whole pool "+seed+"/"+world.Visit+"/"+name);count++;}
      if(world.Visit>0){string line=seed+","+world.Visit+","+record.Sample+","+record.Body.PreviousMilliseconds+","+record.Body.CurrentMilliseconds+","+record.Body.GameMilliseconds+","+record.Body.DeltaMilliseconds+","+record.Completed.PreviousMilliseconds+","+record.Completed.CurrentMilliseconds+","+record.Completed.GameMilliseconds+","+record.Completed.DeltaMilliseconds+",1,1,1";Need(line==PracticeScenarioComparedGoldens.Clocks[clockIndex++],"Native caller clock order");}
     }
    }Need(rowIndex==664&&clockIndex==660&&count==11952,"Four histories, not11952 gameplay scenarios");
   });
   check("C80 producer pools and178 prepared-member2to0 transitions match before the timed consumer without inventing178 shots",delegate{
    Need(ends.Count==4,"Compared histories available");int pools=0,members=0;
    for(int n=0;n<4;n++){
     var end=ends[n];var old=end.History[159].World;var decision=PracticeScenarioOwnerEngine.Sixth(end.WorldState.Startup,old);byte[] shared=old.CopyRegion("Shared");decision.Runtime.CopyTo(shared,0);
     foreach(string name in new[]{"Fleets","Ships","Runtime","Shared","Candidates","PrimaryOrders"}){
      byte[] bytes=name=="Fleets"?decision.Fleets:name=="Ships"?decision.Ships:name=="Runtime"?decision.Runtime:name=="Shared"?shared:name=="Candidates"?decision.Candidates:decision.Orders;
      string[] row=PracticeScenarioComparedGoldens.Producers[pools++].Split(',');Need(row[0]==end.Seed.ToString()&&row[1]=="C80"&&row[2]==name&&row[3]==bytes.Length.ToString()&&row[4]==Hash(bytes),"Independent pre-consumer pool");
     }
     byte[] before=old.CopyRegion("Runtime"),after=end.History[160].World.CopyRegion("Runtime"),later=end.Current.World.CopyRegion("Runtime");
     for(int actor=0;actor<250;actor++)for(int m=0;m<6;m++){
      int at=actor*312+212+m*4,a=I(before,at),b=I(after,at);if(a!=b){Need(a==2&&b==0,"Only ready-to-request transition");members++;}
      Need(b==I(later,at),"No new member transition in five unaligned firing-window cores");
     }
    }Need(pools==24&&members==178,"Independent producer/member totals");
    var seed0=ends[0].History[160].World;Need(seed0.FlightFrame.Created==1&&seed0.FlightFrame.ActiveTimed==1&&seed0.Random==1021056916,"Seed0 C80 launch state");byte[] timed=seed0.CopyRegion("Timed");bool found=false;for(int slot=0;slot<80;slot++)if(I(timed,slot*268)==18&&BitConverter.ToInt16(timed,slot*268+16)==328)found=true;Need(found,"Separately supported source328 weapon18 object");
   });
   check("Controlled firing timer equality164 does not launch while165 consumes one round and uses actual-now plus4000",delegate{
    Need(ends.Count==4,"Compared histories available");var end=ends[3];var equal=end.History[164].World;var later=end.History[165].World;
    Need(equal.Clock==819906&&I(equal.CopyRegion("PrimaryOrders"),323*52+4)==819906&&equal.FlightFrame.Created==0&&equal.FlightFrame.RemainingCells==10&&equal.FlightFrame.ActiveTimed==1&&BitConverter.ToInt16(equal.CopyRegion("Ships"),323*268+232)==29&&equal.Random==3028958908,"No shot at exact timer equality");
    Need(later.Clock==819946&&later.FlightFrame.Created==1&&later.FlightFrame.RemainingCells==9&&later.FlightFrame.ActiveTimed==2&&BitConverter.ToInt16(later.CopyRegion("Ships"),323*268+232)==28&&I(later.CopyRegion("PrimaryOrders"),323*52+4)==823946&&later.Random==1466290831,"Strictly later timer boundary");
    Need(later.FlightFrame.Expired==0&&later.FlightFrame.Effects==0&&BitConverter.ToUInt32(later.CopyRegion("Timed"),24)==827906,"First projectile remains unexpired; no invented effects");
   });
   check("Whole and12-chunk compared execution retain the same histories with immutable earlier records and applied-profile reset",delegate{
    Need(ends.Count==4,"Compared histories available");int observations=0;
    for(int n=0;n<4;n++){
     var split=starts[n];PracticeScenarioCallerState at128=null;
     foreach(int stop in new[]{31,32,63,64,95,96,127,128,159,160,164,165}){split=split.AdvanceComparedTo(stop);if(stop==128)at128=split;}
     Need(split.History.Count==166&&at128.History.Count==129&&starts[n].History.Count==1,"Independent immutable history lengths");
     for(int visit=0;visit<=165;visit++){
      if(visit<=128)Need(Object.ReferenceEquals(at128.History[visit],split.History[visit]),"Earlier records retain identity");
      foreach(string name in PracticeScenarioCycleGoldens.Pools){Need(Hash(split.History[visit].World.CopyRegion(name))==Hash(ends[n].History[visit].World.CopyRegion(name)),"Partitioned execution differs");observations++;}
     }
     var reset=split.Reset();Need(reset.Current.World.Visit==0&&reset.History.Count==1&&reset.WorldState.TimingScale==1000&&reset.Seed==split.Seed,"Reset retains applied profile only");
    }Need(observations==11952,"Same native observations checked twice; not twice as many scenarios");
   });
   check("Compared-run bounds reject zero profile backwards beyond165 and repeated endpoints while legacy95 and phase-specific factories keep their fences",delegate{
    Need(ends.Count==4,"Compared histories available");var start=starts[3];var end=ends[3];
    Need(!end.CanAdvanceCompared&&Reject(delegate{end.AdvanceCompared();})&&Reject(delegate{end.AdvanceComparedTo(166);})&&Reject(delegate{end.AdvanceComparedTo(164);}),"Finite compared endpoint");
    Need(Reject(delegate{start.AdvanceTo(96);})&&Reject(delegate{start.CompleteSixthDecision();})&&Reject(delegate{start.AdvanceFiringWindow();})&&Reject(delegate{end.AdvanceFifthCycle();})&&Reject(delegate{end.CompleteSixthDecision();}),"Older and phase-specific endpoints retained");
    var zero=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,0));Need(!zero.CanAdvanceCompared&&Reject(delegate{zero.AdvanceCompared();})&&Reject(delegate{zero.AdvanceComparedTo(1);}),"Zero-profile runner unavailable");
    Need(end.Current.World.Phase==0x13579c85&&end.Current.World.Cursor==68&&end.Current.World.Cycles==5,"Exact compared final source phase");
   });
  }
 }
}
