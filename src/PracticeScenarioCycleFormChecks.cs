using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioCycleFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool b,string s){if(!b)throw new Exception(s);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Fleet(Form f,int id){var box=C<ComboBox>(f,"cycleFleet");for(int n=0;n<box.Items.Count;n++)if(box.Items[n].ToString().StartsWith("Fleet "+id+" /")){box.SelectedIndex=n;Application.DoEvents();return;}throw new Exception("Missing inspected fleet "+id);}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("First-cycle study completes four compared starts and exposes scheduled movement resources and wrap",delegate
            {
                if(owner is MainForm)Need(owner.Controls.Find("openScenarioCycleStudy",true).Length==1,"One direct first-cycle entry");
                using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();for(int seed=0;seed<4;seed++)
                {
                    C<ComboBox>(f,"cycleSeed").SelectedIndex=seed;Click(f,"cycleLoad");Need(f.State.Current.Visit==0&&f.State.Current.Cursor==8&&f.State.History.Count==1,"Loaded first core copy");
                    Click(f,"cycleActive");Need(f.State.Current.Visit==15&&f.State.Current.MovedFleets==2&&f.State.Current.ResourceMembers==2&&f.State.Current.Cursor==128,"First active scheduler actors");
                    Fleet(f,120);Need(C<TextBox>(f,"cycleDetails").Text.Contains("resource WORD96 1995")&&f.State.Current.SelectedFleet==91&&f.State.Current.SelectedUnit==175,"AWACS resources and separate source selection");
                    Click(f,"cycleOne");Need(f.State.Current.Visit==16&&f.State.Current.MovedFleets==(seed==1?2:3),"Second neutral batch includes seeded flag1 return");
                    Click(f,"cycleFinish");Need(f.State.Current.Visit==31&&f.State.Current.Cursor==4&&f.State.Current.Cycles==1&&f.State.History.Count==32&&!f.State.CanAdvance,"First wrap ends before second aligned decision");
                    Need(!C<Button>(f,"cycleOne").Enabled&&!C<Button>(f,"cycleActive").Enabled&&!C<Button>(f,"cycleFinish").Enabled&&C<Button>(f,"cycleReset").Enabled&&C<Label>(f,"cycleSummary").Text.Contains("Next aligned AI decision available"),"Finite stop and reset reachable");
                }}
            });
            check("First-cycle history and fleet inspector preserve applied state and source selection",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();Click(f,"cycleFinish");var applied=f.State;Fleet(f,126);C<ComboBox>(f,"cycleView").SelectedIndex=0;
                    Need(Object.ReferenceEquals(applied,f.State)&&f.ViewedIndex==0&&C<TextBox>(f,"cycleDetails").Text.Contains("Position 350, 220")&&C<Label>(f,"cycleSummary").Text.Contains("visit 31"),"History does not rewind simulation");
                    C<ComboBox>(f,"cycleView").SelectedIndex=15;Need(C<TextBox>(f,"cycleDetails").Text.Contains("Position 350, 222")&&f.State.Current.Visit==31,"Original scheduled move visible in history");Fleet(f,122);Need(f.ViewedFleet==122&&f.State.Current.SelectedFleet==91,"Modern selection distinct");
                    C<ComboBox>(f,"cycleSeed").SelectedIndex=1;Click(f,"cycleReset");Need(f.State.Seed==0&&f.State.Current.Visit==0&&C<Label>(f,"cyclePending").Text.Contains("pending"),"Reset keeps loaded seed");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Fresh Enter loads pending seed");C<ComboBox>(f,"cycleSeed").SelectedIndex=2;f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Held confirm ignored");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,false);Need(f.State.Seed==uint.MaxValue,"Next fresh confirm loads once");
                }
            });
            check("First-cycle actions details notes and fixed footer fit the supported minimum size",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);Click(f,"cycleTop");var scroll=C<Panel>(f,"cycleScroll");
                    foreach(string name in new[]{"cycleOne","cycleActive","cycleFinish"}){var b=C<Button>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(b.PointToScreen(Point.Empty)),b.Size)),"Action fits "+name);}
                    Click(f,"cycleInspect");var detail=C<TextBox>(f,"cycleDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(detail.PointToScreen(Point.Empty)),detail.Size)),"Details fully reachable");
                    Click(f,"cycleNotes");var notes=C<TextBox>(f,"cycleSourceDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(notes.PointToScreen(Point.Empty)),notes.Size))&&notes.SelectionStart==0&&notes.Text.Contains("not2304 gameplay scenarios")&&notes.Text.Contains("stops BEFORE the third aligned"),"Notes reachable and honest scope");
                    var close=C<Button>(f,"cycleClose");Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(close.PointToScreen(Point.Empty)),close.Size)),"Fixed Close");Click(f,"cycleTop");Need(scroll.AutoScrollPosition.Y==0&&!scroll.HorizontalScroll.Visible,"Return top with no horizontal scroll");
                }
            });
            check("First-cycle parent entry opens a separate modal copy without consuming the following pass",delegate
            {
                using(var parent=new PracticeScenarioStudy(programs)){parent.Show(owner);Application.DoEvents();Need(!C<Button>(parent,"scenarioCycle").Enabled,"Child entry disabled before core");Click(parent,"scenarioInitialize");Click(parent,"scenarioFinish");Click(parent,"scenarioDecision");Click(parent,"scenarioCore");var basis=parent.State;bool opened=false;string error=null;
                    using(var timer=new Timer{Interval=25}){timer.Tick+=delegate{var child=Application.OpenForms["scenarioCycleStudy"] as PracticeScenarioCycleStudy;if(child==null)return;timer.Stop();opened=true;try{Click(child,"cycleActive");Need(child.State.Current.Visit==15,"Modal child advances");}catch(Exception e){error=e.Message;}finally{child.Close();}};timer.Start();Click(parent,"scenarioCycle");timer.Stop();}
                    Need(opened&&error==null&&Object.ReferenceEquals(parent.State,basis)&&parent.State.History.Count==28&&parent.State.Current.WorldCursor==8&&C<Button>(parent,"scenarioFollowing").Enabled,"Parent retains optional following pass");Click(parent,"scenarioFollowing");Need(parent.State.Current.Phase==0x13579be1&&!C<Button>(parent,"scenarioCycle").Enabled,"Legacy following boundary unchanged");
                }
            });
            check("First-cycle focus return clears released keys and suppresses held confirmation and escape",delegate
            {
                using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);C<ComboBox>(f,"cycleSeed").SelectedIndex=1;f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Released elsewhere then fresh press");C<ComboBox>(f,"cycleSeed").SelectedIndex=2;f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Still-held suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,false);Need(f.State.Seed==uint.MaxValue,"New edge applies");f.SynchronizeHeldKeys(false,true);f.StudyKey(Keys.Escape,true);Need(!f.IsDisposed,"Held Escape ignored");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");}
            });
            check("First-cycle close reset and late input at initial and completed boundaries raise no UI exception",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{for(int n=0;n<2;n++)using(var f=new PracticeScenarioCycleStudy(programs)){f.Show(owner);Application.DoEvents();if(n==1){Click(f,"cycleFinish");Click(f,"cycleReset");Need(f.State.Current.Visit==0,"Reset completed cycle");Click(f,"cycleFinish");}Click(f,"cycleClose");f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,false);Need(f.IsDisposed,"Closed cycle");}var disposed=new PracticeScenarioCycleStudy(programs);disposed.Dispose();disposed.StudyKey(Keys.Escape,true);Need(errors==0,"No close exception");}finally{Application.ThreadException-=handler;}
            });
            PracticeScenarioOwnerFormChecks.Run(check,assets,owner);PracticeScenarioLaterFormChecks.Run(check,assets,owner);PracticeScenarioRequestFormChecks.Run(check,assets,owner);
        }
        static void Save(Form f,string file){using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(file,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            Directory.CreateDirectory(output);try{using(var f=new PracticeScenarioCycleStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs"))){f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,Path.Combine(output,"00-initial.png"));Click(f,"cycleOne");Save(f,Path.Combine(output,"01-one-core.png"));Click(f,"cycleActive");Save(f,Path.Combine(output,"02-active.png"));Fleet(f,126);Click(f,"cycleInspect");Save(f,Path.Combine(output,"03-neutral-details.png"));Fleet(f,120);Save(f,Path.Combine(output,"04-awacs-details.png"));Click(f,"cycleOne");Fleet(f,129);Save(f,Path.Combine(output,"05-second-neutral.png"));Click(f,"cycleFinish");Click(f,"cycleTop");Save(f,Path.Combine(output,"06-completed.png"));C<ComboBox>(f,"cycleView").SelectedIndex=0;Fleet(f,126);Click(f,"cycleInspect");Save(f,Path.Combine(output,"07-initial-history.png"));f.ClientSize=new Size(920,650);Click(f,"cycleTop");Save(f,Path.Combine(output,"08-minimum.png"));Click(f,"cycleNotes");Save(f,Path.Combine(output,"09-minimum-notes.png"));C<ComboBox>(f,"cycleSeed").SelectedIndex=1;Click(f,"cycleLoad");Click(f,"cycleActive");Click(f,"cycleOne");Fleet(f,129);Click(f,"cycleInspect");Save(f,Path.Combine(output,"10-seed731-idle.png"));C<ComboBox>(f,"cycleSeed").SelectedIndex=3;Click(f,"cycleLoad");Click(f,"cycleFinish");Click(f,"cycleTop");Save(f,Path.Combine(output,"11-fourth-start.png"));Click(f,"cycleNextAi");Save(f,Path.Combine(output,"12-fourth-next-ai.png"));Fleet(f,99);Click(f,"cycleInspect");Save(f,Path.Combine(output,"13-lost-contact-details.png"));C<ComboBox>(f,"cycleView").SelectedIndex=31;Save(f,Path.Combine(output,"14-before-ai-history.png"));C<ComboBox>(f,"cycleSeed").SelectedIndex=0;Click(f,"cycleLoad");Click(f,"cycleFinish");Click(f,"cycleNextAi");Click(f,"cycleTop");Save(f,Path.Combine(output,"15-seed0-next-ai.png"));f.ClientSize=new Size(920,650);Click(f,"cycleTop");Save(f,Path.Combine(output,"16-next-ai-minimum.png"));f.ClientSize=new Size(1120,860);Click(f,"cycleLaterOne");Click(f,"cycleTop");Save(f,Path.Combine(output,"17-following-one.png"));Click(f,"cycleLaterFinish");Fleet(f,126);Click(f,"cycleTop");Save(f,Path.Combine(output,"18-following-complete.png"));Fleet(f,120);Click(f,"cycleInspect");Save(f,Path.Combine(output,"19-following-resource.png"));C<ComboBox>(f,"cycleView").SelectedIndex=32;Save(f,Path.Combine(output,"20-second-decision-history.png"));f.ClientSize=new Size(920,650);Click(f,"cycleTop");Save(f,Path.Combine(output,"21-following-minimum.png"));Click(f,"cycleNotes");Save(f,Path.Combine(output,"22-following-notes.png"));f.ClientSize=new Size(1120,860);C<ComboBox>(f,"cycleView").SelectedIndex=63;Click(f,"cycleRequests");Click(f,"cycleTop");Save(f,Path.Combine(output,"23-seed0-requests.png"));C<ComboBox>(f,"cycleSeed").SelectedIndex=3;Click(f,"cycleLoad");Click(f,"cycleFinish");Click(f,"cycleNextAi");Click(f,"cycleLaterFinish");Click(f,"cycleRequests");Click(f,"cycleTop");Save(f,Path.Combine(output,"24-fourth-requests.png"));Fleet(f,129);Click(f,"cycleInspect");Save(f,Path.Combine(output,"25-launched-request-details.png"));C<ComboBox>(f,"cycleView").SelectedIndex=63;Save(f,Path.Combine(output,"26-before-requests-history.png"));C<ComboBox>(f,"cycleView").SelectedIndex=64;f.ClientSize=new Size(920,650);Click(f,"cycleTop");Save(f,Path.Combine(output,"27-request-minimum.png"));Click(f,"cycleNotes");Save(f,Path.Combine(output,"28-request-notes.png"));}return 0;}catch(Exception e){File.WriteAllText(Path.Combine(output,"Error.txt"),e.ToString());return 1;}
        }
    }
}
