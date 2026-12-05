using System;using System.IO;
namespace FleetLab
{
    // Separate bounded continuation; the caller165 and route223 tools retain their contracts.
    internal sealed class PracticeScenarioSupportState
    {
        readonly PracticeScenarioCallerState start;
        internal readonly PracticeScenarioCallerState Caller;
        internal bool CanAdvance{get{return Caller.Current.World.Visit<365;}}
        internal static bool CanCreate(PracticeScenarioCallerState state){return state!=null&&state.WorldState.TimingScale==1000&&state.Current.World.Visit==223&&state.Current.World.Phase==0x13579cbf&&state.History.Count==224;}
        internal static PracticeScenarioSupportState Create(PracticeScenarioCallerState state){if(!CanCreate(state))throw new NotSupportedException("Start only from the compared startup1000 core223.");return new PracticeScenarioSupportState(state,state);}
        internal static PracticeScenarioSupportState Load(string programs,uint seed)
        {
            string graphics=Path.Combine(Path.GetDirectoryName(programs),"Assets/Graphics");
            var source=PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,File.ReadAllBytes(Path.Combine(graphics,"BSSB205.SCN")),File.ReadAllBytes(Path.Combine(graphics,"WORLDDOM.FLT")),seed).WithStartupRate()).AdvanceComparedTo(165);
            return Create(PracticeScenarioRouteState.Create(source).AdvanceTo(223).Caller);
        }
        PracticeScenarioSupportState(PracticeScenarioCallerState start,PracticeScenarioCallerState caller){this.start=start;Caller=caller;}
        internal PracticeScenarioSupportState Advance()
        {
            if(!CanAdvance)throw new InvalidOperationException("Support comparison stops365 before the next unverified frame.");
            var next=Caller.CanCompleteEighthDecision?Caller.CompleteEighthDecision():Caller.CanAdvanceEighthCycle?Caller.AdvanceEighthCycle():Caller.CanCompleteNinthDecision?Caller.CompleteNinthDecision():Caller.CanAdvanceNinthCycle?Caller.AdvanceNinthCycle():Caller.CanAdvanceNinthTail?Caller.AdvanceNinthTail():Caller.CanCompleteTenthDecision?Caller.CompleteTenthDecision():Caller.CanCompleteEleventhDecision?Caller.CompleteEleventhDecision():Caller.CanCompleteTwelfthDecision?Caller.CompleteTwelfthDecision():Caller.CanAdvanceComparedLate?Caller.AdvanceComparedLate():null;
            if(next==null)throw new NotSupportedException("Uncompared support continuation phase.");return new PracticeScenarioSupportState(start,next);
        }
        internal PracticeScenarioSupportState AdvanceTo(int target){if(target<Caller.Current.World.Visit||target>365)throw new ArgumentOutOfRangeException("target");var state=this;while(state.Caller.Current.World.Visit<target)state=state.Advance();return state;}
        internal int NextBoundary{get{foreach(int v in new[]{224,238,239,256,261,266,288,320,352,358,359,361,362,363,364,365})if(v>Caller.Current.World.Visit)return v;return 365;}}
        internal PracticeScenarioSupportState Reset(){return new PracticeScenarioSupportState(start,start);}
    }
}
