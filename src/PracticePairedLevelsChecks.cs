using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticePairedLevelsChecks
    {
        static void Need(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);
            var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            Func<uint,PracticeIntentTerrainProfile,int,PracticePairedClock> create=delegate(uint seed,PracticeIntentTerrainProfile terrain,int level)
            {return PracticePairedClock.CreateIntermediateDifficultyCadence(tables,programs,map,presets,seed,terrain,level);};
            var witnesses=new Dictionary<string,PracticePairedClock>();
            check("Intermediate difficulties match8216 full original states across both seeds and terrain histories",delegate
            {
                int index=0,contexts=0,frames=0;
                foreach(uint seed in new[]{731u,0u})foreach(var terrain in new[]{PracticeIntentTerrainProfile.Clear,PracticeIntentTerrainProfile.SingleCopiedObstacle})foreach(int level in new[]{1,2})
                {
                    var s=create(seed,terrain,level);var weights=s.Startup.CopyWeights();int factor=1<<level;
                    Need(s.Startup.Difficulty==level&&weights[0]==32000/factor&&weights[1]==10000/factor&&weights[2]==40000/factor,"All three actual initializer weights");
                    while(true)
                    {
                        var row=PairedLevels1478Goldens.Packets[index++].Split(',');
                        Need(int.Parse(row[0])==s.Startup.CorpusProfile&&int.Parse(row[1])==(int)terrain&&int.Parse(row[2])==level+4&&int.Parse(row[3])==s.RecordIndex&&int.Parse(row[5])==s.WorldFrames&&int.Parse(row[6])==s.ActivePolls,"Original level context/order");
                        Need(row[7]==PracticePairedClockChecks.Digest(s),"Original complete intermediate packet "+seed+"/"+terrain+"/"+level+"/"+s.RecordIndex);
                        if(s.HeaderCalled)
                        {
                            frames++;Need(s.DriverCalled&&s.ActivePolls==s.WorldFrames&&s.PhaseCounter==31+s.WorldFrames&&s.Clock.DeltaMilliseconds==40,"Continuous40ms intermediate body");
                            int equality=level==1?465:265,emit=level==1?481:289,move=level==1?507:318,detour=level==1?538:349;
                            if(seed==731&&(s.WorldFrames==65||s.WorldFrames==equality||s.WorldFrames==emit||s.WorldFrames==move-1||s.WorldFrames==move||s.WorldFrames==move+1||s.WorldFrames==detour-1||s.WorldFrames==detour))witnesses[level+":"+(int)terrain+":"+s.WorldFrames]=s;
                        }
                        if(s.IsReleased)break;s=s.Step();
                    }
                    contexts++;Need(s.FrameLimit==1024&&s.RecordIndex==1026&&s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250,"Complete intermediate lifecycle");
                }
                Need(index==8216&&contexts==8&&frames==8192,"Exact original packet/context/frame extent");
            });
            check("Intermediate wait equality emission scheduler collision and detour retain distinct original boundaries",delegate
            {
                foreach(int level in new[]{1,2})
                {
                    int deadline=level==1?30905:22905,equality=level==1?465:265,emit=level==1?481:289,move=level==1?507:318,detour=level==1?538:349;
                    Func<int,int,PracticePairedClock> at=delegate(int terrain,int frame){return witnesses[level+":"+terrain+":"+frame];};
                    Need(at(0,65).Fleet(16).Deadline==deadline&&at(0,65).Fleet(16).Goal==3,"Original scaled wait");
                    Need(at(0,equality).BodyClock.GameMilliseconds==deadline&&at(0,equality).PhaseCounter%32!=0&&at(0,equality).Fleet(16).Goal==3,"Clock equality unaligned and held");
                    var emitted=at(0,emit);Need(emitted.Fleet(16).Goal==4&&emitted.Fleet(16).FirstWaypoint==new Point(250,0)&&emitted.Fleet(16).Position==new Point(230,420)&&emitted.Fleet(17).Position==new Point(230,250),"Emission enqueues without moving");
                    Need(at(0,move-1).Fleet(16).Position==emitted.Fleet(16).Position&&at(0,move).Fleet(16).Position==new Point(230,418)&&at(0,move).Fleet(17).Position==new Point(227,252),"Later scheduler admits both clear fleets");
                    Need(at(1,move).World.CopyFleetPool()[16*492+482]==254&&at(1,move+1).Fleet(16).NavigationFlag==1,"Collision then prephase navigation");
                    Need(at(1,detour-1).Fleet(16).Position==new Point(230,420)&&at(1,detour).Fleet(16).Position==new Point(232,420),"Original first copied detour");
                }
            });
            check("Intermediate difficulty exports are immutable and reset preserves exact applied initializer context",delegate
            {
                foreach(int level in new[]{1,2})
                {
                    var s=create(0,PracticeIntentTerrainProfile.SingleCopiedObstacle,level);string initial=PracticePairedClockChecks.Digest(s);while(s.WorldFrames<(level==1?538:349))s=s.Step();string before=PracticePairedClockChecks.Digest(s);
                    s.Startup.CopyWeights()[0]=0;s.CopyGrid(16).CopyCells()[0]^=1;s.CopyGrid(17).CopyCells()[0]^=1;s.CopyCandidateScratch()[0]^=1;s.CopySharedTail()[0]^=1;s.Startup.CopyHeapRows()[16*4096]^=1;s.World.CopyTerrainPool()[0]^=1;
                    Need(PracticePairedClockChecks.Digest(s)==before,"Export owns intermediate state");
                    var reset=s.Reset();Need(reset.Startup.Difficulty==level&&(int)reset.Profile==level+4&&reset.Startup.StartupSeed==0&&reset.FrameLimit==1024&&reset.RecordIndex==0&&PracticePairedClockChecks.Digest(reset)==initial,"Exact applied level reset");
                }
            });
            check("Intermediate factories preserve raw0 raw3 legacy clock and bounded navigation admissions",delegate
            {
                int rejected=0;
                foreach(int level in new[]{-1,0,3,4})try{create(731,PracticeIntentTerrainProfile.Clear,level);}catch(NotSupportedException){rejected++;}
                foreach(int level in new[]{1,2})
                {
                    var profile=(PracticePairedClockProfile)(level+4);
                    foreach(Action invalid in new Action[]{delegate{create(1,PracticeIntentTerrainProfile.Clear,level);},delegate{create(731,(PracticeIntentTerrainProfile)2,level);},delegate{PracticePairedClock.CreateDifficultyCadence(tables,programs,map,presets,731,PracticeIntentTerrainProfile.Clear,level);},delegate{PracticePairedClock.Create(tables,programs,map,presets,731,PracticeIntentTerrainProfile.Clear,profile);},delegate{PracticePairedClock.SampleAt(profile,1);},delegate{PracticePairedClock.PauseAt(profile,1);},delegate{PracticePairedClock.ActiveAt(profile,0);},delegate{PracticePairedClock.SourceSampleAt(profile,1025);},delegate{PracticePairedIntent.CreateIntermediateDifficultyFixture(tables,programs,map,presets,731,level).Step();}})
                        try{invalid();}catch(NotSupportedException){rejected++;}catch(ArgumentOutOfRangeException){rejected++;}
                }
                Need(rejected==22&&PracticePairedClock.MaximumFrames==256&&PracticePairedIntent.MaximumPolls==128&&PracticePairedNavigation.MaximumPolls==320&&PracticePairedArrival.MaximumPolls==8192,"Explicit intermediate and prior guards");
            });
        }
    }
}
