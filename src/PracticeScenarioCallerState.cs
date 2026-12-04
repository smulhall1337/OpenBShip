using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace FleetLab
{
    // Supported RIP B9A8...6A569: mode0 caller4109F0..410A60 and410D04
    // around the separately reconstructed362byte world core. Controlled40ms
    // samples only, primary0/network0/source rate0; no live application clock.
    internal sealed class PracticeScenarioCallerRecord
    {
        internal readonly OriginalFrameClock Before,Body,Completed;
        internal readonly PracticeScenarioCycleRecord World;
        internal readonly uint Sample;
        internal bool HasHeader{get{return Body!=null;}}
        internal PracticeScenarioCallerRecord(PracticeScenarioCycleRecord world,OriginalFrameClock initial)
        {World=world;Completed=initial;}
        internal PracticeScenarioCallerRecord(PracticeScenarioCycleRecord world,OriginalFrameClock before,OriginalFrameClock body,OriginalFrameClock completed,uint sample)
        {World=world;Before=before;Body=body;Completed=completed;Sample=sample;}
        public override string ToString(){return "Visit "+World.Visit+" / phase0x"+World.Phase.ToString("X8")+(HasHeader?" / body delta "+Body.DeltaMilliseconds:" / initial core");}
    }

    internal sealed class PracticeScenarioCallerState
    {
        readonly ReadOnlyCollection<PracticeScenarioCallerRecord> history;
        internal readonly PracticeScenarioCycleState WorldState;
        internal ReadOnlyCollection<PracticeScenarioCallerRecord> History{get{return history;}}
        internal PracticeScenarioCallerRecord Current{get{return history[history.Count-1];}}
        internal uint Seed{get{return WorldState.Seed;}}
        internal bool CanCompleteFourthDecision{get{return WorldState.CanCompleteFourthDecision;}}
        internal bool CanAdvance{get{return Current.World.Visit<95;}}
        PracticeScenarioCallerState(PracticeScenarioCycleState world,List<PracticeScenarioCallerRecord> records)
        {WorldState=world;history=records.AsReadOnly();}
        internal static PracticeScenarioCallerState FromCycle(PracticeScenarioCycleState source)
        {
            if(source==null)throw new ArgumentNullException("source");
            var world=source.Reset();var initial=world.Current;
            if(initial.Visit!=0||initial.Phase!=0x13579be0)throw new InvalidOperationException("Compared first world core required.");
            var clock=new OriginalFrameClock(0x34560000,initial.Clock,initial.Clock,0);
            return new PracticeScenarioCallerState(world,new List<PracticeScenarioCallerRecord>{new PracticeScenarioCallerRecord(initial,clock)});
        }
        internal PracticeScenarioCallerState Advance()
        {
            if(!CanAdvance)throw new InvalidOperationException("Stop at95/C3F before the fourth aligned AI decision.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);
            var body=before.BeginFrame(sample,0);
            if(body.GameMilliseconds!=unchecked(Current.World.Clock+40)||!body.WorldWaitSatisfied(sample)||body.WorldWaitSatisfied(unchecked(sample-1)))
                throw new InvalidOperationException("Controlled source caller/world sample mismatch.");
            // The existing finite volley accepts only the independently
            // compared40ms prior duration. Here it comes from the preceding
            // source caller completion, rather than a per-visit override.
            if(Current.World.Visit>=64&&body.DeltaMilliseconds!=40)
                throw new NotSupportedException("Only the compared prior-frame duration is admitted for this volley.");
            PracticeScenarioCycleState next;
            if(WorldState.CanAdvance)next=WorldState.Advance();
            else if(WorldState.CanCompleteNextDecision)next=WorldState.CompleteNextDecision();
            else if(WorldState.CanAdvanceFollowingCycle)next=WorldState.AdvanceFollowingCycle();
            else if(WorldState.CanCompleteRequests)next=WorldState.CompleteRequests();
            else if(WorldState.CanAdvanceThirdCycle)next=WorldState.AdvanceThirdCycle();
            else throw new NotSupportedException("Unreconstructed caller/body boundary.");
            if(next.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("World body disagrees with the source caller sample.");
            var completed=body.CompleteFrame();
            var records=new List<PracticeScenarioCallerRecord>(history);
            records.Add(new PracticeScenarioCallerRecord(next.Current,before,body,completed,sample));
            return new PracticeScenarioCallerState(next,records);
        }
        internal PracticeScenarioCallerState CompleteFourthDecision()
        {
            if(!CanCompleteFourthDecision)throw new InvalidOperationException("Only one compared fourth AI core after the startup-rate95endpoint.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);
            var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared caller duration/sample required.");
            var world=WorldState.CompleteFourthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("C40 caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState AdvanceTo(int visit)
        {
            if(visit<Current.World.Visit||visit>95)throw new ArgumentOutOfRangeException("visit");
            var state=this;while(state.Current.World.Visit<visit)state=state.Advance();return state;
        }
        internal PracticeScenarioCallerState Reset(){return FromCycle(WorldState);}
    }
}
