using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace FleetLab
{
    internal static class PracticeInputStudyChecks
    {
        static void Need(bool b,string message){if(!b)throw new InvalidDataException(message);}
        static string Hash(byte[] b){return PracticeInputUiState.Hash(b);}
        static bool Reject(Action a){try{a();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}}
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeInputStudyModel model=null;Func<PracticeInputStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets);return model;};
            for(int n=0;n<2;n++)for(int sc=0;sc<3;sc++)
            {
                bool near=n!=0;int scale=sc;
                check("Source input matches original complete pools queues and three pixel stages / near "+near+" scale "+scale,delegate
                {
                    int count=0;var m=load();
                    for(int popup=0;popup<2;popup++)for(int variant=0;variant<2;variant++)for(int route=0;route<2;route++)
                    {
                        var state=m.Create(near,scale,popup!=0);string fleet=Hash(state.Copy("Fleets")),ships=Hash(state.Copy("Ships")),timed=Hash(state.Copy("Timed"));
                        for(int step=0;step<4;step++)
                        {
                            var before=state;string prior=Hash(before.Copy("PrimaryOrders"));state=PracticeInputStudyModel.Advance(state,variant,route!=0);
                            Need(prior==Hash(before.Copy("PrimaryOrders")),"Prior snapshot mutated");
                            string[] row=PracticeInputGoldens.Rows[((((near?1:0)*3+scale)*2+popup)*2+variant)*8+route*4+step].Split(',');
                            Need(row[0]==(near?"1":"0")&&row[1]==scale.ToString()&&row[2]==popup.ToString()&&row[3]==variant.ToString()&&row[4]==route.ToString()&&row[5]==step.ToString(),"Native golden identity");
                            Need(state.CurrentMask.ToString()==row[6]&&state.PreviousMask.ToString()==row[7]&&state.Hit.WorldX.ToString()==row[8]&&state.Hit.WorldY.ToString()==row[9]&&state.Hit.Code.ToString()==row[10]&&state.Latch.ToString()==row[11]&&state.AudioRequests.ToString()==row[12],"Source input globals");
                            byte[][] data={state.Copy("PrimaryOrders"),state.Paint.Primary,state.Paint.SpriteQueue,state.Paint.TextQueue,state.Paint.Immediate,state.Paint.Sprites,state.Paint.Pixels};
                            for(int k=0;k<data.Length;k++)Need(Hash(data[k])==row[13+k],"Original input buffer "+k+" step "+step);
                            Need(Hash(state.Copy("Ships"))==ships&&Hash(state.Copy("Fleets"))==fleet&&Hash(state.Copy("Timed"))==timed,"Other whole pools changed");
                            Need(state.Calls==new[]{"","PH","H","R"}[step]&&state.UiRefreshRequests==(step==1?1:0)&&state.RawDownFlag==(step==0?0:1),"Recovered edge/callback order");count++;
                        }
                        Need(!state.CanAdvance&&Reject(delegate{state.Advance();}),"Finite four-poll endpoint");
                    }
                    Need(count==32,"32 compared visits in this supplied near/scale group");
                });
            }
            check("Source input rejects unsupported routes without mutating the prepared copy",delegate
            {
                var s=load().Create(false,2,true);string hash=Hash(s.Copy("PrimaryOrders"));
                Need(Reject(delegate{s.AdvanceAt(0,0);})&&Reject(delegate{s.AdvanceAt(488,404);})&&Reject(delegate{PracticeInputStudyModel.Advance(s,2,false);})&&Reject(delegate{load().Create(false,3,true);}),"Uncompared entry rejected");
                Need(s.NextStep==0&&Hash(s.Copy("PrimaryOrders"))==hash,"Rejected entry changed state");
                var b=s.Copy("Ships");b[0]^=255;Need(Hash(b)!=Hash(s.Copy("Ships")),"Defensive whole-pool copy");
            });
            check("Source input retains callback UI flags rather than inventing queued-row refresh",delegate
            {
                var s=load().Create(false,2,true).Advance().Advance();Need(s.Paint.Primary[42*16+4]==0xc3&&BitConverter.ToInt16(s.Copy("PrimaryOrders"),175*52+8)==4,"Queue coordinate committed after empty-queue callback flags");
                Need(s.OpaqueUiWord==0&&s.Latch==0&&s.AudioRequests==1&&s.UiRefreshRequests==1,"Press effects");
            });
            check("Input endpoint matches a separate world continuation without replacing parent RNG or history",delegate
            {
                var m=load();int history=m.Parent.History.Count;uint random=m.Parent.Current.World.Random;
                foreach(bool near in new[]{false,true}){var s=m.Create(near,2,true);Need(Reject(delegate{m.MatchedWorld(s);}),"Cannot open unqueued continuation");for(int n=0;n<4;n++)s=PracticeInputStudyModel.Advance(s,1,true);var w=m.MatchedWorld(s);Need(w.Visit==512&&w.Caller.Current.World.Random==random,"Matched world keeps real RNG");foreach(string p in PracticePlayerFireGoldens.Pools)Need(Hash(s.Copy(p))==Hash(w.Caller.Current.World.CopyRegion(p)),"Matched complete pool "+p);}
                Need(m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512&&m.Parent.Current.World.Random==random,"Parent stayed at512");
            });
            check("Recovered input edge caller retains gate previous mask and held-button semantics",delegate
            {
                var s=new PracticeInputFrameState(0);s=s.Apply(0,0,1);Need(s.Calls=="PH"&&s.PreviousMask==1,"First down edge");s=s.Apply(1,0,0);Need(s.Calls==""&&s.PreviousMask==1,"Closed gate retains previous");s=s.Apply(0,0,1);Need(s.Calls=="H","Held no second press");s=s.Apply(0,0,0);Need(s.Calls=="R"&&s.PreviousMask==0,"Release edge");
            });
        }
        internal static int WriteReport(string assets,string report)
        {
            int passed=0,failed=0;var text=new StringBuilder();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets);text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;
        }
    }
}
