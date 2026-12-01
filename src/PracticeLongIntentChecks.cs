using System;using System.IO;using System.Drawing;using System.Security.Cryptography;using System.Text;
namespace FleetLab
{
    internal static class PracticeLongIntentChecks
    {
        static void Need(bool b,string m){if(!b)throw new InvalidDataException(m);}
        static string Hash(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
        internal static string Digest(PracticeLongIntent s,int capture){using(var m=new MemoryStream()){using(var w=new BinaryWriter(m,Encoding.UTF8,true))s.WriteOriginalPacket(w,capture);Need(m.Length==1788956,"Complete long packet extent");return Hash(m.ToArray());}}
        internal const string ScalarHeader="Poll,Clock,Cursor,Cycles,SelectedFlag,X,Y,Heading,Speed,Intent,WaypointX,WaypointY,Task,Goal,Navigation,Notifications,Phase,Deadline,Random";
        internal static string Scalar(PracticeLongIntent s){return string.Join(",",new[]{s.MotionPolls.ToString(),s.World.Clock.ToString(),s.Cursor.ToString(),s.CompletedCycles.ToString(),"37",s.FleetPosition.X.ToString(),s.FleetPosition.Y.ToString(),s.HeadingWord.ToString(),s.SpeedWord.ToString(),s.IntentByte.ToString(),s.FirstWaypoint.X.ToString(),s.FirstWaypoint.Y.ToString(),s.TaskKind.ToString(),s.Goal.ToString(),"0","0",s.PhaseCounter.ToString(),unchecked((uint)s.Deadline).ToString(),s.World.RandomState.ToString()});}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));Func<uint,PracticeLongIntent> create=delegate(uint seed){return PracticeLongIntent.Create(tables,programs,map,presets,seed);};
            check("Long initialized intent matches1219 original full samples andall16384 scalarvisits",delegate{
                int at=0,scalars=0;
                foreach(uint seed in new[]{731u,0u})
                {
                    var s=create(seed);int capture=0;Action packet=delegate{var row=LongIntent1317Goldens.Packets[at++].Split(',');Need(int.Parse(row[0])==s.Startup.CorpusProfile&&int.Parse(row[1])==capture&&int.Parse(row[3])==s.MotionPolls,"Original long profile/capture/poll");Need(row[4]==Digest(s,capture),"Original complete long sample "+s.Startup.CorpusProfile+"/"+capture+"/poll"+s.MotionPolls);capture++;};
                    packet();while(!s.HasWaypoint){s=s.Step();packet();}
                    using(var memory=new MemoryStream())
                    {
                        using(var writer=new StreamWriter(memory,new UTF8Encoding(false),4096,true))
                        {
                            writer.NewLine="\r\n";writer.WriteLine(ScalarHeader);
                            while(s.MotionPolls<PracticeLongIntent.MaximumPolls){s=s.Step();writer.WriteLine(Scalar(s));scalars++;var next=LongIntent1317Goldens.Packets[at].Split(',');if(int.Parse(next[2])==10&&int.Parse(next[3])==s.MotionPolls)packet();}
                        }
                        Need(Hash(memory.ToArray())==(seed==731?LongIntent1317Goldens.Scalar731:LongIntent1317Goldens.Scalar0),"Every original scalar/UTF8/CRLF including all unsampled polls");
                    }
                    s=s.Step();packet();Need(capture==(seed==731?610:609)&&s.RecordIndex==8199&&s.IsReleased&&s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250&&s.World.Clock==372026&&s.PhaseCounter==8384&&s.CompletedCycles==260&&s.Cursor==16,"Complete sampled lifecycle andbound");bool rejected=false;try{s.Step();}catch(InvalidOperationException){rejected=true;}Need(rejected,"No step afterrelease");
                }
                Need(at==1219&&scalars==16384,"Entire original long corpus,not16384fullpackets");
            });
            check("Long initialized intent reproduces firstarrival delay equality andcachedpointemission",delegate{
                var s=create(0);while(s.MotionPolls<4539)s=s.Step();Need(s.FirstArrivalPoll==4539&&s.FleetPosition==new Point(530,490)&&s.FirstWaypoint.X==-1&&s.Goal==2,"First source destination arrival");while(s.MotionPolls<4544)s=s.Step();Need(s.Goal==3&&s.Deadline==258106,"Postarrival source delay");while(s.MotionPolls<5344)s=s.Step();Need(s.World.Clock==258106&&s.Goal==3&&s.FirstWaypoint.X==-1,"Exact deadline holds");while(s.MotionPolls<5376)s=s.Step();Need(s.Goal==4&&s.FirstWaypoint==s.Destination&&s.FleetPosition==s.Destination&&s.World.RandomState==4235265784u,"Cached point emitted withoutredraw");Need(s.CopyTrail().Length==146,"Recorded integer trajectory,notinterpolatedsamples");
            });
            check("Long source arrival clears selected14 runtime whileownedexports remainindependent",delegate{
                var s=create(0);while(s.MotionPolls<4538)s=s.Step();Need(s.World.CopyRuntimePool()[14*312+284]==0xa7,"Prearrival opaque byte");s=s.Step();var r=s.World.CopyRuntimePool();Need(r[14*312+284]==0&&r[16*312+284]==0xa7&&BitConverter.ToInt32(r,14*312+304)==0&&s.Startup.SelectedFleet==14&&s.Startup.SelectedUnit==20,"Source selected-vs-actor alias");string before=Digest(s,0);s.CopyTrail()[0]=Point.Empty;s.CopyOrders()[0]^=1;s.CopyCandidateScratch()[0]^=1;s.CopySharedTail()[0]^=1;s.Startup.CopyHeapRows()[0]^=1;Need(Digest(s,0)==before&&s.InitialPosition==new Point(240,200)&&s.Startup.LiveAllocations==16250,"Defensive copies andmanagedinspection");
            });
            check("Long intent keeps aclosedassetprofile immutableinputs andcomplete reset",delegate{
                int rejected=0;var changedMap=(byte[])map.Clone();changedMap[0]^=1;var changedPresets=(byte[])presets.Clone();changedPresets[0]^=1;
                foreach(Action a in new Action[]{delegate{create(1);},delegate{PracticeLongIntent.Create(tables,programs,changedMap,presets,731);},delegate{PracticeLongIntent.Create(tables,programs,map,changedPresets,731);}}){try{a();}catch(NotSupportedException){rejected++;}}Need(rejected==3,"Unsupported seed/map/presets rejected");
                var s=create(731);string initial=Digest(s,0);for(int n=0;n<140;n++)s=s.Step();Need(Digest(s.Reset(),0)==initial&&s.Reset().FirstArrivalPoll==0&&s.Reset().CopyTrail().Length==1,"Reset reconstructs applied fixture");Need(Hash(map)=="1355582241BD807AE2943F5A67D32BB23EA58A77A388BE8928AEA41F5E892F4F"&&Hash(presets)=="DB37974B1A6A343D4534EB769F5069B01457CA04DAB8AC8C7E15C103B4F588C5","Inputs unchanged");
            });
        }
    }
}
