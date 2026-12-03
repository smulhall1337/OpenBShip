using System;
using System.IO;
using System.Collections.Generic;

namespace FleetLab
{
    internal static class PracticeScenarioChecks
    {
        static void Need(bool value,string text){if(!value)throw new InvalidDataException(text);}
        static string Hash(byte[] b){return PracticeScenarioResources.Hash(b);}
        static bool Reject(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(InvalidDataException){return true;}catch(InvalidOperationException){return true;}catch(NotSupportedException){return true;}}
        static void Digests(PracticeScenarioState state,PracticeScenarioRecord record,string[] originals)
        {
            int count=0;foreach(string line in originals)
            {
                string[] row=line.Split(',');if(row[0]!=state.Seed.ToString())continue;byte[] actual;
                switch(row[1])
                {
                    case "Presets":actual=state.Startup.CopyPresets(record.Stage==PracticeScenarioStage.Cold);break;
                    case "Columns":actual=state.Startup.CopyColumns();break;
                    case "Participants":actual=state.Startup.Participants.CopyRecords();break;
                    case "Runtime":actual=record.CopyRuntime();break;
                    case "Bank":actual=record.CopyBank();break;
                    case "Tables":actual=state.Startup.Ai.CopyTables();break;
                    case "Rows":actual=state.Startup.Ai.CopyRows();break;
                    case "Candidates":actual=record.CopyCandidates();break;
                    default:actual=record.CopyRegion(row[1]);break;
                }
                Need(Hash(actual)==row[2],"Complete original buffer "+state.Seed+" / "+record.Stage+" / "+row[1]);count++;
            }
            Need(count==(record.Stage==PracticeScenarioStage.Cold?13:record.Stage==PracticeScenarioStage.Decision?14:17),"Exact stage digest extent");
        }
        internal static void Run(Action<string,Action> check,string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");byte[] map=File.ReadAllBytes(Path.Combine(assets,"Graphics","BSSB205.SCN")),presets=File.ReadAllBytes(Path.Combine(assets,"Graphics","WORLDDOM.FLT"));
            var states=new List<PracticeScenarioState>();
            check("Scenario205 cold and initialized startup match120 complete original buffer digests",delegate
            {
                foreach(uint seed in PracticeScenarioResources.Seeds)
                {
                    var s=PracticeScenarioState.Create(programs,map,presets,seed,false);Digests(s,s.Current,PracticeScenarioGoldens.Cold);
                    s=s.Initialize();Digests(s,s.Current,PracticeScenarioGoldens.Initialized);states.Add(s);
                }
                Need(states.Count==4,"Four supplied startup histories");
            });
            check("Scenario205 startup counters RNG weights selections and supplied contexts match four original profiles",delegate
            {
                Need(states.Count==4,"Startup prerequisite");for(int n=0;n<4;n++)
                {
                    var s=states[n];var row=PracticeScenarioGoldens.Profiles[n].Split(',');var cold=s.History[0];int[] weights=s.Startup.Ai.CopyWeights();
                    Need(row[0]==s.Seed.ToString()&&row[1]==cold.GlobalNextFleet.ToString()&&row[2]==cold.Random.ToString()&&row[3]==s.Current.GlobalNextFleet.ToString()&&row[4]==s.Current.Random.ToString(),"Source startup indices and random states");
                    var bytes=new byte[20];Buffer.BlockCopy(cold.CopyCounters(),0,bytes,0,20);Need(BitConverter.ToString(bytes)==row[7],"Five source owner counters");
                    Need(row[5]==s.Current.SelectedFleet.ToString()&&row[6]==s.Current.SelectedUnit.ToString()&&row[8]==weights[0].ToString()&&row[9]==weights[1].ToString()&&row[10]==weights[2].ToString(),"Selection and divided source weights");
                    Need(cold.Clock==12345&&cold.Phase==0x13579bdf&&cold.SelectedFleet==0&&cold.SelectedUnit==0&&s.Startup.Prefix.GameState==5&&s.Startup.Prefix.ViewContext==7&&s.Startup.Prefix.Owner==0&&s.Startup.Prefix.FileName=="BSSB201.SCN"&&s.Current.PendingEvents==8,"Distinct startup/view contexts, filename and supplied clock/phase");
                }
            });
            check("Scenario205 eight strict convoy boundaries match480 original buffers across96 polls",delegate
            {
                Need(states.Count==4,"Startup prerequisite");int rows=0;
                for(int n=0;n<4;n++)
                {
                    var state=states[n];for(int boundary=0;boundary<8;boundary++)
                    {
                        int start=state.History.Count;state=state.NextArrival();
                        for(int stage=0;stage<3;stage++)
                        {
                            var r=state.History[start+stage];string[] row=PracticeScenarioGoldens.Polls[rows++].Split(',');
                            Need(row[0]==state.Seed.ToString()&&row[1]==(boundary*3+stage).ToString()&&row[2]==(stage+1).ToString()&&row[3]==r.Clock.ToString()&&row[5]==r.Random.ToString()&&row[6]==(stage==1?1:0).ToString()&&row[9]==r.GlobalNextFleet.ToString(),"Source poll ordering, clock, RNG, strict timer and allocation cursor");
                            var counts=new byte[16];Buffer.BlockCopy(r.CopyCounters(),4,counts,0,16);
                            byte[][] actual={r.CopyRegion("Ships"),r.CopyRegion("Fleets"),r.CopyRuntime(),r.CopyBank(),counts};for(int k=0;k<5;k++)Need(Hash(actual[k])==row[10+k],"Whole original convoy buffer "+row[0]+" / "+row[1]+" / "+k);
                        }
                    }
                    Need(state.Arrivals==8&&state.Current.PendingEvents==0&&state.CanDecide&&state.History.Count==26,"Eight arrivals and24 polls");states[n]=state;
                }
                Need(rows==96,"Exactly96 numeric polls,not96 gameplay scenarios");
            });
            check("Scenario205 first default AI decision matches56 complete original world runtime candidate and map digests",delegate
            {
                Need(states.Count==4,"Startup prerequisite");for(int n=0;n<4;n++)
                {
                    var s=states[n].FirstDecision();Digests(s,s.Current,PracticeScenarioGoldens.Decision);var row=PracticeScenarioGoldens.Decisions[n].Split(',');var r=s.Current;
                    Need(row[0]==s.Seed.ToString()&&row[1]==r.Clock.ToString()&&row[3]==r.Random.ToString()&&row[4]==r.Phase.ToString()&&row[6]==r.Waypoint.ToString()&&row[7]==r.RouteRequests.ToString()&&row[10]==r.SelectedFleet.ToString()&&row[11]==r.SelectedUnit.ToString(),"Original first-decision scalar context");
                    Need(row[8]=="0"&&row[9]=="0"&&row[12]=="1"&&row[13]=="2"&&row[14]=="0"&&row[15]=="0","Original callback deltas and participant admission");
                    var f=r.CopyRegion("Fleets");Need(BitConverter.ToInt32(f,120*492)==5&&BitConverter.ToInt32(f,122*492)==5,"Two CPU stored AWACS activated after first member visit");states[n]=s;
                }
            });
            check("Scenario205 records exported buffers and reset isolate the applied history",delegate
            {
                Need(states.Count==4,"Startup prerequisite");foreach(var s in states)
                {
                    string before=Hash(s.History[0].CopyRegion("Ships")),after=Hash(s.Current.CopyRuntime());
                    s.History[0].CopyRegion("Ships")[0]^=1;s.Current.CopyRuntime()[0]^=1;s.Current.CopyCandidates()[0]^=1;s.Current.CopyBank()[0]^=1;s.Current.CopyCounters()[0]++;
                    s.Startup.CopyColumns()[0]^=1;s.Startup.CopyPresets(true)[0]^=1;s.Startup.Ai.CopyRows()[0]^=1;
                    Need(Hash(s.History[0].CopyRegion("Ships"))==before&&Hash(s.Current.CopyRuntime())==after&&s.History.Count==27,"Owned immutable snapshots");
                    var reset=s.Reset();Need(reset.Seed==s.Seed&&reset.CanInitialize&&reset.History.Count==1&&s.Current.Stage==PracticeScenarioStage.Decision&&Hash(reset.Current.CopyRegion("Ships"))==before,"Reset applied seed without altering old history");
                }
            });
            check("Scenario205 refuses unsupported action order duplicate decision and arbitrary source inputs",delegate
            {
                var s=PracticeScenarioState.Create(programs,map,presets,0,false);Need(Reject(delegate{s.NextArrival();})&&Reject(delegate{s.FirstDecision();}),"Cold continuation bounds");
                s=s.Initialize();Need(Reject(delegate{s.Initialize();})&&Reject(delegate{s.FirstDecision();}),"Initialized continuation bounds");
                s=s.FinishArrivals().FirstDecision();Need(Reject(delegate{s.FirstDecision();})&&Reject(delegate{s.NextArrival();})&&Reject(delegate{s.FinishArrivals();}),"Stop after the captured first decision");
                var wrong=(byte[])map.Clone();wrong[wrong.Length-1]^=1;Need(Reject(delegate{PracticeScenarioState.Create(programs,wrong,presets,0);})&&Reject(delegate{PracticeScenarioState.Create(programs,map,presets,1);}),"Map identity and seed admission");
                wrong=(byte[])presets.Clone();wrong[wrong.Length-1]^=1;Need(Reject(delegate{PracticeScenarioState.Create(programs,map,wrong,0);})&&Reject(delegate{PracticeScenarioResources.ValidateInput(null,presets,0);}),"Preset identity and null bounds");
            });
            check("Scenario205 scoped neutral factories preserve earlier public owner guards",delegate
            {
                var catalog=PracticeUnitCatalog.Load(programs);Need(Reject(delegate{PracticeFleetSnapshot.CreateMapObject(catalog,-1,new System.Drawing.Point(10,10),0,0,new System.Drawing.Point(0,0));}),"Earlier public map-object owner admission retained");
                var s=states[0];Need(Reject(delegate{PracticeFleetMemberPreparation.ScenarioFirstVisit(programs,null,new byte[123000],new byte[312],0,12345,0);}),"First member null bounds");
                Need(Reject(delegate{PracticeServiceDestination.Evaluate(s.Current.CopyRegion("Ships"),s.Current.CopyRegion("Fleets"),new PracticeAiSharedBacking(new byte[78560]),0,-1);}),"Earlier public destination owner1 guard retained");
                Need(PracticeScenarioResources.Policy(programs).Length==104,"Pinned data-only scenario policy extracted by Setup");
            });
        }
    }
}
