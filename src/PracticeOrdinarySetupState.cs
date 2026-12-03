using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace FleetLab
{
    // Maintained reconstruction of the compared ordinary game-state2 branch
    // of whole42B940. Original2072R3/2078; independent2073R2/2079 and fresh2075/2081.
    // Cold roots and the explicit inactive-record repeat fixture only. This
    // does not join the application caller, late roster, AI or playable world.
    internal sealed class PracticeOrdinarySetupState
    {
        internal static readonly string[] RegionNames={"Flags16","FleetFlags","PrimaryOrders","SecondaryOrders","Fleets","Terrain","Unknown10","Ships","Timed","SecondaryObjects","Effects"};
        internal static readonly int[] RegionSizes={368,250,78000,78000,123000,246000,1480,402000,21440,61500,800};
        readonly Dictionary<string,byte[]> regions;
        readonly byte[] presets;
        readonly uint[] counters;
        internal PracticeWorldStartupPrefixState Prefix{get;private set;}
        internal uint FirstSeed{get;private set;}
        internal uint Seed{get{return Prefix.ClockSample;}}
        internal uint RandomState{get;private set;}
        internal int FirstFreeFleet{get;private set;}
        internal bool IsRepeated{get;private set;}
        internal bool IsReadyForSimulation{get{return false;}}
        internal const string LoadedResourceName="BSSB202.SCN";

        PracticeOrdinarySetupState(PracticeWorldStartupPrefixState prefix,uint firstSeed,bool repeated,
            Dictionary<string,byte[]> input,byte[] presetTable,uint[] ownerCounters,uint random,int firstFree)
        {
            Prefix=prefix;FirstSeed=firstSeed;IsRepeated=repeated;RandomState=random;FirstFreeFleet=firstFree;
            regions=new Dictionary<string,byte[]>();foreach(string name in RegionNames)regions.Add(name,(byte[])input[name].Clone());
            presets=(byte[])presetTable.Clone();counters=(uint[])ownerCounters.Clone();
        }
        internal static bool IsComparedSeed(uint value){return value==0||value==731||value==0xffffffff||value==143514006;}
        internal static uint NextComparedSeed(uint value)
        {
            if(!IsComparedSeed(value))throw new NotSupportedException("Ordinary setup currently admits four compared seed pairs.");
            return value==0?731u:value==731?0xffffffffu:value==0xffffffff?143514006u:0u;
        }
        static void PinPresets(byte[] file)
        {
            if(file==null||file.Length!=20137)throw new NotSupportedException("Compared WORLDDOM.FLT required.");
            using(var h=SHA256.Create())if(BitConverter.ToString(h.ComputeHash(file)).Replace("-","")!="DB37974B1A6A343D4534EB769F5069B01457CA04DAB8AC8C7E15C103B4F588C5")throw new NotSupportedException("Compared WORLDDOM.FLT identity required.");
        }
        internal static PracticeOrdinarySetupState CreateFirst(string programs,byte[] map,byte[] presetFile,uint seed)
        {
            if(!IsComparedSeed(seed))throw new NotSupportedException("Choose one of the four compared ordinary setup seeds.");
            PinPresets(presetFile);
            var zero=new Dictionary<string,byte[]>();for(int n=0;n<RegionNames.Length;n++)zero.Add(RegionNames[n],new byte[RegionSizes[n]]);
            var prefix=PracticeWorldStartupPrefixState.CreateComparison(zero,12345,0,false,seed,0x13579bdf,2,7);
            var pools=new Dictionary<string,byte[]>();foreach(string name in RegionNames)pools.Add(name,prefix.CopyRegion(name));
            // The existing API also calculates a later pass. Its stages are
            // independent snapshots; take stage2 BEFORE that later data pass.
            var loaded=PracticeMapStartup.CreateBssb202(programs,map,seed);var stage=loaded.Stages[2];
            pools["Ships"]=stage.CopyShipPool();pools["Fleets"]=stage.CopyFleetPool();pools["Terrain"]=loaded.CopyTerrainPool();
            var scene=Scenario.Load(map,LoadedResourceName);
            for(int x=0;x<64;x++)for(int y=0;y<64;y++)if(scene.At(x,y).Kind==5)throw new NotSupportedException("Positive kind5 construction is outside the compared ordinary setup profile.");
            var parsed=PracticeFormationPresets.Read(presetFile);if(parsed.LoadedRecordCount!=40||parsed.VisitedSlots!=40)throw new NotSupportedException("Compared contiguous40-slot preset table required.");
            var table=new byte[40*402];Array.Copy(parsed.CopyTable(),table,table.Length);
            return new PracticeOrdinarySetupState(prefix,seed,false,pools,table,stage.CopyOwnerCounters(),stage.RandomState,stage.NextInactiveFleet);
        }
        internal byte[] CopyRegion(string name)
        {
            byte[] value;if(name==null||!regions.TryGetValue(name,out value))throw new ArgumentException("Unknown ordinary setup region.","name");return(byte[])value.Clone();
        }
        internal byte[] CopyPresets(){return(byte[])presets.Clone();}
        internal uint[] CopyOwnerCounters(){return(uint[])counters.Clone();}
        static void Word(byte[] b,int at,int value){BitConverter.GetBytes(unchecked((short)value)).CopyTo(b,at);}
        static void Dword(byte[] b,int at,uint value){BitConverter.GetBytes(value).CopyTo(b,at);}
        internal Dictionary<string,byte[]> CreateSuppliedRepeatInput()
        {
            if(IsRepeated)throw new InvalidOperationException("Reset to the first setup before preparing another compared repeat.");
            var input=new Dictionary<string,byte[]>();foreach(string name in RegionNames)input.Add(name,CopyRegion(name));
            // Explicit diagnostic mutations in unused records, not gameplay
            // damage or a completed battle. Valid normalized links are cleared
            // by reset; opaque owner/XY/HP/ammunition fields deliberately survive.
            var ships=input["Ships"];var fleets=input["Fleets"];int u=1499*268,f=249*492;
            Word(ships,u+4,0xbeef);Word(ships,u+6,-7);Word(ships,u+8,234);Word(ships,u+10,345);Word(ships,u+16,0x1234);Dword(ships,u+56,(uint)(0x4b47a0+f));ships[u+88]=0xab;Word(ships,u+96,-1234);Word(ships,u+260,0x5678);
            Word(fleets,f+6,-7);Word(fleets,f+12,234);Word(fleets,f+14,345);Dword(fleets,f+16,(uint)(0x4fc340+u));Word(fleets,f+60,17);fleets[f+63]=0xcd;Dword(fleets,f+64+8*4,0xdeadbeef);fleets[f+484]=0xef;fleets[f+485]=0xcc;fleets[f+486]=0xaa;fleets[f+490]=0xbb;
            return input;
        }
        internal static PracticeOrdinarySetupState CreateSecond(PracticeOrdinarySetupState first,string programs,byte[] map,byte[] presetFile)
        {
            if(first==null||first.IsRepeated)throw new InvalidOperationException("One compared first setup is required.");
            uint seed=NextComparedSeed(first.Seed);var input=first.CreateSuppliedRepeatInput();var cold=CreateFirst(programs,map,presetFile,seed);
            var prefix=PracticeWorldStartupPrefixState.CreateComparison(input,0xfffffff0,0,false,seed,0x13579c20,2,7);
            var pools=new Dictionary<string,byte[]>();foreach(string name in RegionNames)
            {
                var reset=prefix.CopyRegion(name);
                if(name=="Ships"||name=="Fleets"||name=="Terrain")
                {
                    var constructed=cold.CopyRegion(name);int stride=name=="Ships"?268:492;
                    for(int at=0;at<constructed.Length;at+=stride)if(BitConverter.ToInt32(constructed,at)!=0)Array.Copy(constructed,at,reset,at,stride);
                }
                pools.Add(name,reset);
            }
            // Validated only for this prior setup and these inactive mutations.
            // Do not use this merge for arbitrary active warm-state fields.
            return new PracticeOrdinarySetupState(prefix,first.FirstSeed,true,pools,cold.presets,cold.counters,cold.RandomState,cold.FirstFreeFleet);
        }
        internal void AdvanceSimulation(){throw new NotSupportedException("Ordinary setup comparison ends here. Application/roster/late/AI continuation and playable Practice are not joined.");}
    }
}
