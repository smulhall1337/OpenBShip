using System;using System.IO;using System.Text;using System.Collections.Generic;
namespace FleetLab
{
    internal static class PracticeRosterStudyChecks
    {
        static string H(byte[] b){return PracticeInputUiState.Hash(b);}
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}
        static bool Reject(Action a){try{a();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidDataException){return true;}}
        static SortedSet<long> Points(byte[] roster)
        {
            var points=new SortedSet<long>();Action<int,int> add=delegate(int x,int y){if(x>=-2&&x<=641&&y>=-2&&y<=481)points.Add(((long)(x+32768)<<16)+(y+32768));};foreach(int[] q in new[]{new[]{0,0},new[]{205,135},new[]{205,136},new[]{206,135},new[]{497,174},new[]{498,174},new[]{497,175},new[]{498,175},new[]{395,385},new[]{-1,-1},new[]{640,480}})add(q[0],q[1]);
            for(int n=0;n<250;n++){int at=n*16,x=BitConverter.ToInt16(roster,at+6),y=BitConverter.ToInt16(roster,at+8),w=BitConverter.ToInt16(roster,at+10),h=roster[at+12];if(w<=0||h<=0)continue;foreach(int px in new[]{x-1,x,x+w/2,x+w-1,x+w})foreach(int py in new[]{y-1,y,y+h/2,y+h-1,y+h})add(px,py);}return points;
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeInputStudyModel input=null;PracticeRosterStudyModel model=null;Func<PracticeRosterStudyModel> load=delegate{if(model==null){input=PracticeInputStudyModel.Load(assets);model=input.CreateRosterStudy();}return model;};
            check("Roster factory matches192 original complete pools layout flags latches queues andindexedpixels",delegate
            {
                int count=0;string[] pools={"Ships","Fleets","PrimaryOrders","Timed","Primary","Secondary","Layout"};foreach(string row in PracticeRosterGoldens.PaintRows){string[] v=row.Split(',');var s=load().CreateCompared(int.Parse(v[2]),int.Parse(v[3]),int.Parse(v[4]),int.Parse(v[6]),v[5]=="1");Need(s.Paint.Commands.Length==int.Parse(v[8])&&H(s.Paint.Roster)==v[9]&&H(s.Paint.Latches)==v[10]&&H(s.Paint.Sprites)==v[11]&&H(s.Paint.Pixels)==v[12]&&H(s.BeforeRoster)==v[13],"Original complete roster draw "+v[0]+"/"+v[1]);for(int n=0;n<pools.Length;n++)Need(H(s.Copy(pools[n]))==v[14+n],"Original complete preparation "+pools[n]);count++;}Need(count==192,"192 controlled draws");
            });
            check("Roster sourceproducer/picker matches24 original contexts and20472 boundaryqueries including copiednegative fixtures",delegate
            {
                int contexts=0,total=0;foreach(string row in PracticeRosterGoldens.QueryRows){string[] v=row.Split(',');var s=load().Create(int.Parse(v[1]),int.Parse(v[2]),0);int profile=int.Parse(v[3]),mode=int.Parse(v[4]);byte[] roster=s.Copy("Roster"),primary=s.Copy("Primary");if(profile==1||profile==2)roster[91*16+4]=(byte)(profile==1?0:255);if(profile==3)Array.Copy(roster,91*16+6,roster,92*16+6,7);if(profile==5){primary[74*16+4]=8;Array.Copy(roster,91*16+6,primary,74*16+6,7);}short index=0;int query=0;var text=new StringBuilder("Query,PixelX,PixelY,WorldX,WorldY,Hit,RosterIndex,NearX,NearY,MiddleX,MiddleY,FarX,FarY,CurrentMask,PreviousMask\n");
                    foreach(long key in Points(roster)){int x=(int)(key>>16)-32768,y=(int)(key&65535)-32768;var hit=PracticeRosterHitTest.Resolve(primary,roster,x,y,mode,index);index=hit.Index;text.Append(query+","+x+","+y+","+hit.WorldX+","+hit.WorldY+","+hit.Code+","+hit.Index+","+hit.NearX+","+hit.NearY+","+hit.WorldX+","+hit.WorldY+","+hit.FarX+","+hit.FarY+",0,1\n");query++;}Need(query==int.Parse(v[5])&&H(Encoding.UTF8.GetBytes(text.ToString()))==v[6],"Original complete query trace "+v[0]);total+=query;contexts++;}Need(contexts==24&&total==20472,"24 controlled contexts,20472 numeric queries");
            });
            check("Roster selectedblink keepsflag1 andcopied unselectedstatus drives visible frames without issuing orders",delegate
            {
                var m=load();var a=m.Create(640,0,0);var b=m.Create(640,4,0);Need(a.Paint.Roster[91*16+4]==1&&b.Paint.Roster[91*16+4]==1&&a.Paint.Commands.Length==b.Paint.Commands.Length+1,"Selectedblink leavesactiveflag");Need(a.Probe(42,431,0).Code==-4&&b.Probe(42,431,0).Index==91,"Hidden selectedicon remains pickable");var status=m.Create(640,2,3);Need(BitConverter.ToInt32(status.Copy("PrimaryOrders"),179*52)==0&&BitConverter.ToInt16(status.Copy("PrimaryOrders"),179*52+8)==3&&status.Copy("Fleets")[92*492+483]==1,"Copiedfields not an issuedrequest");Need(H(status.Paint.Pixels)!=H(m.Create(640,2,0).Paint.Pixels),"Unselected animation visible");
            });
            check("Roster blankdisplay preserves source metadata andsuppliedhover whilecopiedparent remainsunchanged",delegate
            {
                var m=load();int history=m.Parent.History.Count;var s=m.Create(420,8,3);var display=m.Display(s);Need(H(display.Roster)==H(s.Paint.Roster)&&H(display.Latches)==H(s.Paint.Latches)&&H(display.Sprites)==H(s.Paint.Sprites)&&H(display.Pixels)!=H(s.Paint.Pixels),"Only inspectionbackground changes");Need(display.Latches[60]==1&&display.DisabledMediaRequests==1,"Retainedhover anddisabledmediarequest");byte[] copy=s.Copy("Ships");string original=H(copy);copy[0]^=255;Need(H(s.Copy("Ships"))==original,"Defensive copiedpool");var hit=s.Probe(42,431,0);Need(hit.Index==91&&ReferenceEquals(input.Parent,m.Parent)&&m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512,"Querydoesnot consumeparent");
            });
            check("Roster comparison rejects uncaptured dimensions counters status combinations andmalformedhit records",delegate
            {
                var m=load();var s=m.Create(640,0,0);Need(Reject(delegate{m.Create(641,0,0);})&&Reject(delegate{m.Create(640,16,0);})&&Reject(delegate{m.Create(640,0,4);})&&Reject(delegate{m.CreateCompared(640,2,1,91,false);})&&Reject(delegate{m.CreateCompared(640,0,1,92,true);})&&Reject(delegate{s.Probe(642,0,0);})&&Reject(delegate{s.Probe(0,-3,0);})&&Reject(delegate{PracticeRosterHitTest.Resolve(new byte[1],s.Copy("Roster"),0,0,9,0);})&&Reject(delegate{PracticeRosterHitTest.Resolve(s.Copy("Primary"),new byte[1],0,0,9,0);})&&Reject(delegate{PracticeRosterHitTest.Resolve(s.Copy("Primary"),s.Copy("Roster"),0,0,6,0);})&&Reject(delegate{s.Copy("unknown");}),"Eleven malformed/unsupported inputs");
            });
        }
        internal static int WriteReport(string assets,string report){int passed=0,failed=0;var text=new StringBuilder();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets);text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;}
    }
}
