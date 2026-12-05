using System;using System.IO;
namespace FleetLab
{
    internal static class PracticeScenarioImpactChecks
    {
        static void Need(bool value,string text){if(!value)throw new InvalidDataException(text);}
        static string Hash(byte[] value){return PracticeScenarioResources.Hash(value);}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static bool Reject(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            PracticeScenarioLaterImpactState positive=null,zero=null;int index=0;
            foreach(uint seed in PracticeScenarioResources.Seeds){
                int seedIndex=index++;
                check("Later impact seed"+seed+" matches2070new original pools115headers115scalar records and24producer pools",delegate{
                    var initial=PracticeScenarioLaterImpactState.Load(programs,seed);var end=initial.AdvanceTo(480);
                    if(seed==143514006)positive=end;if(seed==0)zero=end;
                    for(int visit=366;visit<=480;visit++){
                        int rowIndex=seedIndex*115+visit-366;var record=end.Caller.History[visit];var world=record.World;
                        var scalar=PracticeScenarioImpactGoldens.Scalars[rowIndex].Split(',');
                        Need(scalar[0]==seed.ToString()&&scalar[1]==visit.ToString()&&scalar[2]==world.Clock.ToString()&&scalar[3]==world.Phase.ToString()&&scalar[4]==world.Cursor.ToString()&&scalar[5]==world.Cycles.ToString()&&scalar[6]==world.Random.ToString(),"Independent frame scalars "+seed+"/"+visit);
                        var row=PracticeScenarioImpactGoldens.Rows[rowIndex].Split(',');var ids=row[2].Split('|');
                        Need(row[0]==seed.ToString()&&row[1]==visit.ToString()&&ids.Length==18,"Independent impact pool row");
                        for(int n=0;n<18;n++){
                            var golden=PracticeScenarioImpactGoldens.Catalog[int.Parse(ids[n])].Split(',');string pool=PracticeScenarioCycleGoldens.Pools[n];byte[] bytes=world.CopyRegion(pool);
                            Need(golden[0]==pool&&golden[1]==bytes.Length.ToString()&&golden[2]==Hash(bytes),"Original impact pool "+seed+"/"+visit+"/"+pool);
                        }
                        string header=seed+","+visit+","+record.Sample+","+record.Body.PreviousMilliseconds+","+record.Body.CurrentMilliseconds+","+record.Body.GameMilliseconds+","+record.Body.DeltaMilliseconds+","+record.Completed.PreviousMilliseconds+","+record.Completed.CurrentMilliseconds+","+record.Completed.GameMilliseconds+","+record.Completed.DeltaMilliseconds+",1,1,1";
                        Need(header==PracticeScenarioImpactGoldens.Clocks[rowIndex],"Independent impact caller header");
                    }
                    int producer=seedIndex*24,scalarIndex=seedIndex*4;
                    foreach(int visit in new[]{384,416,448,480}){
                        var prior=end.Caller.History[visit-1].World;var startup=end.Caller.WorldState.Startup;
                        var d=visit==384?PracticeScenarioOwnerEngine.Thirteenth(startup,prior):visit==416?PracticeScenarioOwnerEngine.Fourteenth(startup,prior):visit==448?PracticeScenarioOwnerEngine.Fifteenth(startup,prior):PracticeScenarioOwnerEngine.Sixteenth(startup,prior);
                        var scalar=PracticeScenarioImpactGoldens.ProducerScalars[scalarIndex++].Split(',');
                        Need(scalar[0]==seed.ToString()&&scalar[2]==d.Random.ToString(),"Independent producer random");
                        byte[] shared=prior.CopyRegion("Shared");d.Runtime.CopyTo(shared,0);
                        foreach(string pool in new[]{"Fleets","Ships","Runtime","Shared","Candidates","PrimaryOrders"}){
                            byte[] bytes=pool=="Fleets"?d.Fleets:pool=="Ships"?d.Ships:pool=="Runtime"?d.Runtime:pool=="Shared"?shared:pool=="Candidates"?d.Candidates:d.Orders;
                            var golden=PracticeScenarioImpactGoldens.Producers[producer++].Split(',');Need(golden[0]==seed.ToString()&&golden[1]==scalar[1]&&golden[2]==pool&&golden[3]==bytes.Length.ToString()&&golden[4]==Hash(bytes),"Independent impact producer");
                        }
                    }
                    Need(initial.Caller.Current.World.Visit==400&&initial.Caller.History.Count==401,"Initial400 boundary retained");
                    for(int n=0;n<=400;n++)Need(Object.ReferenceEquals(initial.Caller.History[n],end.Caller.History[n]),"Immutable400 prefix");
                    Need(!end.CanAdvance&&Reject(delegate{end.Advance();})&&Reject(delegate{end.AdvanceTo(481);})&&Object.ReferenceEquals(end.Reset().Caller,initial.Caller),"Finite480 stop and applied400 reset");
                    Need(end.Caller.Current.World.SelectedFleet==91&&end.Caller.Current.World.SelectedUnit==175,"Original selection retained");
                });
            }
            check("Recovered installation hit455 uses existing segment math actual participant16 score fields and whole-pass return",delegate{
                Need(positive!=null&&zero!=null,"Four histories compared");var a=positive.Caller.History[454].World;var b=positive.Caller.History[455].World;var c=positive.Caller.History[456].World;
                Need(a.Clock==831506&&b.Clock==831546&&b.FlightFrame.Expired==1&&b.FlightFrame.Outcome==PracticeImpactOutcome.Damage&&b.FlightFrame.Victim==144&&b.FlightFrame.ImpactRandomCalls==1&&b.FlightFrame.Effects==0,"Observed455 damage callback");
                Need(W(a.CopyRegion("Ships"),144*268+16)==2&&W(b.CopyRegion("Ships"),144*268+16)==1&&I(b.CopyRegion("Ships"),144*268+116)==0,"HP2to1 and row equipment cleared");
                Need(I(a.CopyRegion("Fleets"),60*492+124)==2&&I(b.CopyRegion("Fleets"),60*492+124)==8,"Local cell1,5 cleared");
                byte[] before=a.CopyRegion("Participants"),after=b.CopyRegion("Participants");Need(I(before,16)-I(after,16)==150,"Source score loses150");for(int n=0;n<176;n++)if(n<16||n>=20)Need(before[n]==after[n],"Other participant bytes unchanged");
                byte[] ta=a.CopyRegion("Timed"),tb=b.CopyRegion("Timed"),tc=c.CopyRegion("Timed");Need(I(tb,268)==0,"Second slot retired");bool resumed=false;for(int n=536;n<ta.Length;n++){Need(ta[n]==tb[n],"Quotient-zero pass returns before later objects");if(tb[n]!=tc[n])resumed=true;}Need(resumed,"Following pass resumes");
                var ordinary=new PracticeTimedImpactState(PracticeUnitCatalog.Load(programs),PracticeDefenseTables.Load(programs),File.ReadAllBytes(Path.Combine(programs,"ClassicVisuals.seqbin")),ta,a.CopyRegion("Ships"),a.CopyRegion("Fleets"),a.CopyRegion("Effects"),before,a.Random,null,a.LaunchSignalWord);
                Need(Reject(delegate{ordinary.Advance(831546,40);}),"Ordinary impact admission remains bounded");
                var equality=zero.Caller.History[462].World;var launch=zero.Caller.History[463].World;Need(equality.FlightFrame.Created==0&&launch.FlightFrame.Created==1&&launch.FlightFrame.MediaRandomCalls==1,"Seed0 repeat463 launch");
            });
            check("Later continuation retains365and400 API caps pending boundaries defensive copies and chunked replay",delegate{
                Need(positive!=null,"Compared positive history");var start=positive.Reset();Need(!start.Caller.CanAdvancePostExpiry&&Reject(delegate{start.Caller.AdvancePostExpiry();}),"Old400 cap retained");
                var earlier=PracticeScenarioSupportState.Load(programs,143514006).AdvanceTo(365);Need(!earlier.CanAdvance&&Reject(delegate{earlier.Advance();})&&Reject(delegate{PracticeScenarioLaterImpactState.Create(earlier.Caller);}),"Old365 cap and wrong child boundary retained");
                var chunk=start;foreach(int visit in new[]{416,448,454,455,456,462,463,479,480})chunk=chunk.AdvanceTo(visit);
                foreach(string pool in PracticeScenarioCycleGoldens.Pools){byte[] bytes=positive.Caller.Current.World.CopyRegion(pool);Need(Hash(bytes)==Hash(chunk.Caller.Current.World.CopyRegion(pool)),"Chunked impact result");bytes[0]^=255;Need(Hash(bytes)!=Hash(positive.Caller.Current.World.CopyRegion(pool)),"Defensive copy");}
                Need(Reject(delegate{PracticeScenarioLaterImpactState.Create(positive.Caller);})&&Reject(delegate{start.AdvanceTo(399);}),"Wrong endpoints rejected");
            });
        }
    }
}
