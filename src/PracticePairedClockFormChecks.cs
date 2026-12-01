using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticePairedClockFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool condition,string message){if(!condition)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        internal static void Drive(PracticePairedClockStudy f)
        {int ticks=0;while(f.IsPlaying){f.StudyTick();if(++ticks>40)throw new Exception("Clocked playback exceeded40ticks");}Application.DoEvents();Need(!C<Label>(f,"clockPairStatus").Text.StartsWith("Study stopped:"),"No hidden clocked-study error");}
        static void Play(PracticePairedClockStudy f,string name){Need(C<Button>(f,name).Enabled,"Enabled playback action "+name);C<Button>(f,name).PerformClick();Drive(f);}
        static void Profile(PracticePairedClockStudy f,int value,int terrain=1,int seed=0)
        {C<ComboBox>(f,"clockPairProfile").SelectedIndex=value;C<ComboBox>(f,"clockPairTerrain").SelectedIndex=terrain;C<ComboBox>(f,"clockPairSeed").SelectedIndex=seed;Click(f,"clockPairLoad");Click(f,"clockPairPrepare");}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Clocked pair direct entry shows AI body sample and prior delta before zero reset",delegate
            {
                Need(owner.Controls.Find("openPairedClockStudy",true).Length==1,"Direct Recovered maps clock entry");
                using(var f=new PracticePairedClockStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Need(f.Snapshot.WorldFrames==0&&!C<Button>(f,"clockPair65").Enabled,"No automatic clock or AI playback");
                    Click(f,"clockPairPrepare");Play(f,"clockPair64");Need(f.Snapshot.WorldFrames==64&&f.Snapshot.PhaseCounter==95,"Before repeated sample");
                    Click(f,"clockPairStep");var s=f.Snapshot;
                    Need(s.WorldFrames==65&&s.BodyClock.GameMilliseconds==75345&&s.BodyClock.DeltaMilliseconds==1000&&s.Clock.GameMilliseconds==1&&s.Clock.DeltaMilliseconds==1&&s.Fleet(16).Deadline==107345,"Original body-versus-after clock and AI deadline");
                    var grid=C<DataGridView>(f,"clockPairClocks");Need(grid.ReadOnly&&grid.RowCount==3&&Convert.ToUInt32(grid.Rows[1].Cells[3].Value)==75345&&Convert.ToUInt32(grid.Rows[2].Cells[3].Value)==1,"Separate readable body/after cells");
                    Click(f,"clockPairStep");Need(f.Snapshot.BodyClock.DeltaMilliseconds==1&&f.Snapshot.Clock.DeltaMilliseconds==77344,"Next body's delta remains the old reset value");
                }
            });
            check("Clocked pause holds active updates while the header runs then shifts owner wait equality and emission",delegate
            {
                using(var f=new PracticePairedClockStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Profile(f,2);Play(f,"clockPair65");
                    Need(f.Snapshot.WorldFrames==65&&f.Snapshot.ActivePolls==64&&f.Snapshot.PauseWord==-32768&&f.Snapshot.PhaseCounter==95&&!f.Snapshot.DriverCalled&&f.Snapshot.HeaderCalled,"Paused frame still runs header");
                    Click(f,"clockPairStep");Need(f.Snapshot.ActivePolls==64&&f.Snapshot.BodyClock.DeltaMilliseconds==1,"Held AI with changing clock");Play(f,"clockPair68");
                    Need(f.Snapshot.ActivePolls==65&&f.Snapshot.PhaseCounter==96&&f.Snapshot.Fleet(16).Deadline==111345,"Resume at source owner phase");
                    Play(f,"clockPairOwner");Need(f.Snapshot.WorldFrames==100&&f.Snapshot.BodyClock.GameMilliseconds==111345&&f.Snapshot.Fleet(16).Goal==3,"Shifted aligned equality holds");
                    Play(f,"clockPairOwner");Need(f.Snapshot.WorldFrames==132&&f.Snapshot.Fleet(16).Goal==4&&f.Snapshot.Fleet(17).Position==new Point(227,252),"Emission precedes same-frame movement");
                }
            });
            check("Continuous clocked owner visits choose source tasks and targets before waiting and first movement",delegate
            {
                using(var f=new PracticePairedClockStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Profile(f,0,0);Play(f,"clockPairOwner");
                    Need(f.Snapshot.WorldFrames==1&&f.Snapshot.Fleet(16).TaskKind==2&&f.Snapshot.Fleet(16).Goal==1&&f.Snapshot.RouteUiRequests==2,"First actual task pushes at phase32");
                    Play(f,"clockPairOwner");Need(f.Snapshot.WorldFrames==33&&f.Snapshot.Fleet(16).Goal==2&&f.Snapshot.Fleet(16).Destination==new Point(250,0),"Actual shared RNG target selection");
                    Play(f,"clockPairOwner");Need(f.Snapshot.WorldFrames==65&&f.Snapshot.Fleet(16).Goal==3,"Wait under real phase progression");
                    Play(f,"clockPairOwner");Need(f.Snapshot.WorldFrames==97&&f.Snapshot.Fleet(16).Goal==3,"Original strict deadline equality");
                    Play(f,"clockPairOwner");Need(f.Snapshot.WorldFrames==129&&f.Snapshot.Fleet(16).Position==new Point(230,418)&&f.Snapshot.Fleet(17).Position==new Point(227,252),"Both first movements after owner emission");
                }
            });
            check("Clocked playback pause focus history pending edits reset and Enter edges retain applied inputs",delegate
            {
                using(var f=new PracticePairedClockStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Click(f,"clockPairPrepare");C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Playback active");Click(f,"clockPairPause");int frame=f.Snapshot.WorldFrames;f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.WorldFrames==frame,"Paused ticks do not advance");
                    C<Button>(f,"clockPairEnd").PerformClick();f.PauseForFocusLoss();f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.WorldFrames==frame,"Focus loss never automatically resumes");
                    var applied=f.Snapshot;C<ComboBox>(f,"clockPairActor").SelectedIndex=1;C<DataGridView>(f,"clockPairTrace").CurrentCell=C<DataGridView>(f,"clockPairTrace").Rows[0].Cells[0];
                    Need(Object.ReferenceEquals(applied,f.Snapshot)&&C<Label>(f,"clockPairViewed").Text.Contains("historical frame 0"),"View-only actor/history");
                    C<Button>(f,"clockPairEnd").PerformClick();C<ComboBox>(f,"clockPairProfile").SelectedIndex=2;Need(!f.IsPlaying,"Profile edit pauses");C<ComboBox>(f,"clockPairSeed").SelectedIndex=1;C<ComboBox>(f,"clockPairTerrain").SelectedIndex=0;Click(f,"clockPairReset");
                    Need(f.Snapshot.Startup.StartupSeed==731&&f.Snapshot.Profile==PracticePairedClockProfile.RepeatedSample&&f.Snapshot.TerrainProfile==PracticeIntentTerrainProfile.SingleCopiedObstacle&&f.Snapshot.RecordIndex==0&&C<Label>(f,"clockPairPending").Text.Contains("pending"),"Applied reset retains pending edits");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.StartupSeed==0&&f.Snapshot.Profile==PracticePairedClockProfile.RepeatedAndPaused&&f.Snapshot.TerrainProfile==PracticeIntentTerrainProfile.Clear,"Enter applies chosen copy");
                    C<ComboBox>(f,"clockPairSeed").SelectedIndex=0;f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.StartupSeed==0,"Held Enter suppressed");f.StudyKey(Keys.Enter,false);
                }
            });
            check("Clocked completion bounds history frees heap and closes cleanly while playback is actually active",delegate
            {
                using(var f=new PracticePairedClockStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Profile(f,2,1,1);Play(f,"clockPairEnd");
                    Need(f.Snapshot.IsReleased&&f.Snapshot.WorldFrames==256&&f.Snapshot.ActivePolls==253&&f.Snapshot.PhaseCounter==284&&f.Snapshot.Startup.LiveAllocations==0,"Original clocked cleanup");
                    Need(C<DataGridView>(f,"clockPairTrace").VirtualMode&&C<DataGridView>(f,"clockPairTrace").RowCount==192&&!C<Button>(f,"clockPairEnd").Enabled&&!C<Button>(f,"clockPairPause").Enabled,"Bounded completed history");
                    f.ClientSize=new Size(960,650);var details=C<TextBox>(f,"clockPairDetails");details.Focus();C<Panel>(f,"clockPairScroll").ScrollControlIntoView(details);Application.DoEvents();Need(details.ReadOnly,"Readonly scrolling details");
                    foreach(string name in new[]{"clockPairPause","clockPairClose"}){var c=C<Button>(f,name);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Fixed footer "+name);}
                    Click(f,"clockPairReset");Click(f,"clockPairPrepare");C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Assert active immediately before close,without clearing history");
                    Click(f,"clockPairClose");f.StudyTick();Application.DoEvents();Need(f.IsDisposed&&!f.IsPlaying,"Clean active-playback exit and queued-tick no-op");
                }
                using(var f=new PracticePairedClockStudy(programs)){f.Show(owner);Application.DoEvents();C<DataGridView>(f,"clockPairTrace").CurrentCell=null;f.Close();f.StudyTick();Need(f.IsDisposed,"Null-history exit");}
            });
        }
        static void Save(Form f,string output,string name){Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(Path.Combine(output,name+".png"),System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            try
            {
                Directory.CreateDirectory(output);using(var f=new PracticePairedClockStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs")))
                {
                    f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,output,"01-initial");
                    Click(f,"clockPairPrepare");Play(f,"clockPairOwner");Save(f,output,"02-first-owner1");Play(f,"clockPair64");Save(f,output,"03-before-repeat64");
                    Click(f,"clockPairStep");Save(f,output,"04-repeat65-body-before-reset");Click(f,"clockPairStep");Save(f,output,"05-next-body-delta1");
                    Play(f,"clockPairOwner");Save(f,output,"06-emission97-and-collision");Click(f,"clockPairStep");Click(f,"clockPairStep");Save(f,output,"07-clocked-route99");
                    Profile(f,2);Play(f,"clockPair65");Save(f,output,"08-paused65");Play(f,"clockPair68");Save(f,output,"09-resumed68");Play(f,"clockPairOwner");Save(f,output,"10-shifted-equality100");
                    f.ClientSize=new Size(960,650);C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,"11-minimum-top");
                    C<TextBox>(f,"clockPairDetails").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=new Point(0,C<Panel>(f,"clockPairScroll").VerticalScroll.Maximum);Save(f,output,"12-minimum-details");
                    f.ClientSize=new Size(1240,940);Profile(f,0,0);Play(f,"clockPair64");Play(f,"clockPairOwner");Play(f,"clockPairOwner");
                    C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,"13-baseline-equality97");
                    Play(f,"clockPairOwner");C<ComboBox>(f,"clockPairActor").SelectedIndex=1;Save(f,output,"14-baseline-first-movement129");Play(f,"clockPairEnd");Save(f,output,"15-released256");f.Close();
                }
                return 0;
            }
            catch(Exception exception){File.WriteAllText(Path.Combine(output,"Error.txt"),exception.ToString());return 1;}
        }
    }
}
