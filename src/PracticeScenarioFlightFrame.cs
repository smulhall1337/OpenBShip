using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace FleetLab
{
    // Original2328R2: future C21..C3F only. The copied core's caller duration
    // is explicitly supplied as40 at4AE824. Source4FB3D0 timing scale stays0.
    internal sealed class PracticeScenarioFlightFrame
    {
        internal const uint PriorDelta=40;
        internal readonly int TimingScale;
        readonly Dictionary<string,byte[]> regions;
        internal readonly uint Random;
        internal readonly int Expired,Created,Consumed,Rejected,ImpactRandomCalls,MediaRandomCalls;
        internal readonly int LastTarget,LaunchSignal,Movie,Effects,RemainingCells,ActiveTimed;
        internal readonly PracticeImpactOutcome? Outcome;
        internal readonly int Victim,ScatterAttempts;

        internal static PracticeScenarioFlightFrame Apply(string programs,PracticeScenarioCycleRecord old,
            byte[] fleets,byte[] ships,uint clock,uint phase)
        {return ApplyProfile(programs,old,fleets,ships,clock,phase,0);}
        internal static PracticeScenarioFlightFrame ApplyStartupRate(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {return ApplyProfile(programs,old,fleets,ships,clock,phase,1000);}
        internal static PracticeScenarioFlightFrame ApplyAfterFourthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=95||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c3f||old.Cursor!=12||old.Cycles!=3||clock!=old.Clock+40||phase!=0x13579c40||orders==null||orders.Length!=78000)
                throw new NotSupportedException("Only one compared startup-rate C40 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterFifthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=127||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c5f||old.Cursor!=16||old.Cycles!=4||clock!=old.Clock+40||phase!=0x13579c60||orders==null||orders.Length!=78000)
                throw new NotSupportedException("Only one compared startup-rate C60 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyFourthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<96||old.Visit>=127||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c41||phase>0x13579c5f)throw new NotSupportedException("Only compared startup1000 cores97..127.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterSeventhAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=191||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c9f||old.Cursor!=24||old.Cycles!=6||clock!=old.Clock+40||phase!=0x13579ca0||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 CA0 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplySeventhCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<192||old.Visit>=223||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579ca1||phase>0x13579cbf)throw new NotSupportedException("Only separately compared scenario cores193..223.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplySixthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<165||old.Visit>=191||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c86||phase>0x13579c9f)throw new NotSupportedException("Only separately compared startup1000 cores166..191.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterSixthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=159||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c7f||old.Cursor!=20||old.Cycles!=5||clock!=old.Clock+40||phase!=0x13579c80||orders==null||orders.Length!=78000)
                throw new NotSupportedException("Only one compared startup-rate C80 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyFifthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<128||old.Visit>=159||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c61||phase>0x13579c7f)throw new NotSupportedException("Only compared startup1000 cores129..159.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyFiringWindow(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<160||old.Visit>=165||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c81||phase>0x13579c85)throw new NotSupportedException("Only compared startup1000 firing-boundary cores161..165.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        static PracticeScenarioFlightFrame ApplyProfile(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,int timingScale)
        {
            if(old==null||clock!=unchecked(old.Clock+40)||old.Visit<64||old.Visit>=95||phase!=old.Phase+1||phase<0x13579c21||phase>0x13579c3f)
                throw new NotSupportedException("Only compared future cores65..95 with explicit40ms prior duration.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,timingScale);
        }
        PracticeScenarioFlightFrame(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,int timingScale,uint? randomOverride=null,byte[] orderOverride=null)
        {
            TimingScale=timingScale;
            byte[] oldTimed=old.CopyRegion("Timed");
            if(timingScale==1000)for(int at=0;at<oldTimed.Length;at+=268)if(BitConverter.ToInt32(oldTimed,at)!=0&&unchecked((int)(BitConverter.ToUInt32(oldTimed,at+24)-clock))<=0)
                throw new NotSupportedException("Startup-rate profile stops before any uncompared expiry.");
            byte[] visuals=File.ReadAllBytes(Path.Combine(programs,"ClassicVisuals.seqbin"));
            var units=PracticeUnitCatalog.Load(programs);
            var impactState=new PracticeTimedImpactState(units,PracticeDefenseTables.Load(programs),visuals,
                oldTimed,ships,fleets,old.CopyRegion("Effects"),old.CopyRegion("Participants"),
                randomOverride.HasValue?randomOverride.Value:old.Random,null,old.LaunchSignalWord);
            var impact=timingScale==1000?impactState.Advance(clock,PriorDelta):impactState.AdvanceWithScenarioMapDefense(clock,PriorDelta);
            Expired=impact.ExpiryCallbacks;ImpactRandomCalls=impact.RandomCalls;
            Outcome=impact.LastImpactOutcome;Victim=impact.LastVictimShip;ScatterAttempts=impact.LastScatterAttempts;
            var weapons=PracticeTimedWeaponCatalog.Load(programs);
            var objects=new PracticeTimedCreationState(weapons,impact.State.CopyTimedPool(),
                impact.State.CopyShipPool(),impact.State.CopyFleetPool(),old.LastTargetFleet);
            var ranges=PracticeFiringRangeTable.Load(programs);var visibility=PracticeVisibility.Load(programs);var rates=PracticeFiringRateTable.Load(programs);
            var consumer=timingScale==1000
                ?PracticeFiringOrders.AdvanceWithLaunch(ranges,visibility,rates,weapons,units,objects,orderOverride??old.CopyRegion("PrimaryOrders"),clock,0,0)
                :PracticeFiringOrders.AdvanceScenarioContinuation(ranges,visibility,rates,weapons,units,objects,orderOverride??old.CopyRegion("PrimaryOrders"),clock,0,0,phase);
            Created=consumer.CreatedObjects;Consumed=consumer.ConsumedOrders;Rejected=consumer.RejectedOrders;
            LastTarget=consumer.Objects.LastTargetFleet;
            Random=phase==0x13579c80?PracticeScenarioRequestCore.SelectC80LaunchMedia(impact.State.RandomState,consumer,old.LaunchSignalWord,phase,out Movie,out LaunchSignal,out MediaRandomCalls):PracticeScenarioRequestCore.SelectLaunchMedia(impact.State.RandomState,consumer,
                old.LaunchSignalWord,out Movie,out LaunchSignal,out MediaRandomCalls);
            var effects=new PracticeVisualPool(impact.State.CopyEffectPool(),visuals).Advance();Effects=effects.Count;
            byte[] timed=consumer.Objects.CopyTimedPool(),orders=consumer.CopyOrderPool();
            for(int at=0;at<timed.Length;at+=268)if(BitConverter.ToInt32(timed,at)!=0)ActiveTimed++;
            for(int unit=0;unit<1500;unit++)RemainingCells+=PracticeScenarioRequestCore.Cells(orders,unit);
            regions=new Dictionary<string,byte[]>
            {
                {"Fleets",consumer.Objects.CopyFleetPool()},{"Ships",consumer.Objects.CopyShipPool()},
                {"Timed",timed},{"PrimaryOrders",orders},{"Effects",effects.CopyEffectPool()},
                {"Participants",impact.State.CopyScoreRegion()}
            };
        }
        internal byte[] CopyRegion(string name)
        {
            byte[] bytes;if(name==null||!regions.TryGetValue(name,out bytes))throw new ArgumentException("Unknown flight-frame pool.","name");
            return (byte[])bytes.Clone();
        }
        internal string Describe()
        {
            var text=new StringBuilder();
            text.AppendLine("CONTINUING VOLLEY: "+Expired+" expiry callback(s), "+Created+" new timed object(s), "+RemainingCells+" queued cells.");
            text.AppendLine("Impact "+(Outcome.HasValue?Outcome.Value.ToString():"none")+" / victim "+Victim+
                " / scatter attempts "+ScatterAttempts+" / impact RNG draws "+ImpactRandomCalls+" / firing-media draws "+MediaRandomCalls+".");
            text.AppendLine("Active timed "+ActiveTimed+" / effects "+Effects+" / last target "+LastTarget+" / launch signal "+LaunchSignal+".");
            text.AppendLine(TimingScale==0?"Supplied prior-frame duration40ms; retained source timing scale0. No natural frame clock or turn movie runs.":"Caller-derived prior-frame40ms; explicit startup-instruction timing scale1000. No natural frame pacing or turn movie runs.");
            return text.ToString();
        }
    }
}
