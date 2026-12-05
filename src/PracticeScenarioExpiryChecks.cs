using System;using System.IO;
namespace FleetLab {
    internal static class PracticeScenarioExpiryChecks {
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static bool Reject(Action run){try{run();return false;}catch(ArgumentException){return true;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}}
        internal static void Run(Action<string,Action> check,string assets){
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");PracticeScenarioAfterImpactState zero=null;int index=0;
            foreach(uint seed in PracticeScenarioResources.Seeds){int seedIndex=index++;
                check("Expiry/owner seed"+seed+" matches576new original pools32headers/scalars and6DE0producer pools",delegate{
                    var initial=PracticeScenarioAfterImpactState.Load(programs,seed);var end=initial.AdvanceTo(512);if(seed==0)zero=end;
                    for(int visit=481;visit<=512;visit++){
                        int rowIndex=seedIndex*32+visit-481;var rec=end.Caller.History[visit];var w=rec.World;var scalar=PracticeScenarioExpiryGoldens.Scalars[rowIndex].Split(',');
                        Need(scalar[0]==seed.ToString()&&scalar[1]==visit.ToString()&&scalar[2]==w.Clock.ToString()&&scalar[3]==w.Phase.ToString()&&scalar[4]==w.Cursor.ToString()&&scalar[5]==w.Cycles.ToString()&&scalar[6]==w.Random.ToString(),"Independent expiry scalars");
                        var row=PracticeScenarioExpiryGoldens.Rows[rowIndex].Split(',');var ids=row[2].Split('|');Need(row[0]==seed.ToString()&&row[1]==visit.ToString()&&ids.Length==18,"Independent expiry pool row");
                        for(int n=0;n<18;n++){var golden=PracticeScenarioExpiryGoldens.Catalog[int.Parse(ids[n])].Split(',');string pool=PracticeScenarioCycleGoldens.Pools[n];byte[] b=w.CopyRegion(pool);Need(golden[0]==pool&&golden[1]==b.Length.ToString()&&golden[2]==Hash(b),"Original expiry pool "+seed+"/"+visit+"/"+pool);}
                        string header=seed+","+visit+","+rec.Sample+","+rec.Body.PreviousMilliseconds+","+rec.Body.CurrentMilliseconds+","+rec.Body.GameMilliseconds+","+rec.Body.DeltaMilliseconds+","+rec.Completed.PreviousMilliseconds+","+rec.Completed.CurrentMilliseconds+","+rec.Completed.GameMilliseconds+","+rec.Completed.DeltaMilliseconds+",1,1,1";
                        Need(header==PracticeScenarioExpiryGoldens.Clocks[rowIndex],"Independent expiry caller header");
                    }
                    var prior=end.Caller.History[511].World;var p=PracticeScenarioOwnerEngine.Seventeenth(end.Caller.WorldState.Startup,prior);var ps=PracticeScenarioExpiryGoldens.ProducerScalars[seedIndex].Split(',');Need(ps[0]==seed.ToString()&&ps[1]=="DE0"&&ps[2]==p.Random.ToString(),"Independent DE0 random");byte[] shared=prior.CopyRegion("Shared");p.Runtime.CopyTo(shared,0);int producer=seedIndex*6;
                    foreach(string pool in new[]{"Fleets","Ships","Runtime","Shared","Candidates","PrimaryOrders"}){byte[] b=pool=="Fleets"?p.Fleets:pool=="Ships"?p.Ships:pool=="Runtime"?p.Runtime:pool=="Shared"?shared:pool=="Candidates"?p.Candidates:p.Orders;var golden=PracticeScenarioExpiryGoldens.Producers[producer++].Split(',');Need(golden[0]==seed.ToString()&&golden[1]=="DE0"&&golden[2]==pool&&golden[3]==b.Length.ToString()&&golden[4]==Hash(b),"Independent DE0 "+pool);}
                    for(int n=0;n<=480;n++)Need(Object.ReferenceEquals(initial.Caller.History[n],end.Caller.History[n]),"Immutable480 prefix");
                    Need(initial.Caller.Current.World.Visit==480&&initial.Caller.History.Count==481&&!end.CanAdvance&&Reject(delegate{end.Advance();})&&Reject(delegate{end.AdvanceTo(513);})&&Object.ReferenceEquals(end.Reset().Caller,initial.Caller),"Finite512 and reset480");
                    Need(end.Caller.Current.World.SelectedFleet==91&&end.Caller.Current.World.SelectedUnit==175&&end.Caller.Current.World.Cursor==72&&end.Caller.Current.World.Cycles==16,"Source selection and scheduler endpoint");
                });
            }
            check("Observed empty-cell expiry490 preserves quotient-zero ordering and resumes slot2 at491",delegate{
                Need(zero!=null,"Compared zero history");var a=zero.Caller.History[488].World;var b=zero.Caller.History[489].World;var c=zero.Caller.History[490].World;var e=zero.Caller.History[491].World;
                Need(b.Clock==853906&&c.Clock==853946&&b.FlightFrame.Expired==0&&c.FlightFrame.Expired==1&&c.FlightFrame.Outcome==PracticeImpactOutcome.NonshipCell&&c.FlightFrame.Victim==-1&&c.FlightFrame.ImpactRandomCalls==1&&c.FlightFrame.Effects==1,"Original490 nonship callback");
                Need(b.Random==1773941803&&c.Random==1565421122,"One original shared RNG draw");byte[] ta=a.CopyRegion("Timed"),tb=b.CopyRegion("Timed"),tc=c.CopyRegion("Timed"),te=e.CopyRegion("Timed");
                for(int n=268;n<536;n++)Need(ta[n]==tb[n],"Slot1 holds before expiry");Need(I(tc,268)==0,"Slot1 retires at490");bool resumes=false;for(int n=536;n<804;n++){Need(ta[n]==tb[n]&&tb[n]==tc[n],"Later slot held across both zero-quotient passes");if(tc[n]!=te[n])resumes=true;}Need(resumes,"Slot2 resumes491");
                byte[] effects=c.CopyRegion("Effects");Need(W(effects,0)==80&&W(effects,2)==4&&W(effects,4)==7&&W(effects,12)==1&&I(effects,16)==28,"Captured new effect fields");Need(I(c.CopyRegion("Fleets"),80*492+64+(4*10+7)*4)==0&&Hash(b.CopyRegion("Participants"))==Hash(c.CopyRegion("Participants")),"Empty cell and participant bytes unchanged");
                Need(zero.Caller.History[502].World.Cursor==244&&zero.Caller.History[503].World.Cursor==0&&zero.Caller.History[503].World.Cycles==16,"Observed scheduler wrap503");
            });
            check("Separate512 wrapper retains old480/400/365 caps defensive pools and chunked replay",delegate{
                Need(zero!=null,"Compared zero history");var start=zero.Reset();var chunk=start;foreach(int visit in new[]{489,490,491,502,503,504,511,512})chunk=chunk.AdvanceTo(visit);
                foreach(string pool in PracticeScenarioCycleGoldens.Pools){byte[] b=zero.Caller.Current.World.CopyRegion(pool);Need(Hash(b)==Hash(chunk.Caller.Current.World.CopyRegion(pool)),"Chunked expiry result");b[0]^=255;Need(Hash(b)!=Hash(zero.Caller.Current.World.CopyRegion(pool)),"Defensive output");}
                var old=PracticeScenarioLaterImpactState.Load(programs,0).AdvanceTo(480);Need(!old.CanAdvance&&Reject(delegate{old.Advance();})&&Reject(delegate{old.AdvanceTo(481);})&&!old.Caller.CanAdvanceLaterImpact&&Reject(delegate{old.Caller.AdvanceLaterImpact();}),"Old480 contracts retained");
                Need(!start.Caller.CanAdvancePostExpiry&&Reject(delegate{start.Caller.AdvancePostExpiry();})&&Reject(delegate{PracticeScenarioAfterImpactState.Create(zero.Caller);})&&Reject(delegate{start.AdvanceTo(479);})&&Reject(delegate{PracticeScenarioAfterImpactState.Create(start.Caller.Reset());}),"Earlier caps and wrong endpoints reject");
            });
        }
    }
}
