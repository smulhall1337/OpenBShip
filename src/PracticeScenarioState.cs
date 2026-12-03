using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace FleetLab
{
    internal enum PracticeScenarioStage { Cold, Initialized, Deadline, Arrived, Repeat, Decision, Core, Following }

    // An owned comparison record. Inspector selection never changes this data.
    internal sealed class PracticeScenarioRecord
    {
        readonly Dictionary<string,byte[]> regions;
        readonly byte[] runtime,bank,candidates,shared;
        readonly uint[] counters;
        internal readonly PracticeScenarioStage Stage;
        internal readonly string Label;
        internal readonly uint Clock,Random,Phase,GlobalNextFleet;
        internal readonly uint? PrefixMarkerAfter;
        internal readonly int Boundary,PendingEvents,SelectedFleet,SelectedUnit,Waypoint;
        internal readonly int MemberVisits,GoalEmissions,ServiceDestinations,RouteRequests;
        internal readonly int WorldCursor,VisibilityChanges;internal readonly bool CoversFirstWorldCore;
        internal PracticeScenarioRecord(PracticeScenarioStartup basis,PracticeGeneratedReinforcements convoys,PracticeScenarioDecision decision,PracticeScenarioStage stage,int boundary,uint? carriedPhase=null)
        {
            Stage=stage;Boundary=boundary;bool cold=stage==PracticeScenarioStage.Cold;
            regions=new Dictionary<string,byte[]>();foreach(string name in PracticeOrdinarySetupState.RegionNames)regions.Add(name,cold?basis.CopyColdRegion(name):basis.CopyRegion(name));
            Clock=convoys==null?PracticeScenarioStartup.SourceClock:convoys.Clock;
            Random=decision!=null?decision.Random:convoys!=null?convoys.RandomState:cold?basis.ColdRandomState:basis.RandomState;
            Phase=carriedPhase??(decision!=null?32:PracticeScenarioStartup.SuppliedPhase);PrefixMarkerAfter=carriedPhase.HasValue?(uint?)0:null;
            GlobalNextFleet=convoys!=null?convoys.NextFleetIndex:(uint)basis.FirstFreeFleet;
            PendingEvents=cold?0:convoys==null?8:convoys.PendingEvents;
            SelectedFleet=cold?0:basis.SelectedFleet;SelectedUnit=cold?0:basis.SelectedUnit;Waypoint=decision==null?0:decision.Waypoint;
            counters=basis.CopyOwnerCounters();bank=cold?new byte[0]:basis.CopyBank();runtime=cold?new byte[0]:basis.Ai.CopyRuntime();candidates=new byte[0];
            if(convoys!=null)
            {
                regions["Ships"]=convoys.CopyShipPool();regions["Fleets"]=convoys.CopyFleetPool();runtime=convoys.CopyRuntimePool();
                bank=new byte[128];for(int owner=0;owner<4;owner++){counters[owner+1]=convoys.OwnerCounter(owner);for(int slot=0;slot<4;slot++){
                    BitConverter.GetBytes(convoys.DeadlineAt(owner,slot)).CopyTo(bank,(owner*4+slot)*4);
                    BitConverter.GetBytes(convoys.PayloadAt(owner,slot)).CopyTo(bank,64+(owner*4+slot)*4);
                }}
            }
            if(decision!=null)
            {
                regions["Ships"]=(byte[])decision.Ships.Clone();regions["Fleets"]=(byte[])decision.Fleets.Clone();regions["PrimaryOrders"]=(byte[])decision.Orders.Clone();
                runtime=(byte[])decision.Runtime.Clone();candidates=(byte[])decision.Candidates.Clone();
                MemberVisits=decision.MemberVisits;GoalEmissions=decision.GoalEmissions;ServiceDestinations=decision.ServiceDestinations;RouteRequests=decision.RouteUi;
            }
            shared=runtime.Length==0?new byte[0]:PracticeScenarioResources.DiagnosticShared(runtime);
            Label=stage==PracticeScenarioStage.Cold?"Cold map setup":stage==PracticeScenarioStage.Initialized?"Roster, bank and AI initialized":stage==PracticeScenarioStage.Decision?"First default AI decision":
                "Arrival "+boundary+" / "+(stage==PracticeScenarioStage.Deadline?"exact deadline":stage==PracticeScenarioStage.Arrived?"deadline + 1 ms":"same-clock repeat");
        }
        internal PracticeScenarioRecord(PracticeScenarioRecord previous,PracticePrephaseNavigationResult pass,uint phase)
        {
            // Shared world arrays are immutable and private; all exports clone.
            regions=previous.regions;runtime=pass.Backing.CopyTaskPool();shared=pass.Backing.CopyRegion();bank=previous.bank;candidates=previous.candidates;counters=previous.counters;
            Stage=PracticeScenarioStage.Following;Label="Following unaligned AI pass";Boundary=previous.Boundary;PendingEvents=previous.PendingEvents;
            Clock=previous.Clock;Random=previous.Random;Phase=phase;PrefixMarkerAfter=0;GlobalNextFleet=previous.GlobalNextFleet;
            SelectedFleet=previous.SelectedFleet;SelectedUnit=previous.SelectedUnit;Waypoint=previous.Waypoint;
            WorldCursor=previous.WorldCursor;VisibilityChanges=previous.VisibilityChanges;CoversFirstWorldCore=previous.CoversFirstWorldCore;
        }
        internal PracticeScenarioRecord(PracticeScenarioRecord previous,byte[] localFleets,int cursor,int changes)
        {
            regions=new Dictionary<string,byte[]>(previous.regions);regions["Fleets"]=(byte[])localFleets.Clone();
            runtime=previous.runtime;shared=previous.shared;bank=previous.bank;candidates=previous.candidates;counters=previous.counters;
            Stage=PracticeScenarioStage.Core;Label="First world core / local visibility";Boundary=previous.Boundary;PendingEvents=previous.PendingEvents;
            Clock=previous.Clock;Random=previous.Random;Phase=previous.Phase;PrefixMarkerAfter=previous.PrefixMarkerAfter;GlobalNextFleet=previous.GlobalNextFleet;
            SelectedFleet=previous.SelectedFleet;SelectedUnit=previous.SelectedUnit;Waypoint=previous.Waypoint;
            WorldCursor=cursor;VisibilityChanges=changes;CoversFirstWorldCore=true;
        }
        internal byte[] CopyShared(){if(shared.Length==0)throw new InvalidOperationException("AI records are not initialized.");return(byte[])shared.Clone();}
        internal byte[] CopyRegion(string name){byte[] b;if(name==null||!regions.TryGetValue(name,out b))throw new ArgumentException("Unknown scenario region.","name");return(byte[])b.Clone();}
        internal byte[] CopyRuntime(){return(byte[])runtime.Clone();}
        internal byte[] CopyBank(){return(byte[])bank.Clone();}
        internal byte[] CopyCandidates(){return(byte[])candidates.Clone();}
        internal uint[] CopyCounters(){return(uint[])counters.Clone();}
        internal int ActiveFleets {get{int count=0;byte[] f=regions["Fleets"];for(int n=0;n<250;n++)if(BitConverter.ToInt32(f,n*492)!=0)count++;return count;}}
        internal int ActiveUnits {get{int count=0;byte[] s=regions["Ships"];for(int n=0;n<1500;n++)if(BitConverter.ToInt32(s,n*268)!=0)count++;return count;}}
        internal int DerivedFreeFleet {get{byte[] f=regions["Fleets"];for(int n=0;n<250;n++)if(BitConverter.ToInt32(f,n*492)==0)return n;return 250;}}
        public override string ToString(){return Label+" / "+Clock+" ms";}
    }

    // Immutable action history for this bounded profile. Clock jumps are
    // diagnostic inputs; no world-frame pacing or full Practice game is run.
    internal sealed class PracticeScenarioState
    {
        readonly PracticeGeneratedReinforcements convoys;
        readonly ReadOnlyCollection<PracticeScenarioRecord> history;
        internal PracticeScenarioStartup Startup {get;private set;}
        internal uint Seed {get{return Startup.Seed;}}
        internal bool CarriesStartupPhase {get;private set;}
        internal ReadOnlyCollection<PracticeScenarioRecord> History {get{return history;}}
        internal PracticeScenarioRecord Current {get{return history[history.Count-1];}}
        internal int Arrivals {get{return convoys==null?0:convoys.CreatedFleetCount;}}
        internal bool CanInitialize {get{return Current.Stage==PracticeScenarioStage.Cold;}}
        internal bool CanArrive {get{return convoys!=null&&convoys.PendingEvents>0&&Current.Stage!=PracticeScenarioStage.Decision;}}
        internal bool CanDecide {get{return convoys!=null&&convoys.PendingEvents==0&&Current.Stage==PracticeScenarioStage.Repeat;}}
        internal bool CanFollow {get{return Current.Stage==PracticeScenarioStage.Decision||Current.Stage==PracticeScenarioStage.Core;}}
        internal bool CanCompleteCore {get{return CarriesStartupPhase&&Current.Stage==PracticeScenarioStage.Decision;}}
        PracticeScenarioState(PracticeScenarioStartup startup,PracticeGeneratedReinforcements c,List<PracticeScenarioRecord> records,bool carryPhase){Startup=startup;convoys=c;history=records.AsReadOnly();CarriesStartupPhase=carryPhase;}
        internal static PracticeScenarioState Create(string programs,byte[] map,byte[] presets,uint seed,bool carryPhase=true)
        {
            PracticeScenarioResources.Policy(programs);
            var startup=PracticeScenarioStartup.Create(programs,map,presets,seed);
            return new PracticeScenarioState(startup,null,new List<PracticeScenarioRecord>{new PracticeScenarioRecord(startup,null,null,PracticeScenarioStage.Cold,0)},carryPhase);
        }
        internal PracticeScenarioState Initialize()
        {
            if(!CanInitialize)throw new InvalidOperationException("Initialization already applied. Reset for another comparison.");
            var c=PracticeGeneratedReinforcements.FromScenarioStartup(PracticeReinforcementTables.Load(Startup.Programs),Startup);
            var records=new List<PracticeScenarioRecord>(history);records.Add(new PracticeScenarioRecord(Startup,c,null,PracticeScenarioStage.Initialized,0));
            return new PracticeScenarioState(Startup,c,records,CarriesStartupPhase);
        }
        internal PracticeScenarioState NextArrival()
        {
            if(!CanArrive)throw new InvalidOperationException("Initialize first; this study contains exactly eight arrival boundaries.");
            var records=new List<PracticeScenarioRecord>(history);int boundary=Arrivals+1;
            var c=convoys.AtNextDeadline();records.Add(new PracticeScenarioRecord(Startup,c,null,PracticeScenarioStage.Deadline,boundary));
            int before=c.CreatedFleetCount;c=c.JustAfterNextDeadline();
            if(c.CreatedFleetCount!=before+1)throw new NotSupportedException("This profile requires one arrival at each compared boundary.");
            records.Add(new PracticeScenarioRecord(Startup,c,null,PracticeScenarioStage.Arrived,boundary));
            c=c.RepeatClock();records.Add(new PracticeScenarioRecord(Startup,c,null,PracticeScenarioStage.Repeat,boundary));
            return new PracticeScenarioState(Startup,c,records,CarriesStartupPhase);
        }
        internal PracticeScenarioState FinishArrivals()
        {
            if(!CanArrive)throw new InvalidOperationException("No pending arrival boundaries.");
            var state=this;for(int n=0;state.CanArrive&&n<8;n++)state=state.NextArrival();
            if(state.Arrivals!=8||!state.CanDecide)throw new InvalidDataException("Eight compared arrivals did not complete.");return state;
        }
        internal PracticeScenarioState FirstDecision()
        {
            if(!CanDecide)throw new InvalidOperationException("Finish eight arrivals before the one admitted AI decision.");
            var d=PracticeScenarioDecision.Apply(Startup,convoys);var records=new List<PracticeScenarioRecord>(history);
            uint? phase=CarriesStartupPhase?(uint?)new OriginalPracticePhase(Current.Phase).Advance(0).Value:null;
            records.Add(new PracticeScenarioRecord(Startup,convoys,d,PracticeScenarioStage.Decision,8,phase));
            return new PracticeScenarioState(Startup,convoys,records,CarriesStartupPhase);
        }
        internal PracticeScenarioState CompleteFirstWorldCore()
        {
            if(!CanCompleteCore)throw new InvalidOperationException("Complete the carried first decision before this one compared world core.");
            if(Current.Phase!=0x13579be0||Current.WorldCursor!=0)throw new NotSupportedException("Only the first compared carried-phase core is admitted.");
            byte[] fleets=Current.CopyRegion("Fleets");var poll=new PracticeFleetScheduler(0,0).TakeWorldPoll(false);int[] slots=poll.CopySlots();
            foreach(int slot in slots)if(BitConverter.ToInt32(fleets,slot*492)!=2||fleets[slot*492+482]!=255)throw new NotSupportedException("Only the original first eight installation early-return bodies are compared here.");
            // Original2200 executes352 source bytes and whole reached callees,
            // retaining375terrain/64secondary objects and all65SCNcolumns.
            // The admitted first core holds other pools and adds the local
            // unfiltered visibility pass. No general secondary/movement skip.
            var visible=PracticeOwnerVisibilityRules.Load(Startup.Programs).Apply(fleets,0,0,0,0,91);
            var records=new List<PracticeScenarioRecord>(history);records.Add(new PracticeScenarioRecord(Current,visible.CopyFleetPool(),poll.Next.BatchStart,visible.ChangedFleets.Count));
            return new PracticeScenarioState(Startup,convoys,records,CarriesStartupPhase);
        }
        internal PracticeScenarioState FollowingSourcePass()
        {
            if(!CanFollow)throw new InvalidOperationException("Complete the first decision before the one compared following pass.");
            uint phase=new OriginalPracticePhase(Current.Phase).Advance(0).Value;
            if((phase&31)==0)throw new NotSupportedException("This continuation admits only the first unaligned owner-driver return.");
            var pass=PracticePrephaseNavigation.Evaluate(Current.CopyRegion("Fleets"),new PracticeAiSharedBacking(Current.CopyShared()));
            var records=new List<PracticeScenarioRecord>(history);records.Add(new PracticeScenarioRecord(Current,pass,phase));
            return new PracticeScenarioState(Startup,convoys,records,CarriesStartupPhase);
        }
        internal PracticeScenarioState Reset(){var basis=Startup.Recreate();return new PracticeScenarioState(basis,null,new List<PracticeScenarioRecord>{new PracticeScenarioRecord(basis,null,null,PracticeScenarioStage.Cold,0)},CarriesStartupPhase);}
    }
}
