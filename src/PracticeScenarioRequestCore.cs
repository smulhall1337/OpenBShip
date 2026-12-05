using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace FleetLab
{
    // Supported RIP B9A8...6A569. One controlled BSSB205 C20 core only.
    // Original2313 / independent2314 / sealed2315 / fresh2316 and2318.
    // The retained source timing scale is ZERO, rather than the normal1000.
    // This records a media choice's RNG effect; it never plays a turn movie.
    internal sealed class PracticeScenarioRequestCore
    {
        internal const int ControlledTimingScale=0;
        internal readonly int TimingScale;
        readonly PracticeScenarioCycleRecord before;
        readonly Dictionary<string,byte[]> producer,changed;
        internal readonly uint ProducerRandom,Random;
        internal readonly int RequestVisits,PreparedMembers,ProducerCells,ProducerRows,RemainingCells;
        internal readonly int Consumed,Rejected,Created,LastTarget,LaunchSignal,Movie,MediaRandomCalls;
        internal readonly int RouteCallbacks,MemberVisits,GoalEmissions,ServiceDestinations,Waypoint;

        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        internal static int Cells(byte[] orders,int unit)
        {
            if(orders==null||orders.Length!=78000||unit<0||unit>=1500)throw new ArgumentException("Complete request row required.");
            int count=0;for(int n=0;n<10;n++)if(W(orders,unit*52+8+n*2)!=-1)count++;
            return count;
        }
        static int CountCells(byte[] orders){int n=0;for(int u=0;u<1500;u++)n+=Cells(orders,u);return n;}
        static int CountRows(byte[] orders){int n=0;for(int u=0;u<1500;u++)if(Cells(orders,u)!=0)n++;return n;}

        internal static PracticeScenarioRequestCore Apply(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
        {return ApplyProfile(startup,before,0);}
        internal static PracticeScenarioRequestCore ApplyStartupRate(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before)
        {return ApplyProfile(startup,before,1000);}
        static PracticeScenarioRequestCore ApplyProfile(PracticeScenarioStartup startup,PracticeScenarioCycleRecord before,int timingScale)
        {
            if(startup==null||before==null)throw new ArgumentNullException("scenario");
            if(before.Visit!=63||before.Phase!=0x13579c1f||before.Cursor!=8||before.Cycles!=2)
                throw new InvalidOperationException("Complete exactly the following cycle before the single C20 request core.");
            byte[] timed=before.CopyRegion("Timed");
            for(int at=0;at<timed.Length;at+=268)if(I(timed,at)!=0)
                throw new NotSupportedException("The compared third decision starts with no timed projectiles.");
            return new PracticeScenarioRequestCore(startup,before,timed,timingScale);
        }
        PracticeScenarioRequestCore(PracticeScenarioStartup startup,PracticeScenarioCycleRecord old,byte[] timed,int timingScale)
        {
            before=old;TimingScale=timingScale;
            var decision=PracticeScenarioOwnerEngine.Third(startup,old);
            ProducerRandom=decision.Random;RequestVisits=decision.RequestAttempts;
            RouteCallbacks=decision.RouteUi;MemberVisits=decision.MemberVisits;
            GoalEmissions=decision.GoalEmissions;ServiceDestinations=decision.ServiceDestinations;Waypoint=decision.Waypoint;
            byte[] shared=old.CopyRegion("Shared");decision.Runtime.CopyTo(shared,0);
            producer=new Dictionary<string,byte[]>
            {
                {"Fleets",(byte[])decision.Fleets.Clone()},{"Ships",(byte[])decision.Ships.Clone()},
                {"Runtime",(byte[])decision.Runtime.Clone()},{"Shared",shared},
                {"Candidates",(byte[])decision.Candidates.Clone()},{"PrimaryOrders",(byte[])decision.Orders.Clone()}
            };
            byte[] previousRuntime=old.CopyRegion("Runtime");
            for(int actor=0;actor<250;actor++)for(int member=0;member<6;member++)
            {
                int at=actor*312+212+member*4;
                if(I(previousRuntime,at)==2&&I(decision.Runtime,at)==0)PreparedMembers++;
            }
            ProducerCells=CountCells(decision.Orders);ProducerRows=CountRows(decision.Orders);
            string programs=startup.Programs;
            var weapons=PracticeTimedWeaponCatalog.Load(programs);
            var objects=new PracticeTimedCreationState(weapons,timed,decision.Ships,decision.Fleets,-1);
            var ranges=PracticeFiringRangeTable.Load(programs);var visibility=PracticeVisibility.Load(programs);var rates=PracticeFiringRateTable.Load(programs);var units=PracticeUnitCatalog.Load(programs);
            var consumer=timingScale==1000
                ?PracticeFiringOrders.AdvanceWithLaunch(ranges,visibility,rates,weapons,units,objects,decision.Orders,unchecked(old.Clock+40),0,0)
                :PracticeFiringOrders.AdvanceScenario205(ranges,visibility,rates,weapons,units,objects,decision.Orders,unchecked(old.Clock+40),0,0,0x13579c20);
            Consumed=consumer.ConsumedOrders;Rejected=consumer.RejectedOrders;Created=consumer.CreatedObjects;
            LastTarget=consumer.Objects.LastTargetFleet;
            byte[] nextTimed=consumer.Objects.CopyTimedPool();
            Random=SelectLaunchMedia(decision.Random,consumer,0,out Movie,out LaunchSignal,out MediaRandomCalls);
            byte[] orders=consumer.CopyOrderPool();
            RemainingCells=CountCells(orders);
            byte[] fleets=PracticeOwnerVisibilityRules.Load(programs).Apply(
                consumer.Objects.CopyFleetPool(),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            changed=new Dictionary<string,byte[]>
            {
                {"Fleets",fleets},{"Ships",consumer.Objects.CopyShipPool()},{"Timed",nextTimed},
                {"PrimaryOrders",orders},{"Runtime",(byte[])decision.Runtime.Clone()},
                {"Shared",(byte[])shared.Clone()},{"Candidates",(byte[])decision.Candidates.Clone()}
            };
        }
        // Original2428: source328 is another class1 / weapon18 launch in
        // the supplied view7 C80 core. The verified416640 selector uses
        // ship class/weapon and one shared random result, not the unit index.
        // Keep the older source323 factory guarded separately.
        internal static uint SelectC80LaunchMedia(uint state,PracticeFiringOrderUpdate consumer,int priorSignal,uint phase,out int movie,out int signal,out int draws)
        {
            if(phase!=0x13579c80)throw new NotSupportedException("Only the separately compared C80 media context.");
            var random=new NativeRandom(state);movie=-1;signal=priorSignal;
            byte[] timed=consumer.Objects.CopyTimedPool(),ships=consumer.Objects.CopyShipPool();
            foreach(int slot in consumer.CopyCreatedSlots())
            {
                int at=slot*268,source=W(timed,at+16),weapon=I(timed,at);
                if(consumer.CreatedObjects!=1||weapon!=18||source!=328||I(ships,source*268)!=1||priorSignal!=0)throw new NotSupportedException("Only compared C80 weapon18/source328/class1 first launch.");
                movie=ClassicWeapons.Movie(1,weapon,random.Next());signal=1;
            }
            draws=random.Calls;return random.State;
        }
        internal static uint SelectRepeated328Media(uint state,PracticeFiringOrderUpdate consumer,int priorSignal,uint phase,out int movie,out int signal,out int draws)
        {
            if(phase!=0x13579ce5)throw new NotSupportedException("Only separately compared CE5 repeat-launch media.");
            var random=new NativeRandom(state);movie=-1;signal=priorSignal;byte[] timed=consumer.Objects.CopyTimedPool(),ships=consumer.Objects.CopyShipPool();
            foreach(int slot in consumer.CopyCreatedSlots()){int at=slot*268,source=W(timed,at+16),weapon=I(timed,at);if(consumer.CreatedObjects!=1||weapon!=18||source!=328||I(ships,source*268)!=1||priorSignal!=1)throw new NotSupportedException("Only compared source328/class1/weapon18 repeat launch with retained signal1.");movie=ClassicWeapons.Movie(1,weapon,random.Next());signal=1;}draws=random.Calls;return random.State;
        }
        internal static uint SelectD4ARepeated328Media(uint state,PracticeFiringOrderUpdate consumer,int priorSignal,uint phase,out int movie,out int signal,out int draws)
        {
            if(phase!=0x13579d4a)throw new NotSupportedException("Only separately compared D4A repeat-launch media.");
            var random=new NativeRandom(state);movie=-1;signal=priorSignal;byte[] timed=consumer.Objects.CopyTimedPool(),ships=consumer.Objects.CopyShipPool();
            foreach(int slot in consumer.CopyCreatedSlots()){int at=slot*268,source=W(timed,at+16),weapon=I(timed,at);if(consumer.CreatedObjects!=1||weapon!=18||source!=328||I(ships,source*268)!=1||priorSignal!=1)throw new NotSupportedException("Only compared source328/class1/weapon18 repeat launch with retained signal1.");movie=ClassicWeapons.Movie(1,weapon,random.Next());signal=1;}draws=random.Calls;return random.State;
        }
        internal static uint SelectDAFRepeated328Media(uint state,PracticeFiringOrderUpdate consumer,int priorSignal,uint phase,out int movie,out int signal,out int draws)
        {
            if(phase!=0x13579daf)throw new NotSupportedException("Only separately compared DAF repeat-launch media.");
            var random=new NativeRandom(state);movie=-1;signal=priorSignal;byte[] timed=consumer.Objects.CopyTimedPool(),ships=consumer.Objects.CopyShipPool();
            foreach(int slot in consumer.CopyCreatedSlots()){int at=slot*268,source=W(timed,at+16),weapon=I(timed,at);if(consumer.CreatedObjects!=1||weapon!=18||source!=328||I(ships,source*268)!=1||priorSignal!=1)throw new NotSupportedException("Only compared source328/class1/weapon18 repeat launch with retained signal1.");movie=ClassicWeapons.Movie(1,weapon,random.Next());signal=1;}draws=random.Calls;return random.State;
        }
        internal static uint SelectLaunchMedia(uint state,PracticeFiringOrderUpdate consumer,int priorSignal,
            out int movie,out int signal,out int draws)
        {
            var random=new NativeRandom(state);movie=-1;signal=priorSignal;
            byte[] timed=consumer.Objects.CopyTimedPool(),ships=consumer.Objects.CopyShipPool();
            foreach(int slot in consumer.CopyCreatedSlots())
            {
                int at=slot*268,source=W(timed,at+16),weapon=I(timed,at);
                if(consumer.CreatedObjects!=1||weapon!=18||source!=323||I(ships,source*268)!=1)
                    throw new NotSupportedException("Only compared weapon18/source323 view7 media selection is admitted.");
                movie=ClassicWeapons.Movie(1,weapon,random.Next());signal=1;
            }
            draws=random.Calls;return random.State;
        }
        internal byte[] CopyProducerRegion(string name)
        {
            byte[] value;
            if(name==null||!producer.TryGetValue(name,out value))throw new ArgumentException("Unknown producer pool.","name");
            return (byte[])value.Clone();
        }
        internal byte[] CopyFinalRegion(string name)
        {
            byte[] value;
            return changed.TryGetValue(name,out value)?(byte[])value.Clone():before.CopyRegion(name);
        }
        internal string MemberDetails(int unit)
        {
            byte[] initial=producer["PrimaryOrders"],orders=changed["PrimaryOrders"];
            int at=unit*52;
            if(Cells(initial,unit)==0)return "Requests: no cells produced; member visit does not guarantee a request row.";
            return "Requests: "+Cells(initial,unit)+" before consumer -> "+Cells(orders,unit)+
                " remain / weapon "+I(initial,at)+" / firing timer "+I(initial,at+4)+" -> "+I(orders,at+4)+".";
        }
        internal string Describe()
        {
            var text=new StringBuilder();
            text.AppendLine("THIRD ALIGNED AI / REQUEST CONSUMER: "+PreparedMembers+" prepared members reset; "+RequestVisits+" request visits.");
            text.AppendLine("Produced "+ProducerCells+" cells in "+ProducerRows+" rows; consumed "+Consumed+
                " row head(s), rejected "+Rejected+" row(s); "+RemainingCells+" queued cells remain; "+Created+" timed object(s).");
            text.AppendLine("Producer random "+ProducerRandom+" -> final "+Random+"; media draws "+MediaRandomCalls+
                "; last target "+LastTarget+" / launch signal "+LaunchSignal+".");
            text.AppendLine(TimingScale==0?"Controlled source timing scale0. This is the captured diagnostic setup; no natural frame timing or impact is advanced.":"Explicit startup-instruction timing scale1000. No full initialization, natural frame pacing or impact is established by this C20 construction.");
            if(Created!=0)
            {
                text.AppendLine("Recorded movie selection "+Movie+" ("+ClassicWeapons.Clip(Movie)+"); no movie is played.");
                byte[] timed=changed["Timed"];
                for(int slot=0;slot<80;slot++)if(I(timed,slot*268)!=0)
                {
                    int at=slot*268;
                    text.AppendLine("Timed "+slot+": weapon "+I(timed,at)+" / source unit "+W(timed,at+16)+
                        " / target fleet "+W(timed,at+12)+" / world "+W(timed,at+8)+","+W(timed,at+10)+
                        " / target offset "+W(timed,at+18)+","+W(timed,at+20)+
                        " / deadline "+BitConverter.ToUInt32(timed,at+24)+". Projectile exists; no hit/miss outcome is established here.");
                }
            }
            return text.ToString();
        }
    }
}
