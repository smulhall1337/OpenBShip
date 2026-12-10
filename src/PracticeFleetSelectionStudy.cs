using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;using System.Text;using System.Windows.Forms;

namespace FleetLab
{
    internal sealed class PracticeFleetSelectionStudy:Form
    {
        readonly PracticeFleetSelectionStudyModel model;
        readonly Label status=new Label();readonly TextBox details=new TextBox();
        readonly FlowLayoutPanel actions=new FlowLayoutPanel();readonly SelectionCanvas canvas=new SelectionCanvas();
        readonly HashSet<Keys> held=new HashSet<Keys>();
        bool closing;int loadedWidth=640,loadedCounter,loadedTarget=92;
        internal PracticeFleetSelectionSnapshot State{get;private set;}
        internal PracticeRosterHit LastProbe{get;private set;}
        internal int ProbeX{get;private set;}
        internal int ProbeY{get;private set;}
        short retainedIndex;
        [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);

        internal PracticeFleetSelectionStudy(PracticeFleetSelectionStudyModel source)
        {
            if(source==null)throw new ArgumentNullException("source");model=source;
            Name="fleetSelectionStudy";Text="Fleet selection - recovered member, camera and menu changes";
            Font=SystemFonts.MessageBoxFont;AutoScaleMode=AutoScaleMode.Dpi;KeyPreview=true;
            ClientSize=new Size(1180,800);MinimumSize=SizeFromClientSize(new Size(1000,700));StartPosition=FormStartPosition.CenterParent;
            BackColor=Color.FromArgb(10,24,34);ForeColor=Color.WhiteSmoke;
            status.Name="fleetSelectionStatus";status.Dock=DockStyle.Top;status.Height=104;status.Padding=new Padding(12,8,8,4);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,Padding=new Padding(8),FlowDirection=FlowDirection.RightToLeft};
            var close=Button("fleetSelectionClose","Close study");close.Width=120;close.Click+=delegate{Close();};footer.Controls.Add(close);
            var notes=Button("fleetSelectionDetailsJump","State / source details");notes.Width=175;notes.Click+=delegate{if(closing)return;actions.AutoScrollPosition=new Point(0,actions.VerticalScroll.Maximum);details.Focus();details.Select(0,0);details.ScrollToCaret();};footer.Controls.Add(notes);
            var top=Button("fleetSelectionActionsJump","Actions");top.Width=110;top.Click+=delegate{if(closing)return;actions.AutoScrollPosition=Point.Empty;C<Button>("fleetSelectionReset").Focus();};footer.Controls.Add(top);
            var probeJump=Button("fleetSelectionProbeJump","Pick query");probeJump.Width=110;
            probeJump.Click+=delegate{if(closing)return;actions.ScrollControlIntoView(C<Control>("fleetSelectionProbeBox"));};footer.Controls.Add(probeJump);
            var zoomJump=Button("fleetSelectionScaleJump","Zoom study");zoomJump.Width=110;zoomJump.Click+=delegate{if(closing)return;actions.ScrollControlIntoView(C<Control>("fleetSelectionScaleBox"));};footer.Controls.Add(zoomJump);
            var keyJump=Button("fleetSelectionKeyJump","Key histories");keyJump.Width=120;keyJump.Click+=delegate{if(closing)return;actions.ScrollControlIntoView(C<Control>("fleetSelectionKeyOpen"));};footer.Controls.Add(keyJump);
            var scaleKeys=Button("fleetSelectionScaleKeysOpen","Scale keys...");scaleKeys.Width=120;scaleKeys.Click+=delegate{if(closing||State==null||State.Stage!=4||State.ScaleX!=State.DesiredZoom)return;using(var child=new PracticeScaleCommandStudy(model.CreateScaleCommandStudy(State)))child.ShowDialog(this);};footer.Controls.Add(scaleKeys);
            var split=new SplitContainer{Dock=DockStyle.Fill,Size=new Size(1180,648),FixedPanel=FixedPanel.Panel2,SplitterWidth=7,SplitterDistance=785,Panel1MinSize=480,Panel2MinSize=365};
            Controls.Add(split);Controls.Add(status);Controls.Add(footer);canvas.Name="fleetSelectionCanvas";canvas.Dock=DockStyle.Fill;split.Panel1.Controls.Add(canvas);canvas.PickPixel=ProbeAt;
            actions.Name="fleetSelectionControls";actions.Dock=DockStyle.Fill;actions.FlowDirection=FlowDirection.TopDown;actions.WrapContents=false;actions.AutoScroll=true;actions.Padding=new Padding(8);split.Panel2.Controls.Add(actions);
            Add(new Label{Text="Separate copied sequence. The canvas inspects picks; use the compared actions below.",Height=40});
            var next=Button("fleetSelectionNext","Apply first compared press + release");next.Height=42;next.Click+=delegate{Advance();};Add(next);
            Choice("fleetSelectionWeapon","Stocked weapon (after ship controls)",new[]{"15: Medium Guns","23: Medium Missile"},0);
            var choose=Button("fleetSelectionChooseWeapon","Select stocked weapon (compared press)");choose.Height=42;choose.Click+=delegate{ChooseStockedWeapon();};Add(choose);
            var reset=Button("fleetSelectionReset","Reset loaded copy");reset.Click+=delegate{ResetStudy();};Add(reset);
            Choice("fleetSelectionTarget","Compared target fleet",new[]{"Fleet 91 / Unit 175 (5 segments)","Fleet 92 / Unit 179 (2 segments)"},1);
            Choice("fleetSelectionWidth","Supplied source width",new[]{"640 pixels","420 pixels"},0);
            Choice("fleetSelectionCounter","Supplied presentation counter",new[]{"0: normal icons visible","4: selected icon blinks off"},0);
            var load=Button("fleetSelectionLoad","Load selected copy");load.Click+=delegate{LoadSelected();};Add(load);
            Add(new Label{Text="Choices apply with Load, which restarts this copy. Reset restores the loaded choices.",Height=40});
            Choice("fleetSelectionView","Inspection view",new[]{"Roster and menu crop","Enlarged command panel","Full source surface"},0);
            var pattern=new CheckBox{Name="fleetSelectionPattern",Text="Show compared pattern background",Height=28};Add(pattern);
            var zoom=new GroupBox{Name="fleetSelectionScaleBox",Text="Source zoom calls (copied option)",Height=209,Width=325,ForeColor=ForeColor};
            var option=new ComboBox{Name="fleetSelectionScaleOption",DropDownStyle=ComboBoxStyle.DropDownList,Left=10,Top=25,Width=290};option.Items.AddRange(new[]{"0: converge within one call","1: one 6 / 4 step per call"});option.SelectedIndex=1;zoom.Controls.Add(option);
            var one=Button("fleetSelectionScaleOnce","One source zoom call");one.SetBounds(10,60,290,31);one.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;one.Click+=delegate{ApplyScaleCall();};zoom.Controls.Add(one);
            var reach=Button("fleetSelectionScaleReach","Reach target + stable call");reach.SetBounds(10,98,290,31);reach.Anchor=one.Anchor;reach.Click+=delegate{ReachScaleTarget();};zoom.Controls.Add(reach);
            zoom.Controls.Add(new Label{Name="fleetSelectionScaleInfo",Text="After stocked selection. Changing option restarts only the copied scale comparison. Calls have no established time unit.",Left=10,Top=139,Width=290,Height=61,Anchor=one.Anchor});Add(zoom);
            option.SelectedIndexChanged+=delegate{if(closing||State==null||State.Stage!=4)return;State=model.ResetScale(State);Sync();};
            var pan=Button("fleetSelectionPanOpen","Edge pan / camera (separate copy)...");pan.Height=42;pan.Click+=delegate{if(closing||State==null||State.Stage!=4||State.ScaleX!=State.DesiredZoom)return;using(var child=new PracticeFleetPanStudy(model.CreatePanStudy(State)))child.ShowDialog(this);};Add(pan);
            var keys=Button("fleetSelectionKeyOpen","Keyboard histories (separate copy)...");keys.Height=42;keys.Click+=delegate{if(closing||State==null||State.Stage!=4||State.ScaleX!=State.DesiredZoom)return;using(var child=new PracticeKeyHistoryStudy(model.CreateKeyHistoryStudy(State)))child.ShowDialog(this);};Add(keys);
            var probes=new GroupBox{Name="fleetSelectionProbeBox",Text="Source pick query (no order)",Height=258,Width=325,ForeColor=ForeColor};
            probes.Controls.Add(new Label{Text="Source pixel X / Y",Left=10,Top=22,Width=285,Height=20});
            probes.Controls.Add(new NumericUpDown{Name="fleetSelectionProbeX",Left=10,Top=45,Width=140,Minimum=-2,Maximum=641,Value=300});
            probes.Controls.Add(new NumericUpDown{Name="fleetSelectionProbeY",Left=160,Top=45,Width=140,Minimum=-2,Maximum=481,Value=480});
            var query=Button("fleetSelectionProbe","Inspect entered pixel");query.SetBounds(10,78,290,31);query.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;
            query.Click+=delegate{ProbeAt((int)C<NumericUpDown>("fleetSelectionProbeX").Value,(int)C<NumericUpDown>("fleetSelectionProbeY").Value);};probes.Controls.Add(query);
            var menuProbe=Button("fleetSelectionProbeMenu","Probe first available menu row");menuProbe.SetBounds(10,115,290,31);menuProbe.Anchor=query.Anchor;
            menuProbe.Click+=delegate{if(State==null||State.Stage==0||closing)return;byte[] p=State.Copy("PaintedPrimary");for(int n=0;n<73;n++){int at=n*16,flags=p[at+4];if((flags&1)==0||(flags&16)!=0)continue;ProbeAt(BitConverter.ToInt16(p,at+6)+BitConverter.ToInt16(p,at+10)/2,BitConverter.ToInt16(p,at+8)+p[at+12]/2);break;}};probes.Controls.Add(menuProbe);
            probes.Controls.Add(new Label{Name="fleetSelectionProbeResult",Left=10,Top=153,Width=300,Height=95,Anchor=query.Anchor});Add(probes);
            details.Name="fleetSelectionDetails";details.Multiline=true;details.ReadOnly=true;details.ScrollBars=ScrollBars.Vertical;details.Height=365;details.BackColor=Color.FromArgb(12,30,42);details.ForeColor=ForeColor;Add(details);Add(new Panel{Height=22});
            C<ComboBox>("fleetSelectionView").SelectedIndexChanged+=delegate{SyncCanvas();};pattern.CheckedChanged+=delegate{SyncCanvas();};
            split.Panel2.Resize+=delegate{Fit();};FormClosing+=delegate{closing=true;held.Clear();};Deactivate+=delegate{held.Clear();};Fit();LoadSelected();
        }
        static Button Button(string name,string text)
        {
            var b=new Button{Name=name,Text=text,Height=33,Width=325,BackColor=Color.FromArgb(28,57,75),ForeColor=Color.WhiteSmoke,UseVisualStyleBackColor=false};
            b.EnabledChanged+=delegate{b.BackColor=b.Enabled?Color.FromArgb(28,57,75):Color.FromArgb(230,235,239);};return b;
        }
        void Add(Control control){control.Width=325;control.Margin=new Padding(0,0,0,6);actions.Controls.Add(control);}
        T C<T>(string name)where T:Control{return(T)Controls.Find(name,true)[0];}
        void Choice(string name,string label,string[] values,int selected)
        {Add(new Label{Text=label,Height=22});var c=new ComboBox{Name=name,DropDownStyle=ComboBoxStyle.DropDownList,Height=27};c.Items.AddRange(values);c.SelectedIndex=selected;Add(c);}
        void Fit(){if(closing||IsDisposed||Disposing)return;foreach(Control c in actions.Controls)c.Width=Math.Max(300,actions.ClientSize.Width-30);}
        internal void LoadSelected()
        {
            if(closing||IsDisposed||Disposing)return;
            loadedWidth=C<ComboBox>("fleetSelectionWidth").SelectedIndex==0?640:420;
            loadedCounter=C<ComboBox>("fleetSelectionCounter").SelectedIndex==0?0:4;
            loadedTarget=C<ComboBox>("fleetSelectionTarget").SelectedIndex==0?91:92;
            State=model.Create(loadedWidth,loadedCounter,loadedTarget);Sync();actions.AutoScrollPosition=Point.Empty;C<Button>("fleetSelectionNext").Focus();
        }
        internal void Advance()
        {if(closing||IsDisposed||Disposing||State==null||!State.CanAdvance)return;State=model.Advance(State);Sync();}
        internal void ChooseStockedWeapon()
        {
            if(closing||IsDisposed||Disposing||State==null||State.Stage!=3)return;
            int[] weapons=State.Fleet==91?new[]{15,16,18,22}:new[]{15,23};
            int index=C<ComboBox>("fleetSelectionWeapon").SelectedIndex;
            if(index<0||index>=weapons.Length)return;
            State=model.ChooseWeapon(State,weapons[index]);Sync();
        }
        internal void ApplyScaleCall()
        {
            if(closing||IsDisposed||Disposing||State==null||State.Stage!=4)return;
            short retained=retainedIndex;State=model.ApplyScaleCall(State,C<ComboBox>("fleetSelectionScaleOption").SelectedIndex);Sync();retainedIndex=retained;
        }
        internal void ReachScaleTarget()
        {
            if(closing||IsDisposed||Disposing||State==null||State.Stage!=4)return;
            int count=0;while(State.ScaleX!=State.DesiredZoom&&count<24){ApplyScaleCall();count++;}ApplyScaleCall();
        }
        internal void ResetStudy()
        {
            if(closing||IsDisposed||Disposing||State==null)return;
            C<ComboBox>("fleetSelectionWidth").SelectedIndex=loadedWidth==640?0:1;
            C<ComboBox>("fleetSelectionCounter").SelectedIndex=loadedCounter==0?0:1;
            C<ComboBox>("fleetSelectionTarget").SelectedIndex=loadedTarget==91?0:1;
            State=model.Create(loadedWidth,loadedCounter,loadedTarget);Sync();actions.AutoScrollPosition=Point.Empty;C<Button>("fleetSelectionNext").Focus();
        }
        void SyncCanvas()
        {
            if(closing||IsDisposed||Disposing||State==null)return;
            canvas.Set(model.Display(State,C<CheckBox>("fleetSelectionPattern").Checked),model.Palette,C<ComboBox>("fleetSelectionView").SelectedIndex,LastProbe,ProbeX,ProbeY);
        }
        internal void ProbeAt(int x,int y)
        {
            if(closing||IsDisposed||Disposing||State==null||State.Stage==0)return;
            var result=model.Probe(State,x,y,retainedIndex);LastProbe=result;ProbeX=x;ProbeY=y;retainedIndex=result.Index;
            C<NumericUpDown>("fleetSelectionProbeX").Value=x;C<NumericUpDown>("fleetSelectionProbeY").Value=y;
            C<Label>("fleetSelectionProbeResult").Text="Pixel "+x+","+y+" -> hit "+result.Code+" / roster index "+result.Index+
                "\r\nNear "+result.NearX+","+result.NearY+" | Middle "+result.WorldX+","+result.WorldY+
                "\r\nFar "+result.FarX+","+result.FarY+"\r\nQuery only; source selection/hover stay held.";SyncCanvas();
        }
        void Sync()
        {
            if(closing||IsDisposed||Disposing||State==null)return;var s=State;LastProbe=null;retainedIndex=s.ReleaseIndex;
            var weaponBox=C<ComboBox>("fleetSelectionWeapon");int target=s.Stage==0?s.Target:s.Fleet;
            string[] options=target==91?new[]{"15: Medium Guns","16: Large Guns","18: Ultra Large Guns","22: Cruise Missile"}:new[]{"15: Medium Guns","23: Medium Missile"};
            if(weaponBox.Items.Count!=options.Length){weaponBox.Items.Clear();weaponBox.Items.AddRange(options);weaponBox.SelectedIndex=0;}
            weaponBox.Enabled=s.Stage==3;C<Button>("fleetSelectionChooseWeapon").Enabled=s.Stage==3;
            foreach(string name in new[]{"fleetSelectionProbeX","fleetSelectionProbeY","fleetSelectionProbe","fleetSelectionProbeMenu"})C<Control>(name).Enabled=s.Stage>0;
            C<Control>("fleetSelectionProbeBox").Enabled=true;
            C<Button>("fleetSelectionProbeMenu").Enabled=s.Stage>0&&s.Stage<4;C<Label>("fleetSelectionProbeResult").Text=s.Stage==0?"Apply the first compared press to enable picking.":"No query in this endpoint. Gold cross = modern inspection cue. A miss retains the last roster index.";
            foreach(string name in new[]{"fleetSelectionScaleOption","fleetSelectionScaleOnce","fleetSelectionScaleReach"})C<Control>(name).Enabled=s.Stage==4;
            C<Button>("fleetSelectionPanOpen").Enabled=s.Stage==4&&s.ScaleX==s.DesiredZoom;
            C<Button>("fleetSelectionKeyOpen").Enabled=s.Stage==4&&s.ScaleX==s.DesiredZoom;
            C<Button>("fleetSelectionScaleKeysOpen").Enabled=s.Stage==4&&s.ScaleX==s.DesiredZoom;
            var next=C<Button>("fleetSelectionNext");next.Enabled=s.CanAdvance;
            next.Text=s.Stage==0?"Apply first compared press + release":s.Stage==1?"Apply same-fleet press + release":s.Stage==2?"Open ship weapon controls (compared press)":"Three compared presses complete";
            status.Text="Separate fleet copy | target "+s.Target+" | "+(s.Stage==0?"waiting for first press":s.Stage==1?"first press: weapon menu":s.Stage==2?"second press: fleet orders":s.Stage==3?"Fire Weapons: ship controls":"stocked weapon selected; popup closed")+
                "\r\nSelected Fleet "+s.Fleet+" / Unit "+s.Unit+" | mode "+s.Mode+" | weapon "+s.Weapon+" | control WORD "+s.Opaque+" | popup "+s.Popup+" | camera "+s.CameraX+","+s.CameraY+
                "\r\nDesired zoom "+s.DesiredZoom+" | current scales "+s.ScaleX+" / "+s.ScaleY+" | source calls "+s.ScaleCalls+" | supplied counter "+s.Counter+" | width "+s.Width+
                "\r\nEnter: first three actions. Weapon / zoom use their buttons. Escape: close. World clock stays fixed.";
            var b=new StringBuilder();b.AppendLine("Loaded: target Fleet "+loadedTarget+", width "+loadedWidth+", counter "+loadedCounter+". Selectors remain pending until Load.");
            if(s.Selection!=null)b.AppendLine("\r\nStored active member slot "+s.Selection.MemberSlot+" -> Unit "+s.Unit+", kind "+s.Selection.UnitKind+", "+s.Selection.Segments+" segments. Selected weapon "+s.Weapon+".");
            b.AppendLine("\r\nFirst press selects the stored active member, centres camera/goal at fleet origin +5 and opens popup1 in mode9. The same-fleet second press keeps popup1 open, changes mode/shadow to1 and desired zoom to147.");
            b.AppendLine("\r\nThe third action presses Fire Weapons in the painted fleet-orders menu. It opens this ship's weapon controls in mode1 with control WORD1; popup, selection, camera, ammunition and desired147 stay held. This opens a menu; it does not launch a shot.\r\n\r\nThese actions compare press/held/release endpoints. Canvas clicks query source pixels; they do not dispatch arbitrary roster or menu orders. Only targets91/92 and the shown copied contexts are established.");
            b.AppendLine("\r\nAfter ship controls, Select stocked weapon applies the actual compared row centre for this ship. The source refresh occurs once in mode9 before the selected-weapon DWORD changes. Popup closes, control WORD stays1, and desired zoom becomes27/15/9 depending on weapon. Current scales stay147/98 until explicit zoom calls. Stock is not spent; no projectile launches. The closed subset retains font cursor/cache and draws only the eligible radar sprite after the roster.");
            b.AppendLine("\r\nDrawing: recovered roster, then command panel. The blank background, crop and enlargement are modern inspection aids. Pattern view reproduces the supplied numeric comparison background. Before the first press this view shows the roster only.");
            b.AppendLine("Source hover remains Fleet60. Its latch is already set, so these draws request no new playback. At counter4, the newly selected fleet's normal icon blinks off while its active flag stays1.");
            b.AppendLine("\r\nDisplay draws preserve the compared press records. Picking uses the painted close rectangle. Its changes do not feed the first/second press comparison. The third action consumes the painted second endpoint. This is an endpoint inspection sequence, not a complete live source frame.");
            b.AppendLine("\r\nOriginal comparisons:8 first-press and8 same-fleet second-press contexts,16 after-selection roster/panel cases and16 shared-surface drawing subsets. Fresh sealed source/data replays reproduce independent/C# outputs. Eight Fire Weapons transitions and24 after-selection/drawing/picker contexts add59,066 numeric queries. Counts describe controlled comparisons, not completed battles.");
            b.AppendLine("\r\nZoom study follows actual stocked selection and closed drawing. Supplied option0 converges within one source call; option1 moves6/4 per call. Reach target adds one stable call. Changing option resets only copied scales147/98, call count and query. These are source function visits, not milliseconds or natural frames. Roster/control pixels remain screen-positioned; world rendering is absent. A source query reports all three planes at the current scales. Query clears after a call while its retained roster index is preserved.");
            b.AppendLine("\r\nParent world/history stay at512. Source clock854826 and diagnostic RNG0xBADC0FFE remain supplied. Explicit zoom calls apply the recovered scale routine and update picking; no natural frame cadence is established. World rendering, effects, zoom UI, call420170, device calls, natural input/frame cadence and full Practice remain incomplete.");
            b.AppendLine("\r\nAfter choosing, hidden close control83 can remain pickable although no panel is drawn. Popup0 uses bit8 command eligibility. The menu-row probe is unavailable at this closed endpoint.\r\nPick query compares source menu/close/roster priority and all three height planes after selection. Hit -4 identifies a roster entry, -2 an admitted world cell and -1 a rejection. Other hits are command indices. A miss retains the last roster index. Gold cross and source-pixel controls are modern inspection aids; probing changes no source pools, selection, clock, hover or orders.");
            b.AppendLine("At source pixel300,480, compare mode9/desired27 with mode1/desired147. The latter rejects cells outside the selected fleet's local10x10 area. The projection still uses current147/98 and a320,240 centre even at source width420.");
            details.Text=b.ToString();details.Select(0,0);SyncCanvas();
        }
        internal bool StudyKey(Keys key,bool down)
        {
            if(key!=Keys.Enter&&key!=Keys.Escape)return false;if(closing||IsDisposed||Disposing)return true;
            if(!down){held.Remove(key);return true;}if(held.Add(key)){if(key==Keys.Escape)Close();else Advance();}return true;
        }
        internal void SynchronizeHeldKeys(bool enter,bool escape)
        {if(closing||IsDisposed||Disposing)return;if(enter)held.Add(Keys.Enter);else held.Remove(Keys.Enter);if(escape)held.Add(Keys.Escape);else held.Remove(Keys.Escape);}
        protected override bool ProcessCmdKey(ref Message m,Keys key){if(StudyKey(key&Keys.KeyCode,true))return true;return base.ProcessCmdKey(ref m,key);}
        protected override void OnKeyUp(KeyEventArgs e){if(StudyKey(e.KeyCode,false))e.Handled=true;base.OnKeyUp(e);}
        protected override void OnActivated(EventArgs e){base.OnActivated(e);if(!closing)SynchronizeHeldKeys((GetAsyncKeyState((int)Keys.Enter)&0x8000)!=0,(GetAsyncKeyState((int)Keys.Escape)&0x8000)!=0);}

