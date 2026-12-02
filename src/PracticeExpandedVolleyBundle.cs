using System;using System.IO;using System.Collections.Generic;using System.Collections.ObjectModel;
namespace FleetLab {
 internal sealed partial class PracticeExpandedVolleyState {
  ExpandedVolleyRules bundle;byte[] secondaryOrders,timed,effects,launchTimed;int lastTarget=-1;
  internal int Consumed{get;private set;}internal int Rejected{get;private set;}internal int Created{get;private set;}internal int Interpolated{get;private set;}internal int LastStoppedAtRecord{get;private set;}internal int PhaseWorkerVisits{get;private set;}
  internal byte[] CopyTimed(){return(byte[])timed.Clone();}internal byte[] CopyEffects(){return(byte[])effects.Clone();}internal byte[] CopySecondaryOrders(){return(byte[])secondaryOrders.Clone();}internal int LastTarget{get{return lastTarget;}}
  internal ReadOnlyCollection<PracticeMemberProjectile> Projectiles{get{var list=new List<PracticeMemberProjectile>();for(int slot=0;slot<80;slot++)if(BitConverter.ToInt32(timed,slot*268)!=0)list.Add(new PracticeMemberProjectile(timed,slot));return list.AsReadOnly();}}
  internal ReadOnlyCollection<PracticeMemberProjectile> LaunchProjectiles{get{var list=new List<PracticeMemberProjectile>();if(launchTimed!=null)for(int slot=0;slot<80;slot++)if(BitConverter.ToInt32(launchTimed,slot*268)!=0)list.Add(new PracticeMemberProjectile(launchTimed,slot));return list.AsReadOnly();}}
  internal int Queued(int unit){if(unit!=30&&unit!=31&&unit!=33)throw new ArgumentOutOfRangeException("unit");int count=0;for(int slot=0;slot<10;slot++)if(BitConverter.ToInt16(orders,unit*52+8+slot*2)!=-1)count++;return count;}
  internal int FiringStock(int unit){if(unit!=30&&unit!=31&&unit!=33)throw new ArgumentOutOfRangeException("unit");int weapon=unit==30?18:unit==31?17:15;return BitConverter.ToInt16(World.CopyShipPool(),unit*268+196+weapon*2);}
  void InitializeBundle(string programs){bundle=new ExpandedVolleyRules(programs);ResetBundle();}
  void ResetBundle(){
   // Reset-derived comparison buffers are separate from the initialized world.
   // This does not run the full startup caller or erase accepted battle state.
   var input=new Dictionary<string,byte[]>{{"Flags16",new byte[368]},{"FleetFlags",new byte[250]},{"PrimaryOrders",basis.CopyOrders()},{"SecondaryOrders",new byte[78000]},{"Fleets",new byte[123000]},{"Terrain",new byte[246000]},{"Unknown10",new byte[1480]},{"Ships",new byte[402000]},{"Timed",new byte[21440]},{"SecondaryObjects",new byte[61500]},{"Effects",new byte[800]}};
   var reset=new PracticeWorldResetState(input).Apply(0);orders=reset.CopyRegion("PrimaryOrders");secondaryOrders=reset.CopyRegion("SecondaryOrders");timed=reset.CopyRegion("Timed");effects=reset.CopyRegion("Effects");lastTarget=-1;launchTimed=null;Consumed=Rejected=Created=Interpolated=PhaseWorkerVisits=0;LastStoppedAtRecord=-1;
  }
  PracticeOwnerRequestsVisit.Result FutureOwner(PracticeAiSharedBacking shared,uint phase,int frame){if(frame<66||frame>81||phase!=31+frame||(phase&31)==0)throw new NotSupportedException("Only the captured unaligned future-owner visits66..81 are admitted.");var fleets=World.CopyFleetPool();for(int slot=0;slot<250;slot++)shared=PracticeNavigationGate.Evaluate(fleets,shared,slot).Backing;return new PracticeOwnerRequestsVisit.Result{Ships=World.CopyShipPool(),Fleets=fleets,Scratch=(byte[])scratch.Clone(),Orders=(byte[])orders.Clone(),Backing=shared,Random=World.RandomState,Selected=SelectedWaypoint,Ui=0};}
  void AdoptBundle(ExpandedVolleyRules.Result result){if(result.Created!=0&&launchTimed==null)launchTimed=(byte[])result.Timed.Clone();secondaryOrders=result.Secondary;timed=result.Timed;effects=result.Effects;lastTarget=result.LastTarget;Consumed+=result.Consumed;Rejected+=result.Rejected;Created+=result.Created;Interpolated+=result.Interpolated;LastStoppedAtRecord=result.Stopped;PhaseWorkerVisits+=result.Worker?1:0;}
 }
 internal sealed class ExpandedVolleyRules {
  readonly PracticeFiringRangeTable ranges;readonly PracticeVisibility visibility;readonly PracticeFiringRateTable rates;readonly PracticeTimedWeaponCatalog weapons;readonly PracticeUnitCatalog units;readonly byte[] visuals;
  internal ExpandedVolleyRules(string programs){ranges=PracticeFiringRangeTable.Load(programs);visibility=PracticeVisibility.Load(programs);rates=PracticeFiringRateTable.Load(programs);weapons=PracticeTimedWeaponCatalog.Load(programs);units=PracticeUnitCatalog.Load(programs);visuals=File.ReadAllBytes(Path.Combine(programs,"ClassicVisuals.seqbin"));}
  internal sealed class Result {internal byte[] Ships,Fleets,Primary,Secondary,Timed,Effects;internal uint Random;internal int LastTarget,Consumed,Rejected,Created,Interpolated,Stopped;internal bool Worker;}
  internal Result Advance(byte[] ships,byte[] fleets,byte[] primary,byte[] secondary,byte[] timed,byte[] effects,int last,uint phase,uint clock,uint priorDelta,uint random){
   if(clock<12345||clock>15545||priorDelta!=40)throw new NotSupportedException("Expanded bundle requires its captured40ms/body12345..15545 history.");
   foreach(int slot in new[]{0,1})if(BitConverter.ToInt32(timed,slot*268)!=0&&unchecked((int)(BitConverter.ToUInt32(timed,slot*268+24)-clock))<=0)throw new NotSupportedException("Expanded bundle stops before first expiry.");
   bool worker=(phase&63)==13;
   // No active yards/secondary entities are admitted. The full original packet
   // comparison establishes their phase worker's net no-op in this fixture.
   if(worker){var producer=PracticeSecondaryTargeting.Generate(ranges,ships,fleets,secondary,random);if(producer.AttemptedOrders!=0||producer.RandomCalls!=0)throw new NotSupportedException("Active AA request production is outside this isolated no-aircraft copy.");secondary=producer.CopyOrderPool();random=producer.RandomState;}
   var objects=new PracticeTimedCreationState(weapons,timed,ships,fleets,last);var second=PracticeSecondaryFiringOrders.AdvanceWithLaunch(ranges,visibility,rates,weapons,units,objects,primary,secondary,clock,0,0);if(second.CreatedObjects!=0||second.ConsumedOrders!=0||second.RejectedOrders!=0||second.LastRoundCallbacks!=0)throw new NotSupportedException("Only idle secondary rows are compared here.");
   var motion=new PracticeTimedMotionState(second.Objects.CopyTimedPool(),second.Objects.CopyFleetPool()).Advance(clock,priorDelta);
   objects=new PracticeTimedCreationState(weapons,motion.State.CopyTimedPool(),second.Objects.CopyShipPool(),motion.State.CopyFleetPool(),second.Objects.LastTargetFleet);
   var first=PracticeFiringOrders.AdvanceWithLaunch(ranges,visibility,rates,weapons,units,objects,second.CopyPrimaryOrders(),clock,0,0);if(first.LastRoundCallbacks!=0)throw new NotSupportedException("Last-round callbacks are outside this copied volley.");
   var visual=new PracticeVisualPool(effects,visuals).Advance();return new Result{Ships=first.Objects.CopyShipPool(),Fleets=first.Objects.CopyFleetPool(),Primary=first.CopyOrderPool(),Secondary=second.CopyOrderPool(),Timed=first.Objects.CopyTimedPool(),Effects=visual.CopyEffectPool(),Random=random,LastTarget=first.Objects.LastTargetFleet,Consumed=first.ConsumedOrders,Rejected=first.RejectedOrders,Created=first.CreatedObjects,Interpolated=motion.InterpolatedRecords,Stopped=motion.StoppedAtRecord,Worker=worker};
  }
 }
}
