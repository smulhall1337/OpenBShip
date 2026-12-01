using System;using System.Collections.Generic;using System.Collections.ObjectModel;
namespace FleetLab {
 // Original1584/independent1585/archive1586/fresh1587:future-only416C40 on
 // exact1547R2 timer12345/empty consumer outputs. Supplied clock/priorDelta.
 internal sealed class PracticeFirstFlightState {
  readonly PracticeFirstConsumerState launch;readonly PracticeTimedMotionState motion;
  internal uint Seed{get{return launch.Seed;}}internal uint Clock{get;private set;}internal uint FirstDeadline{get;private set;}internal uint PriorDelta{get;private set;}
  internal int Updates{get;private set;}internal int InterpolatedRecords{get;private set;}internal int LastStoppedAtRecord{get;private set;}internal bool UsedBoundaryJump{get;private set;}
  internal uint Remaining{get{return FirstDeadline-Clock;}}internal bool AtBoundary{get{return Clock==FirstDeadline-1;}}internal bool CanStep{get{return Clock+PriorDelta<FirstDeadline;}}
  internal byte[] CopyShips(){return launch.CopyShips();}internal byte[] CopyOrders(){return launch.CopyOrders();}internal byte[] CopyFleets(){return motion.CopyFleetPool();}internal byte[] CopyTimed(){return motion.CopyTimedPool();}
  internal ReadOnlyCollection<PracticeMemberProjectile> Projectiles{get{return Items(motion.CopyTimedPool());}}
  internal ReadOnlyCollection<PracticeMemberProjectile> LaunchProjectiles{get{return Items(launch.CopyTimed());}}
  static ReadOnlyCollection<PracticeMemberProjectile> Items(byte[] timed){var list=new List<PracticeMemberProjectile>();foreach(int slot in new[]{0,1})list.Add(new PracticeMemberProjectile(timed,slot));return list.AsReadOnly();}
  internal static PracticeFirstFlightState Create(PracticeFirstConsumerState consumer,uint priorDelta){
   if(consumer==null)throw new ArgumentNullException("consumer");if(!consumer.Executed||consumer.TimerFixture!=1||consumer.CapacityFixture!=0||consumer.Created!=2)throw new NotSupportedException("Future flight requires the completed supplied-timer12345/empty-capacity consumer copy with two projectiles.");
   if(priorDelta!=1&&priorDelta!=16&&priorDelta!=40&&priorDelta!=333)throw new NotSupportedException("Only original-compared supplied prior deltas1,16,40,333 are admitted.");
   var timed=consumer.CopyTimed();if(BitConverter.ToInt32(timed,0)!=18||BitConverter.ToInt32(timed,268)!=17||consumer.CopyCreatedSlots()[0]!=0||consumer.CopyCreatedSlots()[1]!=1)throw new NotSupportedException("Only the original weapon18/17 first-two-record pair is admitted.");
   uint first=Math.Min(BitConverter.ToUInt32(timed,24),BitConverter.ToUInt32(timed,292));if(first!=(consumer.Seed==731?15555u:15655u)||consumer.Clock!=14905)throw new NotSupportedException("Copied flight endpoint/deadline differs from original evidence.");
   return new PracticeFirstFlightState(consumer,new PracticeTimedMotionState(timed,consumer.CopyFleets()),14905,first,priorDelta,0,0,-1,false);
  }
  PracticeFirstFlightState(PracticeFirstConsumerState launch,PracticeTimedMotionState motion,uint clock,uint first,uint delta,int updates,int interpolated,int stopped,bool jump){this.launch=launch;this.motion=motion;Clock=clock;FirstDeadline=first;PriorDelta=delta;Updates=updates;InterpolatedRecords=interpolated;LastStoppedAtRecord=stopped;UsedBoundaryJump=jump;}
  PracticeFirstFlightState Visit(uint clock,bool jump){if(clock<=Clock||clock>=FirstDeadline)throw new NotSupportedException("Stop strictly before the first expiry;impact and damage are outside this copy.");var result=motion.Advance(clock,PriorDelta);return new PracticeFirstFlightState(launch,result.State,clock,FirstDeadline,PriorDelta,Updates+1,InterpolatedRecords+result.InterpolatedRecords,result.StoppedAtRecord,UsedBoundaryJump||jump);}
  internal PracticeFirstFlightState Step(){if(!CanStep)throw new NotSupportedException("No full supplied-delta step remains before expiry;use the boundary control or reset.");return Visit(Clock+PriorDelta,false);}
  internal PracticeFirstFlightState UpTo(int maximum){if(maximum<1||maximum>128)throw new ArgumentOutOfRangeException("maximum");if(!CanStep)throw new NotSupportedException("No complete step remains before expiry.");var n=this;for(int i=0;i<maximum&&n.CanStep;i++)n=n.Step();return n;}
  internal PracticeFirstFlightState ToBoundary(){if(AtBoundary)throw new InvalidOperationException("Already one clock unit before expiry;reset to repeat.");var n=this;int count=0;while(n.CanStep){if(++count>1024)throw new NotSupportedException("Future copy exceeded its bounded history.");n=n.Step();}if(!n.AtBoundary)n=n.Visit(FirstDeadline-1,true);return n;}
  internal PracticeFirstFlightState Reset(){return Create(launch,PriorDelta);}
 }
}
