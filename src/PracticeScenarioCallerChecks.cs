using System;
using System.IO;
using System.Collections.Generic;

namespace FleetLab
{
    internal static class PracticeScenarioCallerChecks
    {
        static void Need(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
        static string Clock(OriginalFrameClock c){return c.PreviousMilliseconds+","+c.CurrentMilliseconds+","+c.GameMilliseconds+","+c.DeltaMilliseconds;}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
            var ends=new List<PracticeScenarioCallerState>();
            check("Joined source caller matches380 complete native clock records and all6912 whole world buffers",delegate
            {
                int frames=0,pools=0,headers=0;
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var state=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,seed));
                    for(int visit=0;visit<96;visit++)
                    {
                        if(visit>0)state=state.Advance();
                        var record=state.Current;string[] row=PracticeScenarioCallerGoldens.Pools[frames++].Split(',');
                        Need(row[0]==seed.ToString()&&row[1]==visit.ToString(),"Captured seed/visit order");
                        string[] indices=row[2].Split('|');Need(indices.Length==18,"Complete world pools");
                        for(int p=0;p<18;p++)
                        {
                            string[] expected=PracticeScenarioCallerGoldens.Catalog[int.Parse(indices[p])].Split(',');
                            byte[] bytes=record.World.CopyRegion(PracticeScenarioCycleGoldens.Pools[p]);
                            Need(expected[0]==PracticeScenarioCycleGoldens.Pools[p]&&bytes.Length==int.Parse(expected[1])&&PracticeScenarioResources.Hash(bytes)==expected[2],"Native2347 whole buffer "+seed+"/"+visit+"/"+expected[0]);pools++;
                        }
                        if(visit==0){Need(!record.HasHeader&&record.Completed.PreviousMilliseconds==0x34560000&&record.Completed.DeltaMilliseconds==0,"Explicit controlled initial fields");continue;}
                        string[] clock=PracticeScenarioCallerGoldens.Clocks[headers++].Split(',');
                        Need(string.Join(",",new[]{clock[0],clock[1],clock[2]})==seed+","+visit+","+record.Sample,"Captured clock identity");
                        Need(string.Join(",",clock,3,4)==Clock(record.Body)&&string.Join(",",clock,7,4)==Clock(record.Completed),"Body and completed four-field native clocks");
                        Need(record.Body.GameMilliseconds==record.World.Clock&&record.Completed.DeltaMilliseconds==40,"Caller owns compared game clock");
                    }
                    ends.Add(state);Need(state.History.Count==96&&!state.CanAdvance,"Finite95/C3F endpoint");
                }
                Need(frames==384&&headers==380&&pools==6912,"Four histories;buffer comparisons are not distinct gameplay scenarios");
            });
            check("Source caller body sees prior duration and completion is immutable across request and impact boundaries",delegate
            {
                Need(ends.Count==4,"Compared histories");
                foreach(var state in ends)
                {
                    for(int n=1;n<96;n++)
                    {
                        var r=state.History[n];var old=state.History[n-1];
                        Need(r.Before==old.Completed&&r.Body.DeltaMilliseconds==(n==1?0u:40u),"Prior completion supplies body duration");
                        Need(r.Body.PreviousMilliseconds==old.Completed.CurrentMilliseconds&&r.Body.CurrentMilliseconds==r.Sample,"Sample before body");
                        Need(r.Completed!=r.Body&&r.Completed.CurrentMilliseconds==r.Body.CurrentMilliseconds,"Separate immutable completion");
                    }
                    Need(state.History[64].World.RequestCore!=null&&state.History[65].World.FlightFrame!=null,"Existing request/expiry boundaries retained");
                }
                Need(ends[3].Current.World.Random==2848138203&&ends[3].Current.World.FlightFrame.Effects==2,"Positive fourth history retains RNG/effects");
            });
            check("Caller copy reset preserves parent source selection and historical world exports cannot mutate applied state",delegate
            {
                Need(ends.Count==4,"Compared histories");var state=ends[3];var reset=state.Reset();var parent=state.WorldState;
                Need(reset.Seed==state.Seed&&reset.History.Count==1&&reset.Current.World.Visit==0&&reset.Current.Completed.DeltaMilliseconds==0,"Reset only this copied comparison");
                Need(parent.Current.Visit==95&&parent.Current.SelectedFleet==91&&parent.Current.SelectedUnit==175,"Parent finite world untouched");
                foreach(string name in PracticeScenarioCycleGoldens.Pools)
                {
                    byte[] bytes=state.History[64].World.CopyRegion(name);string hash=PracticeScenarioResources.Hash(bytes);bytes[0]^=255;
                    Need(PracticeScenarioResources.Hash(state.History[64].World.CopyRegion(name))==hash,"Cloned history export "+name);
                }
                var copied=PracticeScenarioCallerState.FromCycle(parent);Need(copied.History.Count==1&&parent.History.Count==96,"Opening from later parent starts independent initial copy");
                Need(reset.AdvanceTo(64).Current.World.Random==state.History[64].World.Random,"Reset deterministically reaches requests");
            });
            check("Finite caller rejects later AI and backwards range while isolated source zero-duration clock quirk remains separate",delegate
            {
                Need(ends.Count==4,"Compared histories");var end=ends[0];bool later=false,back=false,over=false,missing=false;
                try{end.Advance();}catch(InvalidOperationException){later=true;}
                try{end.AdvanceTo(94);}catch(ArgumentOutOfRangeException){back=true;}
                try{end.Reset().AdvanceTo(96);}catch(ArgumentOutOfRangeException){over=true;}
                try{PracticeScenarioCallerState.FromCycle(null);}catch(ArgumentNullException){missing=true;}
                Need(later&&back&&over&&missing,"Explicit boundaries");
                var zero=new OriginalFrameClock(8,123,123,40).BeginFrame(123,0);
                Need(zero.DeltaMilliseconds==40&&zero.CompleteFrame().DeltaMilliseconds==1&&zero.CompleteFrame().GameMilliseconds==1,"Existing isolated zero-sample behavior unchanged; not admitted by finite fixed40caller");
            });
        }
    }
}
