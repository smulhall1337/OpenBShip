using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Security.Cryptography;
using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeVisibleOwnerChecks
    {
        static void Need(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
        internal static string Digest(PracticeVisibleOwnerState s)
        {using(var m=new MemoryStream()){using(var w=new BinaryWriter(m,Encoding.UTF8,true))s.WriteOriginalPacket(w);Need(m.Length==2035028,"Complete visible owner packet extent");using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(m.ToArray())).Replace("-","");}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            Func<uint,int,PracticeVisibleOwnerState> create=delegate(uint seed,int level){return PracticeVisibleOwnerState.Create(tables,programs,map,presets,seed,level);};var witnesses=new Dictionary<string,PracticeVisibleOwnerState>();
            check("Visible owner prefix matches288 complete original packets across four difficulties and both seeds",delegate
            {
                int packets=0,contexts=0,frames=0;
                foreach(uint seed in new[]{731u,0u})foreach(int level in new[]{0,1,2,3})
                {
                    var s=create(seed,level);Point a=s.Fleet(16).Position,b=s.Fleet(17).Position;
                    while(true)
                    {
                        var row=VisibleOwner1510Goldens.Packets[packets++].Split(',');Need(int.Parse(row[0])==s.Startup.CorpusProfile&&int.Parse(row[1])==0&&int.Parse(row[2])==7+level&&int.Parse(row[3])==s.RecordIndex&&int.Parse(row[5])==s.WorldFrames,"Original visible context/order");
                        Need(row[7]==Digest(s),"Original full visible packet "+seed+"/"+level+"/"+s.RecordIndex);
                        Need(s.Fleet(16).Position==a&&s.Fleet(17).Position==b,"No movement in compared target prefix");
                        if(s.HeaderCalled){frames++;Need(s.PhaseCounter==31+s.WorldFrames&&s.Clock.DeltaMilliseconds==40,"Continuous visible clock/phase");if(s.WorldFrames==1||s.WorldFrames==32||s.WorldFrames==33)witnesses[seed+":"+level+":"+s.WorldFrames]=s;}
                        if(s.IsReleased)break;s=s.Step();
                    }
                    Need(s.RecordIndex==35&&s.WorldFrames==33&&s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250,"Complete visible lifecycle");contexts++;
                }
                Need(packets==288&&contexts==8&&frames==264,"Exact packet/history/world-frame totals");
            });
            check("Produced shared visibility selects task4 tracking separately from random task2 and scales member readiness",delegate
            {
                foreach(uint seed in new[]{731u,0u})foreach(int level in new[]{0,1,2,3})
                {
                    var one=witnesses[seed+":"+level+":1"];var before=witnesses[seed+":"+level+":32"];var end=witnesses[seed+":"+level+":33"];var f=one.World.CopyFleetPool();int expectedDue=12345+10000/(1<<level);
                    Need(f[15*492+467]==3&&f[16*492+480]==1&&f[17*492+480]==0,"Owner-level visibility reaches both scans without giving F17 its own contact");
                    Need(one.Fleet(16).TaskKind==4&&one.Fleet(16).Goal==2&&one.Fleet(16).Destination==new Point(one.Fleet(16).Position.X+10,one.Fleet(16).Position.Y)&&f[16*492+485]==3,"Original visible-contact task and target selector");
                    Need(one.Fleet(17).TaskKind==2&&one.Fleet(17).Goal==1&&one.UiRequests==2&&one.SelectedWaypoint==-1,"Second fleet chooses initial random movement task");
                    Need(one.MemberValue(16,0,212)==1&&one.MemberValue(16,0,236)==expectedDue&&one.MemberValue(16,0,260)==15&&one.MemberValue(16,1,212)==(level<2?0:1),"Source member cursor/difficulty iteration");
                    Need(one.MemberValue(17,0,212)==0&&one.MemberValue(17,1,212)==1&&one.MemberValue(17,1,260)==15,"Original second-fleet ineligible/eligible members");
                    Need(before.MemberValue(16,0,212)==1&&end.MemberValue(16,0,212)==(level==3?2:1)&&end.MemberValue(17,1,212)==(level==3?2:1),"Raw3 readiness expires only on aligned33");
                    Need(end.Fleet(16).TaskKind==4&&end.Fleet(16).Goal==2&&end.Fleet(16).Deadline==0&&end.Fleet(17).Goal==2&&end.UiRequests==0,"Repeated same-kind task resets goal1 then follows contact;random fleet progresses independently");
                    uint expected=one.World.RandomState;expected=unchecked(expected*214013u+2531011u);expected=unchecked(expected*214013u+2531011u);Need(end.World.RandomState==expected,"Only F17 consumes two destination RNG draws");
                }
            });
            check("Visible prefix exports own copied state and exact reset retains seed and difficulty without changing original placement",delegate
            {
                foreach(int level in new[]{0,1,2,3})
                {
                    var s=create(0,level);string initial=Digest(s);var original=s.World.CopyExistingFleetPool();s=s.Step();var copied=s.World.CopyFleetPool();Need(BitConverter.ToInt16(copied,15*492+12)==s.Fleet(16).Position.X+10&&BitConverter.ToInt32(original,15*492)==1,"Explicit supplied placement");
                    Need(BitConverter.ToInt16(s.World.CopyExistingFleetPool(),15*492+12)==BitConverter.ToInt16(original,15*492+12),"Original map target position preserved");
                    while(s.WorldFrames<33)s=s.Step();string current=Digest(s);s.World.CopyShipPool()[30*268+84]^=1;s.World.CopyFleetPool()[15*492+12]^=1;s.World.CopyRuntimePool()[16*312+212]^=1;s.CopyOrders()[0]^=1;s.CopyCandidateScratch()[180]^=1;s.CopySharedTail()[0]^=1;s.Startup.CopyHeapRows()[0]^=1;
                    Need(Digest(s)==current,"No mutable visible exports");var reset=s.Reset();Need(reset.Seed==0&&reset.Level==level&&!reset.Prepared&&reset.WorldFrames==0&&Digest(reset)==initial,"Exact applied visible reset");
                }
            });
            check("Visible comparison stops before firing and keeps legacy no-target factories and frame bounds closed",delegate
            {
                int rejected=0;foreach(Action invalid in new Action[]{delegate{create(731,-1);},delegate{create(731,4);},delegate{create(1,0);},delegate{create(731,0).MemberValue(15,0,212);},delegate{create(731,0).MemberValue(16,6,212);},delegate{create(731,0).MemberValue(16,0,1);}})try{invalid();}catch(NotSupportedException){rejected++;}catch(ArgumentOutOfRangeException){rejected++;}
                var s=create(731,3).Step();var bytes=new byte[78560];s.World.CopyRuntimePool().CopyTo(bytes,0);s.CopySharedTail().CopyTo(bytes,78000);var old=PracticePairedClock.CreateCadence(tables,programs,map,presets,731,PracticeIntentTerrainProfile.Clear);
                try{new PracticePairedClockOwner(programs).Advance(s.World.CopyShipPool(),s.World.CopyFleetPool(),s.World.CopyTerrainPool(),new PracticeAiSharedBacking(bytes),old.CopyGrid(16),old.CopyGrid(17),s.CopyCandidateScratch(),32,12345,s.World.RandomState,4,1,PracticePairedClockProfile.Cadence40Milliseconds);}catch(NotSupportedException){rejected++;}
                while(s.WorldFrames<33)s=s.Step();Need(s.MemberValue(16,0,212)==2,"Ready state observable");s=s.Step();Need(s.IsReleased,"Next action releases instead of executing ready state");try{s.Step();}catch(InvalidOperationException){rejected++;}
                Need(rejected==8&&PracticeVisibleOwnerState.MaximumFrames==33&&PracticePairedClock.MaximumFrames==256&&PracticePairedIntent.MaximumPolls==128&&PracticePairedNavigation.MaximumPolls==320&&PracticePairedArrival.MaximumPolls==8192,"Closed visible and older admissions");
            });
        }
    }
}
