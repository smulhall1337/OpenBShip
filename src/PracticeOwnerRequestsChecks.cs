using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
namespace FleetLab {
    internal static class PracticeOwnerRequestsChecks {
        static void Need(bool ok,string text){if(!ok)throw new InvalidDataException(text);}
        internal static string Digest(PracticeOwnerRequestsState s){using(var m=new MemoryStream()){using(var w=new BinaryWriter(m,Encoding.UTF8,true))s.WriteOriginalPacket(w);Need(m.Length==2035028,"Full request packet extent");using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(m.ToArray())).Replace("-","");}}
        internal static void Run(Action<string,Action> check,string assets){
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");var tables=PracticeReinforcementTables.Load(programs);var map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB202.SCN"));var presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            Func<uint,PracticeOwnerRequestsState> create=delegate(uint seed){return PracticeOwnerRequestsState.Create(tables,programs,map,presets,seed,3);};
            check("Coupled request join matches136 complete original packets across two65frame histories without consuming orders",delegate{
                int packet=0,frames=0;foreach(uint seed in new[]{731u,0u}){var s=create(seed);while(true){var row=OwnerRequests1528Goldens.Packets[packet++].Split(',');Need(int.Parse(row[0])==s.Startup.CorpusProfile&&int.Parse(row[3])==s.RecordIndex&&int.Parse(row[5])==s.WorldFrames,"Original-only request context");Need(row[7]==Digest(s),"Original request packet "+seed+"/"+s.RecordIndex);if(s.HeaderCalled)frames++;if(s.IsReleased)break;s=s.Step();}Need(s.WorldFrames==65&&s.RecordIndex==67&&s.Startup.LiveAllocations==0&&s.Startup.FreedAllocations==16250,"Request complete lifecycle");}Need(packet==136&&frames==130,"Exact request packet/frame totals");
            });
            check("First ready members30,31,33 enqueue30 original grid slots only on65 and retain tagged timers",delegate{
                foreach(uint seed in new[]{731u,0u}){var s=create(seed).Step();var initial=s.CopyOrders();while(s.WorldFrames<64)s=s.Step();Need(s.MemberValue(16,0,212)==2&&s.MemberValue(17,1,212)==2,"Ready before first request visit");Need(Convert.ToBase64String(initial)==Convert.ToBase64String(s.CopyOrders()),"No early request writes");s=s.Step();var orders=s.CopyOrders();int cells=0;foreach(int unit in new[]{30,31,33}){int at=unit*52;Need(BitConverter.ToInt32(orders,at)==(unit==30?18:unit==31?17:15)&&BitConverter.ToUInt32(orders,at+48)==0x4b47a0u+15u*492,"Original primary kind and target");Need(BitConverter.ToInt32(orders,at+4)==BitConverter.ToInt32(initial,at+4),"Producer preserves timer");for(int slot=0;slot<10;slot++){int x=BitConverter.ToInt16(orders,at+8+slot*2),y=BitConverter.ToInt16(orders,at+28+slot*2);Need(x>=0&&x<10&&y>=0&&y<10,"Original requested grid bounds");cells++;}}Need(cells==30&&s.MemberValue(16,0,212)==0&&s.MemberValue(16,1,212)==0&&s.MemberValue(17,1,212)==0,"Producer clears readiness from zero supplied globalweapon0 words");Need(s.Fleet(17).Goal==3&&s.Fleet(17).Deadline==18905&&s.Fleet(16).Goal==2,"Independent tracked/random fleet tasks");}
            });
            check("Request copy reset and exports are immutable and keep all four old33frame factories unchanged",delegate{
                foreach(uint seed in new[]{731u,0u}){var s=create(seed);string initial=Digest(s);while(s.WorldFrames<65)s=s.Step();string current=Digest(s);s.CopyOrders()[30*52]^=1;s.World.CopyShipPool()[33*268+84]^=1;s.CopyCandidateScratch()[0]^=1;Need(Digest(s)==current&&Digest(s.Reset())==initial,"Request copy isolation and exact applied reset");var released=s.Step();bool stopped=false;try{released.Step();}catch(InvalidOperationException){stopped=true;}Need(stopped,"Released request context stops");}
                foreach(int level in new[]{0,1,2,3}){var old=PracticeVisibleOwnerState.Create(tables,programs,map,presets,731,level);while(old.WorldFrames<33)old=old.Step();Need(!old.IsReleased&&old.Step().IsReleased,"Earlier prefix still releases before firing");}
            });
            check("Request admission remains raw3/two seeds/fullvisibility target15 and preserves public cell helper guards",delegate{
                int rejected=0;foreach(Action bad in new Action[]{delegate{PracticeOwnerRequestsState.Create(tables,programs,map,presets,731,0);},delegate{PracticeOwnerRequestsState.Create(tables,programs,map,presets,731,2);},delegate{create(1);},delegate{PracticeOwnerRequestsCells.Apply(new byte[402000],new byte[123000],new byte[78000],32,15);}})try{bad();}catch(NotSupportedException){rejected++;}Need(rejected==4,"Narrow new request factory");Need(PracticeVisibleOwnerState.MaximumFrames==33&&PracticeOwnerRequestsState.MaximumFrames==65,"Independent explicit frame contracts");
            });
        }
    }
}
