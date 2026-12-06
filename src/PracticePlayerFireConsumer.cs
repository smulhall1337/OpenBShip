using System;
using System.IO;

namespace FleetLab {
    internal sealed class PracticePlayerFireConsumerResult {
        readonly byte[] ships, fleets, orders, timed;
        internal readonly PracticeFiringCheck Admission;
        internal readonly PracticeFiringOrderUpdate Schedule;
        internal readonly int CreatedSlot, Movie, MovieRequests;
        internal readonly uint RandomAfter;
        internal int CreatedCount { get { return CreatedSlot < 0 ? 0 : 1; } }
        // Compared selected U175 refresh request; no original callback executes.
        internal int SelectedUiRequests { get { return 1; } }
        internal PracticePlayerFireConsumerResult(byte[] s,byte[] f,byte[] q,byte[] t,
                PracticeFiringCheck admission,PracticeFiringOrderUpdate schedule,int slot,int movie,uint random) {
            ships=(byte[])s.Clone();fleets=(byte[])f.Clone();orders=(byte[])q.Clone();timed=(byte[])t.Clone();
            Admission=admission;Schedule=schedule;CreatedSlot=slot;Movie=movie;MovieRequests=slot<0?0:1;RandomAfter=random;
        }
        internal byte[] Copy(string name) {
            switch(name) { case "Ships":return(byte[])ships.Clone();case "Fleets":return(byte[])fleets.Clone();
                case "PrimaryOrders":return(byte[])orders.Clone();case "Timed":return(byte[])timed.Clone();
                default:throw new NotSupportedException("Player firing study exposes four compared pools."); }
        }
    }

    // Bounded leaf composition for two seed0/core512 U175 -> F80 contexts.
    // The full world consumer's local-owner guard remains intact. Supplied
    // mode6/localowner0/activeowner0/rate1000/+40ms, no real media or whole frame.
    internal static class PracticePlayerFireConsumer {
        internal const uint CommandClock=854826, ConsumerClock=854866, RandomBefore=0xbadc0ffe;
        internal static PracticePlayerFireConsumerResult Apply(string programs,bool near,
                byte[] ships,byte[] fleets,byte[] orders,byte[] timed) {
            PracticePlayerFireGoldens.RequireQueued(near,ships,fleets,orders,timed);
            var ranges=PracticeFiringRangeTable.Load(programs);var visibility=PracticeVisibility.Load(programs);
            var rates=PracticeFiringRateTable.Load(programs);
            var admission=PracticeFiringEligibility.Evaluate(ranges,visibility,ships,fleets,175,80,18,0,0);
            if(admission.Allowed!=near)throw new InvalidDataException("Compared player admission profile differs.");
            int slot=-1,movie=0;uint randomAfter=RandomBefore;
            if(admission.Allowed) {
                var launch=PracticeTimedLaunch.Apply(PracticeTimedWeaponCatalog.Load(programs),PracticeUnitCatalog.Load(programs),
                    timed,ships,fleets,orders,18,175,80,4,7,ConsumerClock,80);
                if(launch.CreatedCount!=1||launch.CopyCreatedSlots()[0]!=1||launch.AttemptedObjects!=1||launch.LastRoundCallbacks!=0)
                    throw new InvalidDataException("Compared one-projectile/stock30 profile differs.");
                ships=launch.State.CopyShipPool();fleets=launch.State.CopyFleetPool();timed=launch.State.CopyTimedPool();orders=launch.CopyOrderPool();
                slot=1;var random=new NativeRandom(RandomBefore);movie=ClassicWeapons.Movie(1,18,random.Next());randomAfter=random.State;
            }
            // Original constructor/media selection precede this queue shift and
            // rate update. Other active CPU orders have future timers here.
            var schedule=PracticeFiringOrders.AdvanceWithoutLaunch(ranges,visibility,rates,ships,fleets,orders,ConsumerClock,1000,0,0);
            if(schedule.RejectedOrders!=(near?0:1)||schedule.ConsumedOrders!=(near?1:0)||schedule.ClampedTimers!=0)
                throw new InvalidDataException("Compared player consumer schedule differs.");
            return new PracticePlayerFireConsumerResult(ships,fleets,schedule.CopyOrderPool(),timed,admission,schedule,slot,movie,randomAfter);
        }
    }
}
