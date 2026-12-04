using System;
using System.IO;
using System.Collections.Generic;

namespace FleetLab
{
    internal static class PracticeScenarioThirdCycleChecks
    {
        static void Need(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static bool Reject(Action action)
        {
            try{action();return false;}
            catch(InvalidOperationException){return true;}
            catch(ArgumentException){return true;}
            catch(NotSupportedException){return true;}
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
            var starts=new List<PracticeScenarioCycleState>();var ends=new List<PracticeScenarioCycleState>();
            check("Continuing scenario volley matches2232 complete original buffers and all124 clock scheduler random and queue-effect observations",delegate
            {
                int index=0,buffers=0;
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var state=PracticeScenarioCycleState.Create(programs,map,presets,seed).AdvanceTo(31).CompleteNextDecision().AdvanceFollowingTo(63).CompleteRequests();starts.Add(state);
                    for(int visit=65;visit<96;visit++)
                    {
                        state=state.AdvanceThirdCycle();var record=state.Current;string[] row=PracticeScenarioThirdCycleGoldens.Frames[index++].Split(',');
                        Need(row[0]==seed.ToString()&&row[1]==visit.ToString()&&row[2]==record.Clock.ToString()&&row[3]==record.Phase.ToString()&&row[4]==record.Cursor.ToString()&&row[5]==record.Cycles.ToString()&&row[6]==record.Random.ToString(),"Independent original frame "+seed+"/"+visit);
                        var flight=record.FlightFrame;
                        Need(row[7]==(flight.ImpactRandomCalls+flight.MediaRandomCalls).ToString()&&row[8]==flight.RemainingCells.ToString()&&row[9]==flight.ActiveTimed.ToString()&&row[10]==flight.Effects.ToString(),"Independent RNG/queue/timed/effect counters");
                        string[] hashes=row[16].Split('|');Need(hashes.Length==18,"All18world pools");
                        for(int pool=0;pool<18;pool++)
                        {
                            string[] expected=PracticeScenarioThirdCycleGoldens.Catalog[int.Parse(hashes[pool])].Split(',');
                            byte[] bytes=record.CopyRegion(PracticeScenarioCycleGoldens.Pools[pool]);
                            Need(expected[0]==PracticeScenarioCycleGoldens.Pools[pool]&&bytes.Length==int.Parse(expected[1])&&Hash(bytes)==expected[2],"Original2328R2 "+seed+"/"+visit+"/"+expected[0]);buffers++;
                        }
                    }
                    Need(state.History.Count==96&&state.Current.Visit==95&&state.Current.Cursor==12&&state.Current.Cycles==3&&!state.CanAdvanceThirdCycle,"Third partial wrap before fourth aligned AI");ends.Add(state);
                }
                Need(index==124&&buffers==2232,"Four31corehistories;2232buffers, not2232gameplay scenarios");
            });
            check("Captured scenario volley distinguishes ten impacts nine continuing launches scatter and visual lifetime",delegate
            {
                Need(ends.Count==4,"Compared histories");int expired=0,created=0,draws=0,scatters=0;
                for(int n=0;n<4;n++)for(int visit=65;visit<96;visit++)
                {
                    var record=ends[n].History[visit];var f=record.FlightFrame;expired+=f.Expired;created+=f.Created;draws+=f.ImpactRandomCalls+f.MediaRandomCalls;
                    if(f.Outcome==PracticeImpactOutcome.ScatteredMiss){scatters++;Need(n==3&&visit==66&&f.Victim==144&&f.ScatterAttempts==2&&f.ImpactRandomCalls==6&&f.MediaRandomCalls==1,"Exact compared map-object scatter");}
                    Need(f.LastTarget==(n==3?60:-1)&&f.LaunchSignal==(n==3?1:0),"Unchanged captured launch scalars through future cores");
                    if(n<3)Need(f.Expired==0&&f.Created==0&&f.Effects==0&&record.Random==starts[n].Current.Random,"No invented projectiles or effects in empty starts");
                }
                Need(expired==10&&created==9&&draws==24&&scatters==1,"Ten expiry callbacks/9additionalshots/24shared draws/one scatter");
                var stop=ends[3].History[74];Need(stop.FlightFrame.ActiveTimed==0&&stop.FlightFrame.RemainingCells==0,"Last queued shot expires by74");
                byte[] t=stop.CopyRegion("Timed");Need(I(t,0)==0&&W(t,8)==289&&W(t,10)==294,"Negative source quotient writes retired coordinates");
                Need(ends[3].Current.FlightFrame.Effects==2&&W(ends[3].Current.CopyRegion("Ships"),323*268+232)==20,"Visuals age independently; stock29to20 in continuation");
                Need(W(ends[3].Current.CopyRegion("Ships"),144*268+16)==2,"Compared map object retainsHP2; no invented damage");
            });
            check("Exact map25 defense continuation preserves ordinary guards and refuses an unverified damage result",delegate
            {
                Need(ends.Count==4,"Compared histories");var r=ends[3].History[65];
                byte[] timed=r.CopyRegion("Timed"),ships=r.CopyRegion("Ships"),fleets=r.CopyRegion("Fleets"),effects=r.CopyRegion("Effects"),players=r.CopyRegion("Participants");
                byte[] visuals=File.ReadAllBytes(Path.Combine(programs,"ClassicVisuals.seqbin"));var tables=PracticeDefenseTables.Load(programs);var units=PracticeUnitCatalog.Load(programs);
                string unchanged=Hash(ships);
                Need(Reject(delegate{PracticeImpact.Resolve(tables,units,visuals,timed,ships,fleets,effects,players,0,r.Random);}),"Default type1..4 boundary still rejects map25");
                Need(Reject(delegate{PracticeImpact.ResolveWithScenarioMapDefense(tables,units,visuals,timed,ships,fleets,effects,players,0,r.Random,815987);}),"Exact source clock required");
                var result=PracticeImpact.ResolveWithScenarioMapDefense(tables,units,visuals,timed,ships,fleets,effects,players,0,r.Random,815986);
                Need(result.Outcome==PracticeImpactOutcome.ScatteredMiss&&result.VictimShip==144&&result.RandomCalls==6&&result.ScatterAttempts==2,"Recovered defense and scatter determine actual outcome");
                uint hitSeed=0;bool found=false;
                for(uint candidate=0;candidate<1000;candidate++)if(PracticeDefense.Resolve(tables,timed,ships,fleets,0,144,candidate).Outcome==PracticeDefenseOutcome.ProceedToDamage){hitSeed=candidate;found=true;break;}
                Need(found,"Find one damage-admitting guard fixture");uint seed=hitSeed;
                Need(Reject(delegate{PracticeImpact.ResolveWithScenarioMapDefense(tables,units,visuals,timed,ships,fleets,effects,players,0,seed,815986);}),"New map25 damage path remains explicitly unsupported");
                Need(Hash(ships)==unchanged,"Rejected and inspected paths leave source arrays unchanged");
            });
            check("Continuing volley retains all earlier immutable history and reset discards later applied state",delegate
            {
                Need(ends.Count==4,"Compared histories");var old=starts[3];var state=ends[3];
                foreach(string name in PracticeScenarioCycleGoldens.Pools)
                {
                    Need(Hash(old.Current.CopyRegion(name))==Hash(state.History[64].CopyRegion(name)),"C20 retained "+name);
                    byte[] exported=state.Current.CopyRegion(name);string hash=Hash(exported);exported[0]^=255;
                    Need(Hash(state.Current.CopyRegion(name))==hash,"Final region export isolated "+name);
                }
                byte[] effect=state.Current.FlightFrame.CopyRegion("Effects");string original=Hash(effect);effect[0]^=255;
                Need(Hash(state.Current.FlightFrame.CopyRegion("Effects"))==original,"Frame inspection export isolated");
                Need(old.History.Count==65&&old.CanAdvanceThirdCycle&&state.Current.SelectedFleet==91&&state.Current.SelectedUnit==175,"Earlier state and original selection preserved");
                var reset=state.Reset();Need(reset.Seed==143514006&&reset.Current.Visit==0&&reset.History.Count==1&&!reset.CanAdvanceThirdCycle,"Reset retains loaded start");
            });
            check("Scenario continuation requires the explicit40ms frame input and cannot cross compared AI boundaries",delegate
            {
                Need(ends.Count==4,"Compared histories");var before=starts[0];var done=ends[0];var r=before.Current;
                Need(Reject(delegate{before.Reset().AdvanceThirdCycle();})&&Reject(delegate{done.AdvanceThirdCycle();})&&Reject(delegate{before.AdvanceThirdTo(96);})&&Reject(delegate{done.CompleteRequests();})&&Reject(delegate{done.AdvanceFollowingCycle();}),"Finite separate continuation and fourth-AI stop");
                Need(PracticeScenarioFlightFrame.PriorDelta==40,"Recorded supplied prior-frame duration");
                Need(Reject(delegate{PracticeScenarioFlightFrame.Apply(programs,r,r.CopyRegion("Fleets"),r.CopyRegion("Ships"),r.Clock+41,r.Phase+1);})&&Reject(delegate{PracticeScenarioFlightFrame.Apply(programs,r,r.CopyRegion("Fleets"),r.CopyRegion("Ships"),r.Clock+40,r.Phase+2);}),"Wrong clock or phase rejected before progression");
                Need(done.Current.Phase==0x13579c3f&&done.Current.FlightFrame.Describe().Contains("Supplied prior-frame duration40ms")&&done.Current.FlightFrame.Describe().Contains("timing scale0"),"Inspection makes timing profile explicit");
            });
        }
    }
}
