using System;
namespace FleetLab
{
    internal sealed class PracticeScenarioLaterImpactState
    {
        readonly PracticeScenarioCallerState start;
        internal readonly PracticeScenarioCallerState Caller;
        internal bool CanAdvance{get{return Caller.Current.World.Visit<480;}}
        internal static PracticeScenarioLaterImpactState Load(string programs,uint seed)
        {
            var prior=PracticeScenarioSupportState.Load(programs,seed).AdvanceTo(365).Caller;
            return Create(PracticeScenarioAfterExpiryState.Create(prior).AdvanceTo(400).Caller);
        }
        internal int NextBoundary{get{foreach(int visit in new[]{416,448,454,455,456,462,463,479,480})if(visit>Caller.Current.World.Visit)return visit;return 480;}}
        internal static PracticeScenarioLaterImpactState Create(PracticeScenarioCallerState caller)
        {
            if(caller==null||caller.WorldState.TimingScale!=1000||caller.Current.World.Visit!=400||caller.Current.World.Phase!=0x13579d70||caller.History.Count!=401)throw new NotSupportedException("Only separately compared startup1000 core400 boundary.");
            return new PracticeScenarioLaterImpactState(caller,caller);
        }
        PracticeScenarioLaterImpactState(PracticeScenarioCallerState start,PracticeScenarioCallerState caller){this.start=start;Caller=caller;}
        internal PracticeScenarioLaterImpactState Advance(){if(!CanAdvance)throw new InvalidOperationException("Stop480 before unverified continuation.");return new PracticeScenarioLaterImpactState(start,Caller.CanCompleteFourteenthDecision?Caller.CompleteFourteenthDecision():Caller.CanCompleteFifteenthDecision?Caller.CompleteFifteenthDecision():Caller.CanCompleteSixteenthDecision?Caller.CompleteSixteenthDecision():Caller.AdvanceLaterImpact());}
        internal PracticeScenarioLaterImpactState AdvanceTo(int target){if(target<Caller.Current.World.Visit||target>480)throw new ArgumentOutOfRangeException("target");var state=this;while(state.Caller.Current.World.Visit<target)state=state.Advance();return state;}
        internal PracticeScenarioLaterImpactState Reset(){return new PracticeScenarioLaterImpactState(start,start);}
    }
}
