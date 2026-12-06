using System;using System.IO;using System.Text;using System.Collections.Generic;
namespace FleetLab {
    internal static class PracticePlayerFlightChecks {
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static bool Reject(Action a){try{a();return false;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}}
        internal static void Run(Action<string,Action> check,string assets){
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");PracticeScenarioCallerState parent=null;var ends=new PracticePlayerFlightHistory[2];
            foreach(bool choice in new[]{false,true}){bool near=choice;int index=near?1:0;
                check(near?"Player flight follows the original near shot through AI576 and nonship-cell expiry603":"Player flight follows the original-position rejection and later AI updates through603",delegate{
                    if(parent==null)parent=PracticeScenarioAfterImpactState.Load(programs,0).AdvanceTo(512).Caller;
                    var state=new PracticePlayerFlightHistory(parent,near);int compared=0;
                    while(state.CanAdvance){state=state.Step();compared++;var w=state.Caller.Current.World;var flight=w.FlightFrame;
                        if(w.Visit==513)Need(flight.Created==(near?1:0)&&flight.Rejected==(near?0:1)&&(!near||flight.Movie==3),"Original player admission on actual parent RNG");
                        if(w.Visit==544||w.Visit==576)Need(w.RouteCallbacks==(near?4:2),"Original AI route request count");
                        if(w.Visit==559)Need(flight.Expired==1&&flight.Outcome==PracticeImpactOutcome.NonshipCell&&flight.Created==0&&flight.MediaRandomCalls==0,"Older AI projectile nonship expiry");
                        if(w.Visit==603){Need(flight.Expired==(near?1:0)&&(!near||flight.Outcome==PracticeImpactOutcome.NonshipCell)&&flight.Created==0&&flight.MediaRandomCalls==0,"Player expiry separated from far history");
                            foreach(string name in new[]{"Ships","Fleets"})Need(Hash(state.Snapshot(602).CopyRegion(name))==Hash(w.CopyRegion(name)),"No ship/fleet change at603 / "+name);}
                    }
                    Need(compared==91&&state.Visit==603&&state.Caller.Current.World.Clock==858466&&state.Caller.Current.World.Random==(near?1557751878u:3514917090u),"Finite original603 endpoint");ends[index]=state;
                });
            }
            check("Player flight preserves immutable inputs earlier API limits and finite checkpoint/reset behavior",delegate{
                Need(parent!=null&&ends[0]!=null&&ends[1]!=null,"Both independent histories");foreach(string name in PracticeScenarioCycleGoldens.Pools)Need(Hash(parent.Current.World.CopyRegion(name))==PracticePlayerWorldGoldens.Before(name),"Original512 retained / "+name);
                foreach(var end in ends){Need(Reject(delegate{end.Step();}),"Stopafter603");var reset=end.Reset();Need(reset.Visit==512&&reset.Near==end.Near&&reset.CanAdvance&&reset.NextCheckpoint==544,"Reset to queued original context");
                    var checkpoints=reset;foreach(int target in new[]{544,559,576,603}){checkpoints=checkpoints.ToNextCheckpoint();Need(checkpoints.Visit==target,"Explicit checkpoint "+target);}Need(!checkpoints.CanAdvance,"Finite checkpoint runner");
                    Need(Reject(delegate{PracticePlayerWorldHistory.Advance(end.Caller);})&&Reject(delegate{end.Caller.AdvancePlayerTail();}),"Old544/559 entry caps retained");
                    var legacy=new PracticePlayerWorldHistory(parent,end.Near).ToLast();Need(legacy.Visit==544&&!legacy.CanAdvance&&Reject(delegate{legacy.Step();}),"Earlier world history still ends544");
                    byte[] copy=end.Snapshot(603).CopyRegion("Timed");copy[0]^=255;Need(Hash(end.Snapshot(603).CopyRegion("Timed"))==PracticePlayerFlightGoldens.Expected(end.Near,603,"Timed"),"Exported buffers remain isolated");}
            });
        }
        internal static int WriteReport(string assets,string path){int passed=0,failed=0;var text=new StringBuilder();text.AppendLine("Recovered player command/flight/expiry comparison;1997RIP B9A8...6A569.");
            Run(delegate(string name,Action action){try{action();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+"\r\n"+e);}},assets);
            text.AppendLine("Player flight checks passed="+passed+" failed="+failed);text.AppendLine("Two91-update supplied histories513..603;3276whole-pool states and182callerheaders. These counts describe state comparisons.");
            text.AppendLine("Older AI projectile expires559 inboth;nearplayerprojectile expires603 throughNonshipCell/effect/RNG1;farhasno playerexpiry. Ship/fleet data unchanged at603. Old544/559caps retained. No naturalinput/actualmedia/fullPractice/campaign claim.");string dir=Path.GetDirectoryName(path);if(!string.IsNullOrEmpty(dir))Directory.CreateDirectory(dir);File.WriteAllText(path,text.ToString());return failed==0?0:1;}
    }
}
