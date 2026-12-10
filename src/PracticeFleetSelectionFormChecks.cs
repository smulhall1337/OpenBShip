using System;using System.IO;using System.Drawing;using System.Threading;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeFleetSelectionFormChecks
    {
        static void Need(bool value,string name){if(!value)throw new InvalidDataException(name);}
        static T C<T>(Form form,string name)where T:Control{return(T)form.Controls.Find(name,true)[0];}
        static void Click(Form form,string name){C<Button>(form,name).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            PracticeFleetSelectionStudyModel model=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return model;};
            StockedChoiceChecks(check,assets,owner);
            ScaleStudyChecks(check,assets,owner);
            PracticeFleetPanFormChecks.Run(check,assets,owner);
            PracticeKeyHistoryFormChecks.Run(check,assets,owner);
            PracticeScaleCommandFormChecks.Run(check,assets,owner);
            check("Fleet selection form applies two compared presses andreset restoresloaded ratherthan pending choices",delegate
            {
                using(var f=new PracticeFleetSelectionStudy(load()))
                {
                    f.Show(owner);Application.DoEvents();Need(f.State.Stage==0&&f.State.Target==92&&f.State.Fleet==91&&f.State.Popup==0,"Prepared defaults");
                    Click(f,"fleetSelectionNext");Need(f.State.Stage==1&&f.State.Fleet==92&&f.State.Unit==179&&f.State.Mode==9&&f.State.Popup==1&&f.State.DesiredZoom==27,"First original endpoint");
                    C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;C<ComboBox>(f,"fleetSelectionWidth").SelectedIndex=1;Need(f.State.Target==92&&f.State.Width==640,"Pending selectors");
                    Click(f,"fleetSelectionNext");Need(f.State.Stage==2&&f.State.Mode==1&&f.State.Popup==1&&f.State.DesiredZoom==147&&C<Button>(f,"fleetSelectionNext").Enabled,"Second endpoint keeps popup");
                    f.Advance();Need(f.State.Stage==3&&!C<Button>(f,"fleetSelectionNext").Enabled,"FireWeapons third endpoint");f.Advance();Need(f.State.Stage==3,"Finite third endpoint");Click(f,"fleetSelectionReset");Need(f.State.Stage==0&&f.State.Target==92&&f.State.Width==640&&C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex==1,"Reset loaded context");f.Close();
                }
            });
            check("Fleet selection form loads supportednarrowblinkcopy andchanges inspectionview withoutparent advance",delegate
            {
                int history=load().Parent.History.Count;using(var f=new PracticeFleetSelectionStudy(load()))
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"fleetSelectionWidth").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionCounter").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;Click(f,"fleetSelectionLoad");Click(f,"fleetSelectionNext");
                    Need(f.State.Width==420&&f.State.Counter==4&&f.State.Fleet==91&&f.State.Unit==175&&f.State.Selection.Segments==5,"Loaded narrow Fleet91");string hash=PracticeInputUiState.Hash(f.State.Copy("Primary"));
                    C<ComboBox>(f,"fleetSelectionView").SelectedIndex=1;C<CheckBox>(f,"fleetSelectionPattern").Checked=true;Need(PracticeInputUiState.Hash(f.State.Copy("Primary"))==hash,"Display does not mutate press input");
                    Need(C<TextBox>(f,"fleetSelectionDetails").Text.Contains("do not dispatch")&&C<TextBox>(f,"fleetSelectionDetails").Text.Contains("full Practice remain incomplete"),"Visible limits");f.Close();
                }
                Need(load().Parent.History.Count==history&&load().Parent.Current.World.Visit==512,"Parent world held");
            });
            check("Fleet selection minimumscrolling freshkeyfocus guards andlate close callbacks remain safe",delegate
            {
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    using(var f=new PracticeFleetSelectionStudy(load()))
                    {
                        f.Show(owner);f.ClientSize=new Size(1000,700);Application.DoEvents();Click(f,"fleetSelectionActionsJump");
                        foreach(string n in new[]{"fleetSelectionCanvas","fleetSelectionStatus","fleetSelectionNext","fleetSelectionClose","fleetSelectionDetailsJump"})
                        {var c=C<Control>(f,n);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Reachable "+n);}
                        Click(f,"fleetSelectionDetailsJump");var pane=C<FlowLayoutPanel>(f,"fleetSelectionControls");var details=C<TextBox>(f,"fleetSelectionDetails");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(details.PointToScreen(Point.Empty)),details.Size)),"Details reachable");
                        Click(f,"fleetSelectionReset");Need(pane.AutoScrollPosition.Y==0,"Reset reaches actions");f.SynchronizeHeldKeys(true,true);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Escape,true);Need(f.State.Stage==0&&!f.IsDisposed,"Held focus keys suppressed");
                        f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,true);Need(f.State.Stage==1,"One fresh key action");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Stage==2,"Second fresh key action");
                        f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.Advance();f.ResetStudy();f.LoadSelected();f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);
                    }
                    Need(errors==0,"No late UI exceptions");
                }
                finally{Application.ThreadException-=handler;}
            });
            check("Fleet selection queries preserve source state andthirdaction opens ship controls with minimumscrolling",delegate
            {
                using(var f=new PracticeFleetSelectionStudy(load()))
                {
                    f.Show(owner);Application.DoEvents();Need(!C<Control>(f,"fleetSelectionProbe").Enabled&&f.LastProbe==null,"Waiting probes disabled");
                    Click(f,"fleetSelectionNext");var first=f.State;Click(f,"fleetSelectionProbeJump");Click(f,"fleetSelectionProbe");
                    Need(Object.ReferenceEquals(first,f.State)&&f.LastProbe.Code==-2&&f.ProbeX==300&&f.ProbeY==480,"Query leaves selected endpoint unchanged");
                    f.ProbeAt(42,431);Need(f.LastProbe.Code==-4&&f.LastProbe.Index==91,"Original roster centre");f.ProbeAt(300,480);Need(f.LastProbe.Index==91,"Miss retains index");
                    Click(f,"fleetSelectionNext");Need(f.LastProbe==null&&f.State.Stage==2,"Next action clears inspection probe");Click(f,"fleetSelectionProbe");Need(f.LastProbe.Code==-1,"Desired147 rejects outside cell");
                    Click(f,"fleetSelectionProbeMenu");Need(f.LastProbe.Code==0,"Fleet order command0 query");Click(f,"fleetSelectionNext");Need(f.State.Stage==3&&f.State.Menu!=null&&f.State.Opaque==1&&!f.State.CanAdvance&&f.LastProbe==null,"Third action opens unit controls andclears probe");
                    var third=f.State;Click(f,"fleetSelectionProbeMenu");Need(f.LastProbe.Code>=38&&f.LastProbe.Code<=58&&Object.ReferenceEquals(third,f.State),"Ship weapon row query does not select aweapon");
                    C<ComboBox>(f,"fleetSelectionView").SelectedIndex=1;f.ClientSize=new Size(1000,700);Click(f,"fleetSelectionProbeJump");
                    var pane=C<FlowLayoutPanel>(f,"fleetSelectionControls");var box=C<Control>(f,"fleetSelectionProbeBox");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(box.PointToScreen(Point.Empty)),box.Size)),"Whole query group reachable at minimum size");
                    foreach(string name in new[]{"fleetSelectionProbeX","fleetSelectionProbeY","fleetSelectionProbe","fleetSelectionProbeMenu","fleetSelectionProbeResult"})Need(box.ClientRectangle.Contains(new Rectangle(box.PointToClient(C<Control>(f,name).PointToScreen(Point.Empty)),C<Control>(f,name).Size)),"Query control fits "+name);
                    Click(f,"fleetSelectionReset");Need(f.State.Stage==0&&f.LastProbe==null&&!C<Control>(f,"fleetSelectionProbe").Enabled,"Reset clears query andthird endpoint");f.Close();f.ProbeAt(300,480);
                }
            });
        }
        static void StockedChoiceChecks(Action<string,Action> check,string assets,Form owner)
        {
            check("Fleet stocked weapon form keeps pending choices separate and closes popup without spending stock",delegate
            {
                var model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();int history=model.Parent.History.Count;
                using(var f=new PracticeFleetSelectionStudy(model))
                {
                    f.Show(owner);Application.DoEvents();Need(!C<Button>(f,"fleetSelectionChooseWeapon").Enabled,"No choice before controls");
                    for(int n=0;n<3;n++)f.Advance();var before=f.State;
                    C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;
                    Need(C<ComboBox>(f,"fleetSelectionWeapon").Items.Count==2&&C<Button>(f,"fleetSelectionChooseWeapon").Enabled,"Choices follow loaded Destroyer, not pending target");
                    C<ComboBox>(f,"fleetSelectionWeapon").SelectedIndex=1;Click(f,"fleetSelectionChooseWeapon");
                    Need(f.State.Stage==4&&f.State.Weapon==23&&f.State.Mode==9&&f.State.Popup==0&&f.State.DesiredZoom==9&&!C<Button>(f,"fleetSelectionChooseWeapon").Enabled,"Fourth endpoint");
                    Need(!C<Button>(f,"fleetSelectionProbeMenu").Enabled&&C<Button>(f,"fleetSelectionProbe").Enabled,"Closed popup keeps pixel query, not menu-row shortcut");
                    f.ProbeAt(300,480);Need(f.LastProbe.Code==-2,"General world result after popup closes");
                    f.ClientSize=new Size(1000,700);Click(f,"fleetSelectionActionsJump");var pane=C<FlowLayoutPanel>(f,"fleetSelectionControls");var choice=C<Button>(f,"fleetSelectionChooseWeapon");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(choice.PointToScreen(Point.Empty)),choice.Size)),"Weapon action reachable at minimum size");
                    var last=f.State;f.ChooseStockedWeapon();Need(Object.ReferenceEquals(last,f.State),"No repeated fourth action");
                    Click(f,"fleetSelectionReset");Need(f.State.Stage==0&&f.State.Target==92&&!C<Button>(f,"fleetSelectionChooseWeapon").Enabled&&f.LastProbe==null,"Reset restores loaded context");
                    C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;Click(f,"fleetSelectionLoad");for(int n=0;n<3;n++)f.Advance();Need(C<ComboBox>(f,"fleetSelectionWeapon").Items.Count==4,"Battleship choices");
                    C<ComboBox>(f,"fleetSelectionWeapon").SelectedIndex=2;Click(f,"fleetSelectionChooseWeapon");Need(f.State.Weapon==18&&f.State.Popup==0,"Battleship Ultra Large Guns");
                    Need(PracticeInputUiState.Hash(before.Copy("Ships"))!=PracticeInputUiState.Hash(f.State.Copy("Ships")),"Different loaded ship endpoint");f.Close();f.ChooseStockedWeapon();
                }
                Need(model.Parent.History.Count==history&&model.Parent.Current.World.Visit==512,"Parent held at512");
            });
        }
        static void ScaleStudyChecks(Action<string,Action> check,string assets,Form owner)
        {
            check("Fleet zoom form applies supplied options and bounded convergence without advancing world or late callbacks",delegate
            {
                var model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();int history=model.Parent.History.Count;
                using(var f=new PracticeFleetSelectionStudy(model))
                {
                    f.Show(owner);Application.DoEvents();Need(!C<Button>(f,"fleetSelectionScaleOnce").Enabled,"Zoom unavailable before selection");for(int n=0;n<3;n++)f.Advance();f.ChooseStockedWeapon();
                    // Default Medium Guns desired27; supply the compared Medium Missile copy.
                    f.ResetStudy();for(int n=0;n<3;n++)f.Advance();C<ComboBox>(f,"fleetSelectionWeapon").SelectedIndex=1;f.ChooseStockedWeapon();Need(f.State.Weapon==23,"Medium Missile selected");
                    f.ClientSize=new Size(1000,700);Click(f,"fleetSelectionScaleJump");var pane=C<FlowLayoutPanel>(f,"fleetSelectionControls");var box=C<Control>(f,"fleetSelectionScaleBox");Need(pane.ClientRectangle.Contains(new Rectangle(pane.PointToClient(box.PointToScreen(Point.Empty)),box.Size)),"Complete zoom group reachable at minimum");
                    string before=PracticeInputUiState.Hash(f.State.Copy("Ships"));f.ProbeAt(42,431);Click(f,"fleetSelectionScaleOnce");Need(f.State.ScaleX==141&&f.State.ScaleY==94&&f.State.ScaleCalls==1&&f.LastProbe==null,"One explicit source call clears query");Click(f,"fleetSelectionScaleReach");Need(f.State.ScaleX==9&&f.State.ScaleY==6&&f.State.ScaleCalls==24,"Reach andone stable call");
                    f.ProbeAt(300,480);Need(f.LastProbe.WorldX==58&&f.LastProbe.WorldY==608,"Scaled original projection");C<ComboBox>(f,"fleetSelectionScaleOption").SelectedIndex=0;Need(f.State.ScaleX==147&&f.State.ScaleCalls==0&&f.LastProbe==null,"Changing supplied option resets only scale variant");
                    Click(f,"fleetSelectionScaleOnce");Need(f.State.ScaleX==9&&f.State.ScaleY==6&&f.State.ScaleCalls==1,"Option0 within-call convergence");Need(PracticeInputUiState.Hash(f.State.Copy("Ships"))==before&&f.State.Weapon==23,"No equipment/world mutation");
                    Click(f,"fleetSelectionReset");Need(f.State.Stage==0&&f.State.ScaleCalls==0&&!C<Button>(f,"fleetSelectionScaleOnce").Enabled,"Whole copy reset clears scale study");f.Close();f.ApplyScaleCall();f.ReachScaleTarget();
                }
                Need(model.Parent.History.Count==history&&model.Parent.Current.World.Visit==512,"Parent512 held");
            });
        }
        internal static int WriteReport(string assets,string report)
        {
            int passed=0,failed=0;var text=new System.Text.StringBuilder();Application.EnableVisualStyles();using(var owner=new Form{ShowInTaskbar=false}){owner.Show();Run(delegate(string name,Action test){try{test();passed++;text.AppendLine("PASS "+name);}catch(Exception e){failed++;text.AppendLine("FAIL "+name+": "+e);}},assets,owner);owner.Close();}text.AppendLine("passed="+passed+" failed="+failed);File.WriteAllText(report,text.ToString());return failed==0?0:1;
        }
        static void Save(Form form,string path)
        {form.PerformLayout();form.Refresh();Application.DoEvents();using(var warm=new Bitmap(form.Width,form.Height))form.DrawToBitmap(warm,new Rectangle(Point.Empty,form.Size));Application.DoEvents();using(var b=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(b,new Rectangle(Point.Empty,form.Size));b.Save(path,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            if(Directory.Exists(output))throw new IOException("Choose a fresh fleet selection preview directory.");Directory.CreateDirectory(output);var model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();
            using(var owner=new Form{ShowInTaskbar=false})using(var f=new PracticeFleetSelectionStudy(model))
            {
                owner.Show();f.Show(owner);Application.DoEvents();Save(f,Path.Combine(output,"00-prepared-roster.png"));Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"01-first-fleet92.png"));Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"02-second-fleet92.png"));C<ComboBox>(f,"fleetSelectionView").SelectedIndex=1;Save(f,Path.Combine(output,"03-enlarged-fleet-orders.png"));
                C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;C<ComboBox>(f,"fleetSelectionCounter").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionView").SelectedIndex=0;Click(f,"fleetSelectionLoad");Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"04-fleet91-blink.png"));Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"05-second-fleet91.png"));
                C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionWidth").SelectedIndex=1;Click(f,"fleetSelectionLoad");Click(f,"fleetSelectionNext");Save(f,Path.Combine(output,"06-narrow-fleet92.png"));Click(f,"fleetSelectionNext");C<CheckBox>(f,"fleetSelectionPattern").Checked=true;Save(f,Path.Combine(output,"07-narrow-pattern-orders.png"));
                C<CheckBox>(f,"fleetSelectionPattern").Checked=false;f.ClientSize=new Size(1000,700);Click(f,"fleetSelectionActionsJump");Save(f,Path.Combine(output,"08-minimum-actions.png"));Click(f,"fleetSelectionDetailsJump");Save(f,Path.Combine(output,"09-minimum-details.png"));
                f.ClientSize=new Size(1180,800);C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=1;C<ComboBox>(f,"fleetSelectionWidth").SelectedIndex=0;C<ComboBox>(f,"fleetSelectionCounter").SelectedIndex=0;Click(f,"fleetSelectionLoad");Click(f,"fleetSelectionNext");Click(f,"fleetSelectionNext");Click(f,"fleetSelectionProbeJump");f.ProbeAt(300,480);Save(f,Path.Combine(output,"10-orders-world-rejection.png"));
                Click(f,"fleetSelectionNext");Click(f,"fleetSelectionActionsJump");Save(f,Path.Combine(output,"11-destroyer-weapon-controls.png"));C<ComboBox>(f,"fleetSelectionView").SelectedIndex=1;Save(f,Path.Combine(output,"12-enlarged-ship-controls.png"));
                f.ClientSize=new Size(1000,700);Click(f,"fleetSelectionProbeJump");Click(f,"fleetSelectionProbeMenu");Save(f,Path.Combine(output,"13-minimum-pick-query.png"));
                f.ClientSize=new Size(1180,800);C<ComboBox>(f,"fleetSelectionWeapon").SelectedIndex=1;Click(f,"fleetSelectionChooseWeapon");Click(f,"fleetSelectionActionsJump");Save(f,Path.Combine(output,"14-destroyer-medium-missile-selected.png"));
                f.ProbeAt(f.State.Layout.X+f.State.Layout.Width+5,f.State.Layout.Y+5);Click(f,"fleetSelectionProbeJump");Save(f,Path.Combine(output,"15-hidden-close-query.png"));
                C<ComboBox>(f,"fleetSelectionTarget").SelectedIndex=0;Click(f,"fleetSelectionLoad");for(int n=0;n<3;n++)f.Advance();C<ComboBox>(f,"fleetSelectionWeapon").SelectedIndex=2;Click(f,"fleetSelectionChooseWeapon");Click(f,"fleetSelectionActionsJump");Save(f,Path.Combine(output,"16-battleship-ultra-large-selected.png"));
                f.ClientSize=new Size(1000,700);Click(f,"fleetSelectionActionsJump");Save(f,Path.Combine(output,"17-minimum-stocked-choice.png"));
                Click(f,"fleetSelectionScaleJump");Click(f,"fleetSelectionScaleOnce");Save(f,Path.Combine(output,"18-minimum-one-source-zoom.png"));Click(f,"fleetSelectionScaleReach");Save(f,Path.Combine(output,"19-minimum-target-stable.png"));
                Click(f,"fleetSelectionProbeJump");f.ProbeAt(300,480);Save(f,Path.Combine(output,"20-scaled-world-query.png"));f.ClientSize=new Size(1180,800);C<ComboBox>(f,"fleetSelectionScaleOption").SelectedIndex=0;Click(f,"fleetSelectionScaleJump");Click(f,"fleetSelectionScaleOnce");Save(f,Path.Combine(output,"21-option-zero-converged.png"));
                using(var pan=new PracticeFleetPanStudy(model.CreatePanStudy(f.State)))
                {pan.Show(f);Application.DoEvents();Save(pan,Path.Combine(output,"22-pan-waiting.png"));pan.Apply();Save(pan,Path.Combine(output,"23-pan-applied.png"));C<ComboBox>(pan,"fleetPanGoal").SelectedIndex=1;C<ComboBox>(pan,"fleetPanPixel").SelectedIndex=11;Click(pan,"fleetPanLoad");pan.Apply();Save(pan,Path.Combine(output,"24-pan-left-top-clamp.png"));pan.ClientSize=new Size(1000,700);Click(pan,"fleetPanDetailsJump");Save(pan,Path.Combine(output,"25-pan-minimum-details.png"));pan.Close();}
                using(var keys=new PracticeKeyHistoryStudy(model.CreateKeyHistoryStudy(f.State)))
                {
                    keys.Show(f);Application.DoEvents();Save(keys,Path.Combine(output,"26-key-history-waiting.png"));keys.Advance();Save(keys,Path.Combine(output,"27-key-history-first.png"));C<ComboBox>(keys,"keyHistoryPhase").SelectedIndex=1;Save(keys,Path.Combine(output,"28-key-message-phase.png"));keys.Advance();Save(keys,Path.Combine(output,"29-key-cache-expired-held.png"));
                    C<ComboBox>(keys,"keyHistoryScenario").SelectedIndex=3;keys.LoadSelected();keys.Advance();Save(keys,Path.Combine(output,"30-key-release-before-visit.png"));C<ComboBox>(keys,"keyHistoryScenario").SelectedIndex=8;keys.LoadSelected();keys.Advance();Save(keys,Path.Combine(output,"31-key-repeat-only.png"));
                    keys.ClientSize=new Size(1000,700);Click(keys,"keyHistoryActionsJump");Save(keys,Path.Combine(output,"32-key-minimum-actions.png"));Click(keys,"keyHistoryDetailsJump");Save(keys,Path.Combine(output,"33-key-minimum-details.png"));
                    C<ComboBox>(keys,"keyHistoryScenario").SelectedIndex=6;keys.LoadSelected();keys.Complete();Save(keys,Path.Combine(output,"34-key-state20-finite.png"));keys.Close();
                }
                using(var scaleKeys=new PracticeScaleCommandStudy(model.CreateScaleCommandStudy(f.State)))
                {
                    scaleKeys.Show(f);Application.DoEvents();Save(scaleKeys,Path.Combine(output,"35-scale-keys-waiting.png"));scaleKeys.Advance();scaleKeys.Advance();Save(scaleKeys,Path.Combine(output,"36-scale-increase-one-call.png"));
                    C<ComboBox>(scaleKeys,"scaleCommandScenario").SelectedIndex=1;scaleKeys.LoadSelected();scaleKeys.Advance();Save(scaleKeys,Path.Combine(output,"37-scale-mode0-keyboard.png"));C<ComboBox>(scaleKeys,"scaleCommandScenario").SelectedIndex=2;scaleKeys.LoadSelected();scaleKeys.Complete();Save(scaleKeys,Path.Combine(output,"38-scale-both-keys.png"));
                    scaleKeys.ClientSize=new Size(1000,700);Click(scaleKeys,"scaleCommandActionsJump");Save(scaleKeys,Path.Combine(output,"39-scale-minimum-actions.png"));Click(scaleKeys,"scaleCommandDetailsJump");Save(scaleKeys,Path.Combine(output,"40-scale-minimum-details.png"));C<ComboBox>(scaleKeys,"scaleCommandScenario").SelectedIndex=4;scaleKeys.LoadSelected();scaleKeys.Complete();Save(scaleKeys,Path.Combine(output,"41-scale-no-key-camera.png"));scaleKeys.Close();
                }
                f.Close();owner.Close();
            }
            return 0;
        }
    }
}
