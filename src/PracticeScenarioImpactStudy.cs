using System;using System.IO;using System.Text;using System.Drawing;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Windows.Forms;
namespace FleetLab
{
    internal sealed class PracticeScenarioImpactStudy:Form
    {
        readonly string programs;readonly ComboBox seed=new ComboBox(),history=new ComboBox(),actor=new ComboBox();
        readonly NumericUpDown target=new NumericUpDown{Minimum=401,Maximum=480,Value=416};
        readonly Label status=new Label(),pending=new Label();readonly TextBox details=new TextBox();readonly FlowLayoutPanel controls=new FlowLayoutPanel();readonly WorldMap canvas=new WorldMap();
        readonly HashSet<Keys> held=new HashSet<Keys>();readonly Dictionary<int,string> producers=new Dictionary<int,string>();bool syncing,closing;int selectedActor=60;
        internal PracticeScenarioLaterImpactState State{get;private set;}
        internal int ViewedVisit{get{return history.SelectedItem is int?(int)history.SelectedItem:State.Caller.Current.World.Visit;}}
        internal int InspectedActor{get{return selectedActor;}}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticeScenarioImpactStudy(string programs):this(programs,null){}
        internal PracticeScenarioImpactStudy(string programs,PracticeScenarioCallerState source)
        {
            this.programs=programs;State=source==null?PracticeScenarioLaterImpactState.Load(programs,0):PracticeScenarioLaterImpactState.Create(source);
            Name="scenarioImpactStudy";Text="Installation hit and later volleys - copied original rules";Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;ClientSize=new Size(1120,780);MinimumSize=SizeFromClientSize(new Size(980,690));StartPosition=FormStartPosition.CenterParent;KeyPreview=true;BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="impactStatus";status.Dock=DockStyle.Top;status.Height=82;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("impactClose","Close");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var inspect=Button("impactDetailsJump","Fleet / event details");inspect.Width=170;inspect.Click+=delegate{if(closing)return;details.Focus();controls.AutoScrollPosition=new Point(0,controls.VerticalScroll.Maximum);details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(inspect);
            var top=Button("impactActionsJump","Actions");top.Width=120;top.Click+=delegate{if(closing)return;controls.AutoScrollPosition=Point.Empty;seed.Focus();};footer.Controls.Add(top);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1120,650),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=700,Panel1MinSize=460,Panel2MinSize=380};Controls.Add(split);Controls.Add(status);Controls.Add(footer);
            canvas.Name="impactCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);
            controls.Name="impactControls";controls.Dock=DockStyle.Fill;controls.FlowDirection=FlowDirection.TopDown;controls.WrapContents=false;controls.AutoScroll=true;controls.Padding=new Padding(8);split.Panel2.Controls.Add(controls);
            Add(new Label{Text="Pinned BSSB205 / supplied 40 ms frames.\r\nThis separate copy runs core400 to480.",Height=38});
            foreach(var combo in new[]{seed,history,actor}){combo.ForeColor=SystemColors.WindowText;combo.BackColor=SystemColors.Window;}
            seed.Name="impactSeed";seed.DropDownStyle=ComboBoxStyle.DropDownList;foreach(uint value in PracticeScenarioResources.Seeds)seed.Items.Add(value);seed.SelectedItem=State.Caller.Seed;Add(seed);
            Add(Button("impactLoad","Load selected start at400"));pending.Name="impactPending";pending.Height=36;Add(pending);
            var row=new FlowLayoutPanel{Height=34,WrapContents=false};row.Controls.Add(new Label{Text="Target core",Width=86,Height=28,TextAlign=ContentAlignment.MiddleLeft});target.Name="impactTarget";target.Width=90;row.Controls.Add(target);Add(row);
            Add(Button("impactOne","One frame (+40 ms)"));Add(Button("impactNext","Next comparison boundary"));Add(Button("impactRun","Run to target core"));Add(Button("impactReset","Reset applied copy to400"));Add(Button("impactExpiry","Prepare expiry: seed143514006 / core454"));
            Add(new Label{Text="Recorded view (inspection only)",Height=22});history.Name="impactHistory";history.DropDownStyle=ComboBoxStyle.DropDownList;Add(history);
            Add(new Label{Text="Inspect fleet grid",Height=22});actor.Name="impactActor";actor.DropDownStyle=ComboBoxStyle.DropDownList;foreach(int id in new[]{60,80,126,127,128,129,130,131,132,145,149,153,96,97,98,99,100})actor.Items.Add(id);actor.SelectedItem=selectedActor;Add(actor);
            details.Name="impactDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=330;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Name="impactScrollEnd",Height=24,TabStop=false});
            C<Button>("impactLoad").Click+=delegate{LoadSelected();};C<Button>("impactOne").Click+=delegate{Advance(State.Caller.Current.World.Visit+1);};C<Button>("impactNext").Click+=delegate{Advance(State.NextBoundary);};C<Button>("impactRun").Click+=delegate{Advance((int)target.Value);};C<Button>("impactReset").Click+=delegate{if(closing)return;State=State.Reset();producers.Clear();Sync();};
            C<Button>("impactExpiry").Click+=delegate{if(closing)return;seed.SelectedItem=143514006u;LoadSelected();Advance(454);};
            history.SelectedIndexChanged+=delegate{if(!syncing)Inspect();};actor.SelectedIndexChanged+=delegate{if(!syncing&&actor.SelectedItem is int){selectedActor=(int)actor.SelectedItem;Inspect();}};seed.SelectedIndexChanged+=delegate{Pending();};target.ValueChanged+=delegate{Buttons();};split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();Sync();
        }
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,Height=33,Width=320,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}void Add(Control c){c.Margin=new Padding(2,3,2,4);controls.Controls.Add(c);}void Fit(){foreach(Control c in controls.Controls)c.Width=Math.Max(310,controls.ClientSize.Width-40);}
        void SelectActor(int id){if(closing)return;if(!actor.Items.Contains(id))actor.Items.Add(id);actor.SelectedItem=id;}
        void LoadSelected(){if(closing||!(seed.SelectedItem is uint))return;State=PracticeScenarioLaterImpactState.Load(programs,(uint)seed.SelectedItem);producers.Clear();Sync();}
        void Advance(int visit){if(closing||!State.CanAdvance||visit<=State.Caller.Current.World.Visit||visit>480)return;UseWaitCursor=true;try{State=State.AdvanceTo(visit);Sync();}finally{UseWaitCursor=false;}}
        void Pending(){if(closing||State==null)return;pending.Text=seed.SelectedItem is uint&&(uint)seed.SelectedItem!=State.Caller.Seed?"Seed change pending: Load selected start.\r\nReset keeps the applied seed.":"Loaded seed "+State.Caller.Seed+". Enter loads; Escape closes. No live timer.";}
        void Buttons(){if(closing||State==null)return;C<Button>("impactOne").Enabled=State.CanAdvance;C<Button>("impactNext").Enabled=State.CanAdvance;C<Button>("impactRun").Enabled=State.CanAdvance&&target.Value>State.Caller.Current.World.Visit;}
        void Sync(){syncing=true;try{history.Items.Clear();for(int v=400;v<=State.Caller.Current.World.Visit;v++)history.Items.Add(v);history.SelectedIndex=history.Items.Count-1;}finally{syncing=false;}Pending();Buttons();Inspect();}
        string Producer(int visit)
        {
            if(visit!=416&&visit!=448&&visit!=480)return "";string text;if(producers.TryGetValue(visit,out text))return text;
            var prior=State.Caller.History[visit-1].World;var startup=State.Caller.WorldState.Startup;var p=visit==416?PracticeScenarioOwnerEngine.Fourteenth(startup,prior):visit==448?PracticeScenarioOwnerEngine.Fifteenth(startup,prior):PracticeScenarioOwnerEngine.Sixteenth(startup,prior);
            byte[] before=prior.CopyRegion("PrimaryOrders");int rows=0,cells=0;var b=new StringBuilder();for(int u=0;u<1500;u++){bool changed=false;for(int n=0;n<52;n++)if(before[u*52+n]!=p.Orders[u*52+n]){changed=true;break;}if(!changed)continue;int count=PracticeScenarioRequestCore.Cells(p.Orders,u);if(count<=0)continue;rows++;cells+=count;b.AppendLine("  U"+u+": "+count+" cells / selected weapon "+BitConverter.ToInt32(p.Ships,u*268+84));}
            text="\r\nAI producer before consumption: "+rows+" changed nonempty request rows / "+cells+" cells.\r\n"+b+"Producer RNG "+p.Random+". This is a recomputed immutable inspector copy; the plotted state is after the whole frame.\r\n";producers.Add(visit,text);return text;
        }
        void Inspect()
        {
            if(closing||State==null)return;var w=State.Caller.History[ViewedVisit].World;byte[] f=w.CopyRegion("Fleets"),s=w.CopyRegion("Ships"),r=w.CopyRegion("Runtime"),timed=w.CopyRegion("Timed");int at=selectedActor*492,t=selectedActor*312;var b=new StringBuilder();
            status.Text="Applied core "+State.Caller.Current.World.Visit+" / viewed "+ViewedVisit+" / seed "+State.Caller.Seed+" / clock "+w.Clock+"\r\nPhase 0x"+w.Phase.ToString("X8")+" / cursor "+w.Cursor+" / cycle "+w.Cycles+" / RNG "+w.Random+"\r\n"+("Viewed core: moved "+w.MovedFleets+" fleets / new objects "+w.FlightFrame.Created+" / expired "+w.FlightFrame.Expired+" / effects "+w.FlightFrame.Effects+" / rejected rows "+w.FlightFrame.Rejected+(State.CanAdvance?" / manual40ms":" / stopped480"));
            b.AppendLine("Fleet "+selectedActor+" / "+PracticeScenarioStudy.Kind(I(f,at))+" / raw kind "+I(f,at)+" / owner "+W(f,at+6));b.AppendLine("Position "+W(f,at+12)+","+W(f,at+14)+" / state "+I(f,at+472)+" / mode "+I(f,at+476)+" / collision "+f[at+482]);b.AppendLine("Task "+I(r,t)+" / goal "+I(r,t+200)+" / navigation "+I(r,t+304)+" / target fleet "+I(r,t+308));
            for(int n=0;n<5;n++){int x=W(f,at+40+n*2);if(x==-1)break;b.AppendLine("Point "+(n+1)+": "+x+","+W(f,at+50+n*2));}
            for(int m=0;m<6;m++){uint ptr=BitConverter.ToUInt32(f,at+16+m*4);if(ptr==0)continue;long off=(long)ptr-0x4fc340;if(off<0||off>=s.Length||off%268!=0)throw new InvalidDataException("Impact inspector member reference.");int u=(int)off;b.AppendLine("U"+u/268+" / type "+I(s,u)+" / parent "+W(s,u+12)+" / HP "+W(s,u+16)+"/"+W(s,u+14)+" / resource WORD96 "+W(s,u+96)+" / preparation "+I(r,t+212+m*4));}
            if(w.FlightFrame!=null){b.AppendLine();b.Append(w.FlightFrame.Describe());b.AppendLine("Consumer: "+w.FlightFrame.Consumed+" rows consumed / "+w.FlightFrame.Rejected+" rejected.");}b.Append(Producer(ViewedVisit));
            for(int n=0;n<80;n++)if(I(timed,n*268)!=0){var p=new PracticeMemberProjectile(timed,n);b.AppendLine("Projectile "+p.Slot+": U"+p.SourceUnit+" -> F"+p.TargetFleet+" / "+p.X+","+p.Y+" / deadline "+p.Deadline);}
            int score=I(w.CopyRegion("Participants"),16)-I(State.Caller.History[400].World.CopyRegion("Participants"),16);
            b.AppendLine("\r\nPlayer0 source score change since400: "+score+". The initial raw score field is diagnostic fill; participant kinds and names remain separate.");
            b.AppendLine("\r\nCompared hit: seed143514006/core454 holds the object;455 at clock831546 is29ms past deadline831517. Unit144 type25 loses one equipment entry and HP2->1; local cell1,5 changes2->8; player0 score changes-150. No explosion effect or destruction is established.");
            b.AppendLine("\r\nBoundaries:416/448/480 AI decisions;454/455/456 map hit;462/463 seed0 repeat launch. Four controlled481-record histories. Manual40ms samples and preloaded400 are diagnostic inputs. Original source selection remains F91/U175. No original effect artwork, cinematic, natural pacing, general AI, full Practice or campaign.");
            details.Text=b.ToString();details.Select(0,0);canvas.Set(w,f,s,selectedActor,score);
        }
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(!held.Add(key))return true;if(key==Keys.Escape)Close();else LoadSelected();return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        sealed class WorldMap:Panel
        {
            PracticeScenarioCycleRecord record;
            byte[] fleets,ships;
            int inspected,scoreDelta;
            internal WorldMap(){DoubleBuffered=true;ResizeRedraw=true;}
            internal void Set(PracticeScenarioCycleRecord record,byte[] fleets,byte[] ships,int inspected,int scoreDelta)
            {
                this.record=record;this.fleets=fleets;this.ships=ships;
                this.inspected=inspected;this.scoreDelta=scoreDelta;Invalidate();
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(record==null||fleets==null||ships==null)return;
                Graphics g=e.Graphics;
                float side=Math.Max(100,Math.Min(Width-64,Height-158)),cell=side/10;
                var grid=new RectangleF(38,48,side,side);
                int at=inspected*492;
                g.DrawString("Fleet "+inspected+" / local grid / recorded core "+record.Visit,Font,Brushes.WhiteSmoke,12,10);

                using(var lines=new Pen(Color.FromArgb(75,99,112)))
                using(var outline=new Pen(Color.Gold,3))
                using(var center=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
                    for(int n=0;n<10;n++){
                        g.DrawString(n.ToString(),Font,Brushes.LightSteelBlue,grid.X+n*cell+cell*.35f,grid.Y-18);
                        g.DrawString(n.ToString(),Font,Brushes.LightSteelBlue,grid.X-22,grid.Y+n*cell+cell*.3f);
                    }
                    for(int x=0;x<10;x++)for(int y=0;y<10;y++){
                        int code=I(fleets,at+64+(x*10+y)*4);
                        var box=new RectangleF(grid.X+y*cell,grid.Y+x*cell,cell,cell);
                        Color color=code==8?Color.FromArgb(143,73,55):code>=2&&code<=7?Color.FromArgb(42,105,139):Color.FromArgb(23,46,62);
                        using(var brush=new SolidBrush(color))g.FillRectangle(brush,box);
                        g.DrawRectangle(lines,box.X,box.Y,box.Width,box.Height);
                        if(code!=0)g.DrawString(code.ToString(),Font,Brushes.WhiteSmoke,box,center);
                        // A fixed modern inspection marker; it never claims to
                        // track a moving unit or reproduce an original cursor.
                        if(inspected==60&&x==1&&y==5)g.DrawRectangle(outline,box.X+2,box.Y+2,box.Width-4,box.Height-4);
                    }
                }
                string text="Rows = local X. Raw cell codes:2 occupied /8 cleared.\r\nGold: fixed examined cell X1,Y5 in Fleet60.";
                if(inspected==60)text+="\r\nInstallation U144 HP "+W(ships,144*268+16)+"/"+W(ships,144*268+14)+"; player0 score change since400: "+scoreDelta+".";
                text+="\r\nSchematic inspection; no original explosion artwork or turn movie.";
                g.DrawString(text,Font,Brushes.WhiteSmoke,12,grid.Bottom+14);
            }
        }

    }
}
