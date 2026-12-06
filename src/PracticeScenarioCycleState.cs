using System;using System.IO;using System.Collections.Generic;using System.Collections.ObjectModel;
namespace FleetLab
{
    // Pinned RIP B9A8...6A569, original2235/2250: first32 core visits and one aligned continuation.
    // Original362-byte410D40..410EAA includes26 call sites/gates. This model
    // compares their admitted data outcomes; it does not busy-wait/copy pixels.
    internal sealed class PracticeScenarioCycleRecord
    {
        readonly Dictionary<string,byte[]> regions;
        readonly PracticeAiSharedBacking backing;
        readonly int[] visited;
        internal readonly uint Clock,Phase,Random,Cycles;
        internal readonly int Visit,Cursor,SelectedFleet,SelectedUnit,Waypoint,MovedFleets,ResourceMembers;
        internal PracticeScenarioCycleRecord(PracticeScenarioState core)
        {
            var r=core.Current;regions=new Dictionary<string,byte[]>();
            foreach(string name in PracticeOrdinarySetupState.RegionNames)regions.Add(name,r.CopyRegion(name));
            regions.Add("Tables",core.Startup.Ai.CopyTables());regions.Add("Rows",core.Startup.Ai.CopyRows());
            regions.Add("Candidates",r.CopyCandidates());regions.Add("Columns",core.Startup.CopyColumns());regions.Add("Participants",core.Startup.Participants.CopyRecords());
            backing=new PracticeAiSharedBacking(r.CopyShared());Clock=r.Clock;Phase=r.Phase;Random=r.Random;Cursor=r.WorldCursor;SelectedFleet=r.SelectedFleet;SelectedUnit=r.SelectedUnit;Waypoint=r.Waypoint;visited=new int[0];
        }
        internal PracticeScenarioCycleRecord(PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,PracticeAiSharedBacking shared,PracticeFleetScheduler schedule,uint clock,uint phase,int waypoint,int[] slots,int moved,int resources,PracticeScenarioFlightFrame flight=null,byte[] rows=null)
        {
            // All unchanged arrays are private immutable storage. Exports clone.
            regions=new Dictionary<string,byte[]>(old.regions);regions["Fleets"]=(byte[])fleets.Clone();regions["Ships"]=(byte[])ships.Clone();backing=shared;if(flight!=null)foreach(string name in new[]{"PrimaryOrders","Timed","Effects","Participants"})regions[name]=flight.CopyRegion(name);if(rows!=null){if(rows.Length!=1024000)throw new InvalidDataException("Complete copied rows required.");regions["Rows"]=(byte[])rows.Clone();}
            Visit=old.Visit+1;Clock=clock;Phase=phase;Random=flight==null?old.Random:flight.Random;FlightFrame=flight;Cursor=schedule.BatchStart;Cycles=schedule.CompletedCycles;
            SelectedFleet=old.SelectedFleet;SelectedUnit=old.SelectedUnit;Waypoint=waypoint;visited=(int[])slots.Clone();MovedFleets=moved;ResourceMembers=resources;
        }
        internal readonly int RouteCallbacks,MemberVisits,GoalEmissions,ServiceDestinations;
        internal bool IsSecondDecision{get{return Visit==32;}}
        internal readonly PracticeScenarioRequestCore RequestCore;
        internal readonly PracticeScenarioFlightFrame FlightFrame;
        internal int LastTargetFleet{get{return FlightFrame!=null?FlightFrame.LastTarget:RequestCore!=null?RequestCore.LastTarget:-1;}}
        internal int LaunchSignalWord{get{return FlightFrame!=null?FlightFrame.LaunchSignal:RequestCore!=null?RequestCore.LaunchSignal:0;}}

        internal bool IsThirdDecision{get{return RequestCore!=null;}}
        internal PracticeScenarioCycleRecord(PracticeScenarioCycleRecord old,PracticeScenarioOwnerEngine decision,byte[] fleets,PracticeFleetScheduler schedule,int[] slots,PracticeScenarioFlightFrame flight=null)
        {
            regions=new Dictionary<string,byte[]>(old.regions);
            regions["Fleets"]=(byte[])fleets.Clone();regions["Ships"]=(byte[])decision.Ships.Clone();
            regions["PrimaryOrders"]=(byte[])decision.Orders.Clone();regions["Candidates"]=(byte[])decision.Candidates.Clone();
            FlightFrame=flight;if(flight!=null)foreach(string name in new[]{"Ships","PrimaryOrders","Timed","Effects","Participants"})regions[name]=flight.CopyRegion(name);
            byte[] shared=old.CopyRegion("Shared");decision.Runtime.CopyTo(shared,0);backing=new PracticeAiSharedBacking(shared);
            Visit=old.Visit+1;Clock=unchecked(old.Clock+40);Phase=new OriginalPracticePhase(old.Phase).Advance(0).Value;Random=flight==null?decision.Random:flight.Random;
            Cursor=schedule.BatchStart;Cycles=schedule.CompletedCycles;SelectedFleet=old.SelectedFleet;SelectedUnit=old.SelectedUnit;Waypoint=decision.Waypoint;visited=(int[])slots.Clone();
            RouteCallbacks=decision.RouteUi;MemberVisits=decision.MemberVisits;GoalEmissions=decision.GoalEmissions;ServiceDestinations=decision.ServiceDestinations;
        }
        internal PracticeScenarioCycleRecord(PracticeScenarioCycleRecord old,PracticeScenarioRequestCore core,PracticeFleetScheduler schedule,int[] slots)
        {
            regions=new Dictionary<string,byte[]>(old.regions);
            foreach(string name in new[]{"Fleets","Ships","PrimaryOrders","Timed","Candidates"})regions[name]=core.CopyFinalRegion(name);
            backing=new PracticeAiSharedBacking(core.CopyFinalRegion("Shared"));RequestCore=core;
            Visit=old.Visit+1;Clock=unchecked(old.Clock+40);Phase=new OriginalPracticePhase(old.Phase).Advance(0).Value;Random=core.Random;
            Cursor=schedule.BatchStart;Cycles=schedule.CompletedCycles;SelectedFleet=old.SelectedFleet;SelectedUnit=old.SelectedUnit;Waypoint=core.Waypoint;visited=(int[])slots.Clone();
            RouteCallbacks=core.RouteCallbacks;MemberVisits=core.MemberVisits;GoalEmissions=core.GoalEmissions;ServiceDestinations=core.ServiceDestinations;
        }
        // PRIVATE2722: immutable copied512 input; original history is retained.
        internal PracticeScenarioCycleRecord(PracticeScenarioCycleRecord old,byte[] fleets,byte[] orders) {
            regions=new Dictionary<string,byte[]>(old.regions);regions["Fleets"]=(byte[])fleets.Clone();regions["PrimaryOrders"]=(byte[])orders.Clone();
            backing=old.backing;visited=(int[])old.visited.Clone();Clock=old.Clock;Phase=old.Phase;Random=old.Random;Cycles=old.Cycles;
            Visit=old.Visit;Cursor=old.Cursor;SelectedFleet=old.SelectedFleet;SelectedUnit=old.SelectedUnit;Waypoint=old.Waypoint;
            MovedFleets=old.MovedFleets;ResourceMembers=old.ResourceMembers;RouteCallbacks=old.RouteCallbacks;MemberVisits=old.MemberVisits;
            GoalEmissions=old.GoalEmissions;ServiceDestinations=old.ServiceDestinations;RequestCore=old.RequestCore;FlightFrame=old.FlightFrame;
        }
        internal byte[] CopyRegion(string name)
        {
            if(name=="Runtime")return backing.CopyTaskPool();if(name=="Shared")return backing.CopyRegion();byte[] bytes;
            if(name==null||!regions.TryGetValue(name,out bytes))throw new ArgumentException("Unknown cycle pool.","name");return(byte[])bytes.Clone();
        }
        internal int[] CopyVisitedSlots(){return(int[])visited.Clone();}
        public override string ToString(){return "Visit "+Visit+" / phase0x"+Phase.ToString("X8")+" / cursor "+Cursor+" / cycle "+Cycles;}
    }

