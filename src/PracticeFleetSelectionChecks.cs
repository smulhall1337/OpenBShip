using System;using System.IO;using System.Text;
namespace FleetLab
{
    internal static class PracticeFleetSelectionChecks
    {
        static string H(byte[] b){return PracticeInputUiState.Hash(b);}
        static void Need(bool value,string name){if(!value)throw new InvalidDataException(name);}
        static bool Reject(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}catch(InvalidDataException){return true;}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeInputStudyModel input=null;PracticeFleetSelectionStudyModel model=null;
            Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null){input=PracticeInputStudyModel.Load(assets);model=input.CreateFleetSelectionStudy();}return model;};
            check("Fleet selection matches16 original endpoints andcomplete world UI roster andpanel draw fixtures",delegate
            {
                int count=0;foreach(string line in PracticeFleetSelectionGoldens.Rows)
                {
                    string[] v=line.Split(',');var m=load();var s=m.Create(int.Parse(v[1]),int.Parse(v[2]),int.Parse(v[3]));
                    for(int n=0;n<int.Parse(v[4]);n++)s=m.Advance(s);
                    Need(s.Unit==int.Parse(v[5])&&s.Mode==int.Parse(v[6])&&s.DesiredZoom==int.Parse(v[7])&&s.CameraX==int.Parse(v[8])&&s.CameraY==int.Parse(v[9])&&s.Popup==1,"Original scalar endpoint "+v[0]);
                    for(int n=0;n<7;n++)Need(H(s.Copy(FleetSelectionPools.Names[n]))==v[10+n],"Original complete pool/UI "+v[0]+FleetSelectionPools.Names[n]);
                    byte[][] rendered={s.Roster.Roster,s.Roster.Latches,s.Roster.Sprites,s.Panel.Primary,s.Panel.Stock,s.Panel.SpriteQueue,s.Panel.TextQueue,s.Panel.Immediate,s.Panel.Sprites,s.Panel.Pixels};
                    for(int n=0;n<rendered.Length;n++)Need(H(rendered[n])==v[17+n],"Original source-order draw "+v[0]+" block"+n);
                    Need(s.Panel.CursorX==int.Parse(v[27])&&s.Panel.CursorY==int.Parse(v[28])&&s.Panel.SpriteCount==int.Parse(v[29])&&s.Panel.TextQueue.Length==int.Parse(v[30]),"Original queues/cursor");count++;
                }
                Need(count==16,"Sixteen controlled endpoints, not gameplay scenarios");
            });
            check("Fleet secondpress keeps popup open andchanges mode desiredzoom andfleetmenu only",delegate
            {
                var m=load();var before=m.Create(640,4,92);var first=m.Advance(before);var second=m.Advance(first);
                Need(before.Fleet==91&&before.Unit==175&&before.Popup==0&&before.Panel==null,"Waiting roster-only state");
                Need(first.Fleet==92&&first.Unit==179&&first.Selection.MemberSlot==0&&first.Selection.UnitKind==4&&first.Selection.Segments==2&&first.Mode==9&&first.DesiredZoom==27,"Stored member and first press");
                Need(second.Popup==1&&second.Mode==1&&second.Selection.ShadowMode==1&&second.DesiredZoom==147&&second.CameraX==185&&second.CameraY==495&&second.CanAdvance,"Samefleet secondpress outcome");
                foreach(string name in new[]{"Ships","Fleets","PrimaryOrders","Timed"})Need(H(before.Copy(name))==H(first.Copy(name))&&H(first.Copy(name))==H(second.Copy(name)),"World stays held "+name);
                Need(H(first.Copy("Primary"))!=H(second.Copy("Primary"))&&PracticeFleetSelection.ScaleX==147&&PracticeFleetSelection.ScaleY==98,"Menu changes independently of current scales");
            });
            check("Fleet painting preserves prepared sourcehover andblink follows selectedfleet withoutmutating press records",delegate
            {
                var m=load();var a=m.Advance(m.Create(640,4,91));var b=m.Advance(m.Create(640,4,92));
                foreach(var command in a.Roster.Commands)Need(command.Layer!="normal"||command.Fleet!=91,"Fleet91 blink");
                foreach(var command in b.Roster.Commands)Need(command.Layer!="normal"||command.Fleet!=92,"Fleet92 blink");
                Need(a.Roster.Latches[60]==1&&b.Roster.Latches[60]==1&&a.Roster.DisabledMediaRequests==0&&b.Roster.DisabledMediaRequests==0,"Retained hover latch, no new media request");
                string state=H(b.Copy("Primary"));var blank=m.Display(b,false);Need(H(blank.Copy("Primary"))==state&&H(blank.Roster.Sprites)==H(b.Roster.Sprites)&&H(blank.Panel.TextQueue)==H(b.Panel.TextQueue)&&H(blank.Pixels)!=H(b.Pixels),"Display background changes without source state");
                Need(H(b.Copy("Primary"))!=H(b.Copy("PaintedPrimary")),"Close-rectangle paint metadata is separate");
            });
            check("Fleet copy keeps parent history andprevioussnapshots unchanged through resetdisplay andtwo transitions",delegate
            {
                var m=load();int history=m.Parent.History.Count;var initial=m.Create(420,0,92);string[] hashes=new string[7];for(int n=0;n<7;n++)hashes[n]=H(initial.Copy(FleetSelectionPools.Names[n]));var first=m.Advance(initial);string firstUi=H(first.Copy("Primary"));var last=m.Advance(first);m.Display(last,false);var reset=m.Create(420,0,92);
                for(int n=0;n<7;n++)Need(H(initial.Copy(FleetSelectionPools.Names[n]))==hashes[n]&&H(reset.Copy(FleetSelectionPools.Names[n]))==hashes[n],"Immutable preparation/reset "+n);
                byte[] copy=last.Copy("Ships");copy[0]^=255;Need(H(copy)!=H(last.Copy("Ships"))&&H(first.Copy("Primary"))==firstUi,"Defensive copies and earlier state");
                Need(ReferenceEquals(input.Parent,m.Parent)&&m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512,"Copied parent remains at512");
            });
            check("Fleet scopedentries reject unsupported sequence andrecords whilelegacycommandguard remainsstrict",delegate
            {
                var m=load();Need(Reject(delegate{m.Create(421,0,92);})&&Reject(delegate{m.Create(640,1,92);})&&Reject(delegate{m.Create(640,0,93);})&&Reject(delegate{m.Advance(null);}),"Unsupported preparation");
                var s=m.Advance(m.Advance(m.Create(640,0,92)));var end=m.Advance(s);Need(end.Stage==3&&!end.CanAdvance&&Reject(delegate{m.Advance(end);})&&Reject(delegate{s.Copy("unknown");}),"Sequence end and unknown region");
                byte[] unit=new byte[268],order=new byte[52];Array.Copy(s.Copy("Ships"),179*268,unit,0,268);Array.Copy(s.Copy("PrimaryOrders"),179*52,order,0,52);
                Need(Reject(delegate{PracticeCommandFlags.Build(s.Copy("Primary"),s.Copy("Secondary"),unit,order,0);}),"Legacy domain still U175");
                Need(Reject(delegate{FleetSelectionPools.Require(new byte[6][]);})&&Reject(delegate{FleetSelectionPools.Require(new[]{new byte[1],new byte[123000],new byte[78000],new byte[21440],new byte[1536],new byte[880],new byte[8]});}),"Malformed pool boundaries");
            });
            PracticeFleetContinuationChecks.Run(check,assets);
        }
        internal static int WriteReport(string assets,string report)
        {
            int passed=0,failed=0;var text=new StringBuilder();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets);text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;
        }
    }
}