        sealed class SelectionCanvas:Control
        {
            Bitmap image;PracticeFleetSelectionSnapshot state;int view;PracticeRosterHit probe;int probeX,probeY;
            Rectangle sourceLast;RectangleF destinationLast;internal Action<int,int> PickPixel;
            internal SelectionCanvas(){DoubleBuffered=true;ResizeRedraw=true;BackColor=Color.FromArgb(8,18,27);}
            internal void Set(PracticeFleetSelectionSnapshot next,Color[] palette,int selectedView,PracticeRosterHit query,int px,int py)
            {
                if(IsDisposed)return;var bitmap=new IndexedImage{Width=next.Width,Height=480,Pixels=next.Pixels,Palette=palette}.Bitmap();var old=image;image=bitmap;if(old!=null)old.Dispose();state=next;view=selectedView;probe=query;probeX=px;probeY=py;Invalidate();
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);if(image==null||state==null)return;var g=e.Graphics;Rectangle source;
                string title;
                if(view==1&&state.Panel!=null&&state.Popup!=0)
                {
                    var layout=state.Layout;source=Rectangle.Intersect(new Rectangle(layout.X-8,layout.Y-4,layout.Width+27,layout.Height+18),new Rectangle(0,0,state.Width,480));title="Enlarged recovered command panel (pick query)";
                }
                else if(view==2){source=new Rectangle(0,0,state.Width,480);title="Full supplied surface (pick query)";}
                else{source=new Rectangle(0,240,state.Width,240);title=state.Stage==0?"Prepared roster; apply first compared press":state.Popup==0?"Recovered roster; command popup closed":"Recovered roster, then recovered command panel";}
                g.DrawString(title,Font,Brushes.WhiteSmoke,12,12);float scale=Math.Min((Width-28f)/source.Width,(Height-90f)/source.Height);scale=Math.Max(.2f,Math.Min(view==1?3:2,scale));
                var dest=new RectangleF(14,42,source.Width*scale,source.Height*scale);g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;g.DrawImage(image,dest,source,GraphicsUnit.Pixel);g.DrawRectangle(Pens.SlateGray,dest.X,dest.Y,dest.Width,dest.Height);sourceLast=source;destinationLast=dest;
                if(probe!=null&&source.Contains(probeX,probeY)){float px=dest.X+(probeX-source.X)*scale,py=dest.Y+(probeY-source.Y)*scale;g.DrawLine(Pens.Gold,px-6,py,px+6,py);g.DrawLine(Pens.Gold,px,py-6,px,py+6);}
                g.DrawString("Click to inspect a source pick. Gold cross, background and scaling are inspection aids.",Font,Brushes.LightSteelBlue,12,Height-30);
            }
            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);if(e.Button!=MouseButtons.Left||state==null||state.Stage==0||PickPixel==null||!destinationLast.Contains(e.Location))return;
                int x=sourceLast.X+(int)((e.X-destinationLast.X)*sourceLast.Width/destinationLast.Width);
                int y=sourceLast.Y+(int)((e.Y-destinationLast.Y)*sourceLast.Height/destinationLast.Height);
                PickPixel(Math.Min(sourceLast.Right-1,x),Math.Min(sourceLast.Bottom-1,y));
            }
            protected override void Dispose(bool disposing){if(disposing&&image!=null){image.Dispose();image=null;}base.Dispose(disposing);}
        }
    }
}
