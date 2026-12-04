using System;using System.Drawing;using System.IO;using System.Text;using System.Windows.Forms;using System.Collections.Generic;
namespace FleetLab
{
    internal sealed class PracticeScenarioRouteStudy:Form
    {
        readonly PracticeScenarioRouteState initial;internal PracticeScenarioRouteState State{get;private set;}
        readonly NumericUpDown target=new NumericUpDown{Minimum=166,Maximum=223,Value=223,Width=70};
        readonly ComboBox history=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},actor=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        readonly Label status=new Label();readonly TextBox details=new TextBox();readonly Panel canvas=new BufferedCanvas();readonly FlowLayoutPanel controls=new FlowLayoutPanel();
        readonly HashSet<Keys> held=new HashSet<Keys>();bool syncing,closing;int selectedActor;
        sealed class BufferedCanvas:Panel{internal BufferedCanvas(){DoubleBuffered=true;ResizeRedraw=true;}}
        internal int ViewedVisit{get{return history.SelectedItem is int?(int)history.SelectedItem:State.Caller.Current.World.Visit;}}
        internal int InspectedActor{get{return selectedActor;}}
        internal PracticeScenarioRouteStudy(string programs,PracticeScenarioCallerState source)
        {
            initial=PracticeScenarioRouteState.Create(source);State=initial;selectedActor=source.Seed==0?98:source.Seed==143514006?96:100;
            Name="scenarioRouteStudy";Text="Route continuation - copied original rules";Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;ClientSize=new Size(1120,780);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;KeyPreview=true;BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(8)};var close=Button("routeClose","Close");close.Click+=delegate{Close();};footer.Controls.Add(close);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1120,732),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=650,Panel1MinSize=450,Panel2MinSize=380};Controls.Add(split);Controls.Add(footer);
            canvas.Name="routeCanvas";canvas.Dock=DockStyle.Fill;canvas.Paint+=Draw;split.Panel1.Controls.Add(canvas);
            controls.Name="routeControls";controls.Dock=DockStyle.Fill;controls.FlowDirection=FlowDirection.TopDown;controls.WrapContents=false;controls.AutoScroll=true;controls.Padding=new Padding(8);split.Panel2.Controls.Add(controls);
            Add(new Label{Text="Finite scenario205 comparison: cores165-223.\r\nChoose a target; actions change only this child copy.",Height=42});
            var row=new FlowLayoutPanel{Height=38,WrapContents=false};row.Controls.Add(new Label{Text="Target core",Width=85,Height=28,TextAlign=ContentAlignment.MiddleLeft});target.Name="routeTarget";row.Controls.Add(target);Add(row);
            Add(Button("routeOne","One frame (+40 ms)"));Add(Button("routeRun","Run to target core"));Add(Button("routeReset","Reset applied copy to165"));
            Add(new Label{Text="Recorded view (inspection only)",Height=22});history.Name="routeHistory";Add(history);
            Add(new Label{Text="Inspect fleet",Height=22});actor.Name="routeActor";foreach(int n in new[]{96,97,98,99,100,120,122})actor.Items.Add(n);actor.SelectedItem=selectedActor;Add(actor);
            status.Name="routeStatus";status.Height=85;Add(status);
            details.Name="routeDetails";details.Multiline=true;details.ReadOnly=true;details.WordWrap=true;details.ScrollBars=ScrollBars.Vertical;details.Height=290;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);
            C<Button>("routeOne").Click+=delegate{Apply(false);};C<Button>("routeRun").Click+=delegate{Apply(true);};C<Button>("routeReset").Click+=delegate{if(closing)return;State=State.Reset();Sync();};target.ValueChanged+=delegate{Buttons();};
            history.SelectedIndexChanged+=delegate{if(!syncing)Inspect();};actor.SelectedIndexChanged+=delegate{if(!syncing&&actor.SelectedItem is int){selectedActor=(int)actor.SelectedItem;Inspect();}};
            split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape){e.Handled=true;Close();}};Fit();Sync();
        }
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,Height=33,Width=300,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        void Add(Control c){c.Margin=new Padding(2,3,2,4);controls.Controls.Add(c);}
        void Fit(){foreach(Control c in controls.Controls)c.Width=Math.Max(310,controls.ClientSize.Width-40);}
        void Apply(bool toTarget){if(closing||!State.CanAdvance)return;int next=toTarget?(int)target.Value:State.Caller.Current.World.Visit+1;if(next<=State.Caller.Current.World.Visit)return;State=State.AdvanceTo(next);Sync();}
        void Buttons(){if(closing)return;C<Button>("routeOne").Enabled=State.CanAdvance;C<Button>("routeRun").Enabled=State.CanAdvance&&target.Value>State.Caller.Current.World.Visit;}
        void Sync(){syncing=true;try{history.Items.Clear();for(int v=165;v<=State.Caller.Current.World.Visit;v++)history.Items.Add(v);history.SelectedIndex=history.Items.Count-1;}finally{syncing=false;}Buttons();Inspect();}
        void Inspect()
        {
            if(closing)return;var w=State.Caller.History[ViewedVisit].World;int at=selectedActor*492,t=selectedActor*312;byte[] f=w.CopyRegion("Fleets"),r=w.CopyRegion("Runtime"),rows=w.CopyRegion("Rows"),ships=w.CopyRegion("Ships");
            status.Text="Applied "+State.Caller.Current.World.Visit+" / viewed "+ViewedVisit+" / seed "+State.Caller.Seed+"\r\nClock "+w.Clock+" / phase0x"+w.Phase.ToString("X8")+"\r\nCursor "+w.Cursor+" / cycle "+w.Cycles+(State.CanAdvance?"\r\nStops before core224 AI.":"\r\nStopped223; next AI not implemented here.");
            int changed=0;for(int n=0;n<4096;n++)if(rows[selectedActor*4096+n]!=0xcd)changed++;
            var text=new StringBuilder();text.AppendLine("Fleet "+selectedActor+" / kind "+BitConverter.ToInt32(f,at)+" / owner "+BitConverter.ToInt16(f,at+6));
            text.AppendLine("Position "+BitConverter.ToInt16(f,at+12)+","+BitConverter.ToInt16(f,at+14)+" / first point "+BitConverter.ToInt16(f,at+40)+","+BitConverter.ToInt16(f,at+50));
            text.AppendLine("Task "+BitConverter.ToInt32(r,t)+" / goal "+BitConverter.ToInt32(r,t+200)+" / navigation "+BitConverter.ToInt32(r,t+304)+" / collision "+f[at+482]);
            text.AppendLine("Route target "+BitConverter.ToInt32(r,t+296)+","+BitConverter.ToInt32(r,t+300)+" / grid bytes changed from copied CD fill "+changed+"/4096.");
            foreach(int air in new[]{120,122})for(int m=0;m<6;m++){uint p=BitConverter.ToUInt32(f,air*492+16+m*4);if(p==0)continue;int u=checked((int)(p-0x4fc340u)/268);if(u>=0&&u<1500)text.AppendLine("AWACS fleet "+air+" unit "+u+" resource "+BitConverter.ToInt16(ships,u*268+96)+".");}
            text.AppendLine("\r\nGold: inspected fleet. Cyan: retained route target. White: queued waypoints. CD: supplied uninitialized-grid fill; FE: open/unvisited; FF: blocked; 1..127: source search costs.");
            text.AppendLine("\r\nOriginal2486R2/independent2487R2/fresh2489R2; maintained whole pools through223. Fixed40ms/startupMOV1000; source selection F91/U175 retained. This schematic is a modern inspection aid. No movies, natural frame pacing, next AI224, expiry, full Practice or campaign.");details.Text=text.ToString();details.Select(0,0);canvas.Invalidate();
        }
        void Draw(object sender,PaintEventArgs e)
        {
            if(State==null||closing)return;var w=State.Caller.History[ViewedVisit].World;byte[] rows=w.CopyRegion("Rows"),f=w.CopyRegion("Fleets"),r=w.CopyRegion("Runtime");int at=selectedActor*492,t=selectedActor*312;
            var g=e.Graphics;float side=Math.Max(64,Math.Min(canvas.ClientSize.Width-48,canvas.ClientSize.Height-80)),cell=side/64f;var box=new RectangleF(30,40,side,side);
            using(var brush=new SolidBrush(ForeColor))g.DrawString("Fleet "+selectedActor+" copied route grid / world0..639 / viewed core "+ViewedVisit,Font,brush,16,12);
            for(int x=0;x<64;x++)for(int y=0;y<64;y++){int value=rows[selectedActor*4096+x*64+y];Color c=value==255?Color.FromArgb(100,108,112):value==254?Color.FromArgb(20,42,54):value==205?Color.FromArgb(10,28,39):value>0&&value<128?Color.FromArgb(20,75+Math.Max(0,100-value/2),115+Math.Max(0,100-value/2)):Color.FromArgb(33,42,54);using(var b=new SolidBrush(c))g.FillRectangle(b,box.X+x*cell,box.Y+y*cell,cell+.2f,cell+.2f);}
            Func<int,int,PointF> point=delegate(int x,int y){return new PointF(box.X+x/10f*cell,box.Y+y/10f*cell);};PointF pos=point(BitConverter.ToInt16(f,at+12),BitConverter.ToInt16(f,at+14));var previous=pos;
            using(var pen=new Pen(Color.WhiteSmoke,2))for(int n=0;n<5;n++){int x=BitConverter.ToInt16(f,at+40+n*2);if(x==-1)break;var p=point(x,BitConverter.ToInt16(f,at+50+n*2));g.DrawLine(pen,previous,p);g.DrawEllipse(pen,p.X-3,p.Y-3,6,6);previous=p;}
            if(BitConverter.ToInt32(r,t+304)==1){var p=point(BitConverter.ToInt32(r,t+296),BitConverter.ToInt32(r,t+300));using(var pen=new Pen(Color.Cyan,2)){g.DrawLine(pen,p.X-6,p.Y,p.X+6,p.Y);g.DrawLine(pen,p.X,p.Y-6,p.X,p.Y+6);}}
            using(var b=new SolidBrush(Color.Gold))g.FillEllipse(b,pos.X-5,pos.Y-5,10,10);using(var pen=new Pen(Color.LightSlateGray))g.DrawRectangle(pen,box.X,box.Y,box.Width,box.Height);
            using(var b=new SolidBrush(ForeColor))g.DrawString("X increases right; Y increases down. Grid is X-major.\r\nSearch costs are evidence; this is not the original game screen.",Font,b,16,box.Bottom+12);
        }
    }
}
