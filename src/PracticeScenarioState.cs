using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace FleetLab
{
    internal enum PracticeScenarioStage { Cold, Initialized, Deadline, Arrived, Repeat, Decision }

    // An owned comparison record. Inspector selection never changes this data.
    internal sealed class PracticeScenarioRecord
    {
        readonly Dictionary<string,byte[]> regions;
        readonly byte[] runtime,bank,candidates;
        readonly uint[] counters;
        internal readonly PracticeScenarioStage Stage;
        internal readonly string Label;
        internal readonly uint Clock,Random,Phase,GlobalNextFleet;
        internal readonly int Boundary,PendingEvents,SelectedFleet,SelectedUnit,Waypoint;
        internal readonly int MemberVisits,GoalEmissions,ServiceDestinations,RouteRequests;
        internal PracticeScenarioRecord(PracticeScenarioStartup basis,PracticeGeneratedReinforcements convoys,PracticeScenarioDecision decision,PracticeScenarioStage stage,int boundary)
        {
            Stage=stage;Boundary=boundary;bool cold=stage==PracticeScenarioStage.Cold;
            regions=new Dictionary<string,byte[]>();foreach(string name in PracticeOrdinarySetupState.RegionNames)regions.Add(name,cold?basis.CopyColdRegion(name):basis.CopyRegion(name));
            Clock=convoys==null?PracticeScenarioStartup.SourceClock:convoys.Clock;
            Random=decision!=null?decision.Random:convoys!=null?convoys.RandomState:cold?basis.ColdRandomState:basis.RandomState;
            Phase=decision!=null?32:PracticeScenarioStartup.SuppliedPhase;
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
            Label=stage==PracticeScenarioStage.Cold?"Cold map setup":stage==PracticeScenarioStage.Initialized?"Roster, bank and AI initialized":stage==PracticeScenarioStage.Decision?"First default AI decision":
                "Arrival "+boundary+" / "+(stage==PracticeScenarioStage.Deadline?"exact deadline":stage==PracticeScenarioStage.Arrived?"deadline + 1 ms":"same-clock repeat");
        }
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
        internal ReadOnlyCollection<PracticeScenarioRecord> History {get{return history;}}
        internal PracticeScenarioRecord Current {get{return history[history.Count-1];}}
        internal int Arrivals {get{return convoys==null?0:convoys.CreatedFleetCount;}}
        internal bool CanInitialize {get{return Current.Stage==PracticeScenarioStage.Cold;}}
        internal bool CanArrive {get{return convoys!=null&&convoys.PendingEvents>0&&Current.Stage!=PracticeScenarioStage.Decision;}}
        internal bool CanDecide {get{return convoys!=null&&convoys.PendingEvents==0&&Current.Stage!=PracticeScenarioStage.Decision;}}
        PracticeScenarioState(PracticeScenarioStartup startup,PracticeGeneratedReinforcements c,List<PracticeScenarioRecord> records){Startup=startup;convoys=c;history=records.AsReadOnly();}
        internal static PracticeScenarioState Create(string programs,byte[] map,byte[] presets,uint seed)
        {
            PracticeScenarioResources.Policy(programs);
            var startup=PracticeScenarioStartup.Create(programs,map,presets,seed);
            return new PracticeScenarioState(startup,null,new List<PracticeScenarioRecord>{new PracticeScenarioRecord(startup,null,null,PracticeScenarioStage.Cold,0)});
        }
        internal PracticeScenarioState Initialize()
        {
            if(!CanInitialize)throw new InvalidOperationException("Initialization already applied. Reset for another comparison.");
            var c=PracticeGeneratedReinforcements.FromScenarioStartup(PracticeReinforcementTables.Load(Startup.Programs),Startup);
            var records=new List<PracticeScenarioRecord>(history);records.Add(new PracticeScenarioRecord(Startup,c,null,PracticeScenarioStage.Initialized,0));
            return new PracticeScenarioState(Startup,c,records);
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
            return new PracticeScenarioState(Startup,c,records);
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
            records.Add(new PracticeScenarioRecord(Startup,convoys,d,PracticeScenarioStage.Decision,8));
            return new PracticeScenarioState(Startup,convoys,records);
        }
        internal PracticeScenarioState Reset(){var basis=Startup.Recreate();return new PracticeScenarioState(basis,null,new List<PracticeScenarioRecord>{new PracticeScenarioRecord(basis,null,null,PracticeScenarioStage.Cold,0)});}
    }
}
