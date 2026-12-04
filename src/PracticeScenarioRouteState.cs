using System;
namespace FleetLab
{
    internal sealed class PracticeScenarioRouteState
    {
        readonly PracticeScenarioCallerState start;
        internal readonly PracticeScenarioCallerState Caller;
        internal bool CanAdvance{get{return Caller.Current.World.Visit<223;}}
        internal static bool CanCreate(PracticeScenarioCallerState state){return state!=null&&state.WorldState.TimingScale==1000&&state.Current.World.Visit==165&&state.Current.World.Phase==0x13579c85&&state.History.Count==166;}
        internal static PracticeScenarioRouteState Create(PracticeScenarioCallerState state){if(!CanCreate(state))throw new NotSupportedException("Start only from the compared startup1000 core165.");return new PracticeScenarioRouteState(state,state);}
        PracticeScenarioRouteState(PracticeScenarioCallerState start,PracticeScenarioCallerState caller){this.start=start;Caller=caller;}
        internal PracticeScenarioRouteState Advance()
        {
            if(!CanAdvance)throw new InvalidOperationException("Route comparison stops223 before the next AI boundary.");
            var next=Caller.CanAdvanceSixthCycle?Caller.AdvanceSixthCycle():Caller.CanCompleteSeventhDecision?Caller.CompleteSeventhDecision():Caller.CanAdvanceSeventhCycle?Caller.AdvanceSeventhCycle():null;
            if(next==null)throw new NotSupportedException("Uncompared route continuation phase.");return new PracticeScenarioRouteState(start,next);
        }
        internal PracticeScenarioRouteState AdvanceTo(int target){if(target<Caller.Current.World.Visit||target>223)throw new ArgumentOutOfRangeException("target");var state=this;while(state.Caller.Current.World.Visit<target)state=state.Advance();return state;}
        internal PracticeScenarioRouteState Reset(){return new PracticeScenarioRouteState(start,start);}
    }
}
