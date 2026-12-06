using System;
using System.IO;

namespace FleetLab {
    internal sealed class PracticePlayerFireState {
        readonly byte[] ships,fleets,orders,timed;
        readonly string programs;
        internal readonly PracticeScenarioCallerState Parent;
        internal bool Near { get; private set; }
        internal PracticeCachedFireCommandResult Command { get; private set; }
        internal PracticePlayerFireConsumerResult Consumer { get; private set; }
        internal bool CanQueue { get { return Command==null; } }
        internal bool CanConsume { get { return Command!=null&&Consumer==null; } }
        internal bool Complete { get { return Consumer!=null; } }
        internal string Stage { get { return Complete?(Consumer.Admission.Allowed?"Projectile created":"Command rejected"):CanConsume?"Command queued":"Ready"; } }
        internal uint SuppliedClock { get { return Complete?PracticePlayerFireConsumer.ConsumerClock:PracticePlayerFireConsumer.CommandClock; } }
        internal int SourceX { get { return Near?370:200; } }
        internal int SourceY { get { return Near?380:60; } }
        internal static PracticePlayerFireState Load(string programs) {
            return new PracticePlayerFireState(programs,PracticeScenarioAfterImpactState.Load(programs,0).AdvanceTo(512).Caller,false);
        }
        internal PracticePlayerFireState(string directory,PracticeScenarioCallerState parent,bool near) {
            if(parent==null||parent.Seed!=0||parent.Current.World.Visit!=512||parent.History.Count!=513)
                throw new NotSupportedException("Player firing study requires the compared seed0/core512 endpoint.");
            programs=directory;Parent=parent;Near=near;
            ships=parent.Current.World.CopyRegion("Ships");fleets=parent.Current.World.CopyRegion("Fleets");
            orders=parent.Current.World.CopyRegion("PrimaryOrders");timed=parent.Current.World.CopyRegion("Timed");
            PracticePlayerFireGoldens.RequireOriginal(ships,fleets,orders,timed);
            if(near) { Word(fleets,91*492+12,370);Word(fleets,91*492+14,380); }
        }
        static void Word(byte[] b,int at,int n) { BitConverter.GetBytes((short)n).CopyTo(b,at); }
        internal PracticePlayerFireState Prepare(bool near) { return new PracticePlayerFireState(programs,Parent,near); }
        internal PracticePlayerFireState Reset() { return Prepare(Near); }
        internal PracticePlayerFireState Queue() {
            if(!CanQueue)throw new InvalidOperationException("Queue once, then run the consumer or reset.");
            var n=(PracticePlayerFireState)MemberwiseClone();n.Command=PracticeCachedFireCommand.Apply(ships,fleets,orders,175,80,394,387,0,18);return n;
        }
        internal PracticePlayerFireState Consume() {
            if(!CanConsume)throw new InvalidOperationException("Queue one command before the one supplied consumer update.");
            var n=(PracticePlayerFireState)MemberwiseClone();n.Consumer=PracticePlayerFireConsumer.Apply(programs,Near,ships,fleets,Command.CopyOrderPool(),timed);return n;
        }
        internal byte[] Copy(string name,bool input) {
            if(!input&&Consumer!=null)return Consumer.Copy(name);
            if(name=="PrimaryOrders"&&!input&&Command!=null)return Command.CopyOrderPool();
            switch(name) { case "Ships":return(byte[])ships.Clone();case "Fleets":return(byte[])fleets.Clone();
                case "PrimaryOrders":return(byte[])orders.Clone();case "Timed":return(byte[])timed.Clone();
                default:throw new NotSupportedException("Choose one of the four compared firing pools."); }
        }
    }
}
