using System;using System.IO;using System.Text;using System.Drawing;using System.Security.Cryptography;
namespace FleetLab
{
    internal static class PracticeNavigationArrivalChecks
    {
        static void Need(bool b,string text){if(!b)throw new InvalidDataException(text);}
        static string Hash(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
        internal static string Digest(PracticeInitializedNavigation s,int capture)
        {using(var m=new MemoryStream()){using(var w=new BinaryWriter(m,Encoding.UTF8,true))s.WriteOriginalPacket(w,capture);Need(m.Length==2034956,"Complete long navigation packet extent");return Hash(m.ToArray());}}
        static string Scalar(PracticeInitializedNavigation s)
        {
            return string.Join(",",new[]{s.MotionPolls.ToString(),s.World.Clock.ToString(),s.Cursor.ToString(),s.CompletedCycles.ToString(),"37",s.FleetPosition.X.ToString(),s.FleetPosition.Y.ToString(),s.HeadingWord.ToString(),s.SpeedWord.ToString(),s.IntentByte.ToString(),s.FirstWaypoint.X.ToString(),s.FirstWaypoint.Y.ToString(),s.TaskKind.ToString(),s.Goal.ToString(),s.NavigationFlag.ToString(),"0",s.PhaseCounter.ToString(),unchecked((uint)s.Deadline).ToString(),s.World.RandomState.ToString()});
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));Func<uint,PracticeInitializedNavigation> create=delegate(uint seed){return PracticeInitializedNavigation.CreateArrival(tables,programs,map,presets,seed);};
            check("Long initialized navigation matches1094 original full samples and16384 scalar visits",delegate
            {
                int packet=0,scalars=0,context=0;
                foreach(uint seed in new[]{731u,0u})
                {
                    var s=create(seed);int capture=0;Action sample=delegate{var r=NavigationArrival1343Goldens.Packets[packet++].Split(',');Need(int.Parse(r[0])==s.Startup.CorpusProfile&&r[1]=="1"&&int.Parse(r[2])==capture&&int.Parse(r[4])==s.MotionPolls,"Source long navigation profile/capture/poll");Need(r[5]==Digest(s,capture),"Source complete long navigation seed"+seed+"/capture"+capture+"/poll"+s.MotionPolls);capture++;};
                    sample();while(!s.TerrainApplied){s=s.Step();sample();}
                    using(var memory=new MemoryStream())
                    {
                        using(var writer=new StreamWriter(memory,new UTF8Encoding(false),4096,true))
                        {
                            writer.NewLine="\r\n";writer.WriteLine("Poll,Clock,Cursor,Cycles,SelectedFlag,X,Y,Heading,Speed,Intent,WaypointX,WaypointY,Task,Goal,Navigation,Notifications,Phase,Deadline,Random");
                            while(s.MotionPolls<s.MaximumMotionPolls){s=s.Step();writer.WriteLine(Scalar(s));scalars++;var r=NavigationArrival1343Goldens.Packets[packet].Split(',');if(r[3]=="10"&&int.Parse(r[4])==s.MotionPolls)sample();}
                        }
                        Need(Hash(memory.ToArray())==NavigationArrival1343Goldens.Scalars[context++],"Entire nineteen-field source history");
                    }
                    s=s.Step();sample();Need(s.RecordIndex==8200&&s.IsReleased&&s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250&&s.PhaseCounter==8384&&s.World.Clock==372026&&s.Cursor==16&&s.CompletedCycles==260,"Long initialized route endpoint/lifecycle");
                    Need(s.FirstDestinationPoll==(seed==731?6775:4728)&&s.NavigationClearedPoll==(seed==731?6776:4729)&&s.FirstEmptyQueuePoll==(seed==731?6838:4791),"Distinct source position/navigation/queue boundaries");
                    bool stopped=false;try{s.Step();}catch(InvalidOperationException){stopped=true;}Need(stopped,"No step after long release");
                }
                Need(packet==1094&&scalars==16384&&context==2,"Whole long obstacle corpus,not16384fullstates");
            });
            check("Detour arrival preserves source queue retirement wait equality and later emission",delegate
            {
                var s=create(0);while(s.MotionPolls<4728)s=s.Step();Need(s.FleetPosition==new Point(530,490)&&s.FirstDestinationPoll==4728&&s.NavigationFlag==1&&s.FirstWaypoint==s.Destination,"Position arrives before navigation/queue retirement");
                s=s.Step();Need(s.NavigationClearedPoll==4729&&s.NavigationFlag==0&&s.FirstEmptyQueuePoll==0,"Actor navigation clears separately");
                while(s.MotionPolls<4791)s=s.Step();Need(s.FirstEmptyQueuePoll==4791&&s.Goal==2&&s.FirstWaypoint.X==-1,"Queued duplicate points consumed separately");
                while(s.MotionPolls<4800)s=s.Step();Need(s.Goal==3&&s.Deadline==268346,"Postarrival delay begins at recovered owner phase");
                while(s.MotionPolls<5600)s=s.Step();Need(s.World.Clock==268346&&s.Goal==3&&s.FirstWaypoint.X==-1,"Strict equality holds after detour");
                while(s.MotionPolls<5632)s=s.Step();Need(s.Goal==4&&s.FirstWaypoint==s.Destination&&s.World.RandomState==4235265784u,"Later cached emission without random redraw");
            });
            check("Long initialized route exports reset and capture ordinals preserve immutable state",delegate
            {
                var s=create(731);string first=Digest(s,0);for(int n=0;n<140;n++)s=s.Step();string before=Digest(s,0);s.CopyOrders()[0]^=1;s.CopyCandidateScratch()[0]^=1;s.CopySharedTail()[0]^=1;s.CopyTrail()[0]=Point.Empty;s.Startup.CopyHeapRows()[0]^=1;s.World.CopyTerrainPool()[0]^=1;Need(Digest(s,0)==before,"Independent copied exports");
                var reset=s.Reset();Need(reset.MaximumMotionPolls==8192&&reset.TerrainProfile==PracticeIntentTerrainProfile.SingleCopiedObstacle&&!reset.TerrainApplied&&reset.FirstDestinationPoll==0&&reset.NavigationClearedPoll==0&&reset.FirstEmptyQueuePoll==0&&Digest(reset,0)==first,"Reset retains long applied context and clears derived witnesses");
                int rejected=0;foreach(int capture in new[]{-1,700})try{Digest(s,capture);}catch(ArgumentOutOfRangeException){rejected++;}Need(rejected==2,"Bounded diagnostic sample ordinals");
            });
            check("Long comparison stays separate from public320-poll and legacy task11 contracts",delegate
            {
                int rejected=0;try{create(1);}catch(NotSupportedException){rejected++;}try{new PracticeInitializedNavigationOwner(programs,321);}catch(NotSupportedException){rejected++;}
                var s=PracticeInitializedNavigation.Create(tables,programs,map,presets,731,PracticeIntentTerrainProfile.SingleCopiedObstacle);while(!s.IsReleased)s=s.Step();Need(s.MaximumMotionPolls==320&&s.MotionPolls==320&&s.RecordIndex==328,"Original public short factory remains320");
                try{s.Step();}catch(InvalidOperationException){rejected++;}Need(rejected==3,"Unsupported inputs and short bound retained");Need(s.Reset().MaximumMotionPolls==320,"Short reset remains short");
            });
        }
    }
}