    internal sealed class PracticeScenarioCycleState
    {
        internal const int MaximumVisits=32,LastFollowingVisit=63,LastThirdVisit=95;
        enum CycleSegment { First, Following, Third, Fourth, Fifth, FiringWindow, Sixth, Seventh, Eighth, Ninth, NinthTail, Later, PostExpiry, LaterImpact, AfterImpact, PlayerWorld, PlayerFollow, PlayerTail, PlayerImpact }
        readonly ReadOnlyCollection<PracticeScenarioCycleRecord> history;
        readonly PracticeOwnerVisibilityRules visibility;
        internal readonly PracticeScenarioStartup Startup;
        internal readonly int TimingScale;
        internal uint Seed{get{return Startup.Seed;}}
        internal ReadOnlyCollection<PracticeScenarioCycleRecord> History{get{return history;}}
        internal PracticeScenarioCycleRecord Current{get{return history[history.Count-1];}}
        internal bool CanAdvance{get{return history.Count<MaximumVisits;}}
        internal bool CanAdvanceFollowingCycle{get{return Current.Visit>=32&&Current.Visit<LastFollowingVisit;}}
        internal bool CanAdvanceThirdCycle{get{return Current.Visit>=64&&Current.Visit<LastThirdVisit;}}
        internal bool CanCompleteFourthDecision{get{return TimingScale==1000&&Current.Visit==95&&Current.Phase==0x13579c3f&&Current.Cursor==12&&Current.Cycles==3;}}
        internal bool CanCompleteRequests{get{return Current.Visit==63&&Current.Phase==0x13579c1f&&Current.Cursor==8&&Current.Cycles==2;}}
        internal bool CanCompleteNextDecision{get{return Current.Visit==31&&Current.Phase==0x13579bff&&Current.Cursor==4&&Current.Cycles==1;}}
        PracticeScenarioCycleState(PracticeScenarioStartup startup,PracticeOwnerVisibilityRules rules,List<PracticeScenarioCycleRecord> records,int timingScale=0){if(timingScale!=0&&timingScale!=1000)throw new ArgumentOutOfRangeException("timingScale");Startup=startup;visibility=rules;history=records.AsReadOnly();TimingScale=timingScale;}
        internal static PracticeScenarioCycleState Create(string programs,byte[] map,byte[] presets,uint seed)
        {return FromCore(PracticeScenarioState.Create(programs,map,presets,seed).Initialize().FinishArrivals().FirstDecision().CompleteFirstWorldCore());}
        internal static PracticeScenarioCycleState FromCore(PracticeScenarioState core)
        {
            if(core==null)throw new ArgumentNullException("core");
            if(!core.CarriesStartupPhase||core.Current.Stage!=PracticeScenarioStage.Core||core.Current.Phase!=0x13579be0||core.Current.WorldCursor!=8||!core.Current.CoversFirstWorldCore)
                throw new InvalidOperationException("Complete the first carried world core before opening this separate cycle copy.");
            return new PracticeScenarioCycleState(core.Startup,PracticeOwnerVisibilityRules.Load(core.Startup.Programs),new List<PracticeScenarioCycleRecord>{new PracticeScenarioCycleRecord(core)});
        }
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static int Unit(uint pointer){long n=(long)pointer-0x4fc340;if(n<0||n>=402000||n%268!=0)throw new InvalidDataException("Cycle roster reference outside the complete normalized ship pool.");return(int)n/268;}
        internal static void RequireNoSecondaryContact(byte[] fleets,byte[] secondary,int[] slots)
        {
            if(fleets==null||fleets.Length!=123000||secondary==null||secondary.Length!=61500||slots==null)throw new InvalidDataException("Complete cycle world pools required.");
            for(int s=0;s<125;s++)
            {
                int at=s*492;if(I(secondary,at)==0)continue;
                foreach(int slot in slots){if(slot<0||slot>=250)throw new ArgumentOutOfRangeException("slots");int f=slot*492;if(I(fleets,f)!=1||W(fleets,f+6)==W(secondary,at+6))continue;
                    if(W(fleets,f+12)<W(secondary,at+12)+10&&W(secondary,at+12)<W(fleets,f+12)+10&&W(fleets,f+14)<W(secondary,at+14)+10&&W(secondary,at+14)<W(fleets,f+14)+10)
                        throw new NotSupportedException("Positive enemy secondary contact is outside this first-cycle comparison.");}
            }
        }
        static int ConsumeResource(byte[] ships,byte[] fleets,int slot,CycleSegment segment)
        {
            int at=slot*492;
            if(I(fleets,at)!=5||W(fleets,at+6)!=1||I(fleets,at+472)!=0||I(fleets,at+476)!=1||(W(fleets,at+40)!=-1&&segment!=CycleSegment.Seventh&&segment!=CycleSegment.Eighth&&segment!=CycleSegment.Ninth&&segment!=CycleSegment.NinthTail&&segment!=CycleSegment.Later&&segment!=CycleSegment.PostExpiry&&segment!=CycleSegment.LaterImpact&&segment!=CycleSegment.AfterImpact&&segment!=CycleSegment.PlayerWorld&&segment!=CycleSegment.PlayerFollow&&segment!=CycleSegment.PlayerTail&&segment!=CycleSegment.PlayerImpact)||fleets[at+485]!=(segment==CycleSegment.First?0:2))
                throw new NotSupportedException("Only the compared idle CPU AWACS resource visit is admitted.");
            int associated=W(fleets,at+8);if(associated<0||associated>=1500)throw new InvalidDataException("Associated AWACS unit.");int home=W(ships,associated*268+12);
            if(home<0||home>=250)throw new InvalidDataException("Associated home fleet.");
            int distance=Math.Max(Math.Abs(W(fleets,home*492+12)-W(fleets,at+12)),Math.Abs(W(fleets,home*492+14)-W(fleets,at+14))),count=0;
            for(int m=0;m<6;m++)
            {
                uint p=BitConverter.ToUInt32(fleets,at+16+m*4);if(p==0)continue;int u=Unit(p)*268;if(I(ships,u)==0)continue;
                if(I(ships,u)!=8||W(ships,u+12)!=slot)throw new NotSupportedException("Only observed AWACS members are admitted.");
                int next=unchecked((short)(W(ships,u+96)-W(fleets,at+60)/2));
                if(next<=distance+20)throw new NotSupportedException("Aircraft return or retirement is outside this high-resource cycle comparison.");
                BitConverter.GetBytes((short)next).CopyTo(ships,u+96);count++;
            }
            return count;
        }
        static int ConsumeEighthHelicopter(byte[] ships,byte[] fleets,int slot)
        {
            int at=slot*492;if((slot!=145&&slot!=149&&slot!=153)||I(fleets,at)!=3||W(fleets,at+6)!=1||I(fleets,at+472)!=9||I(fleets,at+476)!=2||fleets[at+485]!=0)throw new NotSupportedException("Only private225..255 observed task7 helicopter resource prefix.");
            int parent=W(fleets,at+8);if(parent<0||parent>=1500)throw new InvalidDataException("Associated helicopter parent unit.");int home=W(ships,parent*268+12);if(home<0||home>=250)throw new InvalidDataException("Associated helicopter parent fleet.");
            int distance=Math.Max(Math.Abs(W(fleets,home*492+12)-W(fleets,at+12)),Math.Abs(W(fleets,home*492+14)-W(fleets,at+14))),members=0;
            for(int m=0;m<6;m++){uint pointer=BitConverter.ToUInt32(fleets,at+16+m*4);if(pointer==0)continue;int unit=Unit(pointer)*268;if(I(ships,unit)==0)continue;if(I(ships,unit)!=10||W(ships,unit+12)!=slot)throw new NotSupportedException("Only compared helicopter members.");int next=unchecked((short)(W(ships,unit+96)-W(fleets,at+60)/2));if(next<=distance+20)throw new NotSupportedException("Helicopter return/retirement outside225..255 prefix.");BitConverter.GetBytes((short)next).CopyTo(ships,unit+96);members++;}return members;
        }
        internal PracticeScenarioCycleState Advance()
        {
            if(!CanAdvance)throw new InvalidOperationException("First cycle complete. Use the separate next-decision action at the compared boundary, or reset.");
            return AdvanceUnaligned(CycleSegment.First);
        }
        internal PracticeScenarioCycleState AdvanceFollowingCycle()
        {
            if(!CanAdvanceFollowingCycle)throw new InvalidOperationException("Complete the next AI decision, then stop the following cycle before the third aligned decision.");
            return AdvanceUnaligned(CycleSegment.Following);
        }
        internal PracticeScenarioCycleState AdvanceFollowingTo(int visit)
        {
            if(!CanAdvanceFollowingCycle||visit<Current.Visit||visit>LastFollowingVisit)throw new ArgumentOutOfRangeException("visit","Choose a following compared visit through63, before the third AI decision.");
            var next=this;while(next.Current.Visit<visit)next=next.AdvanceFollowingCycle();return next;
        }
        internal bool CanAdvanceFourthCycle{get{return TimingScale==1000&&Current.Visit>=96&&Current.Visit<127;}}
        internal bool CanCompleteFifthDecision{get{return TimingScale==1000&&Current.Visit==127&&Current.Phase==0x13579c5f&&Current.Cursor==16&&Current.Cycles==4;}}
        internal PracticeScenarioCycleState AdvanceFourthCycle()
        {
            if(!CanAdvanceFourthCycle)throw new InvalidOperationException("Only separate startup1000 fourth-cycle cores97..127.");
            return AdvanceUnaligned(CycleSegment.Fourth);
        }
        internal bool CanAdvanceFifthCycle{get{return TimingScale==1000&&Current.Visit>=128&&Current.Visit<159;}}
        internal bool CanCompleteSixthDecision{get{return TimingScale==1000&&Current.Visit==159&&Current.Phase==0x13579c7f&&Current.Cursor==20&&Current.Cycles==5;}}
        internal PracticeScenarioCycleState AdvanceFifthCycle()
        {
            if(!CanAdvanceFifthCycle)throw new InvalidOperationException("Only separate startup1000 fifth-cycle cores129..159.");
            return AdvanceUnaligned(CycleSegment.Fifth);
        }
        internal bool CanCompleteEighthDecision{get{return TimingScale==1000&&Current.Visit==223&&Current.Phase==0x13579cbf&&Current.Cursor==28&&Current.Cycles==7;}}
        internal bool CanAdvanceSeventhCycle{get{return TimingScale==1000&&Current.Visit>=192&&Current.Visit<223;}}
        internal PracticeScenarioCycleState AdvanceSeventhCycle()
        {
            if(!CanAdvanceSeventhCycle)throw new InvalidOperationException("Only separate scenario193..223 continuation.");
            return AdvanceUnaligned(CycleSegment.Seventh);
        }
        internal PracticeScenarioCycleState PreparePlayerWorld(bool near) {
            var old=Current;if(TimingScale!=1000||old.Visit!=512||old.Phase!=0x13579de0||old.Clock!=854826||old.Cursor!=72||old.Cycles!=16||old.Random!=1398644947u||history.Count!=513||old.SelectedFleet!=91||old.SelectedUnit!=175)
                throw new NotSupportedException("Compared player seed0/core512 supplied player context only.");
            byte[] ships=old.CopyRegion("Ships"),fleets=old.CopyRegion("Fleets"),orders=old.CopyRegion("PrimaryOrders"),timed=old.CopyRegion("Timed");
            PracticePlayerFireGoldens.RequireOriginal(ships,fleets,orders,timed);
            if(near){BitConverter.GetBytes((short)370).CopyTo(fleets,91*492+12);BitConverter.GetBytes((short)380).CopyTo(fleets,91*492+14);}
            var command=PracticeCachedFireCommand.Apply(ships,fleets,orders,175,80,394,387,0,18);
            orders=command.CopyOrderPool();PracticePlayerFireGoldens.RequireQueued(near,ships,fleets,orders,timed);
            var records=new List<PracticeScenarioCycleRecord>(history);records[records.Count-1]=new PracticeScenarioCycleRecord(old,fleets,orders);
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState AdvancePlayerWorld() {
            var old=Current;if(TimingScale!=1000||old.Visit!=512||old.Phase!=0x13579de0||old.Clock!=854826||old.Cursor!=72||old.Cycles!=16||old.Random!=1398644947u||history.Count!=513)
                throw new NotSupportedException("Compared player one next513 core only.");
            byte[] f=old.CopyRegion("Fleets");bool near=BitConverter.ToInt16(f,91*492+12)==370;
            PracticePlayerFireGoldens.RequireQueued(near,old.CopyRegion("Ships"),f,old.CopyRegion("PrimaryOrders"),old.CopyRegion("Timed"));
            return AdvanceUnaligned(CycleSegment.PlayerWorld);
        }
        internal PracticeScenarioCycleState AdvancePlayerFollow() {
            var old=Current;if(TimingScale!=1000||old.Visit<513||old.Visit>=543||old.Clock!=834346u+(uint)old.Visit*40||old.Phase!=0x13579be0u+(uint)old.Visit||old.SelectedFleet!=91||old.SelectedUnit!=175||history.Count!=old.Visit+1)
                throw new NotSupportedException("Compared player continuation only supplied post-player513..543 unaligned history.");
            var input=history[512];byte[] f=input.CopyRegion("Fleets");bool near=BitConverter.ToInt16(f,91*492+12)==370;
            if(input.Clock!=854826||input.Random!=1398644947u)throw new NotSupportedException("Retain actual512 parent context.");
            PracticePlayerFireGoldens.RequireQueued(near,input.CopyRegion("Ships"),f,input.CopyRegion("PrimaryOrders"),input.CopyRegion("Timed"));
            return AdvanceUnaligned(CycleSegment.PlayerFollow);
        }
        internal PracticeScenarioCycleState AdvancePlayerTail() {
            var old=Current;if(TimingScale!=1000||old.Visit<544||old.Visit>=559||old.Clock!=834346u+(uint)old.Visit*40||old.Phase!=0x13579be0u+(uint)old.Visit||old.SelectedFleet!=91||old.SelectedUnit!=175||history.Count!=old.Visit+1)
                throw new NotSupportedException("Compared post-AI continuation supplied545..559 continuation only.");
            var input=history[512];byte[] f=input.CopyRegion("Fleets");bool near=BitConverter.ToInt16(f,91*492+12)==370;
            if(input.Clock!=854826||input.Random!=1398644947u)throw new NotSupportedException("Retain actual512 parent context.");
            PracticePlayerFireGoldens.RequireQueued(near,input.CopyRegion("Ships"),f,input.CopyRegion("PrimaryOrders"),input.CopyRegion("Timed"));
            return AdvanceUnaligned(CycleSegment.PlayerTail);
        }
        internal PracticeScenarioCycleState AdvancePlayerImpact() {
            var old=Current;if(TimingScale!=1000||old.Visit<559||old.Visit>=603||old.Visit==575||old.Clock!=834346u+(uint)old.Visit*40||old.Phase!=0x13579be0u+(uint)old.Visit||old.SelectedFleet!=91||old.SelectedUnit!=175||history.Count!=old.Visit+1)
                throw new NotSupportedException("Compared post-AI continuation supplied545..559 continuation only.");
            var input=history[512];byte[] f=input.CopyRegion("Fleets");bool near=BitConverter.ToInt16(f,91*492+12)==370;
            if(input.Clock!=854826||input.Random!=1398644947u)throw new NotSupportedException("Retain actual512 parent context.");
            PracticePlayerFireGoldens.RequireQueued(near,input.CopyRegion("Ships"),f,input.CopyRegion("PrimaryOrders"),input.CopyRegion("Timed"));
            return AdvanceUnaligned(CycleSegment.PlayerImpact);
        }
        internal bool CanAdvanceAfterImpact{get{return TimingScale==1000&&Current.Visit>=480&&Current.Visit<511;}}
        internal PracticeScenarioCycleState AdvanceAfterImpact(){if(!CanAdvanceAfterImpact)throw new InvalidOperationException("Only separately compared481..511 unaligned continuation.");return AdvanceUnaligned(CycleSegment.AfterImpact);}
        internal bool CanCompleteSeventeenthDecision{get{return TimingScale==1000&&Current.Visit==511&&Current.Phase==0x13579ddf&&Current.Cursor==64&&Current.Cycles==16;}}
        internal PracticeScenarioCycleState CompleteSeventeenthDecision()
        {
            if(!CanCompleteSeventeenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through511/DDF before the separate seventeenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Seventeenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(!PracticeAircraftResourceBatch.IsRecordedEarlySkip(decision.Fleets,slot*492))throw new NotSupportedException("Compared DE0 scheduler admits only existing early-return kinds.");
            if(poll.Next.BatchStart!=72||poll.Next.CompletedCycles!=16)throw new NotSupportedException("Compared DE0 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterSeventeenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579de0,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanCompleteEighteenthDecision{get{return TimingScale==1000&&Current.Visit==543&&Current.Phase==0x13579dff&&Current.Cursor==68&&Current.Cycles==17;}}
        internal PracticeScenarioCycleState CompleteEighteenthDecision()
        {
            if(!CanCompleteEighteenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through543/DFF before the separate eighteenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Eighteenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(!PracticeAircraftResourceBatch.IsRecordedEarlySkip(decision.Fleets,slot*492))throw new NotSupportedException("Compared E00 scheduler admits only existing early-return kinds.");
            if(poll.Next.BatchStart!=76||poll.Next.CompletedCycles!=17)throw new NotSupportedException("Compared E00 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterEighteenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579e00,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanCompleteNineteenthDecision{get{return TimingScale==1000&&Current.Visit==575&&Current.Phase==0x13579e1f&&Current.Cursor==72&&Current.Cycles==18;}}
        internal PracticeScenarioCycleState CompleteNineteenthDecision()
        {
            if(!CanCompleteNineteenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through575/E1F before the separate nineteenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Nineteenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(!PracticeAircraftResourceBatch.IsRecordedEarlySkip(decision.Fleets,slot*492))throw new NotSupportedException("Compared E20 scheduler admits only existing early-return kinds.");
            if(poll.Next.BatchStart!=80||poll.Next.CompletedCycles!=18)throw new NotSupportedException("Compared E20 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterNineteenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579e20,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanAdvanceLaterImpact{get{return TimingScale==1000&&Current.Visit>=400&&Current.Visit<480&&Current.Visit!=415&&Current.Visit!=447&&Current.Visit!=479;}}
        internal PracticeScenarioCycleState AdvanceLaterImpact(){if(!CanAdvanceLaterImpact)throw new InvalidOperationException("Only compared401..479 unaligned continuation.");return AdvanceUnaligned(CycleSegment.LaterImpact);}
        internal bool CanCompleteFourteenthDecision{get{return TimingScale==1000&&Current.Visit==415&&Current.Phase==0x13579d7f&&Current.Cursor==52&&Current.Cycles==13;}}
        internal PracticeScenarioCycleState CompleteFourteenthDecision()
        {
            if(!CanCompleteFourteenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through415/D7F before the separate fourteenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Fourteenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(!PracticeAircraftResourceBatch.IsRecordedEarlySkip(decision.Fleets,slot*492))throw new NotSupportedException("Compared D80 scheduler admits only existing early-return kinds.");
            if(poll.Next.BatchStart!=60||poll.Next.CompletedCycles!=13)throw new NotSupportedException("Compared D80 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterFourteenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579d80,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanCompleteFifteenthDecision{get{return TimingScale==1000&&Current.Visit==447&&Current.Phase==0x13579d9f&&Current.Cursor==56&&Current.Cycles==14;}}
        internal PracticeScenarioCycleState CompleteFifteenthDecision()
        {
            if(!CanCompleteFifteenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through447/D9F before the separate fifteenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Fifteenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(!PracticeAircraftResourceBatch.IsRecordedEarlySkip(decision.Fleets,slot*492))throw new NotSupportedException("Compared DA0 scheduler admits only existing early-return kinds.");
            if(poll.Next.BatchStart!=64||poll.Next.CompletedCycles!=14)throw new NotSupportedException("Compared DA0 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterFifteenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579da0,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanCompleteSixteenthDecision{get{return TimingScale==1000&&Current.Visit==479&&Current.Phase==0x13579dbf&&Current.Cursor==60&&Current.Cycles==15;}}
        internal PracticeScenarioCycleState CompleteSixteenthDecision()
        {
            if(!CanCompleteSixteenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through479/DBF before the separate sixteenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Sixteenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(!PracticeAircraftResourceBatch.IsRecordedEarlySkip(decision.Fleets,slot*492))throw new NotSupportedException("Compared DC0 scheduler admits only existing early-return kinds.");
            if(poll.Next.BatchStart!=68||poll.Next.CompletedCycles!=15)throw new NotSupportedException("Compared DC0 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterSixteenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579dc0,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanAdvancePostExpiry{get{return TimingScale==1000&&Current.Visit>=365&&Current.Visit<400&&Current.Visit!=383;}}
        internal PracticeScenarioCycleState AdvancePostExpiry(){if(!CanAdvancePostExpiry)throw new InvalidOperationException("Only compared366..400 unaligned continuation.");return AdvanceUnaligned(CycleSegment.PostExpiry);}
        internal bool CanCompleteThirteenthDecision{get{return TimingScale==1000&&Current.Visit==383&&Current.Phase==0x13579d5f&&Current.Cursor==48&&Current.Cycles==12;}}
        internal PracticeScenarioCycleState CompleteThirteenthDecision()
        {
            if(!CanCompleteThirteenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through383/D5F before the separate thirteenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Thirteenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared D60 scheduler visits installations only.");
            if(poll.Next.BatchStart!=56||poll.Next.CompletedCycles!=12)throw new NotSupportedException("Compared D60 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterThirteenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579d60,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanAdvanceComparedLate{get{return TimingScale==1000&&Current.Visit>=288&&Current.Visit<365&&Current.Visit!=319&&Current.Visit!=351;}}
        internal PracticeScenarioCycleState AdvanceComparedLate(){if(!CanAdvanceComparedLate)throw new InvalidOperationException("Only comparedlateunaligned range.");return AdvanceUnaligned(CycleSegment.Later);}
        internal bool CanCompleteEleventhDecision{get{return TimingScale==1000&&Current.Visit==319&&Current.Phase==0x13579d1f&&Current.Cursor==40&&Current.Cycles==10;}}
        internal PracticeScenarioCycleState CompleteEleventhDecision()
        {
            if(!CanCompleteEleventhDecision)throw new InvalidOperationException("Complete the startup-rate caller through319/D1F before the separate eleventh AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Eleventh(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared D20 scheduler visits installations only.");
            if(poll.Next.BatchStart!=48||poll.Next.CompletedCycles!=10)throw new NotSupportedException("Compared D20 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterEleventhAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579d20,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanCompleteTwelfthDecision{get{return TimingScale==1000&&Current.Visit==351&&Current.Phase==0x13579d3f&&Current.Cursor==44&&Current.Cycles==11;}}
        internal PracticeScenarioCycleState CompleteTwelfthDecision()
        {
            if(!CanCompleteTwelfthDecision)throw new InvalidOperationException("Complete the startup-rate caller through351/D3F before the separate twelfth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Twelfth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared D40 scheduler visits installations only.");
            if(poll.Next.BatchStart!=52||poll.Next.CompletedCycles!=11)throw new NotSupportedException("Compared D40 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterTwelfthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579d40,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanCompleteTenthDecision{get{return TimingScale==1000&&Current.Visit==287&&Current.Phase==0x13579cff&&Current.Cursor==36&&Current.Cycles==9;}}
        internal PracticeScenarioCycleState CompleteTenthDecision()
        {
            if(!CanCompleteTenthDecision)throw new InvalidOperationException("Complete the startup-rate caller through287/CFF before the separate tenth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Tenth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared D00 scheduler visits installations only.");
            if(poll.Next.BatchStart!=44||poll.Next.CompletedCycles!=9)throw new NotSupportedException("Compared D00 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterTenthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579d00,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanAdvanceNinthTail{get{return TimingScale==1000&&Current.Visit>=266&&Current.Visit<287;}}
        internal PracticeScenarioCycleState AdvanceNinthTail(){if(!CanAdvanceNinthTail)throw new InvalidOperationException("Only separate267..287 beforeD00.");return AdvanceUnaligned(CycleSegment.NinthTail);}
        internal bool CanAdvanceNinthCycle{get{return TimingScale==1000&&Current.Visit>=256&&Current.Visit<266;}}
        internal bool CanCompleteNinthDecision{get{return TimingScale==1000&&Current.Visit==255&&Current.Phase==0x13579cdf&&Current.Cursor==32&&Current.Cycles==8;}}
        internal PracticeScenarioCycleState AdvanceNinthCycle(){if(!CanAdvanceNinthCycle)throw new InvalidOperationException("Only private257..266 continuation.");return AdvanceUnaligned(CycleSegment.Ninth);}
        internal PracticeScenarioCycleState CompleteNinthDecision()
        {
            if(!CanCompleteNinthDecision)throw new InvalidOperationException("Complete the startup-rate caller through255/CDF before the separate ninth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Ninth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared CE0 scheduler visits installations only.");
            if(poll.Next.BatchStart!=40||poll.Next.CompletedCycles!=8)throw new NotSupportedException("Compared CE0 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterNinthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579ce0,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal bool CanAdvanceEighthCycle{get{return TimingScale==1000&&Current.Visit>=224&&Current.Visit<255;}}
        internal PracticeScenarioCycleState AdvanceEighthCycle()
        {
            if(!CanAdvanceEighthCycle)throw new InvalidOperationException("Only separate scenario225..255 continuation.");
            return AdvanceUnaligned(CycleSegment.Eighth);
        }
        internal bool CanAdvanceSixthCycle{get{return TimingScale==1000&&Current.Visit>=165&&Current.Visit<191;}}
        internal bool CanCompleteSeventhDecision{get{return TimingScale==1000&&Current.Visit==191&&Current.Phase==0x13579c9f&&Current.Cursor==24&&Current.Cycles==6;}}
        internal PracticeScenarioCycleState AdvanceSixthCycle()
        {
            if(!CanAdvanceSixthCycle)throw new InvalidOperationException("Only separate startup1000 sixth-cycle cores166..191.");
            return AdvanceUnaligned(CycleSegment.Sixth);
        }
        internal bool CanAdvanceFiringWindow{get{return TimingScale==1000&&Current.Visit>=160&&Current.Visit<165;}}
        internal PracticeScenarioCycleState AdvanceFiringWindow()
        {
            if(!CanAdvanceFiringWindow)throw new InvalidOperationException("Only separate startup1000 firing-boundary cores161..165.");
            return AdvanceUnaligned(CycleSegment.FiringWindow);
        }
        internal PracticeScenarioCycleState AdvanceThirdCycle()
        {
            if(!CanAdvanceThirdCycle)throw new InvalidOperationException("Complete C20, then advance only through the compared C3F core.");
            return AdvanceUnaligned(CycleSegment.Third);
        }
        internal PracticeScenarioCycleState AdvanceThirdTo(int visit)
        {
            if(!CanAdvanceThirdCycle||visit<Current.Visit||visit>LastThirdVisit)throw new ArgumentOutOfRangeException("visit");
            var next=this;while(next.Current.Visit<visit)next=next.AdvanceThirdCycle();return next;
        }
        PracticeScenarioCycleState AdvanceUnaligned(CycleSegment segment)
        {
            var old=Current;uint phase=new OriginalPracticePhase(old.Phase).Advance(0).Value,clock=unchecked(old.Clock+40);
            if((phase&31)==0)throw new NotSupportedException("Aligned AI decisions require their separate compared action; the third decision is unsupported.");
            byte[] fleets=old.CopyRegion("Fleets"),ships=old.CopyRegion("Ships"),terrain=old.CopyRegion("Terrain"),secondary=old.CopyRegion("SecondaryObjects");
            var shared=new PracticeAiSharedBacking(old.CopyRegion("Shared"));var schedule=new PracticeFleetScheduler(old.Cursor,old.Cycles);int waypoint=old.Waypoint,moved=0,resources=0;var visited=new List<int>();
            byte[] rows=null;fleets=visibility.Apply(fleets,0,0,0,0,old.SelectedFleet).CopyFleetPool();if(segment==CycleSegment.Seventh||segment==CycleSegment.Eighth||segment==CycleSegment.Ninth||segment==CycleSegment.NinthTail||segment==CycleSegment.Later||segment==CycleSegment.PostExpiry||segment==CycleSegment.LaterImpact||segment==CycleSegment.AfterImpact||segment==CycleSegment.PlayerWorld||segment==CycleSegment.PlayerFollow||segment==CycleSegment.PlayerTail||segment==CycleSegment.PlayerImpact){var nav=segment==CycleSegment.PlayerImpact?PracticeScenarioRoutePrephase.ApplyPlayerImpact(old,fleets,terrain,shared,clock):segment==CycleSegment.PlayerTail?PracticeScenarioRoutePrephase.ApplyPlayerTail(old,fleets,terrain,shared,clock):segment==CycleSegment.PlayerFollow?PracticeScenarioRoutePrephase.ApplyPlayerFollow(old,fleets,terrain,shared,clock):segment==CycleSegment.PlayerWorld?PracticeScenarioRoutePrephase.ApplyPlayerWorld(old,fleets,terrain,shared,clock):segment==CycleSegment.AfterImpact?PracticeScenarioRoutePrephase.ApplyAfterImpact(old,fleets,terrain,shared,clock):segment==CycleSegment.LaterImpact?PracticeScenarioRoutePrephase.ApplyLaterImpact(old,fleets,terrain,shared,clock):segment==CycleSegment.PostExpiry?PracticeScenarioRoutePrephase.ApplyPostExpiry(old,fleets,terrain,shared,clock):segment==CycleSegment.Later?PracticeScenarioRoutePrephase.ApplyComparedLate(old,fleets,terrain,shared,clock):segment==CycleSegment.NinthTail?PracticeScenarioRoutePrephase.ApplyNinthTail(old,fleets,terrain,shared,clock):segment==CycleSegment.Ninth?PracticeScenarioRoutePrephase.ApplyNinthCycle(old,fleets,terrain,shared,clock):segment==CycleSegment.Eighth?PracticeScenarioRoutePrephase.ApplyEighthCycle(old,fleets,terrain,shared,clock):PracticeScenarioRoutePrephase.Apply(old,fleets,terrain,shared,clock);fleets=nav.Fleets;shared=nav.Backing;rows=nav.Rows;waypoint=nav.Waypoint;}else shared=PracticePrephaseNavigation.Evaluate(fleets,shared).Backing;
            for(int batch=0;batch<2;batch++)
            {
                var plan=schedule.TakeBatch();int[] slots=plan.CopySlots();visited.AddRange(slots);
                foreach(int slot in slots)
                {
                    int at=slot*492,kind=I(fleets,at);fleets[at+482]=255;
                    if((kind==1||kind==9)&&fleets[at+485]==1&&(schedule.CompletedCycles&15)==0)
                        for(int m=0;m<6;m++){uint p=BitConverter.ToUInt32(fleets,at+16+m*4);if(p==0||I(ships,Unit(p)*268)==0)continue;if(PracticeInstallationRepair.StepOffscreen(ships,fleets,slot,Unit(p)).Changed)throw new NotSupportedException("Positive repair is outside this healthy first-cycle profile.");}
                    // Original427732..427748 caller return, AFTER healthy repair.
                    if((kind==1||kind==9)&&fleets[at+485]==1&&(schedule.CompletedCycles&1)==0)continue;
                    //427A76..427CCF: a kind1/state0/substate0 fleet with an
                    //empty head returns at427CCF, including flag1 on odd cycles.
                    //Keep the movement leaf's existing flag2/3 guard unchanged.
                    if(kind==1&&fleets[at+485]==1&&W(fleets,at+40)==-1&&I(fleets,at+472)==0&&I(fleets,at+476)==0)continue;
                    if(PracticeAircraftResourceBatch.IsRecordedEarlySkip(fleets,at))continue;
                    if(kind==1){var step=new PracticeMovementState(fleets,terrain,shared.CopyMovementAuxiliary(),old.SelectedFleet,waypoint).Step(slot);fleets=step.State.CopyFleetPool();shared=shared.WithMovementAuxiliary(step.State.CopyAuxiliary());waypoint=step.State.SelectedWaypoint;if(step.Outcome==PracticeMovementOutcome.Moved)moved++;}
                    else if(kind==9){if((segment==CycleSegment.Seventh||segment==CycleSegment.Eighth||segment==CycleSegment.Ninth||segment==CycleSegment.NinthTail||segment==CycleSegment.Later||segment==CycleSegment.PostExpiry||segment==CycleSegment.LaterImpact||segment==CycleSegment.AfterImpact||segment==CycleSegment.PlayerWorld||segment==CycleSegment.PlayerFollow||segment==CycleSegment.PlayerTail||segment==CycleSegment.PlayerImpact)&&W(fleets,at+40)!=-1){var step=new PracticeMovementState(fleets,terrain,shared.CopyMovementAuxiliary(),old.SelectedFleet,waypoint).StepScenarioSubmarine(slot);fleets=step.State.CopyFleetPool();shared=shared.WithMovementAuxiliary(step.State.CopyAuxiliary());waypoint=step.State.SelectedWaypoint;if(step.Outcome==PracticeMovementOutcome.Moved)moved++;}else if(W(fleets,at+40)!=-1||I(fleets,at+472)!=0||I(fleets,at+476)!=0)throw new NotSupportedException("Only empty-waypoint submarines are compared here.");}
                    else if(kind==3&&(segment==CycleSegment.Eighth||segment==CycleSegment.Ninth||segment==CycleSegment.NinthTail||segment==CycleSegment.Later||segment==CycleSegment.PostExpiry||segment==CycleSegment.LaterImpact||segment==CycleSegment.AfterImpact||segment==CycleSegment.PlayerWorld||segment==CycleSegment.PlayerFollow||segment==CycleSegment.PlayerTail||segment==CycleSegment.PlayerImpact)){
                        int members=ConsumeEighthHelicopter(ships,fleets,slot);resources+=members;
                        var prefix=new PracticeAircraftResourceBatchResult(ships,fleets,old.CopyRegion("Participants"),old.CopyRegion("Effects"),schedule,members,0,old.LaunchSignalWord,old.Random);
                        var air=PracticeAircraftWaypointBatch.CompleteAfterResources(prefix,shared.CopyMovementAuxiliary(),slot,waypoint,new System.Drawing.Point(W(fleets,at+12),W(fleets,at+14)),old.SelectedFleet);
                        fleets=air.Batch.CopyFleetPool();shared=shared.WithMovementAuxiliary(air.CopyAuxiliary());waypoint=air.SelectedWaypoint;if(air.Outcome==PracticeAircraftWaypointOutcome.Moved)moved++;
                    }
                    else if(kind==5){
                        if((segment==CycleSegment.Seventh||segment==CycleSegment.Eighth||segment==CycleSegment.Ninth||segment==CycleSegment.NinthTail||segment==CycleSegment.Later||segment==CycleSegment.PostExpiry||segment==CycleSegment.LaterImpact||segment==CycleSegment.AfterImpact||segment==CycleSegment.PlayerWorld||segment==CycleSegment.PlayerFollow||segment==CycleSegment.PlayerTail||segment==CycleSegment.PlayerImpact)&&(slot!=120&&slot!=122))throw new NotSupportedException("Only separately compared AWACS120/122.");
                        int members=ConsumeResource(ships,fleets,slot,segment);resources+=members;
                        if(segment==CycleSegment.Seventh||segment==CycleSegment.Eighth||segment==CycleSegment.Ninth||segment==CycleSegment.NinthTail||segment==CycleSegment.Later||segment==CycleSegment.PostExpiry||segment==CycleSegment.LaterImpact||segment==CycleSegment.AfterImpact||segment==CycleSegment.PlayerWorld||segment==CycleSegment.PlayerFollow||segment==CycleSegment.PlayerTail||segment==CycleSegment.PlayerImpact){
                            var prefix=new PracticeAircraftResourceBatchResult(ships,fleets,old.CopyRegion("Participants"),old.CopyRegion("Effects"),schedule,members,0,old.LaunchSignalWord,old.Random);
                            var air=PracticeAircraftWaypointBatch.CompleteAfterResources(prefix,shared.CopyMovementAuxiliary(),slot,waypoint,new System.Drawing.Point(W(fleets,at+12),W(fleets,at+14)),old.SelectedFleet);
                            fleets=air.Batch.CopyFleetPool();shared=shared.WithMovementAuxiliary(air.CopyAuxiliary());waypoint=air.SelectedWaypoint;if(air.Outcome==PracticeAircraftWaypointOutcome.Moved)moved++;
                        }
                    }
                    else throw new NotSupportedException("Uncompared first-cycle fleet mode at slot "+slot+" kind "+kind);
                }
                RequireNoSecondaryContact(fleets,secondary,slots);schedule=plan.Next;
            }
            var flight=segment==CycleSegment.PlayerImpact?PracticeScenarioFlightFrame.ApplyPlayerImpact(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.PlayerTail?PracticeScenarioFlightFrame.ApplyPlayerTail(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.PlayerFollow?PracticeScenarioFlightFrame.ApplyPlayerFollow(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.PlayerWorld?PracticeScenarioFlightFrame.ApplyPlayerWorld(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.AfterImpact?PracticeScenarioFlightFrame.ApplyAfterImpact(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.LaterImpact?PracticeScenarioFlightFrame.ApplyLaterImpact(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.PostExpiry?PracticeScenarioFlightFrame.ApplyPostExpiry(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Later?PracticeScenarioFlightFrame.ApplyComparedLate(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.NinthTail?PracticeScenarioFlightFrame.ApplyNinthTail(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Ninth?PracticeScenarioFlightFrame.ApplyNinthCycle(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Eighth?PracticeScenarioFlightFrame.ApplyEighthCycle(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Seventh?PracticeScenarioFlightFrame.ApplySeventhCycle(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Sixth?PracticeScenarioFlightFrame.ApplySixthCycle(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.FiringWindow?PracticeScenarioFlightFrame.ApplyFiringWindow(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Fifth?PracticeScenarioFlightFrame.ApplyFifthCycle(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Fourth?PracticeScenarioFlightFrame.ApplyFourthCycle(Startup.Programs,old,fleets,ships,clock,phase):segment==CycleSegment.Third?(TimingScale==1000?PracticeScenarioFlightFrame.ApplyStartupRate(Startup.Programs,old,fleets,ships,clock,phase):PracticeScenarioFlightFrame.Apply(Startup.Programs,old,fleets,ships,clock,phase)):null;
            if(flight!=null){fleets=flight.CopyRegion("Fleets");ships=flight.CopyRegion("Ships");}
            fleets=visibility.Apply(fleets,0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,fleets,ships,shared,schedule,clock,phase,waypoint,visited.ToArray(),moved,resources,flight,rows));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState CompleteNextDecision()
        {
            if(!CanCompleteNextDecision)throw new InvalidOperationException("Finish exactly the first world cycle before the single compared next AI decision.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Second(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("The compared second aligned core visits installations only.");
            if(poll.Next.BatchStart!=12||poll.Next.CompletedCycles!=1)throw new NotSupportedException("Second aligned scheduler profile changed.");
            byte[] fleets=visibility.Apply(decision.Fleets,0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState CompleteFourthDecision()
        {
            if(!CanCompleteFourthDecision)throw new InvalidOperationException("Complete the startup-rate caller through95/C3F before the separate fourth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Fourth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared C40 scheduler visits installations only.");
            if(poll.Next.BatchStart!=20||poll.Next.CompletedCycles!=3)throw new NotSupportedException("Compared C40 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterFourthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579c40,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState CompleteFifthDecision()
        {
            if(!CanCompleteFifthDecision)throw new InvalidOperationException("Complete the startup-rate caller through127/C5F before the separate fifth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Fifth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared C60 scheduler visits installations only.");
            if(poll.Next.BatchStart!=24||poll.Next.CompletedCycles!=4)throw new NotSupportedException("Compared C60 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterFifthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579c60,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState CompleteSixthDecision()
        {
            if(!CanCompleteSixthDecision)throw new InvalidOperationException("Complete the startup-rate caller through159/C7F before the separate sixth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Sixth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared C80 scheduler visits installations only.");
            if(poll.Next.BatchStart!=28||poll.Next.CompletedCycles!=5)throw new NotSupportedException("Compared C80 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterSixthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579c80,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState CompleteSeventhDecision()
        {
            if(!CanCompleteSeventhDecision)throw new InvalidOperationException("Complete the startup-rate caller through191/C9F before the separate seventh AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Seventh(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared CA0 scheduler visits installations only.");
            if(poll.Next.BatchStart!=32||poll.Next.CompletedCycles!=6)throw new NotSupportedException("Compared CA0 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterSeventhAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579ca0,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState CompleteEighthDecision()
        {
            if(!CanCompleteEighthDecision)throw new InvalidOperationException("Complete the startup-rate caller through223/CBF before the separate eighth AI core.");
            var old=Current;var decision=PracticeScenarioOwnerEngine.Eighth(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(I(decision.Fleets,slot*492)!=2)throw new NotSupportedException("Compared CC0 scheduler visits installations only.");
            if(poll.Next.BatchStart!=36||poll.Next.CompletedCycles!=7)throw new NotSupportedException("Compared CC0 scheduler endpoint.");
            var flight=PracticeScenarioFlightFrame.ApplyAfterEighthAI(Startup.Programs,old,decision.Fleets,decision.Ships,old.Clock+40,0x13579cc0,decision.Random,decision.Orders);
            byte[] fleets=visibility.Apply(flight.CopyRegion("Fleets"),0,0,0,0,old.SelectedFleet).CopyFleetPool();
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,decision,fleets,poll.Next,slots,flight));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState CompleteRequests()
        {
            if(!CanCompleteRequests)throw new InvalidOperationException("Complete exactly the following world cycle before the one compared C20 request core.");
            var old=Current;var core=TimingScale==1000?PracticeScenarioRequestCore.ApplyStartupRate(Startup,old):PracticeScenarioRequestCore.Apply(Startup,old);
            var poll=new PracticeFleetScheduler(old.Cursor,old.Cycles).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            byte[] fleets=core.CopyProducerRegion("Fleets");
            foreach(int slot in slots)if(I(fleets,slot*492)!=2)throw new NotSupportedException("The compared third aligned core visits installations only.");
            if(poll.Next.BatchStart!=16||poll.Next.CompletedCycles!=2)throw new NotSupportedException("Third aligned scheduler profile changed.");
            var records=new List<PracticeScenarioCycleRecord>(history);records.Add(new PracticeScenarioCycleRecord(old,core,poll.Next,slots));
            return new PracticeScenarioCycleState(Startup,visibility,records,TimingScale);
        }
        internal PracticeScenarioCycleState AdvanceTo(int visit)
        {
            if(visit<Current.Visit||visit>=MaximumVisits)throw new ArgumentOutOfRangeException("visit","Choose a following compared visit from the applied record through31.");
            var next=this;while(next.Current.Visit<visit)next=next.Advance();return next;
        }
        internal PracticeScenarioCycleState WithStartupRate()
        {
            if(Current.Visit!=0||history.Count!=1)throw new InvalidOperationException("Choose the startup timing profile only on an initial copied core.");
            return new PracticeScenarioCycleState(Startup,visibility,new List<PracticeScenarioCycleRecord>(history),1000);
        }
        internal PracticeScenarioCycleState Reset(){return new PracticeScenarioCycleState(Startup,visibility,new List<PracticeScenarioCycleRecord>{history[0]},TimingScale);}
    }
}
