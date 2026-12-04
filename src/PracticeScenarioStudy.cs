using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticeScenarioStudy:Form
    {
        readonly string programs;
        readonly byte[] map,presets;
        readonly ComboBox seed=new ComboBox(),view=new ComboBox(),fleet=new ComboBox();
        readonly Label pending=new Label(),summary=new Label(),viewed=new Label();
        readonly TextBox details=new TextBox(),observations=new TextBox();
        readonly Panel scroll=new Panel();readonly FlowLayoutPanel content=new FlowLayoutPanel();
        readonly ScenarioChart chart=new ScenarioChart();readonly HashSet<Keys> held=new HashSet<Keys>();
        bool syncing,closing;
        internal PracticeScenarioState State {get;private set;}
        internal int ViewedIndex {get{return view.SelectedIndex;}}
        internal int ViewedFleet {get{return fleet.SelectedItem is FleetChoice?((FleetChoice)fleet.SelectedItem).Id:-1;}}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        sealed class FleetChoice
        {
            internal readonly int Id,Kind,Owner;
            internal FleetChoice(int id,int kind,int owner){Id=id;Kind=kind;Owner=owner;}
            public override string ToString(){return "Fleet "+Id+" / kind "+Kind+" / owner "+Owner;}
        }
        internal PracticeScenarioStudy(string programs)
        {
            this.programs=programs;string graphics=Path.Combine(Path.GetDirectoryName(programs),"Assets","Graphics");
            map=File.ReadAllBytes(Path.Combine(graphics,"BSSB205.SCN"));presets=File.ReadAllBytes(Path.Combine(graphics,"WORLDDOM.FLT"));
            Name="scenarioStartupStudy";Text="Scenario startup and first decision - copied original rules";
            ClientSize=new Size(1120,860);MinimumSize=SizeFromClientSize(new Size(920,650));Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;
            BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;StartPosition=FormStartPosition.CenterParent;KeyPreview=true;
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=50,Padding=new Padding(12,8,8,4),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("scenarioClose","Close");close.Click+=delegate{Close();};footer.Controls.Add(close);
            var notes=Button("scenarioObservations","Source observations");notes.Click+=delegate{ShowObservations();};footer.Controls.Add(notes);
            var inspectDetails=Button("scenarioInspect","Fleet details");inspectDetails.Click+=delegate{ShowDetails();};footer.Controls.Add(inspectDetails);
            var top=Button("scenarioTop","Back to controls");top.Click+=delegate{scroll.AutoScrollPosition=Point.Empty;seed.Focus();};footer.Controls.Add(top);
            scroll.Name="scenarioScroll";scroll.Dock=DockStyle.Fill;scroll.AutoScroll=true;
            content.FlowDirection=FlowDirection.TopDown;content.WrapContents=false;content.AutoSize=true;content.Padding=new Padding(14);scroll.Controls.Add(content);
            Controls.Add(scroll);Controls.Add(footer);
            content.Controls.Add(Caption("BSSB205 startup → initialization → eight arrivals → first AI decision → following source phase.\r\nA bounded reconstruction study. Clock jumps and schematic views are inspection aids; Practice is not yet playable.",44));
            var choices=Flow();choices.Controls.Add(Caption("Compared seed",25,96));seed.Name="scenarioSeed";seed.DropDownStyle=ComboBoxStyle.DropDownList;seed.Width=145;
            foreach(uint value in PracticeScenarioResources.Seeds)seed.Items.Add(value);seed.SelectedIndex=0;choices.Controls.Add(seed);
            foreach(var pair in new[]{new[]{"scenarioLoad","Load selected start"},new[]{"scenarioReset","Reset applied start"}})choices.Controls.Add(Button(pair[0],pair[1]));content.Controls.Add(choices);
            var actions=Flow();foreach(var pair in new[]{new[]{"scenarioInitialize","Initialize roster + AI"},new[]{"scenarioArrival","Next arrival boundary"},new[]{"scenarioFinish","Finish eight arrivals"},new[]{"scenarioDecision","Run first AI decision"},new[]{"scenarioCore","Complete first world core"},new[]{"scenarioFollowing","Next source phase"},new[]{"scenarioCycle","First world cycle (study)..."}})actions.Controls.Add(Button(pair[0],pair[1]));content.Controls.Add(actions);
            pending.Name="scenarioPending";pending.Height=26;content.Controls.Add(pending);
            summary.Name="scenarioSummary";summary.Height=132;summary.Padding=new Padding(8);summary.BackColor=Color.FromArgb(23,49,65);content.Controls.Add(summary);
            var inspect=Flow();inspect.Controls.Add(Caption("Recorded view",26,96));view.Name="scenarioView";view.DropDownStyle=ComboBoxStyle.DropDownList;view.Width=340;inspect.Controls.Add(view);
            inspect.Controls.Add(Caption("Inspect fleet",26,85));fleet.Name="scenarioFleet";fleet.DropDownStyle=ComboBoxStyle.DropDownList;fleet.Width=235;inspect.Controls.Add(fleet);content.Controls.Add(inspect);
            viewed.Name="scenarioViewed";viewed.Height=40;content.Controls.Add(viewed);
            chart.Name="scenarioChart";chart.Height=510;chart.Chosen+=SelectFleet;content.Controls.Add(chart);
            ConfigureText(details,"scenarioDetails",350);content.Controls.Add(details);
            ConfigureText(observations,"scenarioSourceDetails",310);content.Controls.Add(observations);observations.Text=SourceNotes;
            C<Button>("scenarioLoad").Click+=delegate{LoadCopy(false);};C<Button>("scenarioReset").Click+=delegate{LoadCopy(true);};
            C<Button>("scenarioInitialize").Click+=delegate{Apply(0);};C<Button>("scenarioArrival").Click+=delegate{Apply(1);};C<Button>("scenarioFinish").Click+=delegate{Apply(2);};C<Button>("scenarioDecision").Click+=delegate{Apply(3);};C<Button>("scenarioFollowing").Click+=delegate{Apply(4);};C<Button>("scenarioCore").Click+=delegate{Apply(5);};
            C<Button>("scenarioCycle").Click+=delegate{if(State.Current.Stage!=PracticeScenarioStage.Core)return;using(var study=new PracticeScenarioCycleStudy(programs,State))study.ShowDialog(this);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);};
            seed.SelectedIndexChanged+=delegate{Pending();};view.SelectedIndexChanged+=delegate{if(!syncing)Inspect(true);};fleet.SelectedIndexChanged+=delegate{if(!syncing)Inspect(false);};Resize+=delegate{Fit();};
            LoadCopy(false);Fit();
        }
        static FlowLayoutPanel Flow(){return new FlowLayoutPanel{AutoSize=true,WrapContents=true,Margin=new Padding(0,0,0,5)};}
        static Label Caption(string text,int height,int width=500){return new Label{Text=text,Height=height,Width=width,Margin=new Padding(2,3,2,4)};}
        static Button Button(string name,string text)
        {
            var b=new Button{Name=name,Text=text,AutoSize=true,MinimumSize=new Size(155,32),BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};
            b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;
        }
        void ConfigureText(TextBox box,string name,int height){box.Name=name;box.Multiline=true;box.ReadOnly=true;box.WordWrap=true;box.ScrollBars=ScrollBars.Vertical;box.Height=height;box.BackColor=Color.FromArgb(12,30,42);box.ForeColor=ForeColor;}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        void Fit(){if(closing||IsDisposed||Disposing)return;int width=Math.Max(820,scroll.ClientSize.Width-64);content.Width=width+28;foreach(Control c in content.Controls){c.Width=width;var flow=c as FlowLayoutPanel;if(flow!=null)flow.MaximumSize=new Size(width,0);}}
        void LoadCopy(bool reset)
        {
            if(closing||IsDisposed||Disposing)return;
            State=reset&&State!=null?State.Reset():PracticeScenarioState.Create(programs,map,presets,(uint)seed.SelectedItem);Sync();
        }
        void Apply(int action)
        {
            if(closing||IsDisposed||Disposing||State==null)return;
            if(action==0&&State.CanInitialize)State=State.Initialize();else if(action==1&&State.CanArrive)State=State.NextArrival();else if(action==2&&State.CanArrive)State=State.FinishArrivals();else if(action==3&&State.CanDecide)State=State.FirstDecision();else if(action==4&&State.CanFollow)State=State.FollowingSourcePass();else if(action==5&&State.CanCompleteCore)State=State.CompleteFirstWorldCore();else return;Sync();
        }
        void Pending(){if(State==null||closing||IsDisposed)return;pending.Text=(uint)seed.SelectedItem==State.Seed?"Controls match the applied seed. Enter loads once per press; Escape closes.":"Seed change pending. Load applies it; Reset keeps the applied seed.";}
        void Sync()
        {
            if(closing||IsDisposed||Disposing)return;syncing=true;try{view.Items.Clear();foreach(var item in State.History)view.Items.Add(item);view.SelectedIndex=view.Items.Count-1;}finally{syncing=false;}
            C<Button>("scenarioInitialize").Enabled=State.CanInitialize;C<Button>("scenarioArrival").Enabled=C<Button>("scenarioFinish").Enabled=State.CanArrive;C<Button>("scenarioDecision").Enabled=State.CanDecide;C<Button>("scenarioFollowing").Enabled=State.CanFollow;C<Button>("scenarioCore").Enabled=State.CanCompleteCore;
            C<Button>("scenarioCycle").Enabled=State.CarriesStartupPhase&&State.Current.Stage==PracticeScenarioStage.Core;
            var r=State.Current;summary.Text="APPLIED seed "+State.Seed+" / "+r.Label+" / arrivals "+State.Arrivals+" of 8 / pending events "+r.PendingEvents+
                "\r\nGame clock "+r.Clock+" ms / random state "+r.Random+" / phase "+("0x"+r.Phase.ToString("X8")+(r.PrefixMarkerAfter.HasValue?" (source prefix)":" (supplied initial counter)"))+
                "\r\nSource selection F"+r.SelectedFleet+" U"+r.SelectedUnit+" / game state 5 / view context 7 / local owner 0 / raw difficulty 3"+
                "\r\n"+(r.Stage==PracticeScenarioStage.Core?"First core complete: fleet cursor "+r.WorldCursor+", local visibility changed "+r.VisibilityChanges+" fleets. Next source phase is available.":r.Stage==PracticeScenarioStage.Following?"Following unaligned pass complete; compared buffers held. This study stops here.":r.Stage==PracticeScenarioStage.Decision?"First decision: "+r.MemberVisits+" fleet-preparation visits, "+r.ServiceDestinations+" service destinations, "+r.GoalEmissions+" emitted waypoints. Complete first world core, or Next source phase is available.":"Arrival action records equality, +1 ms and a same-clock repeat. No movement or firing is advanced.");Pending();Inspect(true);
        }
        void SelectFleet(int id){if(closing||IsDisposed||Disposing)return;for(int n=0;n<fleet.Items.Count;n++)if(((FleetChoice)fleet.Items[n]).Id==id){fleet.SelectedIndex=n;return;}}
        void Inspect(bool rebuild)
        {
            if(syncing||closing||IsDisposed||Disposing||State==null||view.SelectedIndex<0)return;
            var r=State.History[view.SelectedIndex];byte[] f=r.CopyRegion("Fleets"),s=r.CopyRegion("Ships"),runtime=r.CopyRuntime();int id=ViewedFleet;
            if(rebuild)
            {
                syncing=true;try{fleet.Items.Clear();int chosen=-1;for(int n=0;n<250;n++)if(I(f,n*492)!=0){if(n==id)chosen=fleet.Items.Count;fleet.Items.Add(new FleetChoice(n,I(f,n*492),W(f,n*492+6)));}if(chosen<0){for(int n=0;n<fleet.Items.Count;n++)if(((FleetChoice)fleet.Items[n]).Id==r.SelectedFleet){chosen=n;break;}}fleet.SelectedIndex=chosen>=0?chosen:fleet.Items.Count>0?0:-1;}finally{syncing=false;}id=ViewedFleet;
            }
            viewed.Text="VIEWING record "+(view.SelectedIndex+1)+" of "+State.History.Count+" / "+r.Label+" / clock "+r.Clock+" ms.\r\nGold marks the inspected fleet; source selection remains F"+r.SelectedFleet+" U"+r.SelectedUnit+". Viewing history does not rewind the applied state.";
            chart.Set(State.Startup.Scene,r,f,runtime,id);var text=new StringBuilder();
            text.AppendLine("Viewed record: "+r.Label+". Active fleets "+r.ActiveFleets+" / units "+r.ActiveUnits+"; pending arrivals "+r.PendingEvents+".");
            text.AppendLine("Source phase 0x"+r.Phase.ToString("X8")+(r.PrefixMarkerAfter.HasValue?" / source prefix field4E3880 cleared to0":" / supplied initial counter; prefix not yet applied")+". Clock is held for the compared AI passes.");
            text.AppendLine("World core "+(r.CoversFirstWorldCore?"compared through local visibility":"not completed in this record")+" / fleet cursor "+r.WorldCursor+" / local visibility changes "+r.VisibilityChanges+". The first eight scheduler slots are installations; no motion is established.");
            text.AppendLine("Random state "+r.Random+"; source next-fleet global "+r.GlobalNextFleet+"; derived next inactive slot "+r.DerivedFreeFleet+". These are distinct values.");
            if(id>=0)
            {
                int at=id*492,task=id*312;string kind=Kind(I(f,at));text.AppendLine("\r\nInspected Fleet "+id+" / "+kind+" (kind "+I(f,at)+") / owner "+W(f,at+6)+" / position "+W(f,at+12)+", "+W(f,at+14)+" / state "+I(f,at+472));
                text.AppendLine("Visibility "+f[at+467]+" / contact byte "+f[at+480]+" / route flag "+f[at+485]+" / collision byte "+f[at+482]+".");
                if(runtime.Length!=0)text.AppendLine("Task "+I(runtime,task)+" / goal "+I(runtime,task+200)+" / target fields "+I(runtime,task+8)+", "+I(runtime,task+12)+(I(runtime,task+200)<2?" (destination not yet chosen)":"")+" / timer "+BitConverter.ToUInt32(runtime,task+4)+" / target fleet "+I(runtime,task+308)+".");
                else text.AppendLine("AI records are not initialized at this cold-map stage.");
                for(int member=0;member<6;member++)
                {
                    uint reference=BitConverter.ToUInt32(f,at+16+member*4);if(reference==0)continue;long delta=(long)reference-0x4fc340;if(delta<0||delta>=s.Length||delta%268!=0)throw new InvalidDataException("Inspected member reference outside the copied pool.");int unit=(int)(delta/268),u=unit*268;
                    text.AppendLine("Member "+member+": unit "+unit+" type "+I(s,u)+" / parent "+W(s,u+12)+" / HP "+W(s,u+16)+" / local "+W(s,u+8)+", "+W(s,u+10)+(runtime.Length==0?"":" / preparation "+I(runtime,task+212+member*4)+" / deadline "+BitConverter.ToUInt32(runtime,task+236+member*4)));
                }
            }
            if(r.CopyBank().Length!=0)
            {
                text.AppendLine("\r\nBank-five deadlines (-1 means consumed):");byte[] bank=r.CopyBank();for(int owner=0;owner<2;owner++){text.Append("Owner "+owner+": ");for(int n=0;n<4;n++)text.Append((n==0?"":", ")+I(bank,(owner*4+n)*4));text.AppendLine();}
            }
            text.AppendLine("\r\nTask targets and gold lines show decisions, not completed travel. Local grid rows are local X, columns local Y; world X points right and Y down. Fleet selection is a modern inspection aid.");details.Text=text.ToString();details.Select(0,0);
        }
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        internal static string Kind(int kind){switch(kind){case 1:return "surface fleet";case 2:return "installation";case 3:return "active helicopter";case 4:return "active fighter";case 5:return "active AWACS";case 6:return "stored helicopter";case 7:return "stored fighter";case 8:return "stored AWACS";case 9:return "submarine fleet";case 10:return "service bay";case 11:return "map object";default:return "raw fleet kind";}}
        internal void ShowDetails(){if(closing||IsDisposed||Disposing)return;details.Focus();scroll.AutoScrollPosition=new Point(0,details.Top);details.Select(0,0);details.ScrollToCaret();}
        internal void ShowObservations(){if(closing||IsDisposed||Disposing)return;observations.Focus();scroll.AutoScrollPosition=new Point(0,scroll.VerticalScroll.Maximum);observations.Select(0,0);observations.ScrollToCaret();}
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else LoadCopy(false);return true;}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        internal void SynchronizeHeldKeys(bool enterDown,bool escapeDown)
        {
            if(closing||IsDisposed||Disposing)return;
            if(enterDown)held.Add(Keys.Enter);else held.Remove(Keys.Enter);
            if(escapeDown)held.Add(Keys.Escape);else held.Remove(Keys.Escape);
        }
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        protected override void OnFormClosing(FormClosingEventArgs e){closing=true;base.OnFormClosing(e);}
        const string SourceNotes="RECONSTRUCTION: whole ordinary game-state-5 setup on pinned BSSB205.SCN, late carrier/object configuration, source selection, AI initialization and participant completion, eight bank-five arrivals, first default AI decision, an optional first world core through local visibility, and one following unaligned pass. Existing formation, reinforcement, visibility, aircraft, member, service and goal routines are reused.\r\n\r\nEVIDENCE: original2093/2114R2/2142/2147 and carried-phase2177, independently compared and replayed (archives2179/replay2180). Four supplied seed histories; 120 complete startup buffers, 480 convoy poll buffers and 56 first-decision/map buffers have direct original-capture SHA256 goldens. The carried-phase comparison adds64 complete first-decision and68 following-pass buffers across the same four histories. These are buffer/numeric comparisons, not hundreds of gameplay scenarios.\r\n\r\nSUPPLIED CONTEXT: clock12345, phase0x13579BDF retained through startup then advanced by the source prefix to0x13579BE0 and0x13579BE1, local owner0, game state5, view7, raw difficulty3, neutral numbering word0, CD-filled diagnostic AI allocation rows and explicit file/clock/UI/allocator adapters. The first default decision admits neutral and CPU1; human0 and empty participant slots2/3 skip. The original raw owner control remains1. The observed78560-byte AI comparison backing retains16 suppliedA7guard bytes and544zero tail bytes; this is not a natural movement allocation.\r\n\r\nFIRST WORLD CORE: original2200 retains352 source bytes00410D40..00410EA0, with24 call sites and their original gates. Data-only replay2204 verifies136 complete core/following buffers across four histories. The first eight installation slots advance cursor0 to8; local owner0 visibility changes5/5/5/7 fleets. Other compared pools, real375terrain/64secondary objects, full65SCNcolumns, clock and random state hold. Its original comparison supplies an exact40ms tick endpoint and owned307200-byte copy buffers. This modern schematic does not run the original pixel-copy path or wall-clock wait. Complete core stays in phase0x13579BE0; the next source pass advancesBE1.\r\n\r\nMODERN INSPECTION: seed choice, action buttons, clock jumps, history, fleet selector, schematic map and gold target line. Exact equality does not spawn a convoy; +1ms does; the repeat does not duplicate it. Targets and emitted waypoints are intentions, not motion. Source selection stays separate from the inspected fleet.\r\n\r\nSEPARATE CYCLE: after the first core, First world cycle (study) opens a separate immutable copy through32 compared world visits. It does not change this study or its following-pass action.\r\n\r\nLIMITS: this study stops after one following unaligned return. The optional core ends BEFORE4141A0 selection cache,4115B0 and remaining presentation/caller work. No natural application/frame clock, later aligned owner decisions, live movement, firing, full fog-of-war presentation, campaign, original UI callbacks/media or complete Practice battle. The separate Classic game keeps its accepted behavior. SCN and preset originals are preserved. Source allocation counts are observations, not managed allocations; normalized references are data, never host pointers.";

        internal sealed class ScenarioChart:Panel
        {
            Scenario scene;string recordLabel;uint recordClock;bool cycle;byte[] fleets,runtime;int inspected=-1;RectangleF world;
            internal event Action<int> Chosen;
            internal ScenarioChart(){DoubleBuffered=true;BackColor=Color.FromArgb(8,22,32);}
            internal void Set(Scenario source,PracticeScenarioRecord r,byte[] f,byte[] ai,int id){scene=source;recordLabel=r.Label;recordClock=r.Clock;cycle=false;fleets=f;runtime=ai;inspected=id;Invalidate();}
            internal void SetCycle(Scenario source,PracticeScenarioCycleRecord r,byte[] f,byte[] ai,int id){scene=source;recordLabel=r.ToString();recordClock=r.Clock;cycle=true;fleets=f;runtime=ai;inspected=id;Invalidate();}
            static Color OwnerColor(int owner){return owner==0?Color.DeepSkyBlue:owner==1?Color.Orange:Color.LightGray;}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(scene==null||recordLabel==null||fleets==null)return;Graphics g=e.Graphics;
                float side=Math.Min(440,Math.Min(ClientSize.Height-62,ClientSize.Width*0.55f));world=new RectangleF(30,28,side,side);float scale=side/640f;
                for(int x=0;x<64;x++)for(int y=0;y<64;y++)
                {
                    int kind=scene.At(x,y).Kind;Color color=kind==2?Color.FromArgb(74,65,46):kind==8?Color.FromArgb(24,70,77):kind==5?Color.FromArgb(40,74,56):Color.FromArgb(13,38,54);
                    using(var brush=new SolidBrush(color))g.FillRectangle(brush,world.X+x*side/64,world.Y+y*side/64,side/64+0.4f,side/64+0.4f);
                }
                using(var pen=new Pen(Color.FromArgb(70,96,108)))for(int n=0;n<=8;n++){float d=side*n/8;g.DrawLine(pen,world.X+d,world.Y,world.X+d,world.Bottom);g.DrawLine(pen,world.X,world.Y+d,world.Right,world.Y+d);}
                g.DrawString("World X → / Y ↓  ·  10 source units per map cell",Font,Brushes.WhiteSmoke,world.X,4);
                for(int id=0;id<250;id++)
                {
                    int at=id*492,kind=I(fleets,at);if(kind==0||id==inspected)continue;int x=W(fleets,at+12),y=W(fleets,at+14);if(x<0||x>=640||y<0||y>=640)continue;
                    using(var brush=new SolidBrush(OwnerColor(W(fleets,at+6))))g.FillEllipse(brush,world.X+x*scale-2,world.Y+y*scale-2,4,4);
                }
                if(inspected>=0)
                {
                    int at=inspected*492;float px=world.X+W(fleets,at+12)*scale,py=world.Y+W(fleets,at+14)*scale;
                    if(runtime.Length!=0)
                    {
                        int task=inspected*312,x=I(runtime,task+8),y=I(runtime,task+12);if(I(runtime,task+200)>=2&&x>=0&&x<640&&y>=0&&y<640)
                        {using(var pen=new Pen(Color.Gold,2)){g.DrawLine(pen,px,py,world.X+x*scale,world.Y+y*scale);g.DrawEllipse(pen,world.X+x*scale-4,world.Y+y*scale-4,8,8);}}
                    }
                    using(var pen=new Pen(Color.Gold,2))g.DrawEllipse(pen,px-6,py-6,12,12);g.DrawString("F"+inspected,Font,Brushes.Gold,px+7,py-10);
                    float left=world.Right+48,top=55,cell=Math.Min(24,(ClientSize.Width-left-30)/10);g.DrawString("Inspected F"+inspected+" · local grid",Font,Brushes.WhiteSmoke,left,28);
                    for(int n=0;n<10;n++){g.DrawString(n.ToString(),Font,Brushes.LightBlue,left+n*cell+5,top-18);g.DrawString(n.ToString(),Font,Brushes.LightBlue,left-18,top+n*cell+4);}
                    for(int x=0;x<10;x++)for(int y=0;y<10;y++)
                    {
                        int value=I(fleets,at+64+(x*10+y)*4);var rect=new RectangleF(left+y*cell,top+x*cell,cell-1,cell-1);
                        using(var brush=new SolidBrush(value==2?Color.SteelBlue:value>=5&&value<=8?Color.FromArgb(142,66,48):Color.FromArgb(25,47,61)))g.FillRectangle(brush,rect);
                        if(value!=0&&cell>=18)g.DrawString(value.ToString(),Font,Brushes.WhiteSmoke,rect.X+3,rect.Y+3);
                    }
                    g.DrawString("Rows = local X; columns = local Y\nNumbers are raw grid values.\n\nGold: inspected fleet / chosen target\nBlue: owner 0 · orange: owner 1\nGray: neutral / other\n\nClick a world marker to inspect.\nOverlapping groups: use fleet list.\nStored aircraft share parent positions.\n\n"+(cycle?"Schematic view; supplied-time movement.":"Schematic view; no travel is advanced."),Font,Brushes.WhiteSmoke,left,top+10*cell+16);
                }
                g.DrawString("Viewed: "+recordLabel+" / "+recordClock+" ms",Font,Brushes.WhiteSmoke,world.X,world.Bottom+10);
            }
            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);if(e.Button!=MouseButtons.Left||fleets==null||!world.Contains(e.Location))return;
                int chosen=-1;float best=81;for(int id=0;id<250;id++){int at=id*492;if(I(fleets,at)==0)continue;float dx=world.X+W(fleets,at+12)*world.Width/640-e.X,dy=world.Y+W(fleets,at+14)*world.Height/640-e.Y,d=dx*dx+dy*dy;if(d<best){best=d;chosen=id;}}
                if(chosen>=0&&Chosen!=null)Chosen(chosen);
            }
        }
    }
}
