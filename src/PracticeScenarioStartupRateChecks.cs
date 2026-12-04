using System;
using System.IO;
using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeScenarioStartupRateChecks
    {
        static void Need(bool value,string message){if(!value)throw new InvalidDataException(message);}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static string Clock(OriginalFrameClock c){return c.PreviousMilliseconds+","+c.CurrentMilliseconds+","+c.GameMilliseconds+","+c.DeltaMilliseconds;}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
            var ends=new List<PracticeScenarioCallerState>();var zeroEnds=new List<PracticeScenarioCallerState>();
            check("Startup-instruction rate1000 caller matches6912 independent whole world buffers and380 sourceclock records",delegate
            {
                int frames=0,headers=0,pools=0;
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var initial=PracticeScenarioCycleState.Create(programs,map,presets,seed);
                    var state=PracticeScenarioCallerState.FromCycle(initial.WithStartupRate());
                    Need(initial.TimingScale==0&&state.WorldState.TimingScale==1000,"Independent profile copy");
                    for(int visit=0;visit<96;visit++)
                    {
                        if(visit>0)state=state.Advance();
                        var record=state.Current;string[] row=PracticeScenarioStartupRateGoldens.Pools[frames++].Split(',');
                        Need(row[0]==seed.ToString()&&row[1]==visit.ToString(),"Native profile order");string[] ids=row[2].Split('|');Need(ids.Length==18,"All18pools");
                        for(int p=0;p<18;p++)
                        {
                            string[] expected=PracticeScenarioStartupRateGoldens.Catalog[int.Parse(ids[p])].Split(',');byte[] bytes=record.World.CopyRegion(PracticeScenarioCycleGoldens.Pools[p]);
                            Need(expected[0]==PracticeScenarioCycleGoldens.Pools[p]&&bytes.Length==int.Parse(expected[1])&&PracticeScenarioResources.Hash(bytes)==expected[2],"Native2365 "+seed+"/"+visit+"/"+expected[0]);pools++;
                        }
                        if(visit>0)
                        {
                            string[] c=PracticeScenarioCallerGoldens.Clocks[headers++].Split(',');
                            Need(c[0]==seed.ToString()&&c[1]==visit.ToString()&&c[2]==record.Sample.ToString()&&string.Join(",",c,3,4)==Clock(record.Body)&&string.Join(",",c,7,4)==Clock(record.Completed),"Same captured source header algebra at rate1000");
                        }
                    }
                    ends.Add(state);zeroEnds.Add(PracticeScenarioCallerState.FromCycle(initial).AdvanceTo(95));
                }
                Need(frames==384&&pools==6912&&headers==380,"Four controlled histories, not6912gameplay scenarios");
            });
            check("Startup timing separates firing interval projectile deadline and rounded early motion without inventing impacts",delegate
            {
                Need(ends.Count==4,"Compared starts");var positive=ends[3];
                for(int n=64;n<96;n++)
                {
                    var r=positive.History[n];byte[] timed=r.World.CopyRegion("Timed"),orders=r.World.CopyRegion("PrimaryOrders"),ships=r.World.CopyRegion("Ships");
                    Need(I(timed,0)==18&&W(timed,8)==232&&W(timed,10)==355&&BitConverter.ToUInt32(timed,24)==827906,"One unexpired projectile; subcell rounded source motion");
                    Need(I(orders,323*52+4)==819906&&PracticeScenarioRequestCore.Cells(orders,323)==9&&W(ships,323*268+232)==29,"4000msfiring interval and stock29");
                    Need(r.World.Random==1092028899&&r.Body.DeltaMilliseconds==40,"No extra impact/media RNG; caller-derived duration");
                    if(n>64)Need(r.World.FlightFrame.Expired==0&&r.World.FlightFrame.Created==0&&r.World.FlightFrame.ActiveTimed==1&&r.World.FlightFrame.Effects==0,"No invented expiry or visual");
                }
                Need(positive.Current.World.Clock==817146&&positive.Current.World.Visit==95&&!positive.CanAdvance,"Stop before fire819906 and expiry827906");
                Need(PracticeTimedWeaponCatalog.Load(programs).SourceSpeed(18)==15&&84*1000/(15/2)==12000,"Recovered odd speedword15 uses integerhalf7 and truncated distance produces12sdeadline, not physical calibration");
                for(int n=0;n<3;n++)Need(ends[n].Current.World.Random==zeroEnds[n].Current.World.Random,"Empty history RNG unchanged");
            });
            check("Rate comparison changes only147 captured positive buffers and preserves24 complete producer pools",delegate
            {
                Need(ends.Count==4&&zeroEnds.Count==4,"Compared histories");int changed=0,unchanged=0,producer=0;
                for(int n=0;n<4;n++)for(int visit=0;visit<96;visit++)
                {
                    var a=ends[n].History[visit].World;var b=zeroEnds[n].History[visit].World;
                    foreach(string name in PracticeScenarioCycleGoldens.Pools)
                    {
                        if(PracticeScenarioResources.Hash(a.CopyRegion(name))==PracticeScenarioResources.Hash(b.CopyRegion(name)))unchanged++;
                        else{changed++;Need(n==3&&visit>=64,"Only new positive downstream timing outcomes differ");}
                    }
                    if(visit==64)foreach(string name in new[]{"Fleets","Ships","Runtime","Shared","Candidates","PrimaryOrders"})
                    {Need(PracticeScenarioResources.Hash(a.RequestCore.CopyProducerRegion(name))==PracticeScenarioResources.Hash(b.RequestCore.CopyProducerRegion(name)),"Producer pool unchanged "+name);producer++;}
                }
                Need(changed==147&&unchanged==6765&&producer==24,"Independent2367R2 comparison counts");
                Need(zeroEnds[3].Current.World.Random==2848138203&&zeroEnds[3].Current.World.FlightFrame.Effects==2&&zeroEnds[3].WorldState.TimingScale==0,"Earlier rate0 reconstruction remains intact");
            });
            check("Startup-rate reset and profile boundaries retain old zero-scale APIs and reject uncompared expiry",delegate
            {
                Need(ends.Count==4,"Compared histories");var end=ends[3];var reset=end.Reset();
                Need(reset.WorldState.TimingScale==1000&&reset.History.Count==1&&reset.Current.Completed.DeltaMilliseconds==0,"Reset preserves applied rate and resets caller");
                Need(reset.AdvanceTo(64).Current.World.RequestCore.TimingScale==1000&&end.Current.World.Visit==95,"Deterministic copied reset");
                bool late=false,expiry=false;
                try{reset.AdvanceTo(1).WorldState.WithStartupRate();}catch(InvalidOperationException){late=true;}
                var zero=zeroEnds[3].History[64].World;
                try{PracticeScenarioFlightFrame.ApplyStartupRate(programs,zero,zero.CopyRegion("Fleets"),zero.CopyRegion("Ships"),zero.Clock+40,zero.Phase+1);}catch(NotSupportedException){expiry=true;}
                Need(late&&expiry,"Profile choice only before header1; unverified startup-rate expiry fails clearly");
                Need(zero.RequestCore.TimingScale==0&&zeroEnds[3].History[65].World.FlightFrame.TimingScale==0,"Earlier zero-context action is unchanged");
            });
        }
    }
}
