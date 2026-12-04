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
        readonly Dictionary<string,byte[]> regions;
        internal readonly uint Random;
        internal readonly int Expired,Created,Consumed,Rejected,ImpactRandomCalls,MediaRandomCalls;
        internal readonly int LastTarget,LaunchSignal,Movie,Effects,RemainingCells,ActiveTimed;
        internal readonly PracticeImpactOutcome? Outcome;
        internal readonly int Victim,ScatterAttempts;

        internal static PracticeScenarioFlightFrame Apply(string programs,PracticeScenarioCycleRecord old,
            byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||clock!=unchecked(old.Clock+40)||old.Visit<64||old.Visit>=95||phase!=old.Phase+1||phase<0x13579c21||phase>0x13579c3f)
                throw new NotSupportedException("Only compared future cores65..95 with explicit40ms prior duration.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase);
        }
        PracticeScenarioFlightFrame(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            byte[] visuals=File.ReadAllBytes(Path.Combine(programs,"ClassicVisuals.seqbin"));
            var units=PracticeUnitCatalog.Load(programs);
            var impact=new PracticeTimedImpactState(units,PracticeDefenseTables.Load(programs),visuals,
                old.CopyRegion("Timed"),ships,fleets,old.CopyRegion("Effects"),old.CopyRegion("Participants"),
                old.Random,null,old.LaunchSignalWord).AdvanceWithScenarioMapDefense(clock,PriorDelta);
            Expired=impact.ExpiryCallbacks;ImpactRandomCalls=impact.RandomCalls;
            Outcome=impact.LastImpactOutcome;Victim=impact.LastVictimShip;ScatterAttempts=impact.LastScatterAttempts;
            var weapons=PracticeTimedWeaponCatalog.Load(programs);
            var objects=new PracticeTimedCreationState(weapons,impact.State.CopyTimedPool(),
                impact.State.CopyShipPool(),impact.State.CopyFleetPool(),old.LastTargetFleet);
            var consumer=PracticeFiringOrders.AdvanceScenarioContinuation(PracticeFiringRangeTable.Load(programs),
                PracticeVisibility.Load(programs),PracticeFiringRateTable.Load(programs),weapons,units,
                objects,old.CopyRegion("PrimaryOrders"),clock,0,0,phase);
            Created=consumer.CreatedObjects;Consumed=consumer.ConsumedOrders;Rejected=consumer.RejectedOrders;
            LastTarget=consumer.Objects.LastTargetFleet;
            Random=PracticeScenarioRequestCore.SelectLaunchMedia(impact.State.RandomState,consumer,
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
            text.AppendLine("Supplied prior-frame duration40ms; retained source timing scale0. No natural frame clock or turn movie runs.");
            return text.ToString();
        }
    }
}
