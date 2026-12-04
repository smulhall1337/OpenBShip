using System;
using System.IO;
using System.Collections.Generic;

namespace FleetLab
{
    internal static class PracticeScenarioRequestChecks
    {
        static void Need(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static bool Reject(Action action)
        {
            try{action();return false;}
            catch(InvalidOperationException){return true;}
            catch(ArgumentException){return true;}
            catch(NotSupportedException){return true;}
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics/BSSB205.SCN"));
            byte[] presets=File.ReadAllBytes(Path.Combine(assets,"Graphics/WORLDDOM.FLT"));
            var starts=new List<PracticeScenarioCycleState>();var ends=new List<PracticeScenarioCycleState>();
            check("Third scenario core matches all96 original producer and final pools plus captured clock RNG scheduler and launch scalars",delegate
            {
                int buffers=0;
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var before=PracticeScenarioCycleState.Create(programs,map,presets,seed).AdvanceTo(31).CompleteNextDecision().AdvanceFollowingTo(63);
                    starts.Add(before);Need(before.CanCompleteRequests,"Only the completed following cycle enables requests");
                    var state=before.CompleteRequests();ends.Add(state);var record=state.Current;var core=record.RequestCore;
                    Need(record.Visit==64&&record.Phase==0x13579c20&&record.Cursor==16&&record.Cycles==2&&state.History.Count==65,"C20 finite world core");
                    foreach(string line in PracticeScenarioRequestGoldens.Buffers)
                    {
                        string[] row=line.Split(',');if(row[0]!=seed.ToString())continue;
                        byte[] bytes=row[1]=="Producer"?core.CopyProducerRegion(row[2]):record.CopyRegion(row[2]);
                        Need(bytes.Length==int.Parse(row[3])&&Hash(bytes)==row[4],"Original2313 "+seed+" / "+row[1]+" / "+row[2]);buffers++;
                    }
                    string[] p=null;foreach(string line in PracticeScenarioRequestGoldens.Profiles)if(line.StartsWith(seed+","))p=line.Split(',');
                    Need(p!=null&&record.Clock==uint.Parse(p[1])&&record.Random==uint.Parse(p[2])&&core.ProducerRandom==uint.Parse(p[3]),"Independent original clock and both RNG boundaries");
                    Need(core.RouteCallbacks==int.Parse(p[6])&&core.PreparedMembers==int.Parse(p[7])&&core.ProducerCells==int.Parse(p[8])&&core.RemainingCells==int.Parse(p[9])&&core.ProducerRows==int.Parse(p[10])&&core.Created==int.Parse(p[11])&&core.LastTarget==int.Parse(p[12])&&core.LaunchSignal==int.Parse(p[13])&&int.Parse(p[14])==PracticeScenarioRequestCore.ControlledTimingScale,"Independent producer and launch scalars");
                }
                Need(buffers==96&&ends.Count==4,"Four controlled histories;96whole buffers, not96gameplay scenarios");
            });
            check("Scenario request production remains distinct from rejected queues and visibility-zero member visits",delegate
            {
                Need(ends.Count==4,"Compared states");int cells=0,rows=0,reset=0,rejected=0,consumed=0;
                for(int n=0;n<4;n++)
                {
                    var core=ends[n].Current.RequestCore;cells+=core.ProducerCells;rows+=core.ProducerRows;reset+=core.PreparedMembers;rejected+=core.Rejected;consumed+=core.Consumed;
                    Need(core.RequestVisits==core.PreparedMembers,"Compared state2 visits return to0");
                    Need(core.ProducerCells==core.ProducerRows*10,"Every emitted row fills10cells in these starts");
                    Need(core.ProducerRows-core.Rejected==core.Consumed,"Producer rows are rejected or have one head consumed");
                    if(n<3)Need(core.Created==0&&core.RemainingCells==0&&core.Rejected==core.ProducerRows&&core.MediaRandomCalls==0,"Empty final queues do not mean no requests");
                    else Need(core.RequestVisits==46&&core.ProducerRows==35&&core.RemainingCells==9&&core.Rejected==34&&core.Consumed==1,"Eleven visibility-zero visits emit no cells");
                }
                Need(cells==1670&&rows==167&&reset==178&&rejected==166&&consumed==1,"Independent four-start totals");
            });
            check("Positive scenario launch retains the captured zero timing scale and shared media random draw without inventing an impact",delegate
            {
                Need(ends.Count==4,"Compared states");var r=ends[3].Current;var c=r.RequestCore;
                byte[] t=r.CopyRegion("Timed"),ships=r.CopyRegion("Ships"),fleets=r.CopyRegion("Fleets");
                Need(c.Created==1&&I(t,0)==18&&W(t,16)==323&&W(t,12)==60&&W(t,8)==232&&W(t,10)==355&&W(t,18)==4&&W(t,20)==6&&BitConverter.ToUInt32(t,24)==815906,"Complete original timed object identity and current-clock deadline");
                int dx=W(t,8)-W(fleets,60*492+12)-W(t,18),dy=W(t,10)-W(fleets,60*492+14)-W(t,20);
                Need(dx==58&&dy==-61&&OriginalTimedDistance.Truncated(dx,dy)==84,"Immediate deadline comes from scale0, not zero distance");
                Need(c.ProducerRandom==2612310432u&&r.Random==1092028899u&&c.MediaRandomCalls==1&&c.LaunchSignal==1&&c.LastTarget==60,"View7 media side effect belongs to global random stream");
                byte[] before=c.CopyProducerRegion("Ships");Need(W(before,323*268+232)-W(ships,323*268+232)==1,"Weapon18 stock decremented once");
                Need(c.Describe().Contains("no hit/miss outcome")&&c.Describe().Contains("timing scale0")&&c.Describe().Contains("no movie is played"),"Observable scope distinguishes construction from impact and playback");
                for(int n=1;n<80;n++)Need(I(t,n*268)==0,"Only captured projectile exists");
            });
            check("Third scenario history and producer exports are immutable and reset preserves the loaded start",delegate
            {
                Need(ends.Count==4,"Compared states");var before=starts[3];var after=ends[3];
                foreach(string name in PracticeScenarioCycleGoldens.Pools)
                {
                    Need(Hash(before.Current.CopyRegion(name))==Hash(after.History[63].CopyRegion(name)),"Old record unchanged "+name);
                    byte[] exported=after.Current.CopyRegion(name);string hash=Hash(exported);exported[0]^=255;
                    Need(Hash(after.Current.CopyRegion(name))==hash,"Final export isolated "+name);
                }
                byte[] queue=after.Current.RequestCore.CopyProducerRegion("PrimaryOrders");string original=Hash(queue);queue[8]^=255;
                Need(Hash(after.Current.RequestCore.CopyProducerRegion("PrimaryOrders"))==original,"Producer inspection isolated");
                Need(before.History.Count==64&&before.CanCompleteRequests&&after.History.Count==65&&!after.CanCompleteRequests,"Finite atomic new record");
                var reset=after.Reset();Need(reset.Seed==143514006&&reset.Current.Visit==0&&reset.History.Count==1&&!reset.CanCompleteRequests,"Reset loaded seed and discard continuation");
                Need(after.Current.SelectedFleet==91&&after.Current.SelectedUnit==175&&after.Current.Waypoint==-1,"Original selection remains separate");
            });
            check("Scenario request factories reject wrong boundaries and preserve legacy state and timing defaults",delegate
            {
                Need(ends.Count==4,"Compared states");var before=starts[0];var final=ends[0];
                Need(Reject(delegate{before.Reset().CompleteRequests();})&&Reject(delegate{final.CompleteRequests();})&&Reject(delegate{final.Advance();})&&Reject(delegate{final.AdvanceFollowingCycle();}),"No premature repeated or unsupported later core");
                Need(Reject(delegate{PracticeScenarioOwnerEngine.Third(before.Startup,before.History[32]);}),"Third owner factory rejects earlier phase");
                byte[] s=before.Current.CopyRegion("Ships"),f=before.Current.CopyRegion("Fleets"),runtime=before.Current.CopyRegion("Runtime");int actor=-1;
                for(int a=0;a<250&&actor<0;a++)for(int m=0;m<6;m++)if(I(runtime,a*312+212+m*4)==2){actor=a;break;}
                Need(actor>=0,"Original state2 fixture");byte[] task=new byte[312];Array.Copy(runtime,actor*312,task,0,312);int id=actor;
                Need(Reject(delegate{PracticeFleetMemberPreparation.ScenarioFirstVisit(programs,s,f,task,id,(int)before.Current.Clock,-1);})&&Reject(delegate{PracticeFleetMemberPreparation.ScenarioContinuedVisit(programs,s,f,task,id,(int)before.Current.Clock,-1,1,0x13579c00);}),"Legacy first/second member factories still reject state2");
                var weapons=PracticeTimedWeaponCatalog.Load(programs);
                Need(Reject(delegate{new PracticeTimedCreationState(weapons,before.Current.CopyRegion("Timed"),s,f,-1,1);}),"Uncompared internal timing scale rejected");
                var positive=ends[3].Current.RequestCore;
                var normal=new PracticeTimedCreationState(weapons,starts[3].Current.CopyRegion("Timed"),positive.CopyProducerRegion("Ships"),positive.CopyProducerRegion("Fleets"),-1).Create(18,323,60,4,6,815906);
                Need(BitConverter.ToUInt32(normal.State.CopyTimedPool(),24)>815906,"Normal public creation keeps its1000 timing default");
            });
        }
    }
}
