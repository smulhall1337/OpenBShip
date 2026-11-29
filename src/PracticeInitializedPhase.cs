using System;using System.IO;using System.Collections.Generic;using System.Collections.ObjectModel;
namespace FleetLab
{
    // Original1220/independent1221/fresh1223: initialized startup ->explicit
    // zero-cell idle profile ->actual phase/pause/41D640/consumer/visibility.
    // Raw owner control0 excludes active controllers;no liveAI runs here.
    public sealed class PracticeInitializedPhase
    {
        readonly PracticeReinforcementTables tables;readonly string programs;readonly byte[] map,presets;readonly PracticeOwnerVisibilityRules visibility;readonly ReadOnlyCollection<uint> contacts;
        public const int MaximumFrames=96;
        public PracticeInitializedStartup Startup{get;private set;}public PracticeGeneratedReinforcements World{get{return Startup.World;}}
        public uint InitialPhase{get;private set;}public uint PhaseBefore{get;private set;}public uint PhaseCounter{get;private set;}public int PauseProfile{get;private set;}public int Frames{get;private set;}public int DriverCalls{get;private set;}public int ConsumerPolls{get;private set;}public int FirstDeadline{get;private set;}public int LastDeadline{get;private set;}public short PauseWord{get;private set;}public bool DriverCalled{get;private set;}public bool ConsumerPolled{get;private set;}public uint CallerScratch{get;private set;}
        public ReadOnlyCollection<uint> RefreshContacts{get{return contacts;}}public bool CanStep{get{return!Startup.IsReleased;}}public bool IsReleased{get{return Startup.IsReleased;}}
        public static PracticeInitializedPhase Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,int owner,uint initialPhase,int pauseProfile)
        {
            if(tables==null)throw new ArgumentNullException("tables");if(map==null||presets==null)throw new ArgumentNullException("map/presets");if(seed!=0&&seed!=731)throw new NotSupportedException("Compared seeds are0and731.");if(owner!=-2&&owner!=0&&owner!=1)throw new NotSupportedException("Compared localowners are-2,0and1.");if(initialPhase!=0&&initialPhase!=31)throw new NotSupportedException("Initialized driver compares initial phases0and31.");if(pauseProfile!=0&&pauseProfile!=2)throw new NotSupportedException("Compared pause profiles are None andnegative-word pause.");
            return new PracticeInitializedPhase(tables,programs,map,presets,seed,owner,initialPhase,pauseProfile);
        }
        PracticeInitializedPhase(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,int owner,uint phase,int pause)
        {
            this.tables=tables;this.programs=programs;this.map=(byte[])map.Clone();this.presets=(byte[])presets.Clone();visibility=PracticeOwnerVisibilityRules.Load(programs);InitialPhase=PhaseBefore=PhaseCounter=phase;PauseProfile=pause;CallerScratch=0x13579bdf;contacts=new List<uint>().AsReadOnly();int profile=(phase==0?0:12)+(seed==731?0:6)+(owner==-2?0:owner==0?2:4)+(pause==0?0:1);
            var startup=PracticeInitializedStartup.CreatePhaseFixture(tables,programs,map,presets,seed,owner,profile);Startup=startup.AdoptDriverWorld(startup.World.PrepareInitializedDriverFixture(),8,false);FirstDeadline=World.NextDeadline.Value;LastDeadline=FirstDeadline;for(int group=0;group<2;group++)for(int slot=0;slot<4;slot++)LastDeadline=Math.Max(LastDeadline,World.DeadlineAt(group,slot));Validate(World);
        }
        PracticeInitializedPhase(PracticeInitializedPhase before,PracticeInitializedStartup startup,int frames,uint phase,short pause,bool driver,bool poll,uint caller,List<uint> refreshContacts)
        {
            tables=before.tables;programs=before.programs;map=before.map;presets=before.presets;visibility=before.visibility;Startup=startup;InitialPhase=before.InitialPhase;PhaseBefore=before.PhaseCounter;PhaseCounter=phase;PauseProfile=before.PauseProfile;Frames=frames;FirstDeadline=before.FirstDeadline;LastDeadline=before.LastDeadline;PauseWord=pause;DriverCalled=driver;ConsumerPolled=poll;CallerScratch=caller;contacts=refreshContacts.AsReadOnly();DriverCalls=before.DriverCalls+(driver?1:0);ConsumerPolls=before.ConsumerPolls+(poll?1:0);
        }
        public PracticeInitializedPhase Reset(){return Create(tables,programs,map,presets,Startup.StartupSeed,Startup.LocalOwner,InitialPhase,PauseProfile);}
        public PracticeInitializedPhase Step()
        {
            if(IsReleased)throw new InvalidOperationException("Study heap released; reset the applied profile.");
            if(Frames==MaximumFrames){var cleanup=Startup.AdoptDriverWorld(World.PrepareDriverFrame(World.Clock),6,true);return new PracticeInitializedPhase(this,cleanup,Frames,PhaseCounter,0,false,false,0x13579bdf,new List<uint>());}
            Validate(World);uint clock=(uint)(Frames==0?FirstDeadline:Frames<32?FirstDeadline+1:LastDeadline+1);short pause=(short)(PauseProfile==2&&Frames>=32&&Frames<=34?-32768:0);bool driver=pause==0;uint phase=driver?unchecked(PhaseCounter+1u):PhaseCounter;bool poll=driver&&(phase&31)==0;var world=World.PrepareDriverFrame(clock);var observed=new List<uint>();if(poll){uint contact=world.CopyFleetPool()[249*492+480];world=world.PollSourceDriver();for(int n=0;n<world.RefreshRequests;n++)observed.Add(contact);world=world.ApplyNeutralDriverVisibility(visibility);}Validate(world);var startup=Startup.AdoptDriverWorld(world,7,false);return new PracticeInitializedPhase(this,startup,Frames+1,phase,pause,driver,poll,driver?(poll?0x2468ace0u:0u):0x13579bdf,observed);
        }
        static void Validate(PracticeGeneratedReinforcements world)
        {
            byte[] fleets=world.CopyFleetPool(),runtime=world.CopyRuntimePool();for(int f=0;f<250;f++){int at=f*492,r=f*312;if(fleets[at+482]!=255||fleets[at+486]!=0||BitConverter.ToInt32(runtime,r+204)!=0x4b47a0+at||BitConverter.ToUInt32(runtime,r+208)!=0x70000000u+(uint)(f*6432+16)||BitConverter.ToInt32(runtime,r+304)!=0||BitConverter.ToInt32(fleets,at)!=0&&BitConverter.ToInt16(fleets,at+6)==-1)throw new NotSupportedException("Initialized driver requires its idle/zero-policy/no-neutral fixture.");for(int n=0;n<10;n++)if(BitConverter.ToInt32(runtime,r+n*20)!=0)throw new NotSupportedException("Active AI task queues are outside this driver profile.");}
        }
        internal void WriteOriginalPacket(BinaryWriter writer)
        {
            Startup.WriteOriginalPacket(writer);writer.Write(PhaseBefore);writer.Write(PhaseCounter);writer.Write((int)PauseWord);writer.Write(DriverCalled?1u:0u);writer.Write(CallerScratch);writer.Write(0u);writer.Write((uint)contacts.Count);foreach(uint value in contacts)writer.Write(value);
        }
    }
}
