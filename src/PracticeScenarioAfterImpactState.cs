using System;
namespace FleetLab {
    // Original2626/sealed2628, RIP B9A8...6A569; separate compared480..512 copy.
    internal sealed class PracticeScenarioAfterImpactState {
        readonly PracticeScenarioCallerState start;
        internal readonly PracticeScenarioCallerState Caller;
        internal bool CanAdvance{get{return Caller.Current.World.Visit<512;}}
        internal static PracticeScenarioAfterImpactState Load(string programs,uint seed){return Create(PracticeScenarioLaterImpactState.Load(programs,seed).AdvanceTo(480).Caller);}
        internal static PracticeScenarioAfterImpactState Create(PracticeScenarioCallerState caller){if(caller==null||caller.WorldState.TimingScale!=1000||caller.Current.World.Visit!=480||caller.Current.World.Phase!=0x13579dc0||caller.Current.World.Cursor!=68||caller.Current.World.Cycles!=15||caller.History.Count!=481)throw new NotSupportedException("Only the separately compared480/DC0 caller endpoint.");return new PracticeScenarioAfterImpactState(caller,caller);}
        PracticeScenarioAfterImpactState(PracticeScenarioCallerState first,PracticeScenarioCallerState current){start=first;Caller=current;}
        internal PracticeScenarioAfterImpactState Advance(){if(!CanAdvance)throw new InvalidOperationException("Stop512 before unverified continuation.");return new PracticeScenarioAfterImpactState(start,Caller.CanCompleteSeventeenthDecision?Caller.CompleteSeventeenthDecision():Caller.AdvanceAfterImpact());}
        internal PracticeScenarioAfterImpactState AdvanceTo(int target){if(target<Caller.Current.World.Visit||target>512)throw new ArgumentOutOfRangeException("target");var state=this;while(state.Caller.Current.World.Visit<target)state=state.Advance();return state;}
        internal PracticeScenarioAfterImpactState Reset(){return new PracticeScenarioAfterImpactState(start,start);}
    }
}
