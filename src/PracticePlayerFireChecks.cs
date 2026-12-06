using System;
using System.IO;
using System.Collections.Generic;

namespace FleetLab {
    internal static class PracticePlayerFireChecks {
        static void Need(bool b,string text){if(!b)throw new InvalidDataException(text);}
        static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}catch(InvalidDataException){return true;}catch(ArgumentException){return true;}}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static void Compared(PracticePlayerFireState state,string stage){foreach(string n in PracticePlayerFireGoldens.Pools)Need(Hash(state.Copy(n,false))==PracticePlayerFireGoldens.Expected(state.Near,stage,n),"Original "+stage+" "+n);}
        internal static void Run(Action<string,Action> check,string assets){
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");PracticePlayerFireState original=null;
            check("Player command consumer inputs reproduce original512 and only two supplied near-fleet coordinates",delegate{
                original=PracticePlayerFireState.Load(programs);Compared(original,"Input");var near=original.Prepare(true);Compared(near,"Input");
                byte[] a=original.Copy("Fleets",true),b=near.Copy("Fleets",true);for(int n=0;n<a.Length;n++)if(a[n]!=b[n])Need(n>=91*492+12&&n<91*492+16,"Only source origin changes");
                Need(BitConverter.ToInt16(b,91*492+12)==370&&BitConverter.ToInt16(b,91*492+14)==380,"Supplied near origin");
                foreach(string n in new[]{"Ships","PrimaryOrders","Timed"})Need(Hash(original.Copy(n,true))==Hash(near.Copy(n,true)),"Unchanged near input "+n);
                Need(original.Parent.Current.World.Visit==512&&original.Parent.History.Count==513,"Compared source endpoint");
            });
            check("Player original-position cached command is rejected with all four original consumer pools exact",delegate{
                Need(original!=null,"Original input");var queued=original.Queue();Compared(queued,"Queued");Need(queued.Command.LocalX==4&&queued.Command.LocalY==7&&queued.Command.AudioRequests==1,"Original cached request");
                var end=queued.Consume();Compared(end,"Consumed");Need(!end.Consumer.Admission.Allowed&&end.Consumer.Schedule.RejectedOrders==1&&end.Consumer.Schedule.ConsumedOrders==0&&end.Consumer.CreatedCount==0,"Observed denial/clear path");
                Need(end.Consumer.MovieRequests==0&&end.Consumer.RandomAfter==PracticePlayerFireConsumer.RandomBefore&&BitConverter.ToInt16(end.Copy("Ships",false),175*268+232)==30&&end.Consumer.SelectedUiRequests==1,"No stock/RNG/projectile; counted selected refresh");
            });
            check("Player near-position admitted consumer creates one original timed object with exact stock queue and media random",delegate{
                Need(original!=null,"Original input");var queued=original.Prepare(true).Queue();Compared(queued,"Queued");var end=queued.Consume();Compared(end,"Consumed");var c=end.Consumer;
                Need(c.Admission.Allowed&&c.Schedule.ConsumedOrders==1&&c.Schedule.RejectedOrders==0&&c.CreatedCount==1&&c.CreatedSlot==1,"Observed local projectile creation");
                Need(c.MovieRequests==1&&c.Movie==PracticePlayerFireGoldens.Movie&&c.RandomAfter==PracticePlayerFireGoldens.RandomAfter&&c.SelectedUiRequests==1,"Original movie/RNG/counted selected refresh");
                Need(BitConverter.ToInt16(end.Copy("Ships",false),175*268+232)==29&&BitConverter.ToUInt32(end.Copy("Timed",false),292)==PracticePlayerFireGoldens.Deadline,"Original stock/deadline");
                Need(BitConverter.ToInt32(end.Copy("Fleets",false),80*492+64+(4*10+7)*4)==0,"Target cell remains empty; no impact");
            });
            check("Player command consumer finite stages reset loaded input and defensive copies remain independent",delegate{
                Need(original!=null,"Original input");Need(Reject(delegate{original.Consume();}),"Queue first");
                foreach(bool near in new[]{false,true}){var start=original.Prepare(near);var queued=start.Queue();Need(Reject(delegate{queued.Queue();}),"One queue");var end=queued.Consume();Need(Reject(delegate{end.Consume();})&&Reject(delegate{end.Queue();}),"Stop after one consumer");
                    var reset=end.Reset();Need(reset.CanQueue&&!reset.CanConsume&&!reset.Complete&&reset.Near==near&&Object.ReferenceEquals(reset.Parent,original.Parent),"Reset preserves position comparison");Compared(reset,"Input");
                    foreach(string name in PracticePlayerFireGoldens.Pools){byte[] copy=end.Copy(name,false);string before=Hash(copy);copy[0]^=255;Need(Hash(end.Copy(name,false))==before&&Hash(copy)!=before,"Defensive "+name);Need(Hash(end.Copy(name,true))==Hash(start.Copy(name,true)),"Input inspection retains loaded "+name);}
                }
                Need(Reject(delegate{original.Copy("Unsupported",false);}),"Unsupported region fails clearly");
            });
            check("Player command consumer preserves all eighteen parent regions clock phase RNG history and previous APIs",delegate{
                Need(original!=null,"Original input");var world=original.Parent.Current.World;var clock=world.Clock;var phase=world.Phase;var random=world.Random;
                var hashes=new Dictionary<string,string>();foreach(string n in PracticeScenarioCycleGoldens.Pools)hashes.Add(n,Hash(world.CopyRegion(n)));Need(hashes.Count==18,"Whole parent catalog");
                foreach(bool near in new[]{false,true}){var end=original.Prepare(near).Queue().Consume();Need(Object.ReferenceEquals(end.Parent,original.Parent)&&end.SuppliedClock==854866&&end.Parent.Current.World.Visit==512&&end.Parent.History.Count==513&&!end.Parent.CanAdvanceAfterImpact,"Bounded copied consumer");}
                foreach(var v in hashes)Need(Hash(world.CopyRegion(v.Key))==v.Value,"Parent "+v.Key);Need(world.Clock==clock&&world.Phase==phase&&world.Random==random,"Parent clock/phase/RNG");
                Need(original.CanQueue&&original.SuppliedClock==854826&&original.Parent.Current.World.Visit==512,"Original wrapper unchanged");
            });
            check("Player bounded consumer rejects altered input and retains existing world local-owner callback guard",delegate{
                Need(original!=null,"Original input");var q=original.Prepare(true).Queue();byte[] ships=q.Copy("Ships",false);ships[175*268+232]^=1;
                Need(Reject(delegate{PracticePlayerFireConsumer.Apply(programs,true,ships,q.Copy("Fleets",false),q.Copy("PrimaryOrders",false),q.Copy("Timed",false));}),"Uncompared stock variant rejected");
                Need(Reject(delegate{PracticePlayerFireConsumer.Apply(programs,true,new byte[1],q.Copy("Fleets",false),q.Copy("PrimaryOrders",false),q.Copy("Timed",false));}),"Malformed pool rejected");
                var weapons=PracticeTimedWeaponCatalog.Load(programs);var units=PracticeUnitCatalog.Load(programs);var objects=new PracticeTimedCreationState(weapons,q.Copy("Timed",false),q.Copy("Ships",false),q.Copy("Fleets",false),80);
                Need(Reject(delegate{PracticeFiringOrders.AdvanceWithLaunch(PracticeFiringRangeTable.Load(programs),PracticeVisibility.Load(programs),PracticeFiringRateTable.Load(programs),weapons,units,objects,q.Copy("PrimaryOrders",false),854866,0,0);}),"Earlier worldconsumer local-owner guard retained");
            });
        }
    }
}
