using System;
using System.IO;
using System.Drawing;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace FleetLab
{
    internal static class PracticePairedClockChecks
    {
        static void Need(bool value,string message) { if(!value)throw new InvalidDataException(message); }
        internal static string Digest(PracticePairedClock state)
        {
            using(var memory=new MemoryStream())
            {
                using(var writer=new BinaryWriter(memory,Encoding.UTF8,true))state.WriteOriginalPacket(writer);
                Need(memory.Length==2035028,"Complete PC142201 world/clock packet extent");
                using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(memory.ToArray())).Replace("-","");
            }
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);
            var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            Func<uint,PracticeIntentTerrainProfile,PracticePairedClockProfile,PracticePairedClock> create=delegate(uint seed,PracticeIntentTerrainProfile terrain,PracticePairedClockProfile profile)
            {return PracticePairedClock.Create(tables,programs,map,presets,seed,terrain,profile);};
            var witnesses=new Dictionary<string,PracticePairedClock>();
            check("Clocked initialized pair matches3108 complete original states across12 continuous-phase histories",delegate
            {
                int packets=0,contexts=0,frames=0,held=0,zeros=0;
                foreach(uint seed in new[]{731u,0u})foreach(var terrain in new[]{PracticeIntentTerrainProfile.Clear,PracticeIntentTerrainProfile.SingleCopiedObstacle})
                foreach(var profile in new[]{PracticePairedClockProfile.FastSamples,PracticePairedClockProfile.RepeatedSample,PracticePairedClockProfile.RepeatedAndPaused})
                {
                    var state=create(seed,terrain,profile);
                    while(true)
                    {
                        var row=PairedClock1427Goldens.Packets[packets++].Split(',');
                        Need(int.Parse(row[0])==state.Startup.CorpusProfile&&int.Parse(row[1])==(int)terrain&&int.Parse(row[2])==(int)profile&&
                            int.Parse(row[3])==state.RecordIndex&&int.Parse(row[5])==state.WorldFrames&&int.Parse(row[6])==state.ActivePolls,"Original clocked context/order");
                        Need(row[7]==Digest(state),"Original complete clocked pair seed"+seed+"/"+terrain+"/"+profile+"/record"+state.RecordIndex);
                        if(state.WorldFrames>0&&state.HeaderCalled)
                        {
                            frames++;if(!state.DriverCalled)held++;if(state.Clock.DeltaMilliseconds==1)zeros++;
                            if(seed==731&&terrain==PracticeIntentTerrainProfile.Clear&&Array.IndexOf(new[]{1,33,64,65,66,67,68,97,100,129,132,161,256},state.WorldFrames)>=0)
                                witnesses[(int)profile+":"+state.WorldFrames]=state;
                        }
                        if(state.IsReleased)break;state=state.Step();
                    }
                    contexts++;Need(state.RecordIndex==258&&state.WorldFrames==256&&state.ActivePolls==(profile==PracticePairedClockProfile.RepeatedAndPaused?253:256)&&
                        state.PhaseCounter==(uint)(31+state.ActivePolls)&&state.Startup.LiveAllocations==0&&state.Startup.FreedAllocations==16250,"Original clocked lifecycle");
                }
                Need(packets==3108&&contexts==12&&frames==3072&&held==12&&zeros==8,"Exact full packet/frame/held/zero counts");
            });
            check("Active owner sees body sample before header zero reset and paused frames preserve AI cadence",delegate
            {
                Need(witnesses.Count>30,"Original compared witness snapshots required");
                var baseline=witnesses["0:65"];Need(baseline.Fleet(16).Goal==3&&baseline.Fleet(16).Deadline==108345&&baseline.PhaseCounter==96,"Original wait under continuous source phase");
                var equality=witnesses["0:97"];Need(equality.BodyClock.GameMilliseconds==108345&&equality.Fleet(16).Goal==3&&equality.Fleet(16).FirstWaypoint.X==-1,"Aligned equality holds");
                var emit=witnesses["0:129"];Need(emit.Fleet(16).Goal==4&&emit.Fleet(16).FirstWaypoint==new Point(250,0)&&emit.Fleet(16).Position==new Point(230,418)&&emit.Fleet(17).Position==new Point(227,252),"Owner emits before the same frame's two movement batches");
                var repeated=witnesses["1:65"];Need(repeated.BodyClock.GameMilliseconds==75345&&repeated.BodyClock.DeltaMilliseconds==1000&&repeated.Clock.GameMilliseconds==1&&
                    repeated.Clock.DeltaMilliseconds==1&&repeated.Fleet(16).Deadline==107345&&repeated.World.Clock==1,"Schedule uses75345,not post-header1");
                var next=witnesses["1:66"];Need(next.BodyClock.DeltaMilliseconds==1&&next.Clock.DeltaMilliseconds==77344,"Next body receives reset delta before larger completion delta");
                var paused=witnesses["2:65"];Need(paused.WorldFrames==65&&paused.ActivePolls==64&&paused.PhaseCounter==95&&!paused.DriverCalled&&paused.HeaderCalled&&paused.PauseWord==-32768&&
                    paused.Fleet(16).Goal==2&&paused.Clock.GameMilliseconds==1,"Negative WORD pause holds AI but header resets");
                var resume=witnesses["2:68"];Need(resume.ActivePolls==65&&resume.PhaseCounter==96&&resume.Fleet(16).Goal==3&&resume.Fleet(16).Deadline==111345,"Pause shifts actual owner wait visit");
                Need(witnesses["2:100"].Fleet(16).Goal==3&&witnesses["2:132"].Fleet(16).Goal==4,"Shifted aligned equality and emission");
            });
            check("Clocked copy owns exported heap backing terrain and actor data and resets applied inputs",delegate
            {
                var state=create(0,PracticeIntentTerrainProfile.SingleCopiedObstacle,PracticePairedClockProfile.RepeatedAndPaused);string initial=Digest(state);
                while(state.WorldFrames<160)state=state.Step();string before=Digest(state);
                state.CopyGrid(16).CopyCells()[0]^=1;state.CopyGrid(17).CopyCells()[0]^=1;state.CopyCandidateScratch()[0]^=1;state.CopySharedTail()[0]^=1;
                state.CopyOrders()[0]^=1;state.Startup.CopyHeapRows()[16*4096]^=1;state.World.CopyTerrainPool()[0]^=1;
                Need(Digest(state)==before,"No mutation through clocked exports");var reset=state.Reset();
                Need(reset.Startup.StartupSeed==0&&reset.Profile==PracticePairedClockProfile.RepeatedAndPaused&&reset.TerrainProfile==PracticeIntentTerrainProfile.SingleCopiedObstacle&&
                    reset.RecordIndex==0&&reset.WorldFrames==0&&!reset.TerrainApplied&&reset.Clock.CurrentMilliseconds==12305&&Digest(reset)==initial,"Applied reset reproduces initial full state");
            });
            check("Clocked256-frame profile rejects unsupported contexts and retains earlier128 320 and8192 contracts",delegate
            {
                int rejected=0;var state=create(731,PracticeIntentTerrainProfile.Clear,PracticePairedClockProfile.FastSamples);
                foreach(Action invalid in new Action[]{delegate{create(1,PracticeIntentTerrainProfile.Clear,PracticePairedClockProfile.FastSamples);},
                    delegate{create(731,(PracticeIntentTerrainProfile)2,PracticePairedClockProfile.FastSamples);},
                    delegate{create(731,PracticeIntentTerrainProfile.Clear,(PracticePairedClockProfile)3);},delegate{state.Fleet(18);},delegate{state.CopyGrid(18);},
                    delegate{PracticePairedClock.SampleAt(PracticePairedClockProfile.FastSamples,0);},delegate{PracticePairedClock.PauseAt(PracticePairedClockProfile.FastSamples,257);}})
                    try{invalid();}catch(NotSupportedException){rejected++;}catch(ArgumentOutOfRangeException){rejected++;}
                while(!state.IsReleased)state=state.Step();try{state.Step();}catch(InvalidOperationException){rejected++;}
                Need(rejected==8&&PracticePairedIntent.MaximumPolls==128&&PracticePairedNavigation.MaximumPolls==320&&PracticePairedArrival.MaximumPolls==8192&&PracticeInitializedNavigation.MaximumPolls==320,
                    "Separate bounded APIs and no update after release");
            });
        }
    }
}
