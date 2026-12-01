using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticePairedDifficultyChecks
    {
        static void Need(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);
            var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            Func<uint,PracticeIntentTerrainProfile,PracticePairedClock> create=delegate(uint seed,PracticeIntentTerrainProfile terrain)
            {return PracticePairedClock.CreateDifficultyCadence(tables,programs,map,presets,seed,terrain,3);};
            var witnesses=new Dictionary<string,PracticePairedClock>();
            check("Rawdifficulty3 initialized pair matches4108 complete original states including scaled weights and all carried pools",delegate
            {
                int index=0,contexts=0,frames=0;
                foreach(uint seed in new[]{731u,0u})foreach(var terrain in new[]{PracticeIntentTerrainProfile.Clear,PracticeIntentTerrainProfile.SingleCopiedObstacle})
                {
                    var s=create(seed,terrain);var weights=s.Startup.CopyWeights();Need(s.Startup.Difficulty==3&&weights[0]==4000&&weights[1]==1250&&weights[2]==5000,"Actual original initializer scales all three weights");
                    while(true)
                    {
                        var row=PairedDifficulty1463Goldens.Packets[index++].Split(',');
                        Need(int.Parse(row[0])==s.Startup.CorpusProfile&&int.Parse(row[1])==(int)terrain&&int.Parse(row[2])==4&&int.Parse(row[3])==s.RecordIndex&&
                            int.Parse(row[5])==s.WorldFrames&&int.Parse(row[6])==s.ActivePolls,"Original difficulty context/order");
                        Need(row[7]==PracticePairedClockChecks.Digest(s),"Original full rawdifficulty3 packet "+seed+"/"+terrain+"/record"+s.RecordIndex);
                        if(s.HeaderCalled)
                        {
                            frames++;Need(s.DriverCalled&&s.ActivePolls==s.WorldFrames&&s.PhaseCounter==31+s.WorldFrames&&s.Clock.DeltaMilliseconds==40,"Continuous40ms rawdifficulty3 body");
                            if(seed==731&&Array.IndexOf(new[]{1,33,65,161,165,193,222,223,224,225,254,255,1024},s.WorldFrames)>=0)witnesses[(int)terrain+":"+s.WorldFrames]=s;
                        }
                        if(s.IsReleased)break;s=s.Step();
                    }
                    contexts++;Need(s.FrameLimit==1024&&s.RecordIndex==1026&&s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250,"Complete rawdifficulty3 cleanup");
                }
                Need(index==4108&&contexts==4&&frames==4096,"Exact original difficulty packet/history/frame totals");
            });
            check("Scaled AI wait differs from baseline while owner phase and movement scheduler preserve distinct boundaries",delegate
            {
                Need(witnesses["0:65"].Fleet(16).Deadline==18905&&witnesses["0:65"].Fleet(16).Goal==3,"4000ms wait scheduled at14905");
                var early=witnesses["0:161"];Need(early.PhaseCounter%32==0&&early.BodyClock.GameMilliseconds==18745&&early.Fleet(16).Goal==3,"Aligned visit before deadline");
                var equal=witnesses["0:165"];Need(equal.BodyClock.GameMilliseconds==18905&&equal.PhaseCounter%32!=0&&equal.Fleet(16).Goal==3,"Unaligned clock equality does not execute owner");
                var emit=witnesses["0:193"];Need(emit.Fleet(16).Goal==4&&emit.Fleet(16).FirstWaypoint==new Point(250,0)&&emit.Fleet(16).Position==new Point(230,420)&&emit.Fleet(17).Position==new Point(230,250),"Aligned emission precedes scheduler visit");
                Need(witnesses["0:222"].Fleet(16).Position==emit.Fleet(16).Position&&witnesses["0:223"].Fleet(16).Position==new Point(230,418)&&witnesses["0:223"].Fleet(17).Position==new Point(227,252),"First clear movements223");
                Need(witnesses["1:223"].World.CopyFleetPool()[16*492+482]==254&&witnesses["1:224"].Fleet(16).NavigationFlag==1&&witnesses["1:224"].Fleet(16).Deadline==25265&&
                    witnesses["1:254"].Fleet(16).Position==new Point(230,420)&&witnesses["1:255"].Fleet(16).Position==new Point(232,420),"Scaled route cooldown and first detour255");
                var baseline=PracticePairedClock.CreateCadence(tables,programs,map,presets,731,PracticeIntentTerrainProfile.Clear);while(baseline.WorldFrames<193)baseline=baseline.Step();
                Need(baseline.Startup.Difficulty==0&&baseline.Fleet(16).Goal==3&&baseline.Fleet(16).Deadline==46905&&baseline.Fleet(16).Position==emit.Fleet(16).Position,"Same prepared inputs retain earlier raw0 behavior");
            });
            check("Rawdifficulty3 copy owns exports and resets the exact initial difficulty context",delegate
            {
                var s=create(0,PracticeIntentTerrainProfile.SingleCopiedObstacle);string initial=PracticePairedClockChecks.Digest(s);while(s.WorldFrames<255)s=s.Step();string before=PracticePairedClockChecks.Digest(s);
                s.Startup.CopyWeights()[0]=0;s.CopyGrid(16).CopyCells()[0]^=1;s.CopyGrid(17).CopyCells()[0]^=1;s.CopyCandidateScratch()[0]^=1;s.CopySharedTail()[0]^=1;
                s.Startup.CopyHeapRows()[16*4096]^=1;s.World.CopyTerrainPool()[0]^=1;Need(PracticePairedClockChecks.Digest(s)==before,"No exported mutable difficulty state");
                var reset=s.Reset();Need(reset.Startup.Difficulty==3&&reset.Profile==PracticePairedClockProfile.Difficulty3Cadence&&reset.Startup.StartupSeed==0&&reset.FrameLimit==1024&&
                    reset.RecordIndex==0&&PracticePairedClockChecks.Digest(reset)==initial,"Exact difficulty3 reset through paired preparation");
            });
            check("Difficulty factory rejects unsupported raw levels and preserves old paired and clock factory admissions",delegate
            {
                int rejected=0;
                foreach(int level in new[]{-1,0,1,2,4})try{PracticePairedClock.CreateDifficultyCadence(tables,programs,map,presets,731,PracticeIntentTerrainProfile.Clear,level);}catch(NotSupportedException){rejected++;}
                foreach(Action invalid in new Action[]{delegate{create(1,PracticeIntentTerrainProfile.Clear);},delegate{create(731,(PracticeIntentTerrainProfile)2);},
                    delegate{PracticePairedClock.Create(tables,programs,map,presets,731,PracticeIntentTerrainProfile.Clear,PracticePairedClockProfile.Difficulty3Cadence);},
                    delegate{PracticePairedClock.SampleAt(PracticePairedClockProfile.Difficulty3Cadence,1);},
                    delegate{PracticePairedClock.SourceSampleAt(PracticePairedClockProfile.Difficulty3Cadence,1025);},
                    delegate{PracticePairedIntent.CreateDifficultyFixture(tables,programs,map,presets,731,3).Step();}})
                    try{invalid();}catch(NotSupportedException){rejected++;}catch(ArgumentOutOfRangeException){rejected++;}
                Need(rejected==11&&PracticePairedClock.MaximumFrames==256&&PracticePairedIntent.MaximumPolls==128&&PracticePairedNavigation.MaximumPolls==320&&PracticePairedArrival.MaximumPolls==8192,"Separate raw3 guards and earlier bounds");
            });
        }
    }
}
