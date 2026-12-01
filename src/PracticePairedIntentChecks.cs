using System;using System.IO;using System.Text;using System.Drawing;using System.Security.Cryptography;
namespace FleetLab
{
 internal static class PracticePairedIntentChecks
 {
  static void Need(bool b,string m){if(!b)throw new InvalidDataException(m);}static string Hash(byte[] b){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","");}
  internal static string Digest(PracticePairedIntent s){using(var m=new MemoryStream()){using(var w=new BinaryWriter(m,Encoding.UTF8,true))s.WriteOriginalPacket(w);Need(m.Length==1788956,"Complete paired packet extent");return Hash(m.ToArray());}}
  internal const string ScalarHeader="Poll,Clock,Cursor,Cycles,SelectedFlag,X,Y,Heading,Speed,Intent,WaypointX,WaypointY,Task,Goal,Navigation,Notifications,Phase,Deadline,Random";
  static string Scalar(PracticePairedIntent s,int actor){var f=s.Fleet(actor);return string.Join(",",new[]{s.MotionPolls.ToString(),s.World.Clock.ToString(),s.Cursor.ToString(),s.CompletedCycles.ToString(),"37",f.Position.X.ToString(),f.Position.Y.ToString(),f.HeadingWord.ToString(),f.SpeedWord.ToString(),f.IntentByte.ToString(),f.FirstWaypoint.X.ToString(),f.FirstWaypoint.Y.ToString(),f.TaskKind.ToString(),f.Goal.ToString(),f.NavigationFlag.ToString(),"0",s.PhaseCounter.ToString(),unchecked((uint)f.Deadline).ToString(),s.World.RandomState.ToString()});}
  internal static void Run(Action<string,Action> check,string assets)
  {
   string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));Func<uint,uint,PracticePairedIntent> create=delegate(uint seed,uint first){return PracticePairedIntent.Create(tables,programs,map,presets,seed,first);};
   check("Paired initialized fleets match544 original complete states and1024 actor scalar visits",delegate{
    int packet=0,context=0,scalars=0;
    foreach(uint seed in new[]{731u,0u})foreach(uint first in new[]{31u,32u})
    {
     var s=create(seed,first);var a=new StringBuilder(ScalarHeader+"\r\n");var b=new StringBuilder(ScalarHeader+"\r\n");
     while(true){var row=TwoFleet1355Goldens.Packets[packet++].Split(',');Need(int.Parse(row[0])==s.Startup.CorpusProfile&&int.Parse(row[1])==s.RecordIndex&&int.Parse(row[3])==s.MotionPolls,"Paired source profile/frame/poll");Need(row[4]==Digest(s),"Original complete paired state "+s.Startup.CorpusProfile+"/"+s.RecordIndex);if(s.IsReleased)break;s=s.Step();if(s.MotionPolls>0&&!s.IsReleased){a.Append(Scalar(s,16)).Append("\r\n");b.Append(Scalar(s,17)).Append("\r\n");scalars+=2;}}
     Need(Hash(Encoding.UTF8.GetBytes(a.ToString()))==TwoFleet1355Goldens.Scalars[context++]&&Hash(Encoding.UTF8.GetBytes(b.ToString()))==TwoFleet1355Goldens.Scalars[context++],"Both complete nineteen-field scalar histories");
     Need(s.RecordIndex==135&&s.MotionPolls==128&&s.PhaseCounter==320&&s.World.Clock==49466&&s.Cursor==16&&s.CompletedCycles==4&&s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250,"Paired source lifecycle/endpoint");
    }
    Need(packet==544&&scalars==1024&&context==8,"Four world histories,not1024independent worlds");
   });
   check("Paired owner carries one RNG in source actor order and issues two queue UI requests",delegate{
    var s=create(731,31);uint start=s.World.RandomState;s=s.Step();Need(s.Fleet(16).Goal==0&&s.Fleet(17).Goal==0&&s.SelectedWaypoint==4&&s.RouteUiRequests==0,"Unaligned first visit holds both actors");s=s.Step();Need(s.RouteUiRequests==2&&s.SelectedWaypoint==-1&&s.Fleet(16).Goal==1&&s.Fleet(17).Goal==1,"Two source pushes share global selection");s=s.Step();Need(s.Fleet(16).Destination==new Point(250,0)&&s.Fleet(17).Destination==new Point(80,360)&&s.World.RandomState==1088694923u,"Source ascending actor target assignment");
    var rng=new NativeRandom(start);var firstPoint=new Point(rng.Next()%64*10,rng.Next()%64*10);var secondPoint=new Point(rng.Next()%64*10,rng.Next()%64*10);Need(firstPoint==s.Fleet(16).Destination&&secondPoint==s.Fleet(17).Destination&&rng.State==s.World.RandomState&&firstPoint!=secondPoint,"Same final RNG would not detect reversed actor target assignment");
    var aligned=create(731,32);aligned=aligned.Step().Step();Need(aligned.Fleet(16).Destination==firstPoint&&aligned.Fleet(17).Destination==secondPoint&&aligned.World.RandomState==s.World.RandomState,"Initial phase shifts visit timing without independent per-actor RNG");
   });
   check("Both paired actors move on the same admitted batch with their original speeds",delegate{
    var s=create(731,32);while(!s.HasWaypoints)s=s.Step();Need(s.Fleet(16).SpeedWord==3&&s.Fleet(17).SpeedWord==5&&s.Startup.SelectedFleet==14&&s.Startup.SelectedUnit==20,"Original actors/rosters and distinct source selection");s=s.Step().Step();Need(s.Fleet(16).Position==new Point(230,420)&&s.Fleet(17).Position==new Point(230,250)&&s.Cursor==16,"Both held before actor batch");s=s.Step();Need(s.Fleet(16).Position==new Point(230,418)&&s.Fleet(17).Position==new Point(227,252)&&s.Cursor==24,"Both updated by same source poll");while(s.MotionPolls<128)s=s.Step();Need(s.Fleet(16).Position==new Point(230,412)&&s.Fleet(17).Position==new Point(218,258)&&s.Fleet(16).Goal==2&&s.Fleet(17).Goal==2,"Original paired endpoint");
   });
   check("Paired model owns immutable buffers resets completely and preserves single-fleet admission",delegate{
    var s=create(0,32);string initial=Digest(s);for(int n=0;n<25;n++)s=s.Step();string before=Digest(s);s.CopyOrders()[0]^=1;s.CopyCandidateScratch()[0]^=1;s.CopySharedTail()[0]^=1;s.Startup.CopyHeapRows()[0]^=1;s.World.CopyFleetPool()[0]^=1;Need(Digest(s)==before&&Digest(s.Reset())==initial,"Independent exports and complete applied reset");
    int rejected=0;var changed=(byte[])map.Clone();changed[0]^=1;foreach(Action action in new Action[]{delegate{create(1,32);},delegate{create(731,30);},delegate{PracticePairedIntent.Create(tables,programs,changed,presets,731,32);},delegate{s.Fleet(18);}})try{action();}catch(NotSupportedException){rejected++;}catch(ArgumentOutOfRangeException){rejected++;}Need(rejected==4,"Uncompared factory/actor inputs rejected");
    var single=PracticeInitializedIntent.Create(tables,programs,map,presets,731,PracticeIntentAdmissionProfile.AdmittedOwner,32,false);Need(BitConverter.ToInt32(single.World.CopyFleetPool(),17*492)==0,"Existing single-fleet factory remains single");while(!s.IsReleased)s=s.Step();bool stopped=false;try{s.Step();}catch(InvalidOperationException){stopped=true;}Need(stopped,"No paired step after release");
   });
  }
 }
}
