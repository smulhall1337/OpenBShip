using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace FleetLab
{
    // Ordinary gameState5 startup on the pinned205 map, before any live frame.
    // The data pass suppresses display callbacks through the existing offscreen
    // factories; recorded source requests remain separate observations.
    internal sealed class PracticeScenarioStartup
    {
        readonly Dictionary<string,byte[]> cold,initialized;
        readonly byte[] columns,coldPresets,readyPresets,bank,sourceMap,sourcePresets;
        readonly uint[] counters;
        internal readonly string Programs;
        internal readonly Scenario Scene;
        internal PracticeAiInitializationResult Ai { get; private set; }
        internal PracticeParticipantCompletionResult Participants { get; private set; }
        internal PracticeWorldStartupPrefixState Prefix { get; private set; }
        internal uint Seed { get; private set; }
        internal uint ColdRandomState { get; private set; }
        internal uint RandomState { get; private set; }
        internal int FirstFreeFleet { get; private set; }
        internal int NextInactiveFleet { get; private set; }
        internal int SelectedFleet { get; private set; }
        internal int SelectedUnit { get; private set; }
        internal int LocalFactoryDisplayRequests { get; private set; }
        internal const int SourceClock=12345,RawDifficulty=3;
        internal const ushort SuppliedNeutralWord=0;
        internal const byte SuppliedHeapFill=0xcd;
        internal const uint SuppliedPhase=0x13579bdf;
        PracticeScenarioStartup(string programs,byte[] map,byte[] presets,uint seed)
        {
            PracticeScenarioResources.ValidateInput(map,presets,seed);
            Programs=programs;Seed=seed;sourceMap=(byte[])map.Clone();sourcePresets=(byte[])presets.Clone();Scene=Scenario.Load(sourceMap,"BSSB205.SCN");
            var catalog=PracticeUnitCatalog.Load(programs);
            var empty=new Dictionary<string,byte[]>();
            for(int n=0;n<PracticeOrdinarySetupState.RegionNames.Length;n++)empty.Add(PracticeOrdinarySetupState.RegionNames[n],new byte[PracticeOrdinarySetupState.RegionSizes[n]]);
            Prefix=PracticeWorldStartupPrefixState.CreateComparison(empty,SourceClock,0,false,seed,SuppliedPhase,5,7);
            cold=new Dictionary<string,byte[]>();foreach(string name in PracticeOrdinarySetupState.RegionNames)cold.Add(name,Prefix.CopyRegion(name));
            var mapState=PracticeMapStartup.CreateScenario205(programs,map,presets,seed);var placed=mapState.Stages[2];
            cold["Ships"]=placed.CopyShipPool();cold["Fleets"]=placed.CopyFleetPool();cold["Terrain"]=mapState.CopyTerrainPool();
            ColdRandomState=placed.RandomState;FirstFreeFleet=placed.NextInactiveFleet;counters=placed.CopyOwnerCounters();
            int aux=0;for(int x=0;x<64;x++)for(int y=0;y<64;y++)if(Scene.At(x,y).Kind==5)
            {
                if(aux==125)throw new InvalidDataException("Auxiliary pool exhausted.");int at=aux++*492;
                Put(cold["SecondaryObjects"],at,1);Word(cold["SecondaryObjects"],at+6,-1);Word(cold["SecondaryObjects"],at+12,x*10);Word(cold["SecondaryObjects"],at+14,y*10);
            }
            if(aux!=64)throw new InvalidDataException("Unexpected positive auxiliary object count.");
            coldPresets=mapState.CopyScenarioPresets();columns=PracticeScenarioResources.Columns(Scene,catalog);
            var players=new byte[176];for(int n=0;n<players.Length;n++)players[n]=(byte)(0x6d^(n%11));
            Put(players,0,1);Word(players,4,0);Encoding.ASCII.GetBytes("P0\0").CopyTo(players,24);
            Participants=PracticeParticipantCompletion.Complete(players,2,1,5);
            if(Participants.FinalCount!=2||Participants.KindAt(0)!=1||Participants.KindAt(1)!=2||Participants.KindAt(2)!=0||Participants.KindAt(3)!=0)
                throw new InvalidDataException("Compared participant completion differs.");
            var parsed=PracticeFormationPresets.Read(presets);readyPresets=new byte[16080];Array.Copy(parsed.CopyTable(),readyPresets,readyPresets.Length);
            var late=PracticeScenarioLateConfiguration.ApplyOffscreen(catalog,cold["Ships"],cold["Fleets"],-2,SuppliedNeutralWord);
            initialized=new Dictionary<string,byte[]>();foreach(var entry in cold)initialized.Add(entry.Key,entry.Value);
            initialized["Ships"]=late.CopyShipPool();initialized["Fleets"]=late.CopyFleetPool();NextInactiveFleet=late.NextInactiveFleet;
            foreach(var group in late.CarrierGroups)
            {
                int at=group.DestinationFleet*492;if(BitConverter.ToInt16(initialized["Fleets"],at+6)!=0)continue;
                for(int m=0;m<6;m++)if(BitConverter.ToUInt32(initialized["Fleets"],at+16+m*4)!=0)LocalFactoryDisplayRequests++;
            }
            bank=new byte[128];for(int n=0;n<bank.Length;n++)bank[n]=(byte)(0x5b^n);for(int n=0;n<16;n++)Put(bank,n*4,-1);
            var random=new NativeRandom(ColdRandomState);int[] first={1,3,7,11},range={2,3,3,3};
            for(int owner=0;owner<2;owner++)for(int slot=0;slot<4;slot++)
            {
                uint seconds=(uint)(first[slot]*60)+(uint)random.Next()%(uint)(range[slot]*60);
                Put(bank,(owner*4+slot)*4,unchecked((int)(SourceClock+seconds*1000)));Put(bank,64+(owner*4+slot)*4,slot);
            }
            RandomState=random.State;
            var selection=PracticeConfigurationSelection.Select(initialized["Ships"],initialized["Fleets"],0,0,0);
            SelectedFleet=selection.Fleet;SelectedUnit=selection.Unit;
            var supplied=new byte[78000];for(int n=0;n<supplied.Length;n++)supplied[n]=0xa7;
            Ai=PracticeAiInitialization.Apply(supplied,RawDifficulty,new[]{32000,10000,40000},SuppliedHeapFill);
        }
        internal static PracticeScenarioStartup Create(string programs,byte[] map,byte[] presets,uint seed)
        {
            if(string.IsNullOrWhiteSpace(programs))throw new ArgumentException("Programs folder required.","programs");
            return new PracticeScenarioStartup(programs,map,presets,seed);
        }
        internal PracticeScenarioStartup Recreate(){return Create(Programs,sourceMap,sourcePresets,Seed);}
        internal byte[] CopyColdRegion(string name){byte[] bytes;if(!cold.TryGetValue(name,out bytes))throw new ArgumentException("Unknown scenario region.","name");return(byte[])bytes.Clone();}
        internal byte[] CopyRegion(string name){byte[] bytes;if(!initialized.TryGetValue(name,out bytes))throw new ArgumentException("Unknown scenario region.","name");return(byte[])bytes.Clone();}
        internal byte[] CopyColumns(){return(byte[])columns.Clone();}
        internal byte[] CopyPresets(bool beforeInitialization){return(byte[])(beforeInitialization?coldPresets:readyPresets).Clone();}
        internal byte[] CopyBank(){return(byte[])bank.Clone();}
        internal uint[] CopyOwnerCounters(){return(uint[])counters.Clone();}
        internal uint[] CopyConsumerCounters(){var result=new uint[4];Array.Copy(counters,1,result,0,4);return result;}
        static void Put(byte[] b,int at,int value){BitConverter.GetBytes(value).CopyTo(b,at);}
        static void Word(byte[] b,int at,int value){BitConverter.GetBytes((short)value).CopyTo(b,at);}
    }
}
