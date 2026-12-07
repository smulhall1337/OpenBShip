using System;using System.IO;using System.Text;
namespace FleetLab
{
    internal static class PracticeQueuedStudyChecks
    {
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}
        static string Hash(byte[] b){return PracticeInputUiState.Hash(b);}
        static bool Reject(Action a){try{a();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeInputStudyModel original=null;PracticeQueuedStudyModel queued=null;Func<PracticeQueuedStudyModel> model=delegate{if(queued==null){original=PracticeInputStudyModel.Load(assets);queued=original.CreateQueuedStudy();}return queued;};
            foreach(int k in new[]{18,15})
            {
                int kind=k;check("Queued command explicit refresh matches original metadata queues and three indexed stages / pending "+kind,delegate
                {
                    int count=0;var m=model();foreach(string line in PracticeQueuedGoldens.Rows){string[] v=line.Split(',');if(int.Parse(v[0])!=kind)continue;var view=m.Build(kind,uint.Parse(v[1]),v[2]=="1",v[3]=="1",true);
                        Need(view.PixelX.ToString()==v[4]&&view.PixelY.ToString()==v[5]&&view.Hit.Code.ToString()==v[6]&&view.Paint.Primary[(kind+24)*16+4].ToString()==v[7]&&view.Paint.SpriteCount.ToString()==v[8]&&view.Paint.TextQueue.Length.ToString()==v[9],"Native queued globals");
                        byte[][] data={view.Paint.Primary,m.CopyOrderPool(kind),view.Paint.SpriteQueue,view.Paint.TextQueue,view.Paint.Immediate,view.Paint.Sprites,view.Paint.Pixels,view.Layout.Secondary,view.Layout.Header};for(int n=0;n<data.Length;n++)Need(Hash(data[n])==v[10+n],"Original queued buffer "+n);count++;
                    }Need(count==16,"16 controlled counter/popup/probe cases");
                });
            }
            check("Recovered presentation prefix matches all48 original counter pause and sprite-count observations",delegate
            {
                int count=0;foreach(string line in PracticePresentationGoldens.Rows){string[] v=line.Split(',');var before=new PracticePresentationPrefix(uint.Parse(v[0]),short.Parse(v[1]),uint.Parse(v[2]));var after=before.Advance();Need(after.Counter==uint.Parse(v[3])&&after.SpriteCount==uint.Parse(v[4])&&before.Counter==uint.Parse(v[0])&&before.SpriteCount==uint.Parse(v[2])&&after.Pause==before.Pause,"Original source prefix state");count++;}Need(count==48,"48 original source prefix observations");
            });
            check("Queued drawing bit preserves picking and the paused prefix preserves unsigned wrap boundary",delegate
            {
                var m=model();foreach(int kind in new[]{18,15}){var off=m.Build(kind,0,true,true,true);Need(off.Hit.Code==kind+24&&off.Paint.TextQueue.Length<m.Build(kind,4,true,true,true).Paint.TextQueue.Length,"Blink-hidden row stays pickable");Need(Hash(off.Paint.Pixels)==Hash(m.Build(kind,3,true,true,true).Paint.Pixels)&&Hash(m.Build(kind,4,true,true,true).Paint.Pixels)==Hash(m.Build(kind,5,true,true,true).Paint.Pixels),"Only source bit2 gates drawing");}
                Need(new PracticePresentationPrefix(uint.MaxValue,0,17).Advance().Counter==0&&new PracticePresentationPrefix(uint.MaxValue,-1,17).Advance().Counter==uint.MaxValue,"Wrap and nonzero pause");
            });
            check("Queued presentation copies retain unit selection parent and input endpoint while rejecting other pending kinds",delegate
            {
                var m=model();int history=original.Parent.History.Count;string baseline=Hash(m.CopyOrderPool(18));var view=m.Build(18,4,true,true,true);string pixels=Hash(view.Paint.Pixels);m.Build(15,0,false,false,false);Need(Hash(view.Paint.Pixels)==pixels,"Prior presentation unchanged");byte[] copy=m.CopyOrderPool(18);copy[0]^=255;Need(Hash(m.CopyOrderPool(18))==baseline&&Hash(copy)!=baseline,"Defensive queued pool");Need(BitConverter.ToInt32(m.CopySelectedUnit(),84)==18&&BitConverter.ToInt32(m.CopyOrderPool(15),175*52)==15,"Only pending kind overridden");Need(Reject(delegate{m.Build(14,0,true,false,false);})&&Reject(delegate{m.CopyOrderPool(19);}),"Unsupported pending kinds");Need(original.Parent.History.Count==history&&original.Parent.Current.World.Visit==512,"Parent unchanged");
            });
        }
        internal static int WriteReport(string assets,string report){int passed=0,failed=0;var text=new StringBuilder();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets);text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;}
    }
}
