using System;
using System.IO;
using System.Text;

namespace FleetLab
{
    internal static class PracticeCommandChecks
    {
        static void Need(bool value,string message) { if(!value)throw new InvalidDataException(message); }
        static string Hash(byte[] b) { return PracticeScenarioResources.Hash(b); }
        static bool Reject(Action action)
        { try { action();return false; } catch(ArgumentException) { return true; } catch(NotSupportedException) { return true; } catch(InvalidDataException) { return true; } }
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeCommandStudyState state=null;
            Func<PracticeCommandStudyState> model=delegate { if(state==null)state=PracticeCommandStudyState.Load(assets);return state; };
            PracticeCommandPickerChecks.Run(check,model);
            // These hashes come from the original software renderer, not this
            // painter's output. Each includes entire queues and owned surfaces.
            for(int bound=0;bound<4;bound++)
            {
                int b=bound;
                check("Recovered command painter matches original queues and three full indexed surfaces / bounds "+b,delegate
                {
                    var m=model();int count=0;
                    foreach(string row in PracticeCommandGoldens.Rows)
                    {
                        string[] v=row.Split(',');string[] parts=v[0].Split('-');
                        int profile=int.Parse(parts[0].Substring(1)),options=int.Parse(parts[1].Substring(1)),bounds=int.Parse(parts[2].Substring(1));
                        if(bounds!=b)continue;
                        bool popup=parts[3]=="V1",gate=parts[4]=="G1";
                        int hover=parts[5]=="H"?-1:int.Parse(parts[5].Substring(1));
                        var view=m.Build(profile,options,bounds,popup,gate,hover,true);var p=view.Paint;
                        Need(view.Bounds.Width==int.Parse(v[1])&&view.Bounds.Height==int.Parse(v[2])&&p.SpriteCount==int.Parse(v[4])&&p.TextQueue.Length==int.Parse(v[5]),v[0]+" extents/counts");
                        byte[][] actual={p.Primary,p.Stock,p.SpriteQueue,p.TextQueue,p.Immediate,p.Sprites,p.Pixels};
                        for(int k=0;k<actual.Length;k++) Need(Hash(actual[k])==v[6+k],v[0]+" original output "+k);
                        count++;
                    }
                    Need(count==72,"Complete compared bounds matrix");
                });
            }
            check("Recovered command stock and selection copies retain the original parent world",delegate
            {
                var m=model();var parent=m.Parent;
                string[] before=new string[PracticeScenarioCycleGoldens.Pools.Length];int n=0;
                foreach(string name in PracticeScenarioCycleGoldens.Pools)before[n++]=Hash(parent.Current.World.CopyRegion(name));
                var normal=m.Build(0,0,0,true,false,-1,false);var empty=m.Build(1,0,0,true,false,-1,false);var other=m.Build(2,0,0,true,false,-1,false);
                Need(normal.Paint.Primary[42*16+4]==0xc3&&empty.Paint.Primary[42*16+4]==0x93&&other.Paint.Primary[42*16+4]==0xc1,"Recovered selected and disabled flags");
                Need(BitConverter.ToInt16(normal.Paint.Stock,8)==30&&BitConverter.ToInt16(empty.Paint.Stock,8)==0,"Selected unit ammo cache");
                normal.Paint.Primary[0]^=255;normal.Paint.Pixels[0]^=255;
                Need(Hash(m.Build(0,0,0,true,false,-1,false).Paint.Primary)!=Hash(normal.Paint.Primary),"Exports cannot alter future views");
                n=0;foreach(string name in PracticeScenarioCycleGoldens.Pools)Need(Hash(parent.Current.World.CopyRegion(name))==before[n++],"Parent unchanged / "+name);
                Need(parent.Current.World.Visit==512&&parent.Current.World.Random==1398644947u&&parent.Current.World.Clock==854826,"Parent clock/RNG retained");
            });
            check("Recovered command picking respects disabled stock row overlaps and corrected close geometry",delegate
            {
                var m=model();var normal=m.Build(0,0,0,true,false,-1,false);var empty=m.Build(1,0,0,true,false,-1,false);
                Need(m.Probe(normal,440,403,0).Code==42,"Ultra large guns row");
                Need(m.Probe(empty,440,403,0).Code== -1,"Disabled stock row does not pick");
                Need(m.Probe(normal,420,398,0).Code==40,"Earlier record wins one-pixel row overlap");
                Need(m.Probe(normal,561,338,0).Code==83,"Painted close rectangle");
                Need(m.Probe(normal,566,338,0).Code== -1,"Close right edge exclusive");
                Need(m.Probe(normal,556,403,0).Code== -1,"Command right edge exclusive");
            });
            check("Recovered command popup and temporary paint gate retain distinct visibility inputs",delegate
            {
                var m=model();var shown=m.Build(0,0,0,true,false,-1,false);var hidden=m.Build(0,0,0,false,false,-1,false);var gated=m.Build(0,0,0,true,true,-1,false);
                Need(shown.Paint.TextQueue.Length==315&&hidden.Paint.TextQueue.Length==0&&gated.Paint.TextQueue.Length==0,"Actual paint queue visibility");
                Need(m.Probe(hidden,440,403,0).Code== -1&&m.Probe(gated,440,403,0).Code==42,"Picker uses restored popup input, not temporary drawing gate");
                Need(BitConverter.ToInt16(shown.Paint.Primary,83*16+6)==556,"Visible paint adjusts close position");
            });
            check("Recovered command study rejects unproved profiles and malformed boundaries",delegate
            {
                var m=model();var view=m.Build(0,0,0,true,false,-1,false);
                Need(Reject(delegate{m.Build(3,0,0,true,false,-1,false);})&&Reject(delegate{m.Build(0,2,0,true,false,-1,false);})&&Reject(delegate{m.Build(0,0,4,true,false,-1,false);}),"Profile bounds");
                Need(Reject(delegate{m.Build(0,0,0,true,false,96,false);})&&Reject(delegate{m.Build(0,0,0,true,false,-2,false);}),"Hover bounds");
                Need(Reject(delegate{m.Probe(view,-1,0,0);})&&Reject(delegate{m.Probe(view,640,0,0);})&&Reject(delegate{m.Probe(view,0,480,0);})&&Reject(delegate{m.Probe(view,0,0,3);}),"Picker viewport/scale bounds");
                Need(Reject(delegate{PracticeCommandResources.ReadTextRecords(new byte[1],48,96);})&&Reject(delegate{PracticeCommandResources.Register(new byte[1535],new byte[0],new byte[0]);}),"Resource boundaries");
            });
        }
        internal static int WriteReport(string assets,string path)
        {
            int passed=0,failed=0;var text=new StringBuilder();
            Run(delegate(string name,Action action){try{action();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+"\r\n"+e);}},assets);
            text.AppendLine("Command control model groups passed="+passed+" failed="+failed);
            text.AppendLine("288 bounded render cases;75,340,800 indexed pixels per compared phase, three phases. These are numeric comparisons, not gameplay scenarios. Supplied selection/banks/bounds/pattern. No full frame, press dispatch, physical display or full Practice claim.");
            File.WriteAllText(path,text.ToString());return failed==0?0:1;
        }
    }
}
