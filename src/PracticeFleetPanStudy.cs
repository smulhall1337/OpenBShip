using System;using System.Collections.Generic;using System.Drawing;using System.Runtime.InteropServices;using System.Text;using System.Windows.Forms;
namespace FleetLab
{
    internal sealed class PracticeFleetPanStudyModel
    {
        readonly byte[][] pools;readonly byte[] primary,roster;
        internal readonly PracticeFleetSelectionSnapshot Baseline;
        internal readonly PracticeScenarioCallerState Parent;
        internal PracticeFleetPanStudyModel(PracticeFleetSelectionStudyModel owner,PracticeFleetSelectionSnapshot source)
        {
            if(owner==null||source==null)throw new ArgumentNullException("source");
            if(source.Stage!=4||source.Choice==null||source.Mode!=9||source.Popup!=0||source.Opaque!=1||source.ScaleX!=source.DesiredZoom||source.ScaleY!=source.DesiredZoom*2/3||source.CameraX!=(source.Fleet==91?205:185)||source.CameraY!=(source.Fleet==91?65:495))throw new InvalidOperationException("Choose a compared stocked weapon and reach its zoom target first.");
            Baseline=source;Parent=owner.Parent;pools=source.CopyPools();primary=source.Copy("PaintedPrimary");roster=source.Copy("Roster");
        }
        internal PracticeFleetPanStep Apply(int goal,int pixel,int mask)
        {return PracticeFleetPanStep.Apply(primary,roster,Baseline.Fleet,Baseline.Width,Baseline.Weapon,goal,pixel,mask,Baseline.ReleaseIndex);}
        internal byte[] Copy(string name){return FleetSelectionPools.Copy(pools,name);}
    }
    internal sealed class PracticeFleetPanStudy:Form
    {
        readonly PracticeFleetPanStudyModel model;readonly FlowLayoutPanel actions=new FlowLayoutPanel();readonly Label status=new Label();readonly TextBox details=new TextBox();readonly PanCanvas canvas=new PanCanvas();readonly HashSet<Keys> held=new HashSet<Keys>();bool closing;
        internal PracticeFleetPanStep State{get;private set;}
        internal int LoadedGoal{get;private set;}internal int LoadedPixel{get;private set;}internal int LoadedMask{get;private set;}
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
        internal PracticeFleetPanStudy(PracticeFleetPanStudyModel source)
        {
            if(source==null)throw new ArgumentNullException("source");model=source;Name="fleetPanStudy";Text="Edge pan and camera - copied original rules";Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;KeyPreview=true;ClientSize=new Size(1080,780);MinimumSize=SizeFromClientSize(new Size(1000,700));BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;StartPosition=FormStartPosition.CenterParent;
            status.Name="fleetPanStatus";status.Dock=DockStyle.Top;status.Height=126;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};var close=Button("fleetPanClose","Close study");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);var notes=Button("fleetPanDetailsJump","Source details");notes.Width=150;notes.Click+=delegate{if(closing)return;actions.ScrollControlIntoView(details);details.Focus();details.Select(0,0);details.ScrollToCaret();int overflow=details.Bottom-actions.ClientSize.Height+actions.Padding.Bottom;if(overflow>0)actions.AutoScrollPosition=new Point(0,-actions.AutoScrollPosition.Y+overflow);};footer.Controls.Add(notes);var top=Button("fleetPanActionsJump","Actions");top.Width=110;top.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("fleetPanReset").Focus();};footer.Controls.Add(top);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1080,606),FixedPanel=FixedPanel.Panel2,SplitterDistance=706,SplitterWidth=7,Panel1MinSize=430,Panel2MinSize=340};Controls.Add(split);Controls.Add(status);Controls.Add(footer);canvas.Name="fleetPanCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);actions.Name="fleetPanControls";actions.Dock=DockStyle.Fill;actions.AutoScroll=true;actions.WrapContents=false;actions.FlowDirection=FlowDirection.TopDown;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label{Text="Separate supplied case. Button commands and keyboard dispatch are excluded.",Height=40});var step=Button("fleetPanApply","Apply supplied pan + camera");step.Height=42;step.Click+=delegate{Apply();};Add(step);var reset=Button("fleetPanReset","Reset loaded case");reset.Click+=delegate{ResetStudy();};Add(reset);
            Choice("fleetPanGoal","Supplied goal before pan",new[]{"Selected fleet centre","0, 0","640, 640","0, 640","640, 0"},0);
            var labels=new string[14];for(int n=0;n<14;n++){int[] p=PracticeFleetPanStep.Pixel(n);labels[n]=n+": source pixel "+p[0]+", "+p[1];}Choice("fleetPanPixel","Supplied source pointer",labels,4);
            Choice("fleetPanMask","Supplied mask (no button commands)",new[]{"0: no buttons","1: left bit","2: right bit blocks edge rules","3: both bits block edge rules"},0);var load=Button("fleetPanLoad","Load selected case");load.Click+=delegate{LoadSelected();};Add(load);
            Add(new Label{Text="Selectors apply with Load. Each case begins from the copied selected-fleet camera. Reset restores loaded choices.",Height=57});
            details.Name="fleetPanDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=350;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Height=20});split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();LoadSelected();
        }
        static Button Button(string name,string text){var b=new Button{Name=name,Text=text,Height=33,Width=310,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;}
        void Add(Control c){c.Width=310;c.Margin=new Padding(0,0,0,6);actions.Controls.Add(c);}void Choice(string name,string label,string[] values,int index){Add(new Label{Text=label,Height=22});var c=new ComboBox{Name=name,DropDownStyle=ComboBoxStyle.DropDownList};c.Items.AddRange(values);c.SelectedIndex=index;Add(c);}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}void Fit(){if(closing||IsDisposed||Disposing)return;foreach(Control c in actions.Controls)c.Width=Math.Max(300,actions.ClientSize.Width-30);}
        internal void LoadSelected(){if(closing||IsDisposed||Disposing)return;LoadedGoal=C<ComboBox>("fleetPanGoal").SelectedIndex;LoadedPixel=C<ComboBox>("fleetPanPixel").SelectedIndex;LoadedMask=C<ComboBox>("fleetPanMask").SelectedIndex;State=null;Sync();actions.AutoScrollPosition=Point.Empty;C<Button>("fleetPanApply").Focus();}
        internal void ResetStudy(){if(closing||IsDisposed||Disposing)return;C<ComboBox>("fleetPanGoal").SelectedIndex=LoadedGoal;C<ComboBox>("fleetPanPixel").SelectedIndex=LoadedPixel;C<ComboBox>("fleetPanMask").SelectedIndex=LoadedMask;State=null;Sync();actions.AutoScrollPosition=Point.Empty;C<Button>("fleetPanApply").Focus();}
        internal void Apply(){if(closing||IsDisposed||Disposing||State!=null)return;State=model.Apply(LoadedGoal,LoadedPixel,LoadedMask);Sync();}
        void Sync()
        {
            if(closing||IsDisposed||Disposing)return;var b=model.Baseline;int[] goal=PracticeFleetPanStep.Goal(LoadedGoal,b.Fleet),pixel=PracticeFleetPanStep.Pixel(LoadedPixel);C<Button>("fleetPanApply").Enabled=State==null;
            status.Text="Separate edge-pan copy | Fleet "+b.Fleet+" / Unit "+b.Unit+" / weapon "+b.Weapon+" | settled scales "+b.ScaleX+" / "+b.ScaleY+
                "\r\nLoaded goal "+goal[0]+","+goal[1]+" | pointer "+pixel[0]+","+pixel[1]+" | supplied mask "+LoadedMask+
                (State==null?"\r\nWaiting: camera starts at "+b.CameraX+","+b.CameraY:"\r\nAfter tail: goal "+State.GoalX+","+State.GoalY+" | after explicit camera call: "+State.CameraX+","+State.CameraY+" | source step "+State.Step+
                "\r\nPick "+State.Pick.Code+" / retained index "+State.Pick.Index+" | world "+State.Pick.WorldX+","+State.Pick.WorldY)+
                "\r\nWorld / ammunition / parent stay held. Enter: apply once. Escape: close.";
            var text=new StringBuilder();text.AppendLine("Original tail410F4E..411118 updates goals and previous mask. The separate camera408C30 call then copies the goals in this mode9/desired9,15,27 scope.");text.AppendLine("\r\nSource step is2 when desired>=27, otherwise10. RightX>630 adds both goals; leftX<10 subtracts both; topY<10 AND X<466 addsX/subtractsY; bottomY>470 subtractsX/addsY. Each admitted branch clamps both goals0..640 before the next branch. Corner order matters.");text.AppendLine("\r\nMask bit2 blocks the edge rules. The explicit camera call still copies the supplied goal, so a boundary goal can differ from the starting camera even when edge movement is blocked. These supplied masks do not execute left/right button commands.");text.AppendLine("\r\nThe original cached-keyboard4224F0 call lies between tail and camera. Keyboard dispatch, button commands, world rendering and a natural complete frame are explicitly outside this study. The original picker runs before input at410EA5. The picker here queries the resulting camera as a diagnostic; it does not establish the original complete-frame order. Calls have no established time unit. No shot, movie or sound is played.");text.AppendLine("\r\nDiagram, colours and markers are modern inspection aids in world-coordinate space, not the original rendered scene. Cyan is selected-fleet centre; gold is supplied goal; green is camera after the explicit call; magenta is the middle-plane source pick when in0..640. Controls remain in screen space in the source.");text.AppendLine("\r\nLoad restarts an independent supplied case. Apply is finite; Reset restores loaded choices. Pending selectors do not change the applied case. Parent source selection, zoom, input history and world512 remain unchanged.");
            if(State!=null)text.AppendLine("\r\nThree source planes: near "+State.Pick.NearX+","+State.Pick.NearY+"; middle "+State.Pick.WorldX+","+State.Pick.WorldY+"; far "+State.Pick.FarX+","+State.Pick.FarY+". A non-roster result retains the supplied previous roster index.");details.Text=text.ToString();details.Select(0,0);canvas.Set(model.Baseline,goal,State);
        }
        internal bool StudyKey(Keys key,bool down){if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;if(!down){held.Remove(key);return true;}if(held.Add(key)){if(key==Keys.Escape)Close();else Apply();}return true;}
        internal void SynchronizeHeldKeys(bool enter,bool escape){if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);if(!closing)SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}
        sealed class PanCanvas:Control
        {
            PracticeFleetSelectionSnapshot baseline;int[] goal;PracticeFleetPanStep step;internal PanCanvas(){DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(8,18,27);}internal void Set(PracticeFleetSelectionSnapshot b,int[] g,PracticeFleetPanStep s){baseline=b;goal=(int[])g.Clone();step=s;Invalidate();}
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(baseline==null)return;var g=e.Graphics;g.DrawString("Modern world-coordinate diagram (not original scene)",Font,Brushes.WhiteSmoke,12,12);float size=Math.Max(100,Math.Min(Width-78,Height-190)),left=45,top=42,scale=size/640;
                for(int n=0;n<=4;n++){float p=n*160*scale;g.DrawLine(Pens.DarkSlateGray,left+p,top,left+p,top+size);g.DrawLine(Pens.DarkSlateGray,left,top+p,left+size,top+p);g.DrawString((n*160).ToString(),Font,Brushes.LightSteelBlue,left+p-8,top+size+5);g.DrawString((n*160).ToString(),Font,Brushes.LightSteelBlue,8,top+p-6);}g.DrawRectangle(Pens.SlateGray,left,top,size,size);
                Action<int,int,Brush> dot=delegate(int x,int y,Brush brush){float xx=left+x*scale,yy=top+y*scale;g.FillEllipse(brush,xx-5,yy-5,10,10);};g.DrawEllipse(Pens.Cyan,left+baseline.CameraX*scale-8,top+baseline.CameraY*scale-8,16,16);g.DrawRectangle(Pens.Gold,left+goal[0]*scale-6,top+goal[1]*scale-6,12,12);
                if(step!=null){dot(step.CameraX,step.CameraY,Brushes.Lime);if(step.Pick.WorldX>=0&&step.Pick.WorldX<=640&&step.Pick.WorldY>=0&&step.Pick.WorldY<=640){float x=left+step.Pick.WorldX*scale,y=top+step.Pick.WorldY*scale;g.DrawLine(Pens.Magenta,x-7,y,x+7,y);g.DrawLine(Pens.Magenta,x,y-7,x,y+7);}}
                g.DrawString("Cyan: selected centre\nGold: supplied goal\nGreen: camera after explicit call\nMagenta: middle-plane source pick",Font,Brushes.LightSteelBlue,12,top+size+32);
            }
        }
    }
}
