using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;

namespace FleetLab
{
    internal static class PracticePairedCadenceChecks
    {
        static void Need(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);
            var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            Func<uint,PracticeIntentTerrainProfile,PracticePairedClock> create=delegate(uint seed,PracticeIntentTerrainProfile terrain)
            {return PracticePairedClock.CreateCadence(tables,programs,map,presets,seed,terrain);};
            var witnesses=new Dictionary<string,PracticePairedClock>();
            check("40ms initialized pair matches4108 complete original clock/world states across four1024-frame histories",delegate
            {
                int index=0,contexts=0,frames=0;
                foreach(uint seed in new[]{731u,0u})foreach(var terrain in new[]{PracticeIntentTerrainProfile.Clear,PracticeIntentTerrainProfile.SingleCopiedObstacle})
                {
                    var s=create(seed,terrain);
                    while(true)
                    {
                        var row=PairedCadence1444Goldens.Packets[index++].Split(',');
                        Need(int.Parse(row[0])==s.Startup.CorpusProfile&&int.Parse(row[1])==(int)terrain&&int.Parse(row[2])==3&&
                            int.Parse(row[3])==s.RecordIndex&&int.Parse(row[5])==s.WorldFrames&&int.Parse(row[6])==s.ActivePolls,"Original40ms context/order");
                        Need(row[7]==PracticePairedClockChecks.Digest(s),"Original full40ms packet seed"+seed+"/"+terrain+"/record"+s.RecordIndex);
                        if(s.HeaderCalled)
                        {
                            frames++;Need(s.DriverCalled&&s.PauseWord==0&&s.ActivePolls==s.WorldFrames&&s.Clock.DeltaMilliseconds==40&&
                                s.BodyClock.DeltaMilliseconds==40&&s.BodyClock.GameMilliseconds==PracticePairedClock.CadenceSampleAt(s.WorldFrames)&&
                                s.PhaseCounter==31+s.WorldFrames,"Complete40ms continuous phase and no clock reset");
                            if(seed==731&&Array.IndexOf(new[]{1,33,65,864,865,866,896,897,898,915,916,917,918,947,948,1024},s.WorldFrames)>=0)
                                witnesses[(int)terrain+":"+s.WorldFrames]=s;
                        }
                        if(s.IsReleased)break;s=s.Step();
                    }
                    contexts++;Need(s.FrameLimit==1024&&s.RecordIndex==1026&&s.WorldFrames==1024&&s.PhaseCounter==1055&&
                        s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250,"Original40ms cleanup after1024 frames");
                }
                Need(index==4108&&contexts==4&&frames==4096,"Exact source record/history/frame counts");
            });
            check("40ms source wait equality waypoint emission scheduler admission and obstacle replan stay distinct",delegate
            {
                var wait=witnesses["0:65"];Need(wait.Fleet(16).Goal==3&&wait.Fleet(16).Deadline==46905&&wait.Fleet(17).Deadline==46905,"Actual first long wait");
                var equality=witnesses["0:865"];Need(equality.BodyClock.GameMilliseconds==46905&&equality.Fleet(16).Goal==3&&equality.Fleet(16).FirstWaypoint.X==-1,"Strict aligned equality holds");
                Need(witnesses["0:866"].Fleet(16).Goal==3&&witnesses["0:896"].Fleet(16).FirstWaypoint.X==-1,"Nonaligned after-deadline frames do not emit");
                var emitted=witnesses["0:897"];Need(emitted.Fleet(16).Goal==4&&emitted.Fleet(16).FirstWaypoint==new Point(250,0)&&
                    emitted.Fleet(16).Position==new Point(230,420)&&emitted.Fleet(17).Position==new Point(230,250),"Emission is not a movement visit");
                Need(witnesses["0:915"].Fleet(16).Position==emitted.Fleet(16).Position&&witnesses["0:915"].Fleet(17).Position==emitted.Fleet(17).Position,"Scheduler still holds through915");
                var moved=witnesses["0:916"];Need(moved.Fleet(16).Position==new Point(230,418)&&moved.Fleet(17).Position==new Point(227,252),"Both clear fleets first move at916");
                var blocked=witnesses["1:916"];Need(blocked.Fleet(16).Position==new Point(230,420)&&blocked.World.CopyFleetPool()[16*492+482]==254&&blocked.Fleet(16).NavigationFlag==0,"Obstacle collision before navigation");
                Need(witnesses["1:917"].Fleet(16).NavigationFlag==1&&witnesses["1:947"].Fleet(16).Position==new Point(230,420)&&
                    witnesses["1:948"].Fleet(16).Position==new Point(232,420),"Replan917,first detour movement948");
            });
            check("40ms copies own grids backing and terrain and reset applied cadence with full initial state",delegate
            {
                var initial=create(0,PracticeIntentTerrainProfile.SingleCopiedObstacle);string digest=PracticePairedClockChecks.Digest(initial);var s=initial;
                while(s.WorldFrames<948)s=s.Step();string before=PracticePairedClockChecks.Digest(s);
                s.CopyGrid(16).CopyCells()[0]^=1;s.CopyGrid(17).CopyCells()[0]^=1;s.CopyCandidateScratch()[0]^=1;s.CopySharedTail()[0]^=1;
                s.CopyOrders()[0]^=1;s.Startup.CopyHeapRows()[16*4096]^=1;s.World.CopyTerrainPool()[0]^=1;
                Need(PracticePairedClockChecks.Digest(s)==before,"No mutable exported cadence state");var reset=s.Reset();
                Need(reset.Profile==PracticePairedClockProfile.Cadence40Milliseconds&&reset.FrameLimit==1024&&reset.Startup.StartupSeed==0&&
                    reset.TerrainProfile==PracticeIntentTerrainProfile.SingleCopiedObstacle&&reset.RecordIndex==0&&PracticePairedClockChecks.Digest(reset)==digest,"Exact applied40ms reset");
            });
            check("40ms factory has separate boundaries while old256 128 320 8192 admissions retain their guards",delegate
            {
                int rejected=0;
                foreach(Action invalid in new Action[]{delegate{create(1,PracticeIntentTerrainProfile.Clear);},delegate{create(731,(PracticeIntentTerrainProfile)2);},
                    delegate{PracticePairedClock.CadenceSampleAt(0);},delegate{PracticePairedClock.CadenceSampleAt(1025);},
                    delegate{PracticePairedClock.Create(tables,programs,map,presets,731,PracticeIntentTerrainProfile.Clear,PracticePairedClockProfile.Cadence40Milliseconds);},
                    delegate{PracticePairedClock.SampleAt(PracticePairedClockProfile.Cadence40Milliseconds,1);},
                    delegate{PracticePairedClock.PauseAt(PracticePairedClockProfile.Cadence40Milliseconds,1);},
                    delegate{PracticePairedClock.ActiveAt(PracticePairedClockProfile.Cadence40Milliseconds,0);},
                    delegate{PracticePairedClock.SampleAt(PracticePairedClockProfile.FastSamples,257);}})
                    try{invalid();}catch(NotSupportedException){rejected++;}catch(ArgumentOutOfRangeException){rejected++;}
                Need(rejected==9&&PracticePairedClock.MaximumFrames==256&&PracticePairedIntent.MaximumPolls==128&&
                    PracticePairedNavigation.MaximumPolls==320&&PracticePairedArrival.MaximumPolls==8192,"No broadened old contracts");
                var s=create(731,PracticeIntentTerrainProfile.Clear);while(!s.IsReleased)s=s.Step();bool stopped=false;
                try{s.Step();}catch(InvalidOperationException){stopped=true;}Need(stopped,"No cadence update after release");
            });
        }
    }
}
