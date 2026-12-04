using System;
using System.IO;
using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeScenarioFourthChecks
    {
        static void Need(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}catch(ArgumentException){return true;}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
            var starts=new List<PracticeScenarioCallerState>();var ends=new List<PracticeScenarioCallerState>();int final=0,producer=0;
            check("Fourth aligned startup-rate core matches72 final24 producer pools and all four original caller profiles",delegate
            {
                int profile=0;
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var old=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,seed).WithStartupRate()).AdvanceTo(95);starts.Add(old);
                    var decision=PracticeScenarioOwnerEngine.Fourth(old.WorldState.Startup,old.Current.World);byte[] shared=old.Current.World.CopyRegion("Shared");decision.Runtime.CopyTo(shared,0);
                    foreach(string name in new[]{"Fleets","Ships","Runtime","Shared","Candidates","PrimaryOrders"})
                    {
                        byte[] bytes=name=="Fleets"?decision.Fleets:name=="Ships"?decision.Ships:name=="Runtime"?decision.Runtime:name=="Shared"?shared:name=="Candidates"?decision.Candidates:decision.Orders;
                        string[] expected=PracticeScenarioFourthGoldens.Producer[producer++].Split(',');
                        Need(expected[0]==seed.ToString()&&expected[1]==name&&expected[2]==bytes.Length.ToString()&&expected[3]==Hash(bytes),"Independent C40 preconsumer "+seed+"/"+name);
                    }
                    var next=old.CompleteFourthDecision();ends.Add(next);var world=next.Current.World;string[] row=PracticeScenarioFourthGoldens.Profiles[profile].Split(',');
                    Need(row[0]==seed.ToString()&&row[1]==world.Clock.ToString()&&row[2]==world.Phase.ToString()&&row[3]==world.Cursor.ToString()&&row[4]==world.Cycles.ToString()&&row[5]==world.Random.ToString(),"Native C40 identity/clock/scheduler/RNG");
                    foreach(string name in PracticeScenarioCycleGoldens.Pools)
                    {
                        byte[] bytes=world.CopyRegion(name);string[] expected=PracticeScenarioFourthGoldens.Final[final++].Split(',');
                        Need(expected[0]==seed.ToString()&&expected[1]=="96"&&expected[2]==name&&expected[3]==bytes.Length.ToString()&&expected[4]==Hash(bytes),"Independent C40 whole pool "+name);
                    }
                    string[] clocks=PracticeScenarioFourthGoldens.Clocks[profile++].Split(',');
                    Need(clocks[2]==next.Current.Sample.ToString()&&clocks[3]==next.Current.Body.PreviousMilliseconds.ToString()&&clocks[4]==next.Current.Body.CurrentMilliseconds.ToString()&&clocks[5]==next.Current.Body.GameMilliseconds.ToString()&&clocks[6]==next.Current.Body.DeltaMilliseconds.ToString(),"Native C40 body clock");
                    Need(clocks[7]==next.Current.Completed.PreviousMilliseconds.ToString()&&clocks[8]==next.Current.Completed.CurrentMilliseconds.ToString()&&clocks[9]==next.Current.Completed.GameMilliseconds.ToString()&&clocks[10]==next.Current.Completed.DeltaMilliseconds.ToString(),"Native C40 completion");
                    Need(world.RouteCallbacks.ToString()==row[8]&&world.FlightFrame.RemainingCells.ToString()==row[12]&&world.FlightFrame.ActiveTimed.ToString()==row[13]&&world.FlightFrame.Effects.ToString()==row[14],"Route and queue/timed/effect descriptors");
                }
                Need(final==72&&producer==24&&profile==4,"All four controlled C40 cases");
            });
            check("Fourth AI renews all178 recorded state-zero member waits and preserves the pending shot and shared random order",delegate
            {
                Need(ends.Count==4,"Compared starts");int count=0,total=0;
                foreach(string line in PracticeScenarioFourthGoldens.Members)
                {
                    string[] v=line.Split(',');int n=Array.IndexOf(PracticeScenarioResources.Seeds,uint.Parse(v[0])),actor=int.Parse(v[1]),member=int.Parse(v[2]);
                    byte[] before=starts[n].Current.World.CopyRegion("Runtime"),after=ends[n].Current.World.CopyRegion("Runtime");int at=actor*312;
                    Need(I(before,at+212+member*4)==int.Parse(v[3])&&I(after,at+212+member*4)==int.Parse(v[4])&&v[3]=="0"&&v[4]=="1","Observed0->1 renewal");
                    Need(I(before,at+236+member*4)==int.Parse(v[5])&&I(after,at+236+member*4)==int.Parse(v[6]),"Original wait deadline fields");
                    Need(BitConverter.ToUInt32(before,at+260+member*4).ToString("X8")==v[7]&&BitConverter.ToUInt32(after,at+260+member*4).ToString("X8")==v[8],"Original target fields");count++;
                }
                for(int n=0;n<4;n++)
                {
                    var old=starts[n].Current.World;var current=ends[n].Current.World;byte[] before=old.CopyRegion("Runtime"),after=current.CopyRegion("Runtime");int changes=0;uint rng=old.Random;int draws=0;
                    for(int actor=0;actor<250;actor++)for(int m=0;m<6;m++)if(I(before,actor*312+212+m*4)!=I(after,actor*312+212+m*4))changes++;
                    while(rng!=current.Random&&draws<100){rng=unchecked(rng*214013+2531011);draws++;}
                    Need(changes==int.Parse(PracticeScenarioFourthGoldens.Profiles[n].Split(',')[7])&&draws==7,"Recorded member counts and seven LCG advances");total+=changes;
                    Need(current.FlightFrame.Expired==0&&current.FlightFrame.Created==0&&current.FlightFrame.Effects==0,"No invented impact/launch/media");
                    Need(current.LastTargetFleet==(n==3?60:-1)&&current.LaunchSignalWord==(n==3?1:0),"Retained launch globals across aligned AI");
                }
                Need(count==178&&total==178,"178member renewals, not178gameplay scenarios");
                var positive=ends[3].Current.World;Need(positive.FlightFrame.RemainingCells==9&&positive.FlightFrame.ActiveTimed==1&&BitConverter.ToUInt32(positive.CopyRegion("Timed"),24)==827906&&I(positive.CopyRegion("PrimaryOrders"),323*52+4)==819906,"Positive source shot and next firing timer still pending");
            });
            check("Fourth AI retains every earlier complete buffer and immutable clock history while copied reset discards the extra core",delegate
            {
                Need(ends.Count==4,"Compared starts");int index=0,pools=0;
                for(int n=0;n<4;n++)
                {
                    var old=starts[n];var next=ends[n];Need(old.History.Count==96&&next.History.Count==97&&old.Current.World.Visit==95,"Separate immutable extension");
                    for(int visit=0;visit<96;visit++)
                    {
                        string[] row=PracticeScenarioStartupRateGoldens.Pools[index++].Split(',');string[] ids=row[2].Split('|');
                        Need(Object.ReferenceEquals(old.History[visit],next.History[visit]),"Earlier caller record retained");
                        for(int p=0;p<18;p++)
                        {
                            string[] expected=PracticeScenarioStartupRateGoldens.Catalog[int.Parse(ids[p])].Split(',');byte[] bytes=next.History[visit].World.CopyRegion(PracticeScenarioCycleGoldens.Pools[p]);Need(Hash(bytes)==expected[2],"Unchanged whole prior pool");pools++;
                        }
                    }
                    Need(next.Current.Before==old.Current.Completed&&next.Current.Body.DeltaMilliseconds==40&&next.Current.Completed.DeltaMilliseconds==40,"Prior source completion carries40");
                    var reset=next.Reset();Need(reset.Current.World.Visit==0&&reset.WorldState.TimingScale==1000&&reset.History.Count==1,"Reset applied profile after C40");
                    Need(reset.AdvanceTo(95).CompleteFourthDecision().Current.World.Random==next.Current.World.Random,"Deterministic copied rerun");
                }
                Need(pools==6912&&index==384,"All earlier four96corehistories preserved");
            });
            check("Fourth AI factories require startup1000 and one precise C3F boundary while all earlier phase limits remain intact",delegate
            {
                Need(ends.Count==4,"Compared starts");var start=starts[3];var end=ends[3];
                // A separately constructed zero-scale world, not a flag edit.
                var zero=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,143514006)).AdvanceTo(95);
                Need(!zero.CanCompleteFourthDecision&&!zero.CanAdvance&&Reject(delegate{zero.CompleteFourthDecision();}),"Zero-scale C40 remains unsupported");
                Need(Reject(delegate{PracticeScenarioOwnerEngine.Fourth(zero.WorldState.Startup,zero.Current.World);}),"Owner factory also rejects wrong rate profile");
                Need(Reject(delegate{PracticeScenarioFlightFrame.ApplyAfterFourthAI(programs,zero.Current.World,zero.Current.World.CopyRegion("Fleets"),zero.Current.World.CopyRegion("Ships"),zero.Current.World.Clock+40,0x13579c40,zero.Current.World.Random,zero.Current.World.CopyRegion("PrimaryOrders"));}),"Flight factory also rejects wrong rate profile");
                Need(!end.CanCompleteFourthDecision&&!end.CanAdvance&&Reject(delegate{end.CompleteFourthDecision();})&&Reject(delegate{end.Advance();}),"Exactly one new core");
                Need(Reject(delegate{start.AdvanceTo(96);})&&Reject(delegate{start.Reset().CompleteFourthDecision();})&&Reject(delegate{PracticeScenarioOwnerEngine.Third(start.WorldState.Startup,start.Current.World);}),"Existing95/thirdAI/input boundaries unchanged");
            });
        }
    }
}
