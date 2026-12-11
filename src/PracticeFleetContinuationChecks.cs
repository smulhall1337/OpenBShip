using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace FleetLab
{
    internal static class PracticeFleetContinuationChecks
    {
        static string H(byte[] bytes){return PracticeInputUiState.Hash(bytes);}
        static void Need(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
        static bool Reject(Action action)
        {try{action();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}}

        internal static SortedSet<long> Points(byte[] primary,byte[] roster,int fleet)
        {
            var points=new SortedSet<long>();
            Action<int,int> add=delegate(int x,int y){if(x>=-2&&x<=641&&y>=-2&&y<=481)points.Add(((long)(x+32768)<<16)+(y+32768));};
            foreach(int[] p in new[]{new[]{0,0},new[]{205,135},new[]{205,136},new[]{206,135},new[]{497,174},new[]{498,174},new[]{497,175},new[]{498,175},new[]{320,240},new[]{300,480},new[]{-1,-1},new[]{640,480}})add(p[0],p[1]);
            foreach(byte[] records in new[]{primary,roster})for(int n=0;n<records.Length/16;n++)
            {
                int at=n*16,x=BitConverter.ToInt16(records,at+6),y=BitConverter.ToInt16(records,at+8),w=BitConverter.ToInt16(records,at+10),h=records[at+12];
                if(w<=0||h<=0)continue;
                foreach(int xx in new[]{x-1,x,x+w/2,x+w-1,x+w})foreach(int yy in new[]{y-1,y,y+h/2,y+h-1,y+h})add(xx,yy);
            }
            int fx=fleet==91?200:180,fy=fleet==91?60:490,cx=fx+5,cy=fy+5;
            int ox=320+(cx+cy)*147/-6,oy=240+(cx-cy)*98/6;
            foreach(int wx in new[]{fx-1,fx,fx+1,fx+9,fx+10})foreach(int wy in new[]{fy-1,fy,fy+1,fy+9,fy+10})
            {
                double x=ox+(wx+wy)*147.0/6,y=oy+(wy-wx)*98.0/6;
                foreach(int xx in new[]{(int)Math.Floor(x)-1,(int)Math.Floor(x),(int)Math.Floor(x)+1,(int)Math.Ceiling(x)+1})
                    foreach(int yy in new[]{(int)Math.Floor(y)-1,(int)Math.Floor(y),(int)Math.Floor(y)+1,(int)Math.Ceiling(y)+1})add(xx,yy);
            }
            return points;
        }

        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeFleetSelectionStudyModel model=null;
            Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return model;};
            PracticeFleetChoiceChecks.Run(check,assets);
            PracticeFleetScaleChecks.Run(check,assets);
            PracticeFleetPanChecks.Run(check,assets);
            PracticeKeyHistoryChecks.Run(check,assets);
            PracticeCachedCommandChecks.Run(check,assets);
            PracticeCachedKeyboardDirectionChecks.Run(check,assets);
            PracticeScaleCommandChecks.Run(check,assets);
            PracticeScaleCommandModelChecks.Run(check,assets);
            check("Fleet FireWeapons matches eight original third endpoints and complete source ordered drawing fixtures",delegate
            {
                int count=0;
                foreach(string row in PracticeFleetContinuationGoldens.Menus)
                {
                    string[] v=row.Split(',');var m=load();var s=m.Create(int.Parse(v[1]),int.Parse(v[2]),int.Parse(v[3]));
                    for(int n=0;n<3;n++)s=m.Advance(s);
                    Need(s.Stage==3&&s.Unit==int.Parse(v[5])&&s.Mode==1&&s.DesiredZoom==147&&s.CameraX==int.Parse(v[8])&&s.CameraY==int.Parse(v[9])&&s.Popup==1&&!s.CanAdvance,"Original third scalar endpoint "+v[0]);
                    for(int n=0;n<7;n++)Need(H(s.Copy(FleetSelectionPools.Names[n]))==v[10+n],"Original third complete pool/UI "+v[0]+FleetSelectionPools.Names[n]);
                    byte[][] rendered={s.Roster.Roster,s.Roster.Latches,s.Roster.Sprites,s.Panel.Primary,s.Panel.Stock,s.Panel.SpriteQueue,s.Panel.TextQueue,s.Panel.Immediate,s.Panel.Sprites,s.Panel.Pixels};
                    for(int n=0;n<rendered.Length;n++)Need(H(rendered[n])==v[17+n],"Original third source-order draw "+v[0]+" block"+n);
                    Need(s.Panel.CursorX==int.Parse(v[27])&&s.Panel.CursorY==int.Parse(v[28])&&s.Panel.SpriteCount==int.Parse(v[29])&&s.Panel.TextQueue.Length==int.Parse(v[30]),"Original third queue/cursor");
                    Need(s.Opaque==int.Parse(v[31])&&s.SourceHover==int.Parse(v[32])&&s.Menu.PixelX==int.Parse(v[33])&&s.Menu.PixelY==int.Parse(v[34]),"Actual command0 centre/released hit/WORD");
                    Need(s.Layout.DerivedCaptions[5]==(s.Fleet==91?"FLEET 1, Battleship":"FLEET 2, Destroyer"),"Unit-kind title");count++;
                }
                Need(count==8,"Eight numeric endpoint contexts");
            });
            check("Fleet picker matches all59066 original boundary queries across24 actual selection drawing endpoints",delegate
            {
                int contexts=0,total=0;
                foreach(string row in PracticeFleetContinuationGoldens.Queries)
                {
                    string[] v=row.Split(',');var m=load();var s=m.Create(int.Parse(v[1]),int.Parse(v[2]),int.Parse(v[3]));
                    for(int n=0;n<int.Parse(v[4]);n++)s=m.Advance(s);
                    byte[] primary=s.Copy("PaintedPrimary"),roster=s.Copy("Roster");string before=H(primary)+H(roster);
                    Need(H(primary)==v[7]&&H(roster)==v[8],"Actual drawing/picker metadata join "+v[0]);
                    var text=new StringBuilder("Query,PixelX,PixelY,WorldX,WorldY,Hit,RosterIndex,NearX,NearY,MiddleX,MiddleY,FarX,FarY,CurrentMask,PreviousMask\n");
                    short index=(short)s.Fleet;int count=0;
                    foreach(long key in Points(primary,roster,s.Fleet))
                    {
                        int x=(int)(key>>16)-32768,y=(int)(key&65535)-32768;
                        var hit=PracticeFleetHitTest.Resolve(primary,roster,x,y,s.Fleet,s.Mode,index);index=hit.Index;
                        text.Append(count).Append(',').Append(x).Append(',').Append(y).Append(',').Append(hit.WorldX).Append(',').Append(hit.WorldY).Append(',').Append(hit.Code).Append(',').Append(index).Append(',').Append(hit.NearX).Append(',').Append(hit.NearY).Append(',').Append(hit.WorldX).Append(',').Append(hit.WorldY).Append(',').Append(hit.FarX).Append(',').Append(hit.FarY).Append(",0,0\n");count++;
                    }
                    Need(count==int.Parse(v[5])&&H(Encoding.UTF8.GetBytes(text.ToString()))==v[6],"Every original query/plane/hit/retained index "+v[0]);
                    Need(before==H(primary)+H(roster),"Immutable pick tables");contexts++;total+=count;
                }
                Need(contexts==24&&total==59066,"Controlled numeric queries, not gameplay scenarios");
            });
            check("Fleet picking uses painted close metadata and desired zoom while FireWeapons preserves world and parent",delegate
            {
                var m=load();int history=m.Parent.History.Count;var waiting=m.Create(640,0,92);var first=m.Advance(waiting);var second=m.Advance(first);var third=m.Advance(second);
                Need(m.Probe(first,300,480,92).Code==-2&&m.Probe(second,300,480,92).Code==-1&&m.Probe(third,300,480,92).Code==-1,"Original desired-dependent outside-cell rejection");
                var roster=m.Probe(second,42,431,92);Need(roster.Code==-4&&roster.Index==91,"Original numeric Fleet91 roster centre");
                var miss=m.Probe(second,300,480,roster.Index);Need(miss.Code==-1&&miss.Index==91,"World miss retains previous roster index");
                Need(m.Probe(second,second.Layout.X+second.Layout.Width/2,295,92).Code==0,"Actual FireWeapons command0 centre");
                Need(m.Probe(third,third.Layout.X+third.Layout.Width+5,third.Layout.Y+5,92).Code==83,"Painted close rectangle");
                foreach(string name in new[]{"Ships","Fleets","PrimaryOrders","Timed"})Need(H(waiting.Copy(name))==H(third.Copy(name)),"No world/equipment/order advance "+name);
                Need(third.SourceHover==-1&&third.Opaque==1&&third.Popup==1&&third.Mode==1&&third.DesiredZoom==147,"Ship controls retain released source state");
                var blank=m.Display(third,false);Need(H(blank.Copy("Primary"))==H(third.Copy("Primary"))&&H(blank.Panel.TextQueue)==H(third.Panel.TextQueue),"Display does not mutate third input");
                Need(m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512,"Parent held at512");
            });
            check("Fleet continuation rejects unsupported probes and finite end and protects earlier copied endpoints",delegate
            {
                var m=load();var initial=m.Create(420,4,92);Need(Reject(delegate{m.Probe(initial,300,480,92);})&&Reject(delegate{m.Probe(null,300,480,92);}),"Popup0/null probes rejected");
                var first=m.Advance(initial);var second=m.Advance(first);string before=H(second.Copy("Primary"));var last=m.Advance(second);
                foreach(int x in new[]{-3,642})Need(Reject(delegate{m.Probe(last,x,200,92);}),"Unsupported X");
                foreach(int y in new[]{-3,482})Need(Reject(delegate{m.Probe(last,200,y,92);}),"Unsupported Y");
                foreach(short index in new short[]{-1,250})Need(Reject(delegate{m.Probe(last,200,200,index);}),"Invalid retained roster index");
                Need(Reject(delegate{m.Advance(last);})&&H(second.Copy("Primary"))==before,"Finite sequence and earlier snapshot");
                byte[] copy=last.Menu.Copy("Primary");copy[0]^=255;Need(H(copy)!=H(last.Menu.Copy("Primary")),"Defensive menu copies");
                var reset=m.Create(420,4,92);Need(reset.Stage==0&&reset.Menu==null&&reset.Opaque==0&&reset.Panel==null,"Reset independent waiting copy");
            });
        }
    }
}
