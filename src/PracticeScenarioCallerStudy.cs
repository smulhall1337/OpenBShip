using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticeScenarioCallerStudy:Form
    {
        readonly string programs;readonly byte[] map,presets;
        readonly ComboBox seed=new ComboBox(),view=new ComboBox(),fleet=new ComboBox();
        readonly Label pending=new Label(),summary=new Label(),clocks=new Label();
        readonly TextBox details=new TextBox(),notes=new TextBox();
        readonly Panel scroll=new Panel();readonly FlowLayoutPanel content=new FlowLayoutPanel();
        readonly PracticeScenarioStudy.ScenarioChart chart=new PracticeScenarioStudy.ScenarioChart();
        readonly HashSet<Keys> held=new HashSet<Keys>();bool syncing,closing;int inspectedFleet=129;
        internal int InspectedFleet{get{return inspectedFleet;}}
        sealed class FleetChoice{internal readonly int Id;readonly int kind,owner;internal FleetChoice(int id,int kind,int owner){Id=id;this.kind=kind;this.owner=owner;}public override string ToString(){return "Fleet "+Id+" / kind "+kind+" / owner "+owner;}}
        internal PracticeScenarioCallerState State{get;private set;}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticeScenarioCallerStudy(string programs,PracticeScenarioCycleState source)
        {
            this.programs=programs;string graphics=Path.Combine(Path.GetDirectoryName(programs),"Assets","Graphics");
            map=File.ReadAllBytes(Path.Combine(graphics,"BSSB205.SCN"));presets=File.ReadAllBytes(Path.Combine(graphics,"WORLDDOM.FLT"));
            State=PracticeScenarioCallerState.FromCycle(source);
            Name="scenarioCallerStudy";Text="Frame caller - controlled original clock";Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;
            ClientSize=new Size(1120,860);MinimumSize=SizeFromClientSize(new Size(920,650));StartPosition=FormStartPosition.CenterParent;KeyPreview=true;BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=50,Padding=new Padding(12,8,8,4),FlowDirection=FlowDirection.RightToLeft};
            foreach(var pair in new[]{new[]{"callerClose","Close"},new[]{"callerNotes","Source observations"},new[]{"callerDetails","Clock / world details"},new[]{"callerTop","Back to controls"}})footer.Controls.Add(Button(pair[0],pair[1]));
            scroll.Name="callerScroll";scroll.Dock=DockStyle.Fill;scroll.AutoScroll=true;content.FlowDirection=FlowDirection.TopDown;content.WrapContents=false;content.AutoSize=true;content.Padding=new Padding(14);scroll.Controls.Add(content);Controls.Add(scroll);Controls.Add(footer);
            content.Controls.Add(Caption("Recovered caller clock around the finite BSSB205 world study.\r\nExplicit 40 ms samples; primary0 / network0 / timing scale0. This is not a live Practice battle.",44));
            var choices=Flow();choices.Controls.Add(Caption("Compared seed",26,96));seed.Name="callerSeed";seed.DropDownStyle=ComboBoxStyle.DropDownList;seed.Width=145;
            foreach(uint n in PracticeScenarioResources.Seeds)seed.Items.Add(n);seed.SelectedIndex=0;for(int n=0;n<seed.Items.Count;n++)if((uint)seed.Items[n]==State.Seed)seed.SelectedIndex=n;
            choices.Controls.Add(seed);choices.Controls.Add(Button("callerLoad","Load selected start"));choices.Controls.Add(Button("callerReset","Reset applied caller"));content.Controls.Add(choices);
            var actions=Flow();foreach(var pair in new[]{new[]{"callerOne","One caller frame (+40 ms)"},new[]{"callerRequests","Advance through requests (64)"},new[]{"callerScatter","Advance through core 66"},new[]{"callerFinish","Finish through core 95"}})actions.Controls.Add(Button(pair[0],pair[1]));content.Controls.Add(actions);
            pending.Name="callerPending";pending.Height=26;content.Controls.Add(pending);
            summary.Name="callerSummary";summary.Height=92;summary.Padding=new Padding(8);summary.BackColor=Color.FromArgb(23,49,65);content.Controls.Add(summary);
            var views=Flow();views.Controls.Add(Caption("Recorded view",26,96));view.Name="callerView";view.DropDownStyle=ComboBoxStyle.DropDownList;view.Width=340;views.Controls.Add(view);views.Controls.Add(Caption("Inspect fleet",26,85));fleet.Name="callerFleet";fleet.DropDownStyle=ComboBoxStyle.DropDownList;fleet.Width=235;views.Controls.Add(fleet);content.Controls.Add(views);
            clocks.Name="callerClocks";clocks.Height=96;clocks.Font=new Font(FontFamily.GenericMonospace,9);content.Controls.Add(clocks);
            chart.Name="callerChart";chart.Height=510;chart.Chosen+=SelectFleet;content.Controls.Add(chart);Configure(details,"callerWorldDetails",320);content.Controls.Add(details);Configure(notes,"callerSourceDetails",270);notes.Text=SourceNotes;content.Controls.Add(notes);
            C<Button>("callerOne").Click+=delegate{Advance(1);};C<Button>("callerRequests").Click+=delegate{Advance(64);};C<Button>("callerScatter").Click+=delegate{Advance(66);};C<Button>("callerFinish").Click+=delegate{Advance(95);};
            C<Button>("callerLoad").Click+=delegate{Load(false);};C<Button>("callerReset").Click+=delegate{Load(true);};C<Button>("callerClose").Click+=delegate{Close();};
            C<Button>("callerTop").Click+=delegate{scroll.AutoScrollPosition=Point.Empty;seed.Focus();};C<Button>("callerNotes").Click+=delegate{Reveal(notes,true);};C<Button>("callerDetails").Click+=delegate{Reveal(details,false);};
            seed.SelectedIndexChanged+=delegate{Pending();};view.SelectedIndexChanged+=delegate{if(!syncing)Inspect();};fleet.SelectedIndexChanged+=delegate{if(!syncing&&fleet.SelectedItem is FleetChoice)SelectFleet(((FleetChoice)fleet.SelectedItem).Id);};Resize+=delegate{Fit();};Sync();Fit();
        }
        static FlowLayoutPanel Flow(){return new FlowLayoutPanel{AutoSize=true,WrapContents=true,Margin=new Padding(0,0,0,5)};}
        static Label Caption(string text,int height,int width=500){return new Label{Text=text,Height=height,Width=width,Margin=new Padding(2,3,2,4)};}
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,AutoSize=true,MinimumSize=new Size(155,32),BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        void Configure(TextBox box,string name,int height){box.Name=name;box.Multiline=true;box.ReadOnly=true;box.WordWrap=true;box.ScrollBars=ScrollBars.Vertical;box.Height=height;box.BackColor=Color.FromArgb(12,30,42);box.ForeColor=ForeColor;}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        void Fit(){if(closing||IsDisposed||Disposing)return;int width=Math.Max(820,scroll.ClientSize.Width-64);content.Width=width+28;foreach(Control c in content.Controls){c.Width=width;var flow=c as FlowLayoutPanel;if(flow!=null)flow.MaximumSize=new Size(width,0);}}
        void Load(bool reset){if(closing||IsDisposed||Disposing)return;State=reset?State.Reset():PracticeScenarioCallerState.FromCycle(PracticeScenarioCycleState.Create(programs,map,presets,(uint)seed.SelectedItem));Sync();}
        void Advance(int target){if(closing||IsDisposed||Disposing||!State.CanAdvance)return;int visit=target==1?State.Current.World.Visit+1:target;if(visit<=State.Current.World.Visit)return;State=State.AdvanceTo(visit);Sync();}
        void Pending(){if(State==null||closing||IsDisposed)return;pending.Text=(uint)seed.SelectedItem==State.Seed?"Controls match the loaded seed. Enter loads once per press; Escape closes.":"Seed change pending. Load applies it; Reset keeps the loaded seed.";}
        void Sync()
        {
            if(closing||IsDisposed||Disposing)return;syncing=true;try{view.Items.Clear();foreach(var record in State.History)view.Items.Add(record);view.SelectedIndex=view.Items.Count-1;}finally{syncing=false;}
            var world=State.Current.World;C<Button>("callerOne").Enabled=C<Button>("callerFinish").Enabled=State.CanAdvance;C<Button>("callerRequests").Enabled=world.Visit<64;C<Button>("callerScatter").Enabled=world.Visit<66;
            summary.Text="APPLIED seed "+State.Seed+" / visit "+world.Visit+" / phase0x"+world.Phase.ToString("X8")+" / cursor "+world.Cursor+" / cycle "+world.Cycles+
                "\r\nGame clock "+world.Clock+" / completed duration "+State.Current.Completed.DeltaMilliseconds+" ms / random state "+world.Random+
                "\r\n"+(State.CanAdvance?"One sample before each world body; duration completes after that body.":"Stopped95/C3F before fourth aligned AI. Reset or load another compared start.")+
                "\r\nHistory viewing does not rewind the applied copy; parent world study stays unchanged.";Pending();Inspect();
        }
        static string Clock(OriginalFrameClock clock){return clock.PreviousMilliseconds+" / "+clock.CurrentMilliseconds+" / "+clock.GameMilliseconds+" / "+clock.DeltaMilliseconds;}
        void Inspect()
        {
            if(syncing||closing||IsDisposed||Disposing||view.SelectedIndex<0)return;var record=State.History[view.SelectedIndex];var world=record.World;
            byte[] fleetPool=world.CopyRegion("Fleets");syncing=true;try{fleet.Items.Clear();int chosen=0;for(int n=0;n<250;n++){int at=n*492,kind=BitConverter.ToInt32(fleetPool,at);if(kind==0)continue;if(n==inspectedFleet)chosen=fleet.Items.Count;fleet.Items.Add(new FleetChoice(n,kind,BitConverter.ToInt16(fleetPool,at+6)));}fleet.SelectedIndex=fleet.Items.Count==0?-1:chosen;if(fleet.SelectedItem is FleetChoice)inspectedFleet=((FleetChoice)fleet.SelectedItem).Id;}finally{syncing=false;}
            clocks.Text="VIEW visit "+world.Visit+"; fields: previous / current / game / delta (ms)\r\n"+
                (record.HasHeader?"Before:    "+Clock(record.Before)+"\r\nBody:      "+Clock(record.Body)+"\r\nCompleted: "+Clock(record.Completed):"Initial:   "+Clock(record.Completed)+"\r\nFirst core already complete; no caller header asserted for visit0.");
            chart.SetCycle(State.WorldState.Startup.Scene,world,fleetPool,world.CopyRegion("Runtime"),inspectedFleet);
            var text=new StringBuilder();text.AppendLine("Recorded visit "+world.Visit+" / applied visit "+State.Current.World.Visit+". Source selection F"+world.SelectedFleet+" U"+world.SelectedUnit+".");
            if(record.HasHeader)text.AppendLine("Input sample "+record.Sample+". Body observes prior duration "+record.Body.DeltaMilliseconds+" ms; source completion derives "+record.Completed.DeltaMilliseconds+" ms afterward.");
            text.AppendLine("Two recovered four-slot batches; cursor "+world.Cursor+" / cycle "+world.Cycles+". Latest moves "+world.MovedFleets+" / AWACS resource updates "+world.ResourceMembers+".");
            if(world.RequestCore!=null)text.AppendLine(world.RequestCore.Describe());if(world.FlightFrame!=null)text.AppendLine(world.FlightFrame.Describe());
            text.AppendLine("Gold fleet"+inspectedFleet+" is a modern inspection marker. The source selection is unchanged. Schematic positions and numeric effects; no original effect sprites or movies.");
            details.Text=text.ToString();details.Select(0,0);
        }
        internal void SelectFleet(int fleet){if(closing||IsDisposed||Disposing||fleet<0||fleet>=250||view.SelectedIndex<0)return;if(BitConverter.ToInt32(State.History[view.SelectedIndex].World.CopyRegion("Fleets"),fleet*492)==0)return;inspectedFleet=fleet;Inspect();}
        void Reveal(TextBox box,bool bottom){if(closing||IsDisposed||Disposing)return;box.Focus();scroll.AutoScrollPosition=new Point(0,bottom?scroll.VerticalScroll.Maximum:box.Top);box.Select(0,0);box.ScrollToCaret();}
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else Load(false);return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message message,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref message,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        protected override void OnFormClosing(FormClosingEventArgs e){closing=true;base.OnFormClosing(e);}
        const string SourceNotes="RECONSTRUCTION: supported397824byteRIP B9A8...6A569 only. Original112byte4109F0mode0 header plus3byte410D04epilogue surrounds the existing362byte/26gate world core. Native2347/independent2352/sealed2353/fresh2354 compare380header records and6912whole world buffers across four96core histories; these are buffer observations, not6912gameplay scenarios.\r\n\r\nORDER: BeginFrame samples once, moves old current to previous, updates game in network mode<=1 and preserves the prior delta. The world body sees that prior delta. CompleteFrame derives current-previous afterward. In this controlled profile body1sees0; the next94bodies see40. The prior duration for the volley now comes from the earlier caller completion, rather than a per-visit write. The existing isolated source clock model retains the zero-duration quirk, but this finite child only admits explicit40ms samples.\r\n\r\nSUPPLIED CONTEXT: first world core is already complete at visit0. Its current clock is seeded into the caller; previous begins0x34560000 and delta0. Primary0,network0 and source timing scale0 are explicit. The original startup writer sets timing scale1000; this cold controlled comparison does not claim normal initialization. End95/C3F before fourth aligned AI. No natural frame pacing, arbitrary sample history, network dispatch, original busy wait, OS input, pixel rendering, movie playback, map25 damage, campaign or full Practice game is established.\r\n\r\nMODERN INSPECTION: an independent reset copy of the parent world study. Buttons, seed/history selectors, gold inspection marker, diagram and scrolling details are modern aids. The original comparison accounts all6407mapped image bytes, including1332caller clock bytes; underlying world write maps and all6912portable buffers match the earlier bounded study.";
    }
}
