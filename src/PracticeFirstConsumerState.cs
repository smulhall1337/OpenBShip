using System;using System.IO;
namespace FleetLab {
 // Original1547R2/independent1548/archive1549/fresh1550. A separate one-pass
 // data handoff,not another owner/frame update. Explicit fixtures stay visible.
 internal sealed class PracticeFirstConsumerState {
  readonly string programs;readonly PracticeOwnerRequestsState producer;readonly PracticeFiringRangeTable ranges;readonly PracticeVisibility visibility;readonly PracticeFiringRateTable rates;readonly PracticeTimedWeaponCatalog weapons;readonly PracticeUnitCatalog units;
  PracticeTimedCreationState objects;byte[] orders;int[] slots=new int[0];
  internal int TimerFixture{get;private set;}internal int CapacityFixture{get;private set;}internal bool Executed{get;private set;}
  internal int Consumed{get;private set;}internal int Rejected{get;private set;}internal int Clamped{get;private set;}internal int Attempted{get;private set;}
  internal uint Seed{get{return producer.Seed;}}internal int Clock{get{return 14905;}}internal int Created{get{return slots.Length;}}internal int LastTarget{get{return objects.LastTargetFleet;}}
  internal byte[] CopyShips(){return objects.CopyShipPool();}internal byte[] CopyFleets(){return objects.CopyFleetPool();}internal byte[] CopyTimed(){return objects.CopyTimedPool();}internal byte[] CopyOrders(){return(byte[])orders.Clone();}internal int[] CopyCreatedSlots(){return(int[])slots.Clone();}
  static void Unit(int u){if(u!=30&&u!=31&&u!=33)throw new ArgumentOutOfRangeException("unit");}
  internal int Weapon(int u){Unit(u);return BitConverter.ToInt32(orders,u*52);}internal int Stock(int u){Unit(u);return BitConverter.ToInt16(objects.CopyShipPool(),u*268+196+Weapon(u)*2);}internal int TimerAt(int u){Unit(u);return BitConverter.ToInt32(orders,u*52+4);}
  internal int Queued(int u){Unit(u);int count=0;for(int n=0;n<10;n++)if(BitConverter.ToInt16(orders,u*52+8+n*2)!=-1)count++;return count;}
  internal PracticeFiringCheck Eligibility(int u){Unit(u);return PracticeFiringEligibility.Evaluate(ranges,visibility,objects.CopyShipPool(),objects.CopyFleetPool(),u,15,Weapon(u),0,0);}
  static void Word(byte[] b,int at,int value){BitConverter.GetBytes((short)value).CopyTo(b,at);}static void Int(byte[] b,int at,int value){BitConverter.GetBytes(value).CopyTo(b,at);}
  internal PracticeFirstConsumerState(string programs,PracticeOwnerRequestsState source,int timer,int capacity){
   if(source==null)throw new ArgumentNullException("source");if(source.IsReleased||!source.Prepared||source.WorldFrames!=65||source.Level!=3||(source.Seed!=731&&source.Seed!=0)||source.Clock.GameMilliseconds!=14905||source.PhaseCounter!=96)throw new NotSupportedException("Only completed unreleased raw3/frame65/seeds731or0 request snapshots are admitted.");
   if(timer<0||timer>4)throw new ArgumentOutOfRangeException("timer");if(capacity<0||capacity>2)throw new ArgumentOutOfRangeException("capacity");this.programs=programs;producer=source;TimerFixture=timer;CapacityFixture=capacity;
   ranges=PracticeFiringRangeTable.Load(programs);visibility=PracticeVisibility.Load(programs);rates=PracticeFiringRateTable.Load(programs);weapons=PracticeTimedWeaponCatalog.Load(programs);units=PracticeUnitCatalog.Load(programs);var ships=source.World.CopyShipPool();var fleets=source.World.CopyFleetPool();orders=source.CopyOrders();
   for(int u=0;u<1500;u++){
    if(u!=30&&u!=31&&u!=33){for(int n=0;n<10;n++)Word(orders,u*52+8+n*2,-1);continue;}
    int weapon=u==30?18:u==31?17:15;if(Weapon(u)!=weapon||BitConverter.ToUInt32(orders,u*52+48)!=0x4b47a0u+15u*492||BitConverter.ToInt16(ships,u*268+6)!=1||BitConverter.ToInt16(ships,u*268+196+weapon*2)<=1||Queued(u)!=10)throw new NotSupportedException("Exact original30/31/33 requests,owner1 and no-depletion stock required.");
    if(timer!=0)Int(orders,u*52+4,timer==1?12345:timer==2?14905:timer==3?14904:29905);
   }
   var timed=new byte[21440];int occupied=capacity==0?0:capacity==1?79:80;for(int slot=0;slot<occupied;slot++){Int(timed,slot*268,99);Word(timed,slot*268+4,slot);}objects=new PracticeTimedCreationState(weapons,timed,ships,fleets,-1);
  }
  internal PracticeFirstConsumerState Execute(){if(Executed)throw new InvalidOperationException("This one consumer pass is complete;reset or load another copy.");var result=PracticeFiringOrders.AdvanceWithLaunch(ranges,visibility,rates,weapons,units,objects,orders,14905,0,0);if(result.LastRoundCallbacks!=0)throw new NotSupportedException("Depletion callbacks are outside this comparison.");var n=(PracticeFirstConsumerState)MemberwiseClone();n.objects=result.Objects;n.orders=result.CopyOrderPool();n.slots=result.CopyCreatedSlots();n.Executed=true;n.Consumed=result.ConsumedOrders;n.Rejected=result.RejectedOrders;n.Clamped=result.ClampedTimers;n.Attempted=result.AttemptedObjects;return n;}
  internal PracticeFirstConsumerState Reset(){return new PracticeFirstConsumerState(programs,producer,TimerFixture,CapacityFixture);}
 }
}
