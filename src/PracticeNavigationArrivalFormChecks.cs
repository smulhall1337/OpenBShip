using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeNavigationArrivalFormChecks
    {
        static T C<T>(Form f,string n)where T:Control{return(T)f.Controls.Find(n,true)[0];}static void Need(bool b,string message){if(!b)throw new Exception(message);}static void Click(Form f,string n){C<Button>(f,n).PerformClick();Application.DoEvents();}
        internal static void Drive(PracticeInitializedNavigationStudy f){int ticks=0;while(f.IsPlaying){f.StudyTick();if(++ticks>1300)throw new Exception("Long navigation playback exceeded bounded1300ticks");}Application.DoEvents();}
        static void Play(PracticeInitializedNavigationStudy f,string button){C<Button>(f,button).PerformClick();Drive(f);}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Detour arrival study exposes separate position navigation queue wait and equality boundaries",delegate
            {
                using(var parent=new PracticeInitializedMotionStudy(programs))using(var f=new PracticeInitializedNavigationStudy(programs,true))
                {
                    Need(parent.Controls.Find("motionNavigationArrival",true).Length==1,"Discoverable long navigation entry");f.Show(owner);Application.DoEvents();Need(f.Snapshot.MaximumMotionPolls==8192&&!C<ComboBox>(f,"navTerrain").Enabled,"Closed long obstacle profile");
                    Play(f,"navPlayDestination");Need(f.Snapshot.MotionPolls==6775&&f.Snapshot.FirstDestinationPoll==6775&&f.Snapshot.NavigationFlag==1&&f.Snapshot.FirstEmptyQueuePoll==0,"Position reaches destination before retirement");
                    Play(f,"navPlayQueue");Need(f.Snapshot.MotionPolls==6838&&f.Snapshot.NavigationClearedPoll==6776&&f.Snapshot.FirstEmptyQueuePoll==6838&&f.Snapshot.Goal==2,"Separate navigation and empty-queue boundaries");
                    Play(f,"navPlayBoundary");Need(f.Snapshot.MotionPolls==6848&&f.Snapshot.Goal==3&&f.Snapshot.Deadline==350266,"Postarrival wait");
                    Play(f,"navPlayBoundary");Need(f.Snapshot.MotionPolls==7648&&f.Snapshot.World.Clock==350266&&f.Snapshot.Goal==3,"Exact deadline held");
                    Play(f,"navPlayBoundary");Need(f.Snapshot.MotionPolls==7680&&f.Snapshot.Goal==4&&f.Snapshot.FirstWaypoint==new Point(250,0),"Later cached emission");
                }
            });
            check("Detour playback pause focusloss reset and held Enter retain applied seed and span",delegate
            {
                using(var f=new PracticeInitializedNavigationStudy(programs,true))
                {
                    f.Show(owner);Application.DoEvents();C<Button>(f,"navPlayDestination").PerformClick();f.StudyTick();Need(f.IsPlaying&&f.Snapshot.RecordIndex>0,"Playback progresses synchronously before focus events");Click(f,"navPause");int record=f.Snapshot.RecordIndex;f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.RecordIndex==record,"Paused ticks do not advance");
                    C<Button>(f,"navPlayDestination").PerformClick();f.PauseForFocusLoss();record=f.Snapshot.RecordIndex;f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.RecordIndex==record,"Focus loss pauses without resume");
                    C<ComboBox>(f,"navSeed").SelectedIndex=1;Click(f,"navReset");Need(f.Snapshot.Startup.StartupSeed==731&&f.Snapshot.MaximumMotionPolls==8192&&f.Snapshot.RecordIndex==0&&C<Label>(f,"navPending").Text.Contains("pending"),"Reset retains long applied context");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.StartupSeed==0,"Enter applies seed");C<ComboBox>(f,"navSeed").SelectedIndex=0;f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.StartupSeed==0,"Held Enter ignored");f.StudyKey(Keys.Enter,false);
                }
            });
            check("Detour long completion bounds virtual history and frees initialized heap",delegate
            {
                using(var f=new PracticeInitializedNavigationStudy(programs,true))
                {
                    f.Show(owner);Application.DoEvents();C<ComboBox>(f,"navSeed").SelectedIndex=1;Click(f,"navLoad");Play(f,"navPlayEnd");Need(f.Snapshot.MotionPolls==8192&&f.Snapshot.IsReleased&&f.Snapshot.FleetPosition==new Point(530,490)&&f.Snapshot.FirstDestinationPoll==4728&&f.Snapshot.NavigationClearedPoll==4729&&f.Snapshot.FirstEmptyQueuePoll==4791,"Seed0 complete source history");
                    Need(C<DataGridView>(f,"navTrace").VirtualMode&&C<DataGridView>(f,"navTrace").Rows.Count==192&&!C<Button>(f,"navPlayEnd").Enabled&&!C<Button>(f,"navPause").Enabled&&f.Snapshot.Startup.LiveAllocations==0,"Bounded completed inspection");
                }
            });
            check("Detour minimum scrolling fixed Pause Close and exit during playback are clean",delegate
            {
                using(var f=new PracticeInitializedNavigationStudy(programs,true))
                {
                    f.Show(owner);Application.DoEvents();Click(f,"navPrepare");Click(f,"nav32");f.ClientSize=new Size(960,650);C<NumericUpDown>(f,"navRuntime").Value=14;var details=C<TextBox>(f,"navDetails");details.Focus();C<Panel>(f,"navScroll").ScrollControlIntoView(details);Application.DoEvents();Need(details.ReadOnly&&details.Text.Contains("Runtime fleet 14"),"Scrolled runtime inspection");
                    foreach(string name in new[]{"navPause","navClose"}){var c=C<Button>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Fixed footer "+name);}
                    C<Button>(f,"navPlayDestination").PerformClick();f.StudyTick();C<DataGridView>(f,"navTrace").CurrentCell=null;Click(f,"navClose");f.StudyTick();Need(f.IsDisposed||!f.Visible,"No post-disposal timer failure");
                }
            });
        }
        static void Save(Form f,string output,string name){Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(Path.Combine(output,name+".png"),System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            try{Directory.CreateDirectory(output);using(var f=new PracticeInitializedNavigationStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs"),true)){f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,output,"01-prepared-long");Click(f,"navPrepare");for(int n=0;n<4;n++)Click(f,"nav32");Save(f,output,"02-detour-travel");Play(f,"navPlayDestination");Save(f,output,"03-position-at-destination");Play(f,"navPlayQueue");Save(f,output,"04-navigation-and-queue-retired");Play(f,"navPlayBoundary");Save(f,output,"05-post-arrival-wait");Play(f,"navPlayBoundary");Save(f,output,"06-exact-deadline-held");Play(f,"navPlayBoundary");Save(f,output,"07-cached-point-emitted");f.ClientSize=new Size(960,650);C<NumericUpDown>(f,"navRuntime").Value=14;C<TextBox>(f,"navDetails").Focus();C<Panel>(f,"navScroll").AutoScrollPosition=new Point(0,C<Panel>(f,"navScroll").VerticalScroll.Maximum);Save(f,output,"08-minimum-runtime14");f.ClientSize=new Size(1240,940);C<ComboBox>(f,"navSeed").SelectedIndex=1;Click(f,"navLoad");Play(f,"navPlayDestination");C<Button>(f,"navClose").Focus();C<Panel>(f,"navScroll").AutoScrollPosition=Point.Empty;f.PerformLayout();Save(f,output,"09-seed0-position");Play(f,"navPlayEnd");Save(f,output,"10-seed0-released");f.Close();}return 0;}catch(Exception e){File.WriteAllText(Path.Combine(output,"Error.txt"),e.ToString());return 1;}
        }
    }
}
