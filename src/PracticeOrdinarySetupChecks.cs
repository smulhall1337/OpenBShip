using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
namespace FleetLab
{
    internal static class PracticeOrdinarySetupChecks
    {
        static readonly uint[] Seeds={0u,731u,0xffffffffu,143514006u};
        static void Need(bool value,string text){if(!value)throw new InvalidDataException(text);}
        static string Hash(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
        static bool Reject(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(InvalidDataException){return true;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}}
        static Dictionary<string,byte[]> Zeros(){var input=new Dictionary<string,byte[]>();for(int n=0;n<PracticeOrdinarySetupState.RegionNames.Length;n++)input.Add(PracticeOrdinarySetupState.RegionNames[n],new byte[PracticeOrdinarySetupState.RegionSizes[n]]);return input;}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN")),file=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            check("Ordinary whole startup and supplied repeat match88 original before and88 after complete region digests",delegate
            {
                int row=0;foreach(uint seed in Seeds)
                {
                    var first=PracticeOrdinarySetupState.CreateFirst(programs,map,file,seed);
                    for(int pass=0;pass<2;pass++)
                    {
                        var input=pass==0?Zeros():first.CreateSuppliedRepeatInput();var state=pass==0?first:PracticeOrdinarySetupState.CreateSecond(first,programs,map,file);
                        foreach(string name in PracticeOrdinarySetupState.RegionNames)
                        {
                            var original=OrdinarySetupGoldens.Regions[row++].Split(',');Need(original[0]==seed.ToString()&&original[1]==pass.ToString()&&original[2]==name,"Original region ordering");
                            Need(Hash(input[name])==original[3]&&Hash(state.CopyRegion(name))==original[4],"Complete original ordinary region "+seed+"/"+pass+"/"+name);
                        }
                    }
                }
                Need(row==88,"Eight supplied invocations,eleven complete regions each");
            });
            check("Ordinary startup preserves216 original scalar observations and independent resource context transitions",delegate
            {
                int profile=0,scalar=0;foreach(uint seed in Seeds)
                {
                    var first=PracticeOrdinarySetupState.CreateFirst(programs,map,file,seed);
                    for(int pass=0;pass<2;pass++)
                    {
                        var state=pass==0?first:PracticeOrdinarySetupState.CreateSecond(first,programs,map,file);var source=OrdinarySetupGoldens.Profiles[profile++].Split(',');
                        Need(source[0]==seed.ToString()&&source[1]==pass.ToString()&&source[2]==state.Seed.ToString()&&source[3]==state.Prefix.GameMilliseconds.ToString()&&source[4]==state.Prefix.PhaseCounter.ToString()&&source[5]==state.FirstFreeFleet.ToString()&&source[6]==state.RandomState.ToString(),"Original seed/clock/phase/RNG/index");
                        var counts=new List<string>();foreach(uint v in state.CopyOwnerCounters())foreach(byte b in BitConverter.GetBytes(v))counts.Add(b.ToString("X2"));Need(source[7]==string.Join("-",counts.ToArray()),"Original owner counters");
                        Need(source[8]==(10*(pass+1)).ToString()&&source[9]==(pass+1).ToString(),"Recorded original UI/clock adapter observations");
                        Need(source[10]==(66*(pass+1)).ToString()&&source[11]==(pass==0?0:65).ToString()&&source[12]==(pass==0?66:67).ToString()&&source[13]==pass.ToString(),"Recorded original controlled allocator observations");
                        Need(Hash(state.CopyPresets())==source[14]&&state.Prefix.GameState==2&&state.Prefix.ViewContext==7&&state.Prefix.Owner==0&&state.Prefix.SelectedFleet==0&&state.Prefix.SelectedUnit==0&&state.Prefix.FileName=="BSSB201.SCN"&&PracticeOrdinarySetupState.LoadedResourceName=="BSSB202.SCN","Distinct contexts,names,selections and complete preset table");
                        foreach(var field in state.Prefix.OriginalScalarSettings){string row=seed+","+pass+","+field.Address.ToString("X8")+","+field.Bytes+","+field.Value;Need(OrdinarySetupGoldens.Scalars[scalar++]==row,"Original scalar retained through whole resource load");}
                    }
                }
                Need(profile==8&&scalar==216,"Exact numeric source profile/scalar extents");
            });
            check("Ordinary repeat retains unused fields clears reset fields isolates snapshots and rejects unsupported continuation",delegate
            {
                int changed=0;foreach(uint seed in Seeds)
                {
                    var first=PracticeOrdinarySetupState.CreateFirst(programs,map,file,seed);string retained=Hash(first.CopyRegion("Ships"));var input=first.CreateSuppliedRepeatInput();input["Ships"][0]^=1;input.Remove("Fleets");Need(Hash(first.CopyRegion("Ships"))==retained,"Supplied input isolation");
                    var second=PracticeOrdinarySetupState.CreateSecond(first,programs,map,file);byte[] s=second.CopyRegion("Ships"),f=second.CopyRegion("Fleets");int u=1499*268,v=249*492;
                    Need(BitConverter.ToInt16(s,u+16)==0x1234&&BitConverter.ToInt16(s,u+6)==-7&&BitConverter.ToInt16(s,u+260)==0x5678&&BitConverter.ToInt16(f,v+6)==-7&&BitConverter.ToInt16(f,v+12)==234&&f[v+484]==0xef,"Opaque inactive state retained");
                    Need(BitConverter.ToInt16(s,u+4)==1499&&BitConverter.ToUInt32(s,u+56)==0&&s[u+88]==0&&BitConverter.ToUInt32(f,v+16)==0&&BitConverter.ToUInt32(f,v+96)==0&&f[v+485]==0&&f[v+486]==0&&f[v+490]==0,"Sparse reset writes clear their fields");
                    Need(BitConverter.ToUInt32(second.CopyRegion("PrimaryOrders"),4)==0xfffffff0&&second.Prefix.PhaseCounter==0x13579c20,"Unsigned deadline and supplied advanced phase retained");
                    var wrong=PracticeOrdinarySetupState.CreateFirst(programs,map,file,second.Seed);Need(Hash(wrong.CopyRegion("Ships"))!=Hash(s)&&Hash(wrong.CopyRegion("Fleets"))!=Hash(f),"Fresh zero replacement is detected");changed++;
                    s[0]^=1;second.CopyPresets()[0]^=1;second.CopyOwnerCounters()[0]^=1;Need(Hash(first.CopyRegion("Ships"))==retained&&Hash(second.CopyRegion("Ships"))!=Hash(s),"Snapshot export isolation");
                    Need(!first.IsReadyForSimulation&&!second.IsReadyForSimulation&&Reject(delegate{second.AdvanceSimulation();})&&Reject(delegate{PracticeOrdinarySetupState.CreateSecond(second,programs,map,file);}),"Explicit continuation and third-setup boundaries");
                }
                var good=PracticeOrdinarySetupState.CreateFirst(programs,map,file,0);Need(Reject(delegate{PracticeOrdinarySetupState.CreateFirst(programs,map,file,1);})&&Reject(delegate{good.CopyRegion("Unknown");}),"Unsupported seed and unknown region reject");
                var bad=(byte[])file.Clone();bad[0]^=1;Need(Reject(delegate{PracticeOrdinarySetupState.CreateFirst(programs,map,bad,0);}),"Changed file identity rejects");
                var badMap=(byte[])map.Clone();badMap[0]^=1;Need(Reject(delegate{PracticeOrdinarySetupState.CreateFirst(programs,badMap,file,0);}),"Changed map identity rejects");Need(changed==4,"Four source substitution controls");
            });
            check("Reset then initialize prefix matches20 original numeric cases220 complete regions and540 scalar observations",delegate
            {
                int region=0,scalar=0;for(int id=0;id<20;id++)
                {
                    var row=OrdinarySetupGoldens.PrefixCases[id].Split(',');var input=new Dictionary<string,byte[]>();for(int n=0;n<PracticeOrdinarySetupState.RegionNames.Length;n++){var bytes=new byte[PracticeOrdinarySetupState.RegionSizes[n]];for(int at=0;at<bytes.Length;at++)bytes[at]=(byte)(at*17+n*13+id*7+3);input.Add(PracticeOrdinarySetupState.RegionNames[n],bytes);}
                    var state=PracticeWorldStartupPrefixState.CreateComparison(input,uint.Parse(row[18]),int.Parse(row[0]),row[1]=="1",uint.Parse(row[2]),uint.Parse(row[14]),int.Parse(row[19]),int.Parse(row[20]));
                    Need(state.RandomState==uint.Parse(row[4])&&state.Owner==int.Parse(row[5])&&state.LocalOwner==int.Parse(row[6])&&state.FileName==row[7]&&state.CameraX==int.Parse(row[8])&&state.CameraY==int.Parse(row[9])&&state.ScaleX==int.Parse(row[10])&&state.ScaleY==int.Parse(row[11])&&state.TargetZoom==int.Parse(row[12])&&state.AnimateZoom==(row[13]=="1")&&state.PhaseCounter==uint.Parse(row[15])&&state.SelectedFleet==int.Parse(row[16])&&state.SelectedUnit==int.Parse(row[17]),"Original prefix header");
                    foreach(string name in PracticeOrdinarySetupState.RegionNames){var original=OrdinarySetupGoldens.PrefixRegions[region++].Split(',');Need(original[0]==id.ToString()&&original[1]==name&&original[2]==Hash(state.CopyRegion(name)),"Original prefix complete region");}
                    foreach(var field in state.OriginalScalarSettings)Need(OrdinarySetupGoldens.PrefixScalars[scalar++]==id+","+field.Address.ToString("X8")+","+field.Bytes+","+field.Value,"Original prefix scalar");
                    Need(!state.IsReadyForSimulation&&Reject(delegate{state.AdvanceBeyondResourceBoundary();}),"Prefix resource boundary explicit");
                }
                Need(region==220&&scalar==540,"Exact original prefix numeric totals");
            });
        }
    }
}
