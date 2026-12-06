using System;using System.IO;using System.Text;using System.Collections.Generic;
namespace FleetLab {
    internal static class PracticePlayerWorldChecks {
        static void Need(bool b,string text){if(!b)throw new InvalidDataException(text);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static bool Reject(Action a){try{a();return false;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}catch(InvalidDataException){return true;}}
        internal static void Run(Action<string,Action> check,string assets){
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");PracticeScenarioCallerState parent=null;
            var ends=new PracticeScenarioCallerState[2];var firsts=new PracticeScenarioCycleRecord[2];
            foreach(bool choice in new[]{false,true}){
                bool near=choice;int profile=near?1:0;
                check(near?"Player command creates a shot on the retained world RNG and follows the compared near history":"Player command is rejected at original positions within the compared world history",delegate{
                    if(parent==null)parent=PracticeScenarioAfterImpactState.Load(programs,0).AdvanceTo(512).Caller;
                    foreach(string name in PracticeScenarioCycleGoldens.Pools)Need(Hash(parent.Current.World.CopyRegion(name))==PracticePlayerWorldGoldens.Before(name),"Original512 parent / "+name);
                    var state=parent.PreparePlayerWorld(near).AdvancePlayerWorld();firsts[profile]=state.Current.World;
                    for(int visit=513;visit<=PracticePlayerWorldGoldens.LastVisit;visit++){
                        var r=state.Current;var w=r.World;
                        foreach(string name in PracticeScenarioCycleGoldens.Pools)Need(Hash(w.CopyRegion(name))==PracticePlayerWorldGoldens.Expected(near,visit,name),"Original whole world / "+profile+" / "+visit+" / "+name);
                        string meta=w.Clock+","+w.Phase+","+w.Random+","+w.Cursor+","+w.Cycles;
                        Need(meta==PracticePlayerWorldGoldens.Metadata(near,visit),"Original world header/RNG / "+visit);
                        Need(w.Visit==visit&&r.Body.GameMilliseconds==w.Clock&&r.Body.CurrentMilliseconds==w.Clock&&r.Body.PreviousMilliseconds+40==w.Clock&&r.Body.DeltaMilliseconds==40&&r.Completed.DeltaMilliseconds==40&&r.Completed.GameMilliseconds==w.Clock&&r.Completed.CurrentMilliseconds==w.Clock&&r.Completed.PreviousMilliseconds==r.Body.PreviousMilliseconds,"Caller begin/body/completion");
                        var flight=w.FlightFrame;
                        if(visit==513){Need(flight.Created==(near?1:0)&&flight.Rejected==(near?0:1)&&flight.Consumed==(near?1:0),"Observed player admission");Need(flight.MediaRandomCalls==(near?1:0)&&(!near||flight.Movie==PracticePlayerWorldGoldens.NearMovie),"Movie selection on actual parent RNG");}
                        else {Need(flight.Expired==0&&flight.Created==0&&flight.MediaRandomCalls==0,"Compared preimpact interval");if(visit<544)Need(flight.Rejected==0&&flight.Consumed==0,"No unaligned requests");else Need(w.RouteCallbacks==(near?4:2),"Aligned544 route callbacks");}
                        if(visit<PracticePlayerWorldGoldens.LastVisit)state=PracticePlayerWorldHistory.Advance(state);
                    }
                    ends[profile]=state;
                });
            }
            check("Player world comparison preserves parent pools and established API limits and stops at its boundary",delegate{
                Need(parent!=null&&ends[0]!=null&&ends[1]!=null,"Both independently compared profiles");
                foreach(string name in PracticeScenarioCycleGoldens.Pools){Need(Hash(parent.Current.World.CopyRegion(name))==PracticePlayerWorldGoldens.Before(name),"Parent retained / "+name);for(int n=0;n<2;n++)Need(Hash(firsts[n].CopyRegion(name))==PracticePlayerWorldGoldens.Expected(n==1,513,name),"First513 snapshot immutable");}
                Need(parent.Current.World.Visit==512&&parent.Current.World.Clock==854826&&parent.Current.World.Random==1398644947u&&parent.History.Count==513&&!parent.CanAdvanceAfterImpact,"Original512 caps/header/RNG");
                Need(Reject(delegate{parent.AdvancePlayerWorld();}),"Queue a command first");
                foreach(var end in ends){Need(end.History.Count==PracticePlayerWorldGoldens.LastVisit+1,"Finite caller history");Need(Reject(delegate{PracticePlayerWorldHistory.Advance(end);}),"Stop at compared endpoint");Need(Reject(delegate{end.AdvancePlayerWorld();})&&Reject(delegate{end.AdvancePlayerFollow();}),"Earlier entry caps retained");byte[] copy=end.Current.World.CopyRegion("Timed");copy[0]^=255;Need(Hash(end.Current.World.CopyRegion("Timed"))==PracticePlayerWorldGoldens.Expected(end==ends[1],PracticePlayerWorldGoldens.LastVisit,"Timed"),"Independent exported bytes");}
                var queued=parent.PreparePlayerWorld(true).Current.World;var weapons=PracticeTimedWeaponCatalog.Load(programs);var units=PracticeUnitCatalog.Load(programs);
                var objects=new PracticeTimedCreationState(weapons,queued.CopyRegion("Timed"),queued.CopyRegion("Ships"),queued.CopyRegion("Fleets"),queued.LastTargetFleet);
                Need(Reject(delegate{PracticeFiringOrders.AdvanceWithLaunch(PracticeFiringRangeTable.Load(programs),PracticeVisibility.Load(programs),PracticeFiringRateTable.Load(programs),weapons,units,objects,queued.CopyRegion("PrimaryOrders"),854866,0,0);}),"General local-owner callback guard retained");
            });
        }
        internal static int WriteReport(string assets,string path){
            int passed=0,failed=0;var text=new StringBuilder();text.AppendLine("Recovered player command/world comparison; supported1997RIP B9A8...6A569.");
            Run(delegate(string name,Action action){try{action();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+"\r\n"+e);}},assets);
            text.AppendLine("Player world checks passed="+passed+" failed="+failed);text.AppendLine("Two supplied histories; "+(2*(PracticePlayerWorldGoldens.LastVisit-512)*18)+" whole-pool states plus caller clocks, through update "+PracticePlayerWorldGoldens.LastVisit+". These are state comparisons, not that many gameplay scenarios.");
            text.AppendLine("Cached player0/U175/weapon18/target80/local4,7 after512; near case changes only copied Fleet91 origin. Actual parent RNG retained; callbacks counted/suppressed. No natural mouse input, actual media, impact, whole application frame or full Practice/campaign claim. The separate interactive shot-admission study retains its explicit isolated random input.");
            string dir=Path.GetDirectoryName(path);if(!string.IsNullOrEmpty(dir))Directory.CreateDirectory(dir);File.WriteAllText(path,text.ToString());return failed==0?0:1;
        }
    }
}
