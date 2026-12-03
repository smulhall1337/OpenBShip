using System;
using System.IO;
using System.Security.Cryptography;

namespace FleetLab
{
    // Only the four original2093/2114/2142 BSSB205 histories are admitted.
    // Source world coordinates are 10 units per map cell; SCN storage is X-major.
    internal static class PracticeScenarioResources
    {
        internal const string MapHash="09481585EE2CE781D9549D4E5FF06D182D31EB30FECFC68EF2B96CB50428BB0D";
        internal const string PresetsHash="DB37974B1A6A343D4534EB769F5069B01457CA04DAB8AC8C7E15C103B4F588C5";
        internal const string PolicyHash="1B460281D288AC47FE3BFF146CBF5BC3D8826D08565AEC521C6776CC7C2E306B";
        internal static uint[] Seeds { get { return new[]{0u,731u,uint.MaxValue,143514006u}; } }
        internal static string Hash(byte[] bytes)
        {
            if(bytes==null)throw new ArgumentNullException("bytes");
            using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","");
        }
        internal static void ValidateInput(byte[] map,byte[] presets,uint seed)
        {
            if(map==null||map.Length!=33489||Hash(map)!=MapHash)throw new InvalidDataException("This study requires the compared BSSB205.SCN.");
            if(presets==null||presets.Length!=20137||Hash(presets)!=PresetsHash)throw new InvalidDataException("This study requires the compared WORLDDOM.FLT.");
            if(Array.IndexOf(Seeds,seed)<0)throw new NotSupportedException("Choose one of the four compared scenario seeds.");
        }
        internal static byte[] Policy(string programs)
        {
            var bytes=File.ReadAllBytes(Path.Combine(programs,"ScenarioFivePolicy.seqbin"));
            if(bytes.Length!=104||Hash(bytes)!=PolicyHash)throw new InvalidDataException("Scenario policy is missing or changed. Run Setup again with the supported original game folder.");
            return bytes;
        }
        // Observed comparison backing: the first16 tail bytes are supplied
        // A7 guard canaries; the remaining544 bytes are zero in all four native
        // fixtures. This is not a recovered natural movement allocation.
        internal static byte[] DiagnosticShared(byte[] runtime)
        {
            if(runtime==null||runtime.Length!=78000)throw new InvalidDataException("A complete initialized task pool is required.");
            var shared=new byte[78560];Array.Copy(runtime,shared,runtime.Length);for(int n=78000;n<78016;n++)shared[n]=0xa7;return shared;
        }
        internal static byte[] Terrain(Scenario scene)
        {
            var records=new byte[500*492];
            for(int n=0;n<500;n++)BitConverter.GetBytes((short)n).CopyTo(records,n*492+4);
            int slot=0;
            for(int x=0;x<64;x++)for(int y=0;y<64;y++)
            {
                var cell=scene.At(x,y);if(cell.Kind!=2)continue;
                if(slot==500)throw new InvalidDataException("Terrain pool exceeds the source boundary.");
                int at=slot++*492,value=unchecked((sbyte)cell.Value);
                BitConverter.GetBytes(1).CopyTo(records,at);
                BitConverter.GetBytes((short)(value==-1?0:value)).CopyTo(records,at+6);
                BitConverter.GetBytes((short)(x*10)).CopyTo(records,at+12);BitConverter.GetBytes((short)(y*10)).CopyTo(records,at+14);
            }
            if(slot!=375)throw new InvalidDataException("Unexpected compared scenario terrain count.");
            return records;
        }
        internal static byte[] Columns(Scenario scene,PracticeUnitCatalog catalog)
        {
            var bytes=new byte[65*64*402];
            for(int x=0;x<64;x++)for(int y=0;y<64;y++)
            {
                int at=(x*64+y)*402;var cell=scene.At(x,y);bytes[at]=cell.Kind;bytes[at+1]=cell.Value;
                if(cell.Payload!=null)Array.Copy(cell.Payload,0,bytes,at+2,400);
            }
            for(int player=0;player<scene.Players;player++)for(int category=0;category<2;category++)
            {
                int slot=0;
                foreach(var payload in scene.Groups[player][category])
                {
                    int at=64*64*402+(player*10+category*5+slot++)*402+2;
                    if(at>bytes.Length-400)throw new InvalidDataException("Group payload exceeds the allocated SCN column.");
                    Array.Copy(payload,0,bytes,at,400);
                    // 40332D..34A consumes the low byte of each source run.
                    // The remaining three bytes of every grid DWORD retain.
                    for(int row=0;row<10;row++)for(int column=0;column<10;column++)
                    {
                        int code=bytes[at+(row*10+column)*4];if(code==1)continue;
                        if(code<1||code>catalog.Markers.Length||catalog.Markers[code-1]==0||catalog.Markers[code-1]>10)
                            throw new NotSupportedException("The group contains an uncompared source construction dispatch.");
                        for(int end=column;end<10;end++){int dest=at+(row*10+end)*4;if(bytes[dest]==1)break;bytes[dest]=1;}
                    }
                }
            }
            return bytes;
        }
    }
}
