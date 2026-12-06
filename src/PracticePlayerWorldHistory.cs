using System;
using System.IO;

namespace FleetLab {
    // Two supplied, original-compared contexts. This is not a general world loop.
    internal sealed class PracticePlayerWorldHistory {
        internal readonly PracticeScenarioCallerState Parent,Caller;
        internal readonly bool Near;
        internal int Visit { get { return Caller.Current.World.Visit; } }
        internal bool CanAdvance { get { return Visit<PracticePlayerWorldGoldens.LastVisit; } }
        internal int ComparedStates { get { return Visit-512; } }
        internal PracticePlayerWorldHistory(PracticeScenarioCallerState parent,bool near) {
            if(parent==null||parent.Seed!=0||parent.Current.World.Visit!=512)
                throw new NotSupportedException("Load the compared seed0/core512 parent.");
            foreach(string name in PracticeScenarioCycleGoldens.Pools)
                if(PracticeScenarioResources.Hash(parent.Current.World.CopyRegion(name))!=PracticePlayerWorldGoldens.Before(name))
                    throw new InvalidDataException("Original512 parent differs: "+name);
            Parent=parent;Near=near;Caller=parent.PreparePlayerWorld(near);
        }
        PracticePlayerWorldHistory(PracticePlayerWorldHistory before,PracticeScenarioCallerState caller) {
            Parent=before.Parent;Near=before.Near;Caller=caller;Verify(caller.Current,Near);
        }
        internal static PracticeScenarioCallerState Advance(PracticeScenarioCallerState state) {
            if(state==null)throw new ArgumentNullException("state");int visit=state.Current.World.Visit;
            if(visit==512)return state.AdvancePlayerWorld();
            if(visit>=513&&visit<543)return state.AdvancePlayerFollow();
            if(visit==543)return state.CompleteEighteenthDecision();
            throw new NotSupportedException("This player-command sequence stops at original-compared update544.");
        }
        internal PracticePlayerWorldHistory Step() { return new PracticePlayerWorldHistory(this,Advance(Caller)); }
        internal PracticePlayerWorldHistory ToLast() {var state=this;while(state.CanAdvance)state=state.Step();return state;}
        internal PracticePlayerWorldHistory Reset() { return new PracticePlayerWorldHistory(Parent,Near); }
        internal PracticeScenarioCycleRecord Snapshot(int visit) {
            if(visit<512||visit>Visit)throw new ArgumentOutOfRangeException("visit");return Caller.History[visit].World;
        }
        internal static void Verify(PracticeScenarioCallerRecord record,bool near) {
            var world=record.World;int visit=world.Visit;
            if(visit<513||visit>544)throw new NotSupportedException("Compared history513..544 only.");
            foreach(string name in PracticeScenarioCycleGoldens.Pools)
                if(PracticeScenarioResources.Hash(world.CopyRegion(name))!=PracticePlayerWorldGoldens.Expected(near,visit,name))
                    throw new InvalidDataException("Original comparison failed at update "+visit+" / "+name);
            string meta=world.Clock+","+world.Phase+","+world.Random+","+world.Cursor+","+world.Cycles;
            if(meta!=PracticePlayerWorldGoldens.Metadata(near,visit)||record.Body.PreviousMilliseconds+40!=world.Clock||
                    record.Body.CurrentMilliseconds!=world.Clock||record.Body.GameMilliseconds!=world.Clock||
                    record.Body.DeltaMilliseconds!=40||record.Completed.DeltaMilliseconds!=40)
                throw new InvalidDataException("Original caller/header comparison failed at update "+visit);
        }
    }
}
