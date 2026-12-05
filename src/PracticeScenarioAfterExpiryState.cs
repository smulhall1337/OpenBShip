using System;
namespace FleetLab
{
    internal sealed class PracticeScenarioAfterExpiryState
    {
        readonly PracticeScenarioCallerState start;
        internal readonly PracticeScenarioCallerState Caller;
        internal bool CanAdvance{get{return Caller.Current.World.Visit<400;}}
        internal static PracticeScenarioAfterExpiryState Create(PracticeScenarioCallerState caller)
        {
            if(caller==null||caller.WorldState.TimingScale!=1000||caller.Current.World.Visit!=365||caller.Current.World.Phase!=0x13579d4d||caller.History.Count!=366)throw new NotSupportedException("Only separately compared startup1000 core365 boundary.");
            return new PracticeScenarioAfterExpiryState(caller,caller);
        }
        PracticeScenarioAfterExpiryState(PracticeScenarioCallerState start,PracticeScenarioCallerState caller){this.start=start;Caller=caller;}
        internal PracticeScenarioAfterExpiryState Advance(){if(!CanAdvance)throw new InvalidOperationException("Stop400 before unverified continuation.");return new PracticeScenarioAfterExpiryState(start,Caller.CanCompleteThirteenthDecision?Caller.CompleteThirteenthDecision():Caller.AdvancePostExpiry());}
        internal PracticeScenarioAfterExpiryState AdvanceTo(int target){if(target<Caller.Current.World.Visit||target>400)throw new ArgumentOutOfRangeException("target");var state=this;while(state.Caller.Current.World.Visit<target)state=state.Advance();return state;}
        internal PracticeScenarioAfterExpiryState Reset(){return new PracticeScenarioAfterExpiryState(start,start);}
    }
}
