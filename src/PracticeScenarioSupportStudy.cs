using System;using System.IO;using System.Text;using System.Drawing;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Windows.Forms;
namespace FleetLab
{
    internal sealed class PracticeScenarioSupportStudy:Form
    {
        readonly string programs;readonly ComboBox seed=new ComboBox(),history=new ComboBox(),actor=new ComboBox();
        readonly NumericUpDown target=new NumericUpDown{Minimum=224,Maximum=365,Value=224};
        readonly Label status=new Label(),pending=new Label();readonly TextBox details=new TextBox();readonly FlowLayoutPanel controls=new FlowLayoutPanel();readonly WorldMap canvas=new WorldMap();
        readonly HashSet<Keys> held=new HashSet<Keys>();readonly Dictionary<int,string> producers=new Dictionary<int,string>();bool syncing,closing;int selectedActor=145;
        internal PracticeScenarioSupportState State{get;private set;}
        internal int ViewedVisit{get{return history.SelectedItem is int?(int)history.SelectedItem:State.Caller.Current.World.Visit;}}
        internal int InspectedActor{get{return selectedActor;}}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticeScenarioSupportStudy(string programs):this(programs,null){}
        internal PracticeScenarioSupportStudy(string programs,PracticeScenarioCallerState source)
        {
            this.programs=programs;State=source==null?PracticeScenarioSupportState.Load(programs,0):PracticeScenarioSupportState.Create(source);
            Name="scenarioSupportStudy";Text="Helicopter support and first expiry - copied original rules";Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;ClientSize=new Size(1120,780);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;KeyPreview=true;BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="supportStatus";status.Dock=DockStyle.Top;status.Height=82;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("supportClose","Close");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var inspect=Button("supportDetailsJump","Fleet / event details");inspect.Width=170;inspect.Click+=delegate{if(closing)return;details.Focus();controls.AutoScrollPosition=new Point(0,controls.VerticalScroll.Maximum);details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(inspect);
            var top=Button("supportActionsJump","Actions");top.Width=120;top.Click+=delegate{if(closing)return;controls.AutoScrollPosition=Point.Empty;seed.Focus();};footer.Controls.Add(top);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1120,650),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=700,Panel1MinSize=460,Panel2MinSize=380};Controls.Add(split);Controls.Add(status);Controls.Add(footer);
            canvas.Name="supportCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);canvas.Chosen+=delegate(int id){SelectActor(id);};
            controls.Name="supportControls";controls.Dock=DockStyle.Fill;controls.FlowDirection=FlowDirection.TopDown;controls.WrapContents=false;controls.AutoScroll=true;controls.Padding=new Padding(8);split.Panel2.Controls.Add(controls);
            Add(new Label{Text="Pinned BSSB205 / supplied 40 ms frames.\r\nThis separate copy stops at core365.",Height=38});
            seed.Name="supportSeed";seed.DropDownStyle=ComboBoxStyle.DropDownList;foreach(uint value in PracticeScenarioResources.Seeds)seed.Items.Add(value);seed.SelectedItem=State.Caller.Seed;Add(seed);
            Add(Button("supportLoad","Load selected start at223"));pending.Name="supportPending";pending.Height=36;Add(pending);
            var row=new FlowLayoutPanel{Height=34,WrapContents=false};row.Controls.Add(new Label{Text="Target core",Width=86,Height=28,TextAlign=ContentAlignment.MiddleLeft});target.Name="supportTarget";target.Width=90;row.Controls.Add(target);Add(row);
            Add(Button("supportOne","One frame (+40 ms)"));Add(Button("supportNext","Next comparison boundary"));Add(Button("supportRun","Run to target core"));Add(Button("supportReset","Reset applied copy to223"));Add(Button("supportExpiry","Prepare expiry: seed143514006 / core363"));
            Add(new Label{Text="Recorded view (inspection only)",Height=22});history.Name="supportHistory";history.DropDownStyle=ComboBoxStyle.DropDownList;Add(history);
            Add(new Label{Text="Inspect fleet (gold marker)",Height=22});actor.Name="supportActor";actor.DropDownStyle=ComboBoxStyle.DropDownList;foreach(int id in new[]{145,149,153,96,97,98,99,100,120,122,80,87,88})actor.Items.Add(id);actor.SelectedItem=selectedActor;Add(actor);
            details.Name="supportDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=330;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Name="supportScrollEnd",Height=24,TabStop=false});
            C<Button>("supportLoad").Click+=delegate{LoadSelected();};C<Button>("supportOne").Click+=delegate{Advance(State.Caller.Current.World.Visit+1);};C<Button>("supportNext").Click+=delegate{Advance(State.NextBoundary);};C<Button>("supportRun").Click+=delegate{Advance((int)target.Value);};C<Button>("supportReset").Click+=delegate{if(closing)return;State=State.Reset();producers.Clear();Sync();};
            C<Button>("supportExpiry").Click+=delegate{if(closing)return;seed.SelectedItem=143514006u;LoadSelected();Advance(363);};
            history.SelectedIndexChanged+=delegate{if(!syncing)Inspect();};actor.SelectedIndexChanged+=delegate{if(!syncing&&actor.SelectedItem is int){selectedActor=(int)actor.SelectedItem;Inspect();}};seed.SelectedIndexChanged+=delegate{Pending();};target.ValueChanged+=delegate{Buttons();};split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();Sync();
        }
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,Height=33,Width=320,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}void Add(Control c){c.Margin=new Padding(2,3,2,4);controls.Controls.Add(c);}void Fit(){foreach(Control c in controls.Controls)c.Width=Math.Max(310,controls.ClientSize.Width-40);}
        void SelectActor(int id){if(closing)return;if(!actor.Items.Contains(id))actor.Items.Add(id);actor.SelectedItem=id;}
        void LoadSelected(){if(closing||!(seed.SelectedItem is uint))return;State=PracticeScenarioSupportState.Load(programs,(uint)seed.SelectedItem);producers.Clear();Sync();}
        void Advance(int visit){if(closing||!State.CanAdvance||visit<=State.Caller.Current.World.Visit||visit>365)return;UseWaitCursor=true;try{State=State.AdvanceTo(visit);Sync();}finally{UseWaitCursor=false;}}
        void Pending(){if(closing||State==null)return;pending.Text=seed.SelectedItem is uint&&(uint)seed.SelectedItem!=State.Caller.Seed?"Seed change pending: Load selected start.\r\nReset keeps the applied seed.":"Loaded seed "+State.Caller.Seed+". Enter loads; Escape closes. No live timer.";}
        void Buttons(){if(closing||State==null)return;C<Button>("supportOne").Enabled=State.CanAdvance;C<Button>("supportNext").Enabled=State.CanAdvance;C<Button>("supportRun").Enabled=State.CanAdvance&&target.Value>State.Caller.Current.World.Visit;}
        void Sync(){syncing=true;try{history.Items.Clear();for(int v=223;v<=State.Caller.Current.World.Visit;v++)history.Items.Add(v);history.SelectedIndex=history.Items.Count-1;}finally{syncing=false;}Pending();Buttons();Inspect();}
        string Producer(int visit)
        {
            if(visit!=224&&visit!=256&&visit!=288&&visit!=320&&visit!=352)return "";string text;if(producers.TryGetValue(visit,out text))return text;
            var prior=State.Caller.History[visit-1].World;var startup=State.Caller.WorldState.Startup;var p=visit==224?PracticeScenarioOwnerEngine.Eighth(startup,prior):visit==256?PracticeScenarioOwnerEngine.Ninth(startup,prior):visit==288?PracticeScenarioOwnerEngine.Tenth(startup,prior):visit==320?PracticeScenarioOwnerEngine.Eleventh(startup,prior):PracticeScenarioOwnerEngine.Twelfth(startup,prior);
            byte[] before=prior.CopyRegion("PrimaryOrders");int rows=0,cells=0;var b=new StringBuilder();for(int u=0;u<1500;u++){bool changed=false;for(int n=0;n<52;n++)if(before[u*52+n]!=p.Orders[u*52+n]){changed=true;break;}if(!changed)continue;int count=PracticeScenarioRequestCore.Cells(p.Orders,u);if(count<=0)continue;rows++;cells+=count;b.AppendLine("  U"+u+": "+count+" cells / selected weapon "+BitConverter.ToInt32(p.Ships,u*268+84));}
            text="\r\nAI producer before consumption: "+rows+" changed nonempty request rows / "+cells+" cells.\r\n"+b+"Producer RNG "+p.Random+". This is a recomputed immutable inspector copy; the plotted state is after the whole frame.\r\n";producers.Add(visit,text);return text;
        }
        void Inspect()
        {
            if(closing||State==null)return;var w=State.Caller.History[ViewedVisit].World;byte[] f=w.CopyRegion("Fleets"),s=w.CopyRegion("Ships"),r=w.CopyRegion("Runtime"),timed=w.CopyRegion("Timed");int at=selectedActor*492,t=selectedActor*312;var b=new StringBuilder();
            status.Text="Applied core "+State.Caller.Current.World.Visit+" / viewed "+ViewedVisit+" / seed "+State.Caller.Seed+" / clock "+w.Clock+"\r\nPhase 0x"+w.Phase.ToString("X8")+" / cursor "+w.Cursor+" / cycle "+w.Cycles+" / RNG "+w.Random+"\r\n"+("Viewed core: moved "+w.MovedFleets+" fleets / new objects "+w.FlightFrame.Created+" / expired "+w.FlightFrame.Expired+" / effects "+w.FlightFrame.Effects+" / rejected rows "+w.FlightFrame.Rejected+(State.CanAdvance?" / manual40ms":" / stopped365"));
            b.AppendLine("Fleet "+selectedActor+" / "+PracticeScenarioStudy.Kind(I(f,at))+" / raw kind "+I(f,at)+" / owner "+W(f,at+6));b.AppendLine("Position "+W(f,at+12)+","+W(f,at+14)+" / state "+I(f,at+472)+" / mode "+I(f,at+476)+" / collision "+f[at+482]);b.AppendLine("Task "+I(r,t)+" / goal "+I(r,t+200)+" / navigation "+I(r,t+304)+" / target fleet "+I(r,t+308));
            for(int n=0;n<5;n++){int x=W(f,at+40+n*2);if(x==-1)break;b.AppendLine("Point "+(n+1)+": "+x+","+W(f,at+50+n*2));}
            for(int m=0;m<6;m++){uint ptr=BitConverter.ToUInt32(f,at+16+m*4);if(ptr==0)continue;long off=(long)ptr-0x4fc340;if(off<0||off>=s.Length||off%268!=0)throw new InvalidDataException("Support inspector member reference.");int u=(int)off;b.AppendLine("U"+u/268+" / type "+I(s,u)+" / parent "+W(s,u+12)+" / resource WORD96 "+W(s,u+96)+" / preparation "+I(r,t+212+m*4));}
            if(w.FlightFrame!=null){b.AppendLine();b.Append(w.FlightFrame.Describe());b.AppendLine("Consumer: "+w.FlightFrame.Consumed+" rows consumed / "+w.FlightFrame.Rejected+" rejected.");}b.Append(Producer(ViewedVisit));
            for(int n=0;n<80;n++)if(I(timed,n*268)!=0){var p=new PracticeMemberProjectile(timed,n);b.AppendLine("Projectile "+p.Slot+": U"+p.SourceUnit+" -> F"+p.TargetFleet+" / "+p.X+","+p.Y+" / deadline "+p.Deadline);}
            if(State.Caller.Seed==143514006&&ViewedVisit>=363)b.AppendLine("\r\nExpiry example: core363 holds slot0;364 at exact deadline827906 retires it with NonshipCell, one effect and one impact RNG draw. The zero quotient returns the whole projectile pass; remaining objects resume365. No ship damage is established by this event.");
            b.AppendLine("\r\nBoundaries:224 helicopter activation;238/239 flight/resource use;256/288/320/352 AI;359 avoidance;seed0 repeat launch362;seed143514006 expiry364/resume365. Other seeds need not show an expiry here.");b.AppendLine("\r\nWhole-pool comparison: four original histories through365, sealed2538/fresh2539 and maintained2564/fresh2566. World X right/Y down; local grid rows X/columns Y. Gold is modern inspection; original selection remains F91/U175. Supplied timing scale1000 and 40ms endpoint are diagnostic inputs. This schematic has no original effect artwork, movies, wall-clock pacing, general AI, complete Practice or campaign.");details.Text=b.ToString();details.Select(0,0);canvas.Set(State.Caller.WorldState.Startup.Scene,w,f,r,selectedActor);
        }
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else LoadSelected();return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        sealed class WorldMap:Panel
        {
            Scenario scene;PracticeScenarioCycleRecord record;byte[] fleets;int inspected;RectangleF box;internal event Action<int> Chosen;
            internal WorldMap(){DoubleBuffered=true;ResizeRedraw=true;}
            internal void Set(Scenario scene,PracticeScenarioCycleRecord record,byte[] fleets,byte[] runtime,int inspected){this.scene=scene;this.record=record;this.fleets=fleets;this.inspected=inspected;Invalidate();}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(scene==null||record==null)return;var g=e.Graphics;float side=Math.Max(64,Math.Min(Width-48,Height-100));box=new RectangleF(24,36,side,side);float scale=side/640f;Func<int,int,PointF> p=delegate(int x,int y){return new PointF(box.X+x*scale,box.Y+y*scale);};
                for(int x=0;x<64;x++)for(int y=0;y<64;y++){int k=scene.At(x,y).Kind;using(var brush=new SolidBrush(k==2?Color.FromArgb(74,65,46):k==8?Color.FromArgb(24,70,77):k==5?Color.FromArgb(40,74,56):Color.FromArgb(13,38,54)))g.FillRectangle(brush,box.X+x*side/64,box.Y+y*side/64,side/64+.4f,side/64+.4f);}
                using(var pen=new Pen(Color.FromArgb(65,90,105)))for(int n=0;n<=8;n++){float d=side*n/8;g.DrawLine(pen,box.X+d,box.Y,box.X+d,box.Bottom);g.DrawLine(pen,box.X,box.Y+d,box.Right,box.Y+d);}
                for(int id=0;id<250;id++){int at=id*492;if(I(fleets,at)==0)continue;var pos=p(W(fleets,at+12),W(fleets,at+14));using(var brush=new SolidBrush(id==inspected?Color.Gold:W(fleets,at+6)==1?Color.Orange:W(fleets,at+6)==0?Color.DeepSkyBlue:Color.LightGray))g.FillEllipse(brush,pos.X-3,pos.Y-3,6,6);}
                int a=inspected*492;var previous=p(W(fleets,a+12),W(fleets,a+14));using(var pen=new Pen(Color.Cyan,2))for(int n=0;n<5;n++){int x=W(fleets,a+40+n*2);if(x==-1)break;var q=p(x,W(fleets,a+50+n*2));g.DrawLine(pen,previous,q);g.DrawEllipse(pen,q.X-3,q.Y-3,6,6);g.DrawString((n+1).ToString(),Font,Brushes.Cyan,q.X+4,q.Y);previous=q;}
                var marker=p(W(fleets,a+12),W(fleets,a+14));using(var pen=new Pen(Color.Gold,2))g.DrawEllipse(pen,marker.X-7,marker.Y-7,14,14);g.DrawString("F"+inspected,Font,Brushes.Gold,marker.X+8,marker.Y-14);
                byte[] timed=record.CopyRegion("Timed");for(int n=0;n<80;n++)if(I(timed,n*268)!=0){var shot=new PracticeMemberProjectile(timed,n);var pos=p(shot.X,shot.Y);g.FillRectangle(Brushes.WhiteSmoke,pos.X-2,pos.Y-2,4,4);}
                g.DrawString("World X right / Y down / core "+record.Visit,Font,Brushes.WhiteSmoke,12,10);g.DrawString("Gold: inspected fleet. Cyan: queued points. White squares: timed objects.\r\nBlue: owner0 / orange: owner1 / gray: neutral. Click a fleet to inspect.\r\nSchematic positions; no original effect artwork or cinematic.",Font,Brushes.WhiteSmoke,12,box.Bottom+10);
            }
            protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button!=MouseButtons.Left||fleets==null||!box.Contains(e.Location))return;int chosen=-1;float best=100;for(int id=0;id<250;id++){int at=id*492;if(I(fleets,at)==0)continue;float x=box.X+W(fleets,at+12)*box.Width/640-e.X,y=box.Y+W(fleets,at+14)*box.Height/640-e.Y,d=x*x+y*y;if(d<best){best=d;chosen=id;}}if(chosen>=0&&Chosen!=null)Chosen(chosen);}
        }
    }
}
