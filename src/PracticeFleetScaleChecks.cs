using System;using System.IO;using System.Text;
namespace FleetLab
{
    internal static class PracticeFleetScaleChecks
    {
        static string H(byte[] b){return PracticeInputUiState.Hash(b);}
        static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}
        static bool Reject(Action a){try{a();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}}
        static PracticeFleetSelectionSnapshot Fourth(PracticeFleetSelectionStudyModel m,int width,int counter,int fleet,int weapon)
        {var s=m.Create(width,counter,fleet);for(int n=0;n<3;n++)s=m.Advance(s);return m.ChooseWeapon(s,weapon);}
        internal static int[][] Probes(byte[] p,int weapon)
        {
            int row=(weapon+24)*16,close=83*16;
            return new[]{new[]{300,480},new[]{320,240},new[]{42,431},new[]{-1,-1},new[]{640,480},new[]{205,135},new[]{206,136},new[]{497,174},new[]{498,175},new[]{BitConverter.ToInt16(p,row+6)+BitConverter.ToInt16(p,row+10)/2,BitConverter.ToInt16(p,row+8)+p[row+12]/2},new[]{BitConverter.ToInt16(p,close+6)+5,BitConverter.ToInt16(p,close+8)+5}};
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeFleetSelectionStudyModel model=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return model;};
            check("Fleet zoom calls match596 original visits and6556 after-call picks from24 actual stocked selections",delegate
            {
                int contexts=0,calls=0,queries=0;
                foreach(string line in PracticeFleetScaleGoldens.Contexts)
                {
                    string[] v=line.Split(',');var m=load();var fourth=Fourth(m,int.Parse(v[1]),int.Parse(v[2]),int.Parse(v[3]),int.Parse(v[4]));short index=fourth.ReleaseIndex;
                    Need(fourth.DesiredZoom==int.Parse(v[5])&&index==int.Parse(v[6]),"Compared fourth join "+v[0]);
                    var visits=new StringBuilder("Flag,Visit,BeforeX,BeforeY,AfterX,AfterY,Desired,Reached\n");var picks=new StringBuilder("Flag,Visit,Query,PixelX,PixelY,WorldX,WorldY,Hit,RosterIndex,NearX,NearY,MiddleX,MiddleY,FarX,FarY\n");int localCalls=0,localQueries=0;
                    foreach(int option in new[]{0,1})
                    {
                        var state=m.ResetScale(fourth);int visit=0;bool reached=false;
                        while(true)
                        {
                            int bx=state.ScaleX,by=state.ScaleY;state=m.ApplyScaleCall(state,option);Need(state.ScaleCalls==visit+1,"Modern call count");
                            visits.Append(option).Append(',').Append(visit).Append(',').Append(bx).Append(',').Append(by).Append(',').Append(state.ScaleX).Append(',').Append(state.ScaleY).Append(',').Append(state.DesiredZoom).Append(',').Append(state.ScaleX==state.DesiredZoom?1:0).Append('\n');calls++;localCalls++;
                            int qid=0;foreach(int[] p in Probes(state.Copy("PaintedPrimary"),state.Weapon))
                            {
                                var hit=m.Probe(state,p[0],p[1],index);index=hit.Index;
                                picks.Append(option).Append(',').Append(visit).Append(',').Append(qid).Append(',').Append(p[0]).Append(',').Append(p[1]).Append(',').Append(hit.WorldX).Append(',').Append(hit.WorldY).Append(',').Append(hit.Code).Append(',').Append(index).Append(',').Append(hit.NearX).Append(',').Append(hit.NearY).Append(',').Append(hit.WorldX).Append(',').Append(hit.WorldY).Append(',').Append(hit.FarX).Append(',').Append(hit.FarY).Append('\n');qid++;queries++;localQueries++;
                            }
                            visit++;if(reached)break;if(state.ScaleX==state.DesiredZoom)reached=true;Need(visit<25,"Bounded compared lattice");
                        }
                    }
                    Need(localCalls==int.Parse(v[7])&&localQueries==int.Parse(v[8])&&H(Encoding.UTF8.GetBytes(visits.ToString()))==v[9]&&H(Encoding.UTF8.GetBytes(picks.ToString()))==v[10],"Every actual scale/pick record "+v[0]);contexts++;
                }
                Need(contexts==24&&calls==596&&queries==6556,"Controlled numeric calls/probes, not gameplay scenarios");
            });
            check("Fleet zoom preserves complete world UI ammunition cache cursor and screen-positioned drawing",delegate
            {
                var m=load();int history=m.Parent.History.Count;
                foreach(int fleet in new[]{91,92})foreach(int weapon in fleet==91?new[]{15,16,18,22}:new[]{15,23})
                {
                    var fourth=Fourth(m,420,4,fleet,weapon);var state=fourth;
                    for(int n=0;n<24&&state.ScaleX!=state.DesiredZoom;n++)state=m.ApplyScaleCall(state,1);state=m.ApplyScaleCall(state,1);
                    foreach(string name in FleetSelectionPools.Names)Need(H(fourth.Copy(name))==H(state.Copy(name)),"Full world/UI held "+name);
                    Need(H(state.Pixels)==H(fourth.Pixels)&&H(state.Panel.Stock)==H(fourth.Panel.Stock)&&state.Panel.CursorX==fourth.Panel.CursorX&&state.Panel.CursorY==fourth.Panel.CursorY,"Screen UI/cache/font cursor held");
                    Need(state.Stage==4&&state.Mode==9&&state.Popup==0&&state.Weapon==weapon&&state.ScaleX==state.DesiredZoom&&3*state.ScaleY==2*state.ScaleX,"Closed selected state held");
                    Need(fourth.Scale==null&&fourth.ScaleCalls==0&&fourth.ScaleX==147&&fourth.ScaleY==98,"Earlier immutable fourth state");
                    var blank=m.Display(state,false);Need(blank.ScaleX==state.ScaleX&&blank.ScaleCalls==state.ScaleCalls&&H(blank.Copy("Ships"))==H(state.Copy("Ships")),"Display preserves current scale copy");
                }
                Need(m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512,"Parent remains512");
            });
            check("Fleet supplied zoom options converge differently while explicit reset restores only the copied scale variant",delegate
            {
                var m=load();var fourth=Fourth(m,640,0,92,23);var one=m.ApplyScaleCall(fourth,1);Need(one.ScaleX==141&&one.ScaleY==94&&one.ScaleCalls==1,"One recovered6/4 step");
                var instant=m.ApplyScaleCall(fourth,0);Need(instant.ScaleX==9&&instant.ScaleY==6&&instant.ScaleCalls==1,"Within-call convergence");
                var stable=m.ApplyScaleCall(instant,0);Need(stable.ScaleX==9&&stable.ScaleY==6&&stable.ScaleCalls==2,"Reached target holds");
                var initial=m.Probe(fourth,300,480,92);var changed=m.Probe(instant,300,480,92);Need(initial.WorldX!=changed.WorldX&&changed.WorldX==58&&changed.WorldY==608,"Current-scale projection follows source");
                var reset=m.ResetScale(one);Need(reset.ScaleCalls==0&&reset.Scale==null&&reset.ScaleX==147&&reset.Weapon==23&&H(reset.Copy("Ships"))==H(fourth.Copy("Ships")),"Reset affects copied scales only");
            });
            check("Fleet zoom rejects unsupported phases options lattices and malformed picker records",delegate
            {
                var m=load();var first=m.Create(640,0,92);Need(Reject(delegate{m.ApplyScaleCall(first,1);})&&Reject(delegate{m.ResetScale(first);})&&Reject(delegate{m.ApplyScaleCall(null,1);}),"Only selected fourth endpoint");
                var fourth=Fourth(m,640,0,92,23);Need(Reject(delegate{m.ApplyScaleCall(fourth,2);})&&Reject(delegate{m.ApplyScaleCall(m.ApplyScaleCall(fourth,1),0);}),"Supplied option changes require reset");
                foreach(int[] p in new[]{new[]{146,98,9},new[]{147,97,9},new[]{147,98,147},new[]{3,2,9}})Need(Reject(delegate{PracticeFleetScaleCall.Apply(p[0],p[1],p[2],1);}),"Unsupported paired scale");
                Need(Reject(delegate{PracticeFleetScaledPick.Resolve(new byte[1535],fourth.Copy("Roster"),300,480,92,9,147,98,92);})&&Reject(delegate{PracticeFleetScaledPick.Resolve(fourth.Copy("PaintedPrimary"),new byte[3999],300,480,92,9,147,98,92);}),"Malformed records");
                Need(Reject(delegate{PracticeFleetScaledPick.Resolve(fourth.Copy("PaintedPrimary"),fourth.Copy("Roster"),642,200,92,9,147,98,92);})&&Reject(delegate{PracticeFleetScaledPick.Resolve(fourth.Copy("PaintedPrimary"),fourth.Copy("Roster"),300,480,93,9,147,98,92);}),"Unsupported pixel/fleet");
            });
        }
    }
}
