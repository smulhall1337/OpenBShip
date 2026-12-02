using System;using System.IO;using System.Text;
namespace FleetLab
{
    // Composed original1210/independent1211R2/fresh1213. This is an explicit
    // map/clock/allocator/UI-adapter study. No source UI or live AI runs here.
    public sealed class PracticeInitializedStartup
    {
        readonly PracticeReinforcementTables tables;readonly string programs;readonly byte[] map,presetFile,participants;readonly PracticeFormationPresetResult presets;readonly PracticeAiInitializationResult ai;readonly int nextVisit;
        public PracticeGeneratedReinforcements World{get;private set;}
        public uint StartupSeed{get;private set;}public int LocalOwner{get;private set;}public int Difficulty{get;private set;}public byte DiagnosticFill{get;private set;}public bool CatchUp{get;private set;}
        public int SelectedFleet{get;private set;}public int SelectedUnit{get;private set;}public int UiRefreshRequests{get;private set;}public int Frame{get;private set;}public int Stage{get;private set;}public bool IsReleased{get;private set;}
        public int CorpusProfile{get;private set;}public int LiveAllocations{get{return IsReleased?0:ai.AllocationCount;}}public int FreedAllocations{get{return IsReleased?ai.AllocationCount:0;}}public int AllocationCount{get{return ai.AllocationCount;}}public int RequestedBytes{get{return ai.RequestedBytes;}}
        public bool CanStep{get{return!IsReleased;}}public int SourceMode{get{return IsReleased?20:5;}}public int[] CopyWeights(){return ai.CopyWeights();}public byte[] CopyParticipants(){return(byte[])participants.Clone();}public byte[] CopyHeapTables(){return ai.CopyTables();}public byte[] CopyHeapRows(){return ai.CopyRows();}
        public string StageDescription{get{return Stage==2?"Startup complete in the supplied study":Stage==3?"Exact deadline: held":Stage==4?"After deadline: consume due events":Stage==5?"Repeat clock: no duplicate events":Stage==7?"Bounded original phase driver":Stage==8?"Initialized idle-driver copy prepared":Stage==9?"Initialized owner-intent copy prepared":Stage==10?"Initialized waypoint movement":"Supplied mode-20 cleanup: leases released";}}
        public static PracticeInitializedStartup Create(PracticeReinforcementTables tables,string programs,byte[] map,byte[] presets,uint seed,int localOwner,int difficulty,byte fill,bool catchUp)
        {
            if(map==null)throw new ArgumentNullException("map");if(presets==null)throw new ArgumentNullException("presets");
            if(tables==null)throw new ArgumentNullException("tables");if(seed!=0&&seed!=731)throw new NotSupportedException("Compared startup seeds are0 and731.");if(localOwner!=-2&&localOwner!=0&&localOwner!=1)throw new NotSupportedException("Compared local owners are-2(no match),0and1.");if(difficulty!=0&&difficulty!=3)throw new NotSupportedException("Composed startup compares raw difficulty0and3.");if(fill!=0xcd&&fill!=0x73)throw new NotSupportedException("Compared diagnostic fills are CD and73.");
            return new PracticeInitializedStartup(tables,programs,map,presets,seed,localOwner,difficulty,fill,catchUp);
        }
        internal static PracticeInitializedStartup CreatePhaseFixture(PracticeReinforcementTables tables,string programs,byte[] map,byte[] file,uint seed,int owner,int profile)
        {
            if(profile<0||profile>=24)throw new ArgumentOutOfRangeException("profile");return new PracticeInitializedStartup(tables,programs,map,file,seed,owner,0,0xcd,false,profile);
        }
        internal static PracticeInitializedStartup CreateIntentFixture(PracticeReinforcementTables tables,string programs,byte[] map,byte[] file,uint seed,int profile)
        {
            if(profile<0||profile>=16)throw new ArgumentOutOfRangeException("profile");
            return new PracticeInitializedStartup(tables,programs,map,file,seed,0,0,0xcd,false,profile);
        }
        // Original1455/independent1456/fresh1458: separate prepared pair context.
        internal static PracticeInitializedStartup CreateDifficultyIntentFixture(PracticeReinforcementTables tables,string programs,byte[] map,byte[] file,uint seed,int profile,int rawDifficulty)
        {
            if(rawDifficulty!=3||(seed!=731&&seed!=0)||profile!=(seed==731?7:15))throw new NotSupportedException("Only the compared rawdifficulty3 pair fixture is admitted.");
            return new PracticeInitializedStartup(tables,programs,map,file,seed,0,3,0xcd,false,profile);
        }
        // Original1474 / independent1475 / fresh1477: additional explicit fixtures.
        internal static PracticeInitializedStartup CreateIntermediateDifficultyIntentFixture(PracticeReinforcementTables tables,string programs,byte[] map,byte[] file,uint seed,int profile,int rawDifficulty)
        {
            if((rawDifficulty!=1&&rawDifficulty!=2)||(seed!=731&&seed!=0)||profile!=(seed==731?7:15))throw new NotSupportedException("Only compared intermediate difficulty pair fixtures are admitted.");
            return new PracticeInitializedStartup(tables,programs,map,file,seed,0,rawDifficulty,0xcd,false,profile);
        }
        PracticeInitializedStartup(PracticeReinforcementTables tables,string programs,byte[] map,byte[] file,uint seed,int owner,int difficulty,byte fill,bool catchUp,int fixture=-1)
        {
            this.tables=tables;this.programs=programs;this.map=(byte[])map.Clone();presetFile=(byte[])file.Clone();StartupSeed=seed;LocalOwner=owner;Difficulty=difficulty;DiagnosticFill=fill;CatchUp=catchUp;CorpusProfile=fixture>=0?fixture:(catchUp?24:0)+(seed==731?0:12)+(difficulty==0?0:6)+(owner==-2?0:owner==0?2:4)+(fill==0xcd?0:1);
            var before=new byte[128];for(int n=0;n<128;n++)before[n]=(byte)(0x5b^CorpusProfile^n);World=PracticeGeneratedReinforcements.CreateMappedFixture(tables,programs,map,2,2,seed,0,before);
            var p=new byte[176];for(int n=0;n<p.Length;n++)p[n]=(byte)(0x6d^(n%11));BitConverter.GetBytes(1).CopyTo(p,0);BitConverter.GetBytes((short)0).CopyTo(p,4);Encoding.ASCII.GetBytes("P0\0").CopyTo(p,24);participants=PracticeParticipantCompletion.Complete(p,2,1,5).CopyRecords();
            var table=new byte[17688];for(int n=0;n<table.Length;n++)table[n]=(byte)(0x6d^CorpusProfile^(n%17));presets=PracticeFormationPresets.Apply(file,table);if(presets.LoadedRecordCount!=40||presets.ConsumedBytes!=16081)throw new InvalidDataException("The composed study requires the supported40-record preset file.");
            byte[] ships=World.CopyShipPool(),fleets=World.CopyFleetPool();SelectedFleet=SelectedUnit=0;Select(ships,fleets,owner);UiRefreshRequests=1;
            for(int f=23;f<29;f++){int at=f*492,kind=BitConverter.ToInt32(fleets,at);if(kind<6||kind>8||BitConverter.ToInt16(fleets,at+6)!=owner)continue;for(int m=0;m<6;m++)if(BitConverter.ToUInt32(fleets,at+16+m*4)!=0)UiRefreshRequests++;}
            ai=PracticeAiInitialization.Apply(World.CopyRuntimePool(),difficulty,new[]{32000,10000,40000},fill);World=World.WithInitializedRuntime(ai.CopyRuntime());Frame=2;Stage=2;nextVisit=0;
        }
        PracticeInitializedStartup(PracticeInitializedStartup source,PracticeGeneratedReinforcements world,int stage,int next,bool released,byte[] copiedParticipants=null,PracticeAiInitializationResult copiedAi=null)
        {
            tables=source.tables;programs=source.programs;map=source.map;presetFile=source.presetFile;participants=copiedParticipants==null?source.participants:(byte[])copiedParticipants.Clone();presets=source.presets;ai=copiedAi??source.ai;StartupSeed=source.StartupSeed;LocalOwner=source.LocalOwner;Difficulty=source.Difficulty;DiagnosticFill=source.DiagnosticFill;CatchUp=source.CatchUp;CorpusProfile=source.CorpusProfile;SelectedFleet=source.SelectedFleet;SelectedUnit=source.SelectedUnit;World=world;Frame=source.Frame+1;Stage=stage;nextVisit=next;IsReleased=released;
            foreach(var created in world.LastCreated)if(created.Group==LocalOwner)UiRefreshRequests+=created.Units.Count;
        }
        void Select(byte[] ships,byte[] fleets,int owner)
        {
            int chosen=-1;for(int f=0;f<250;f++)if(BitConverter.ToInt32(fleets,f*492)==1&&BitConverter.ToInt16(fleets,f*492+6)==owner){chosen=f;break;}if(chosen==-1)for(int f=0;f<250;f++)if(BitConverter.ToInt16(fleets,f*492+6)==owner){chosen=f;break;}if(chosen==-1)return;SelectedFleet=chosen;
            uint first=BitConverter.ToUInt32(fleets,chosen*492+16);SelectedUnit=first==0?-1:Unit(first);for(int n=0;n<6;n++){uint pointer=BitConverter.ToUInt32(fleets,chosen*492+16+n*4);if(pointer!=0&&BitConverter.ToInt32(ships,Unit(pointer)*268)!=0){SelectedUnit=Unit(pointer);break;}}
        }
        static int Unit(uint pointer){long offset=(long)pointer-0x4fc340;if(offset<0||offset>=402000||offset%268!=0)throw new InvalidDataException("Unrecovered startup roster pointer.");return(int)(offset/268);}
        public PracticeInitializedStartup Reset(){return Create(tables,programs,map,presetFile,StartupSeed,LocalOwner,Difficulty,DiagnosticFill,CatchUp);}
        internal PracticeInitializedStartup AdoptDriverWorld(PracticeGeneratedReinforcements world,int stage,bool released){return new PracticeInitializedStartup(this,world,stage,0,released);}
        internal PracticeInitializedStartup AdoptIntentWorld(PracticeGeneratedReinforcements world,int stage,bool released,byte[] copiedParticipants)
        {
            if(copiedParticipants==null||copiedParticipants.Length!=176)throw new InvalidDataException("Four complete participant records required.");
            return new PracticeInitializedStartup(this,world,stage,0,released,copiedParticipants);
        }
        internal PracticeInitializedStartup AdoptNavigationWorld(PracticeGeneratedReinforcements world,PracticeAiRouteGrid grid,int stage,bool released)
        {
            if(world==null||grid==null||grid.TaskSlot!=16||BitConverter.ToUInt32(world.CopyRuntimePool(),16*312+208)!=grid.NormalizedTableReference)throw new InvalidDataException("Initialized route heap identity must match actor16's runtime table.");
            return new PracticeInitializedStartup(this,world,stage,0,released,participants,ai.WithComparedRouteGrid(grid));
        }
        internal PracticeInitializedStartup AdoptPairedArrivalWorld(PracticeGeneratedReinforcements world,
            PracticeAiRouteGrid first, PracticeAiRouteGrid second, int stage, bool released)
        {
            if (world == null || first == null || second == null || first.TaskSlot != 16 || second.TaskSlot != 17)
                throw new InvalidDataException("Paired arrival requires complete initialized actors16/17.");
            var records = world.CopyRuntimePool();
            foreach (var grid in new[] { first, second })
                if (BitConverter.ToUInt32(records, grid.TaskSlot * 312 + 208) != grid.NormalizedTableReference)
                    throw new InvalidDataException("Paired route heap identities must match their runtime tables.");
            return new PracticeInitializedStartup(this,world,stage,0,released,participants,ai.WithPairedArrivalGrids(first,second));
        }
        // Explicit comparison-host output; immutable clone, not source UI execution.
        internal PracticeInitializedStartup WithComparedUiRefreshRequests(int requests)
        {if(requests<0||requests>1)throw new ArgumentOutOfRangeException("requests");var n=(PracticeInitializedStartup)MemberwiseClone();n.UiRefreshRequests=requests;return n;}
        public PracticeInitializedStartup Step()
        {
            if(IsReleased)throw new InvalidOperationException("Study heap already released; reset the applied copy.");
            if(nextVisit==0&&!World.NextDeadline.HasValue)return new PracticeInitializedStartup(this,World.PrepareDriverFrame(World.Clock),6,0,true);
            int stage=nextVisit==0?3:nextVisit==1?4:5;
            var world=nextVisit==0?World.AtNextDeadline():nextVisit==1?(CatchUp?World.JumpPastRemaining():World.JustAfterNextDeadline()):World.RepeatClock();
            return new PracticeInitializedStartup(this,world,stage,(nextVisit+1)%3,false);
        }
        internal void WriteOriginalPacket(BinaryWriter writer,uint? diagnosticRandom=null)
        {
            World.WriteOriginalSnapshot(writer,diagnosticRandom);writer.Write(participants);writer.Write(2);writer.Write(2);writer.Write(SourceMode);writer.Write(1);writer.Write(presets.CopyTable());writer.Write(40u);writer.Write(16081);writer.Write(1);for(int n=0;n<4;n++)writer.Write(1u);
            writer.Write(SelectedFleet);writer.Write(SelectedUnit);writer.Write((uint)UiRefreshRequests);writer.Write(0x4b4300u);writer.Write(Difficulty);foreach(int weight in ai.CopyWeights())writer.Write(weight);writer.Write(ai.AllocationCount);writer.Write(FreedAllocations);writer.Write(ai.RequestedBytes);writer.Write(ai.DiagnosticArenaBytes);writer.Write(LiveAllocations);ai.WriteHeap(writer);
        }
    }
}


