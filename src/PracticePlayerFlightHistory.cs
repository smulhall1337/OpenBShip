using System;using System.IO;
namespace FleetLab {
    // A separate sequence preserves the earlier world-history544 entry and cap.
    internal sealed class PracticePlayerFlightHistory {
        internal readonly PracticeScenarioCallerState Parent,Caller;internal readonly bool Near;
        internal int Visit {get{return Caller.Current.World.Visit;}}
        internal bool CanAdvance {get{return Visit<603;}}
        internal int ComparedStates {get{return Visit-512;}}
        internal int NextCheckpoint {get{foreach(int n in new[]{544,559,576,603})if(n>Visit)return n;return 603;}}
        internal PracticePlayerFlightHistory(PracticeScenarioCallerState parent,bool near){var input=new PracticePlayerWorldHistory(parent,near);Parent=parent;Near=near;Caller=input.Caller;}
        PracticePlayerFlightHistory(PracticePlayerFlightHistory before,PracticeScenarioCallerState caller){Parent=before.Parent;Near=before.Near;Caller=caller;Verify(caller.Current,Near);}
        internal static PracticeScenarioCallerState Advance(PracticeScenarioCallerState state){
            if(state==null)throw new ArgumentNullException("state");int visit=state.Current.World.Visit;
            if(visit>=512&&visit<544)return PracticePlayerWorldHistory.Advance(state);
            if(visit>=544&&visit<559)return state.AdvancePlayerTail();
            if(visit==575)return state.CompleteNineteenthDecision();
            if(visit>=559&&visit<603)return state.AdvancePlayerImpact();
            throw new NotSupportedException("This separate player-flight comparison stops at603.");
        }
        internal PracticePlayerFlightHistory Step(){return new PracticePlayerFlightHistory(this,Advance(Caller));}
        internal PracticePlayerFlightHistory ToNextCheckpoint(){var state=this;int target=NextCheckpoint;while(state.Visit<target)state=state.Step();return state;}
        internal PracticePlayerFlightHistory ToLast(){var state=this;while(state.CanAdvance)state=state.Step();return state;}
        internal PracticePlayerFlightHistory Reset(){return new PracticePlayerFlightHistory(Parent,Near);}
        internal PracticeScenarioCycleRecord Snapshot(int visit){if(visit<512||visit>Visit)throw new ArgumentOutOfRangeException("visit");return Caller.History[visit].World;}
        internal static void Verify(PracticeScenarioCallerRecord record,bool near){
            if(record.World.Visit<=544){PracticePlayerWorldHistory.Verify(record,near);return;}
            var w=record.World;int visit=w.Visit;if(visit<545||visit>603)throw new NotSupportedException("Compared flight545..603 only.");
            foreach(string name in PracticeScenarioCycleGoldens.Pools)if(PracticeScenarioResources.Hash(w.CopyRegion(name))!=PracticePlayerFlightGoldens.Expected(near,visit,name))throw new InvalidDataException("Original flight comparison failed at "+visit+" / "+name);
            string meta=w.Clock+","+w.Phase+","+w.Random+","+w.Cursor+","+w.Cycles;
            if(meta!=PracticePlayerFlightGoldens.Metadata(near,visit)||record.Body.PreviousMilliseconds+40!=w.Clock||record.Body.CurrentMilliseconds!=w.Clock||record.Body.GameMilliseconds!=w.Clock||record.Body.DeltaMilliseconds!=40||record.Completed.DeltaMilliseconds!=40)throw new InvalidDataException("Original flight caller/header differs at "+visit);
        }
    }
}
