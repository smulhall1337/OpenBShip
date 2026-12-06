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
        internal PracticeScenarioCallerState CompleteFifthDecision()
        {
            if(!CanCompleteFifthDecision)throw new InvalidOperationException("Only one compared fifth AI core after startup1000 core127.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);
            var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared caller duration/sample required.");
            var world=WorldState.CompleteFifthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("C60 caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceFourthCycle{get{return WorldState.CanAdvanceFourthCycle;}}
        internal bool CanCompleteFifthDecision{get{return WorldState.CanCompleteFifthDecision;}}
        internal PracticeScenarioCallerState AdvanceFourthCycle()
        {
            if(!CanAdvanceFourthCycle)throw new InvalidOperationException("Separate startup1000 cores97..127 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceFourthCycle();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Fourth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState CompleteSixthDecision()
        {
            if(!CanCompleteSixthDecision)throw new InvalidOperationException("Only one compared sixth AI core after startup1000 core159.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);
            var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared caller duration/sample required.");
            var world=WorldState.CompleteSixthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("C80 caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteEighthDecision{get{return WorldState.CanCompleteEighthDecision;}}
        internal bool CanAdvanceSeventhCycle{get{return WorldState.CanAdvanceSeventhCycle;}}
        internal PracticeScenarioCallerState AdvanceSeventhCycle()
        {
            if(!CanAdvanceSeventhCycle)throw new InvalidOperationException("Separate startup1000 cores193..223 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceSeventhCycle();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Seventh cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState PreparePlayerWorld(bool near) {
            var world=WorldState.PreparePlayerWorld(near);var old=Current;var records=new List<PracticeScenarioCallerRecord>(history);
            records[records.Count-1]=new PracticeScenarioCallerRecord(world.Current,old.Before,old.Body,old.Completed,old.Sample);
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState AdvancePlayerWorld() {
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared player supplied40ms caller only.");
            var world=WorldState.AdvancePlayerWorld();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Player world/caller clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState AdvancePlayerFollow() {
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared player continuation supplied40ms caller only.");
            var world=WorldState.AdvancePlayerFollow();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Player follow caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState AdvancePlayerTail() {
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared player continuation supplied40ms caller only.");
            var world=WorldState.AdvancePlayerTail();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Player tail caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState AdvancePlayerImpact() {
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared player continuation supplied40ms caller only.");
            var world=WorldState.AdvancePlayerImpact();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Player tail caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceAfterImpact{get{return WorldState.CanAdvanceAfterImpact;}}
        internal PracticeScenarioCallerState AdvanceAfterImpact()
        {
            if(!CanAdvanceAfterImpact)throw new InvalidOperationException("Separate startup1000 cores481..511 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceAfterImpact();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Ninth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteSeventeenthDecision{get{return WorldState.CanCompleteSeventeenthDecision;}}
        internal PracticeScenarioCallerState CompleteSeventeenthDecision()
        {
            if(!CanCompleteSeventeenthDecision)throw new InvalidOperationException("Only one compared seventeenth AI core after startup1000 core511.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteSeventeenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Seventeenth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteEighteenthDecision{get{return WorldState.CanCompleteEighteenthDecision;}}
        internal PracticeScenarioCallerState CompleteEighteenthDecision()
        {
            if(!CanCompleteEighteenthDecision)throw new InvalidOperationException("Only one compared eighteenth AI core after startup1000 core543.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteEighteenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Eighteenth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteNineteenthDecision{get{return WorldState.CanCompleteNineteenthDecision;}}
        internal PracticeScenarioCallerState CompleteNineteenthDecision()
        {
            if(!CanCompleteNineteenthDecision)throw new InvalidOperationException("Only one compared nineteenth AI core after startup1000 core575.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteNineteenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Nineteenth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceLaterImpact{get{return WorldState.CanAdvanceLaterImpact;}}
        internal PracticeScenarioCallerState AdvanceLaterImpact()
        {
            if(!CanAdvanceLaterImpact)throw new InvalidOperationException("Separate startup1000 cores401..479exceptaligned only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceLaterImpact();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Ninth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteFourteenthDecision{get{return WorldState.CanCompleteFourteenthDecision;}}
        internal PracticeScenarioCallerState CompleteFourteenthDecision()
        {
            if(!CanCompleteFourteenthDecision)throw new InvalidOperationException("Only one compared fourteenth AI core after startup1000 core415.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteFourteenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Fourteenth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteFifteenthDecision{get{return WorldState.CanCompleteFifteenthDecision;}}
        internal PracticeScenarioCallerState CompleteFifteenthDecision()
        {
            if(!CanCompleteFifteenthDecision)throw new InvalidOperationException("Only one compared fifteenth AI core after startup1000 core447.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteFifteenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Fifteenth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteSixteenthDecision{get{return WorldState.CanCompleteSixteenthDecision;}}
        internal PracticeScenarioCallerState CompleteSixteenthDecision()
        {
            if(!CanCompleteSixteenthDecision)throw new InvalidOperationException("Only one compared sixteenth AI core after startup1000 core479.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteSixteenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Sixteenth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvancePostExpiry{get{return WorldState.CanAdvancePostExpiry;}}
        internal PracticeScenarioCallerState AdvancePostExpiry()
        {
            if(!CanAdvancePostExpiry)throw new InvalidOperationException("Separate startup1000 cores366..400except384 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvancePostExpiry();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Ninth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteThirteenthDecision{get{return WorldState.CanCompleteThirteenthDecision;}}
        internal PracticeScenarioCallerState CompleteThirteenthDecision()
        {
            if(!CanCompleteThirteenthDecision)throw new InvalidOperationException("Only one compared thirteenth AI core after startup1000 core383.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteThirteenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Thirteenth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceComparedLate{get{return WorldState.CanAdvanceComparedLate;}}
        internal PracticeScenarioCallerState AdvanceComparedLate()
        {
            if(!CanAdvanceComparedLate)throw new InvalidOperationException("Separate startup1000 coreslate289..365exceptaligned only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceComparedLate();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Ninth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteEleventhDecision{get{return WorldState.CanCompleteEleventhDecision;}}
        internal PracticeScenarioCallerState CompleteEleventhDecision()
        {
            if(!CanCompleteEleventhDecision)throw new InvalidOperationException("Only one compared eleventh AI core after startup1000 core319.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteEleventhDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Eleventh caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteTwelfthDecision{get{return WorldState.CanCompleteTwelfthDecision;}}
        internal PracticeScenarioCallerState CompleteTwelfthDecision()
        {
            if(!CanCompleteTwelfthDecision)throw new InvalidOperationException("Only one compared twelfth AI core after startup1000 core351.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteTwelfthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Twelfth caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanCompleteTenthDecision{get{return WorldState.CanCompleteTenthDecision;}}
        internal PracticeScenarioCallerState CompleteTenthDecision()
        {
            if(!CanCompleteTenthDecision)throw new InvalidOperationException("Only one compared tenth AI core after startup1000 core287.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteTenthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("D00 caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceNinthTail{get{return WorldState.CanAdvanceNinthTail;}}
        internal PracticeScenarioCallerState AdvanceNinthTail()
        {
            if(!CanAdvanceNinthTail)throw new InvalidOperationException("Separate startup1000 cores267..287 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceNinthTail();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Ninth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceNinthCycle{get{return WorldState.CanAdvanceNinthCycle;}}
        internal bool CanCompleteNinthDecision{get{return WorldState.CanCompleteNinthDecision;}}
        internal PracticeScenarioCallerState AdvanceNinthCycle()
        {
            if(!CanAdvanceNinthCycle)throw new InvalidOperationException("Separate startup1000 cores257..266 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceNinthCycle();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Ninth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState CompleteNinthDecision()
        {
            if(!CanCompleteNinthDecision)throw new InvalidOperationException("Only one compared ninth AI core after startup1000 core255.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteNinthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("CE0 caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceEighthCycle{get{return WorldState.CanAdvanceEighthCycle;}}
        internal PracticeScenarioCallerState AdvanceEighthCycle()
        {
            if(!CanAdvanceEighthCycle)throw new InvalidOperationException("Separate startup1000 cores225..255 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceEighthCycle();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Eighth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceSixthCycle{get{return WorldState.CanAdvanceSixthCycle;}}
        internal bool CanCompleteSeventhDecision{get{return WorldState.CanCompleteSeventhDecision;}}
        internal PracticeScenarioCallerState AdvanceSixthCycle()
        {
            if(!CanAdvanceSixthCycle)throw new InvalidOperationException("Separate startup1000 cores166..191 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceSixthCycle();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Sixth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState CompleteSeventhDecision()
        {
            if(!CanCompleteSeventhDecision)throw new InvalidOperationException("Only one compared seventh AI core after startup1000 core191.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteSeventhDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("CA0 caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal PracticeScenarioCallerState CompleteEighthDecision()
        {
            if(!CanCompleteEighthDecision)throw new InvalidOperationException("Only one compared eighth AI core after startup1000 core223.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.CompleteEighthDecision();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("CC0 caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceFifthCycle{get{return WorldState.CanAdvanceFifthCycle;}}
        internal bool CanCompleteSixthDecision{get{return WorldState.CanCompleteSixthDecision;}}
        internal PracticeScenarioCallerState AdvanceFifthCycle()
        {
            if(!CanAdvanceFifthCycle)throw new InvalidOperationException("Separate startup1000 cores129..159 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceFifthCycle();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Fifth cycle caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        internal bool CanAdvanceFiringWindow{get{return WorldState.CanAdvanceFiringWindow;}}
        internal PracticeScenarioCallerState AdvanceFiringWindow()
        {
            if(!CanAdvanceFiringWindow)throw new InvalidOperationException("Separate startup1000 firing-boundary cores161..165 only.");
            var before=Current.Completed;uint sample=unchecked(before.CurrentMilliseconds+40);var body=before.BeginFrame(sample,0);
            if(body.DeltaMilliseconds!=40||body.GameMilliseconds!=Current.World.Clock+40||!body.WorldWaitSatisfied(sample))throw new NotSupportedException("Compared40ms caller only.");
            var world=WorldState.AdvanceFiringWindow();if(world.Current.Clock!=body.GameMilliseconds)throw new InvalidOperationException("Firing-boundary caller/world clock mismatch.");
            var records=new List<PracticeScenarioCallerRecord>(history);records.Add(new PracticeScenarioCallerRecord(world.Current,before,body,body.CompleteFrame(),sample));
            return new PracticeScenarioCallerState(world,records);
        }
        // Modern comparison orchestration over the already verified source
        // phase actions. Earlier manual entrypoints retain their own fences.
        internal bool CanAdvanceCompared{get{return WorldState.TimingScale==1000&&Current.World.Visit<165;}}
        internal PracticeScenarioCallerState AdvanceCompared()
        {
            if(!CanAdvanceCompared)throw new InvalidOperationException("Only the compared startup1000 sequence through165/C85.");
            if(CanAdvance)return Advance();
            if(CanCompleteFourthDecision)return CompleteFourthDecision();
            if(CanAdvanceFourthCycle)return AdvanceFourthCycle();
            if(CanCompleteFifthDecision)return CompleteFifthDecision();
            if(CanAdvanceFifthCycle)return AdvanceFifthCycle();
            if(CanCompleteSixthDecision)return CompleteSixthDecision();
            if(CanAdvanceFiringWindow)return AdvanceFiringWindow();
            throw new NotSupportedException("Uncompared phase in bounded world runner.");
        }
        internal PracticeScenarioCallerState AdvanceComparedTo(int visit)
        {
            if(visit<Current.World.Visit||visit>165)throw new ArgumentOutOfRangeException("visit");
            var state=this;while(state.Current.World.Visit<visit)state=state.AdvanceCompared();return state;
        }
        internal PracticeScenarioCallerState AdvanceTo(int visit)
        {
            if(visit<Current.World.Visit||visit>95)throw new ArgumentOutOfRangeException("visit");
            var state=this;while(state.Current.World.Visit<visit)state=state.Advance();return state;
        }
        internal PracticeScenarioCallerState Reset(){return FromCycle(WorldState);}
    }
}
