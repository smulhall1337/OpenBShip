using System;using System.IO;using System.Text;
namespace FleetLab
{
    internal static class PracticeWeaponStudyChecks
    {
        static readonly string[] blocks={"Ships","Fleets","PrimaryOrders","Timed","Primary","Secondary","Layout"};
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}
        static string H(byte[] b){return PracticeInputUiState.Hash(b);}
        static bool Reject(Action a){try{a();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}}
        static PracticeWeaponPrepared Prepare(PracticeWeaponStudyModel m,string[] v)
        {return m.Prepare(int.Parse(v[3]),v[0]=="1",short.Parse(v[1]),v[2]=="1",v[4]=="1",v[5]=="1");}
        static void After(PracticeWeaponSelection result,string[] v)
        {
            int[] actual={result.Hit,result.Mode,result.Weapon,result.CachedWeapon,result.ShadowMode,result.CursorRequests,result.Popup,result.Opaque,result.GoalX,result.GoalY,result.CameraX,result.CameraY,result.DesiredZoom,PracticeWeaponSelection.ScaleX,PracticeWeaponSelection.ScaleY,PracticeWeaponSelection.AuxiliaryFleet};
            for(int n=0;n<actual.Length;n++)Need(actual[n]==int.Parse(v[8+n]),"Original dispatch scalar "+n);
            for(int n=0;n<blocks.Length;n++)Need(H(result.Copy(blocks[n]))==v[31+n],"Original complete after "+blocks[n]);
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeInputStudyModel input=null;PracticeWeaponStudyModel model=null;
            Func<PracticeWeaponStudyModel> load=delegate{if(model==null){input=PracticeInputStudyModel.Load(assets);model=input.CreateWeaponStudy();}return model;};
            check("Weapon selection preparation reproduces all40 original copied pools menu blocks and prepared drawings",delegate
            {
                int count=0;foreach(string line in PracticeWeaponGoldens.Rows){string[] v=line.Split(',');var prepared=Prepare(load(),v);Need(prepared.PixelX==int.Parse(v[6])&&prepared.PixelY==int.Parse(v[7])&&prepared.Hit==int.Parse(v[8]),"Original row-center admission");for(int n=0;n<blocks.Length;n++)Need(H(prepared.CopyBefore(blocks[n]))==v[24+n],"Original complete preparation "+blocks[n]);Need(H(prepared.Paint.Pixels)==v[38],"Original prepared source pixels");Need(prepared.Display.Pixels.Length==640*480&&H(prepared.Display.Primary)==H(prepared.Paint.Primary)&&H(prepared.Display.Stock)==H(prepared.Paint.Stock)&&H(prepared.Display.SpriteQueue)==H(prepared.Paint.SpriteQueue)&&H(prepared.Display.TextQueue)==H(prepared.Paint.TextQueue),"Blank inspection background preserves source metadata and drawing queues");count++;}Need(count==40,"40 original preparations");
            });
            check("Admitted weapon presses match32 original mode transitions whole pools menu records and camera states",delegate
            {
                int count=0;foreach(string line in PracticeWeaponGoldens.Rows){string[] v=line.Split(',');if(v[4]!="1"||v[5]!="1")continue;var prepared=Prepare(load(),v);var result=prepared.Dispatch();After(result,v);Need(result.Admitted&&result.UiRefreshRequests==2&&result.UiWeapon==18&&result.PreviousMask==1,"Two pre-equipment refreshes and retained button");Need(H(prepared.CopyBefore("Ships"))==v[24],"Preparation remains unchanged");count++;}Need(count==32,"32 admitted source cases");
            });
            check("Hidden and empty-stock weapon rows match eight original popup-only rejected dispatches",delegate
            {
                int count=0;foreach(string line in PracticeWeaponGoldens.Rows){string[] v=line.Split(',');if(v[4]=="1"&&v[5]=="1")continue;var prepared=Prepare(load(),v);var result=prepared.Dispatch();After(result,v);Need(!result.Admitted&&result.UiRefreshRequests==0&&result.CursorRequests==0&&result.Mode1Layout==null&&result.Mode9Layout==null,"Rejected source dispatch has no mode refresh/cursor request");count++;}Need(count==8,"Eight source rejection cases");
            });
            check("Weapon changes retain old selected or pending menu flags queue contents and current projection scales",delegate
            {
                var m=load();var queued=m.Prepare(15,false,0,true,true,true);var result=queued.Dispatch();Need(result.Weapon==15&&result.Copy("Primary")[42*16+4]==0x87&&(result.Copy("Primary")[39*16+4]&2)==0,"Old selected pending18 menu is retained until a later refresh");Need(H(result.Copy("PrimaryOrders"))==H(queued.CopyBefore("PrimaryOrders"))&&BitConverter.ToInt32(result.Copy("PrimaryOrders"),175*52)==18,"Weapon selection does not rewrite queued18 order");Need(result.DesiredZoom==27&&PracticeWeaponSelection.ScaleX==147&&PracticeWeaponSelection.ScaleY==98,"Desired zoom is separate from unchanged current scales");var other=m.Prepare(15,false,1,true,true,true).Dispatch();Need(H(other.Copy("Primary"))!=H(result.Copy("Primary"))&&other.Weapon==result.Weapon,"Opaque WORD chooses intermediate menu and retains inactive geometry");
            });
            check("Weapon comparison copies preserve source parent and reject uncaptured contexts",delegate
            {
                var m=load();int history=m.Parent.History.Count;var prepared=m.Prepare(22,true,1,false,true,true);string original=H(prepared.CopyBefore("Ships"));byte[] copy=prepared.CopyBefore("Ships");copy[0]^=255;Need(H(prepared.CopyBefore("Ships"))==original,"Defensive prepared pool");var result=prepared.Dispatch();copy=result.Copy("Ships");copy[0]^=255;Need(H(copy)!=H(result.Copy("Ships")),"Defensive result pool");Need(Reject(delegate{m.Prepare(14,false,0,false,true,true);})&&Reject(delegate{m.Prepare(15,false,2,false,true,true);})&&Reject(delegate{m.Prepare(15,true,0,false,false,true);})&&Reject(delegate{m.Prepare(15,false,1,false,false,true);})&&Reject(delegate{m.Prepare(15,false,0,true,false,true);})&&Reject(delegate{m.Prepare(15,false,0,false,false,false);})&&Reject(delegate{result.Copy("unknown");})&&Reject(delegate{prepared.CopyBefore("unknown");}),"Eight unsupported contexts/regions");Need(m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512&&ReferenceEquals(input.Parent,m.Parent)&&PracticeWeaponSelection.Clock==854826&&PracticeWeaponSelection.Random==0xbadc0ffe,"Source parent and supplied leaf clock/RNG unchanged");
            });
        }
        internal static int WriteReport(string assets,string report){int passed=0,failed=0;var text=new StringBuilder();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets);text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;}
    }
}
