using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeScenarioFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool b,string message){if(!b)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Fleet(Form f,int id){var box=C<ComboBox>(f,"scenarioFleet");for(int n=0;n<box.Items.Count;n++)if(box.Items[n].ToString().StartsWith("Fleet "+id+" /")){box.SelectedIndex=n;Application.DoEvents();return;}throw new Exception("Missing inspected fleet "+id);}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Scenario startup direct entry completes four compared starts through eight arrivals and first decision",delegate
            {
                if(owner is MainForm)Need(owner.Controls.Find("openScenarioStartupStudy",true).Length==1,"One direct entry");
                using(var f=new PracticeScenarioStudy(programs)){f.Show(owner);Application.DoEvents();for(int n=0;n<4;n++)
                {
                    C<ComboBox>(f,"scenarioSeed").SelectedIndex=n;Click(f,"scenarioLoad");Need(f.State.CanInitialize&&!C<Button>(f,"scenarioDecision").Enabled,"Cold start");
                    Click(f,"scenarioInitialize");Need(f.State.Current.SelectedFleet==91&&f.State.Current.SelectedUnit==175&&f.State.Current.PendingEvents==8,"Source initialization");
                    Click(f,"scenarioArrival");Need(f.State.Arrivals==1&&f.State.History.Count==5&&f.State.History[2].PendingEvents==8&&f.State.History[3].PendingEvents==7&&f.State.History[4].PendingEvents==7,"Strict boundary/repeat records");
                    Click(f,"scenarioFinish");Need(f.State.Arrivals==8&&f.State.History.Count==26&&C<Button>(f,"scenarioDecision").Enabled,"Eight arrivals");
                    Click(f,"scenarioDecision");Need(f.State.Current.Stage==PracticeScenarioStage.Decision&&f.State.History.Count==27&&!C<Button>(f,"scenarioDecision").Enabled&&!C<Button>(f,"scenarioArrival").Enabled&&C<Label>(f,"scenarioSummary").Text.Contains("Next source phase")&&C<Button>(f,"scenarioFollowing").Enabled&&f.State.Current.Phase==0x13579be0,"Bounded first decision");
                    Click(f,"scenarioFollowing");Need(f.State.History.Count==28&&f.State.Current.Phase==0x13579be1&&!f.State.CanFollow&&C<Label>(f,"scenarioSummary").Text.Contains("study stops here"),"Following source phase holds and stops");
                    Fleet(f,120);Need(C<TextBox>(f,"scenarioDetails").Text.Contains("active AWACS (kind 5)")&&f.State.Current.SelectedFleet==91,"Activated CPU aircraft and distinct source selection");
                }}
            });
            check("Scenario history pending seed reset and held Enter keep applied state separate",delegate
            {
                using(var f=new PracticeScenarioStudy(programs)){f.Show(owner);Application.DoEvents();Click(f,"scenarioInitialize");Click(f,"scenarioFinish");Click(f,"scenarioDecision");var applied=f.State;
                    C<ComboBox>(f,"scenarioView").SelectedIndex=0;Need(Object.ReferenceEquals(applied,f.State)&&f.ViewedIndex==0&&C<Label>(f,"scenarioViewed").Text.Contains("does not rewind"),"View cold record without rewinding");
                    C<ComboBox>(f,"scenarioSeed").SelectedIndex=1;Click(f,"scenarioReset");Need(f.State.Seed==0&&f.State.CanInitialize&&C<Label>(f,"scenarioPending").Text.Contains("pending"),"Reset keeps applied seed");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Fresh Enter loads selected seed");C<ComboBox>(f,"scenarioSeed").SelectedIndex=2;f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Held Enter ignored");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,false);Need(f.State.Seed==uint.MaxValue,"New press loads once");
                    Click(f,"scenarioInitialize");Fleet(f,122);Need(f.ViewedFleet==122&&f.State.Current.SelectedFleet==91,"Inspection does not change source selection");
                }
            });
            check("Scenario controls schematic map source notes and fixed close remain reachable at minimum size",delegate
            {
                using(var f=new PracticeScenarioStudy(programs)){f.Show(owner);Application.DoEvents();f.ClientSize=new Size(920,650);var scroll=C<Panel>(f,"scenarioScroll");scroll.AutoScrollPosition=Point.Empty;Application.DoEvents();
                    foreach(string name in new[]{"scenarioInitialize","scenarioArrival","scenarioFinish","scenarioDecision","scenarioCore","scenarioFollowing"}){var b=C<Button>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(b.PointToScreen(Point.Empty)),b.Size)),"Top action fits: "+name);}
                    Click(f,"scenarioInspect");Application.DoEvents();var detail=C<TextBox>(f,"scenarioDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(detail.PointToScreen(Point.Empty)),detail.Size)),"Fleet details fully reachable");
                    Click(f,"scenarioObservations");Application.DoEvents();var notes=C<TextBox>(f,"scenarioSourceDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(notes.PointToScreen(Point.Empty)),notes.Size)),"Complete source notes reachable");Need(notes.SelectionStart==0&&notes.SelectionLength==0&&notes.Text.Contains("phase0x13579BDF retained through startup")&&notes.Text.Contains("not hundreds of gameplay scenarios"),"Notes start and source context");
                    var close=C<Button>(f,"scenarioClose");Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(close.PointToScreen(Point.Empty)),close.Size)),"Fixed Close");Click(f,"scenarioTop");Need(scroll.AutoScrollPosition.Y==0,"Back to controls");
                }
            });
            check("Scenario optional first world core retains phase advances cursor and exposes local visibility",delegate
            {
                using(var f=new PracticeScenarioStudy(programs)){f.Show(owner);Application.DoEvents();for(int n=0;n<4;n++)
                {
                    C<ComboBox>(f,"scenarioSeed").SelectedIndex=n;Click(f,"scenarioLoad");Need(!C<Button>(f,"scenarioCore").Enabled,"Core disabled before decision");
                    Click(f,"scenarioInitialize");Click(f,"scenarioFinish");Click(f,"scenarioDecision");var decision=f.State;Need(C<Button>(f,"scenarioCore").Enabled,"Core action admitted");
                    Click(f,"scenarioCore");Need(f.State.Current.Stage==PracticeScenarioStage.Core&&f.State.Current.Phase==0x13579be0&&f.State.Current.WorldCursor==8&&f.State.History.Count==28&&f.State.CanFollow&&!f.State.CanCompleteCore,"Compared core boundary");
                    Fleet(f,62);Need(C<TextBox>(f,"scenarioDetails").Text.Contains("Visibility 1")&&C<Label>(f,"scenarioSummary").Text.Contains("local visibility changed"),"Local visibility readout");
                    C<ComboBox>(f,"scenarioView").SelectedIndex=26;Need(f.State.Current.CoversFirstWorldCore&&C<TextBox>(f,"scenarioDetails").Text.Contains("Visibility 0"),"Earlier CPU view remains independent");
                    Click(f,"scenarioFollowing");Need(f.State.History.Count==29&&f.State.Current.Phase==0x13579be1&&f.State.Current.WorldCursor==8&&f.State.Current.CoversFirstWorldCore&&!f.State.CanFollow&&f.State.Current.Clock==decision.Current.Clock&&f.State.Current.Random==decision.Current.Random,"Following core hold and explicit stop");
                }}
            });
            check("Scenario focus return clears released confirmation keys and suppresses still-held keys",delegate
            {
                using(var f=new PracticeScenarioStudy(programs)){f.Show(owner);Application.DoEvents();
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);C<ComboBox>(f,"scenarioSeed").SelectedIndex=1;
                    f.SynchronizeHeldKeys(false,false);f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Released elsewhere then new press loads immediately");
                    C<ComboBox>(f,"scenarioSeed").SelectedIndex=2;f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Seed==731,"Still-held confirm suppressed on return");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,false);Need(f.State.Seed==uint.MaxValue,"Release then fresh confirm");
                    f.SynchronizeHeldKeys(false,true);f.StudyKey(Keys.Escape,true);Need(!f.IsDisposed,"Held Escape suppressed");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");
                }
            });
            check("Scenario closing before and after decision and late keys raise no UI thread exceptions",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{for(int n=0;n<2;n++)using(var f=new PracticeScenarioStudy(programs)){f.Show(owner);Application.DoEvents();if(n==1){Click(f,"scenarioInitialize");Click(f,"scenarioFinish");Click(f,"scenarioDecision");}Click(f,"scenarioClose");f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,false);Need(f.IsDisposed,"Closed study disposed");}var disposed=new PracticeScenarioStudy(programs);disposed.Dispose();disposed.StudyKey(Keys.Escape,true);Need(errors==0,"No close/deactivation exception");}finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form f,string file){using(var bitmap=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bitmap,new Rectangle(Point.Empty,f.Size));bitmap.Save(file,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            Directory.CreateDirectory(output);try{using(var f=new PracticeScenarioStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs"))){f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,Path.Combine(output,"00-cold.png"));Click(f,"scenarioInitialize");Save(f,Path.Combine(output,"01-initialized.png"));Click(f,"scenarioArrival");for(int n=2;n<=4;n++){C<ComboBox>(f,"scenarioView").SelectedIndex=n;Application.DoEvents();Save(f,Path.Combine(output,"0"+n+"-first-boundary.png"));}Click(f,"scenarioFinish");Save(f,Path.Combine(output,"05-eight-arrivals.png"));Click(f,"scenarioDecision");Save(f,Path.Combine(output,"06-first-decision.png"));Click(f,"scenarioCore");Save(f,Path.Combine(output,"06a-first-core.png"));Fleet(f,62);Click(f,"scenarioInspect");Save(f,Path.Combine(output,"06a-local-visibility.png"));Click(f,"scenarioTop");Click(f,"scenarioFollowing");Save(f,Path.Combine(output,"06b-following-phase.png"));Fleet(f,120);Click(f,"scenarioInspect");Application.DoEvents();Save(f,Path.Combine(output,"07-awacs.png"));Fleet(f,99);Click(f,"scenarioInspect");Application.DoEvents();Save(f,Path.Combine(output,"08-contact-intent.png"));C<ComboBox>(f,"scenarioView").SelectedIndex=0;Click(f,"scenarioTop");Save(f,Path.Combine(output,"09-cold-history.png"));f.ClientSize=new Size(920,650);Click(f,"scenarioTop");Save(f,Path.Combine(output,"10-minimum-top.png"));Click(f,"scenarioObservations");Save(f,Path.Combine(output,"11-minimum-notes.png"));}return 0;}catch(Exception e){File.WriteAllText(Path.Combine(output,"Error.txt"),e.ToString());return 1;}
        }
    }
}
