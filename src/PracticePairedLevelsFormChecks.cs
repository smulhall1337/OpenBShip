using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticePairedLevelsFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool condition,string message){if(!condition)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Play(PracticePairedClockStudy f,string name)
        {
            Need(C<Button>(f,name).Enabled,"Enabled intermediate action "+name);C<Button>(f,name).PerformClick();int ticks=0;
            while(f.IsPlaying){f.StudyTick();if(++ticks>140)throw new Exception("Bounded intermediate playback exceeded140ticks");}
            Application.DoEvents();Need(!C<Label>(f,"clockPairStatus").Text.StartsWith("Study stopped:"),"No hidden intermediate error");
        }
        static void Load(PracticePairedClockStudy f,int level,int terrain,int seed=0)
        {C<ComboBox>(f,"clockPairSeed").SelectedIndex=seed;C<ComboBox>(f,"clockPairTerrain").SelectedIndex=terrain;C<ComboBox>(f,"clockPairProfile").SelectedIndex=level+4;Click(f,"clockPairLoad");Click(f,"clockPairPrepare");}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Both intermediate difficulty controls expose actual weights equality emission and later movement",delegate
            {
                foreach(int level in new[]{1,2})using(var f=new PracticePairedClockStudy(programs,true,level))
                {
                    f.Show(owner);Application.DoEvents();Need(f.Snapshot.Startup.Difficulty==level&&C<ComboBox>(f,"clockPairProfile").SelectedIndex==level+4&&!f.IsPlaying,"Applied intermediate initial context");Load(f,level,0);
                    Need(C<Button>(f,"clockPair64").Text=="Watch to frame 65"&&C<Button>(f,"clockPair65").Text=="Watch to frame "+(level==1?465:265),"Dynamic intermediate milestones");
                    Play(f,"clockPair64");Need(f.Snapshot.Fleet(16).Deadline==(level==1?30905:22905)&&C<Label>(f,"clockPairSummary").Text.Contains(level==1?"16000 / 5000 / 20000":"8000 / 2500 / 10000"),"Actual copied original weights");
                    Play(f,"clockPair65");Need(f.Snapshot.WorldFrames==(level==1?465:265)&&f.Snapshot.BodyClock.GameMilliseconds==f.Snapshot.Fleet(16).Deadline&&f.Snapshot.PhaseCounter%32!=0&&f.Snapshot.Fleet(16).Goal==3,"Unaligned equality held");
                    Play(f,"clockPair68");Need(f.Snapshot.WorldFrames==(level==1?481:289)&&f.Snapshot.Fleet(16).Goal==4&&f.Snapshot.Fleet(16).Position==new Point(230,420)&&f.Snapshot.Fleet(17).Position==new Point(230,250),"Emission and point before movement");
                    Play(f,"clockPairMove");Need(f.Snapshot.WorldFrames==(level==1?507:318)&&f.Snapshot.Fleet(16).Position==new Point(230,418)&&f.Snapshot.Fleet(17).Position==new Point(227,252),"Original later scheduler admission");
                }
            });
            check("Intermediate copied obstacles and both seeds reach navigation detour bounded history and released lifecycle",delegate
            {
                foreach(int level in new[]{1,2})foreach(int seed in new[]{0,1})using(var f=new PracticePairedClockStudy(programs,true,level))
                {
                    f.Show(owner);Application.DoEvents();Load(f,level,1,seed);Play(f,"clockPairNav");Need(f.Snapshot.WorldFrames==(level==1?508:319)&&f.Snapshot.Fleet(16).NavigationFlag==1,"Original intermediate route start");
                    Play(f,"clockPairMove");Need(f.Snapshot.WorldFrames==(level==1?538:349)&&f.Snapshot.Fleet(16).Position==(seed==0?new Point(232,420):new Point(242,200)),"Original intermediate first detour");
                    Play(f,"clockPairEnd");Need(f.Snapshot.WorldFrames==1024&&f.Snapshot.IsReleased&&f.Snapshot.Startup.Difficulty==level&&f.Snapshot.Startup.LiveAllocations==0&&f.Snapshot.Startup.FreedAllocations==16250&&C<DataGridView>(f,"clockPairTrace").RowCount==192,"Release all intermediate leases with bounded history");
                    f.ClientSize=new Size(960,650);var details=C<TextBox>(f,"clockPairDetails");details.Focus();C<Panel>(f,"clockPairScroll").ScrollControlIntoView(details);Application.DoEvents();
                    foreach(string id in new[]{"clockPairPause","clockPairClose"}){var c=C<Button>(f,id);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Fixed intermediate footer "+id);}
                }
            });
            check("Intermediate settings remain pending until explicit load and preserve reset focus history and confirmation edges",delegate
            {
                foreach(int level in new[]{1,2})using(var f=new PracticePairedClockStudy(programs,true,level))
                {
                    f.Show(owner);Application.DoEvents();Click(f,"clockPairPrepare");C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Intermediate active playback");f.PauseForFocusLoss();int frame=f.Snapshot.WorldFrames;f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.WorldFrames==frame,"Focus no autoresume");
                    var applied=f.Snapshot;C<ComboBox>(f,"clockPairActor").SelectedIndex=1;C<DataGridView>(f,"clockPairTrace").CurrentCell=C<DataGridView>(f,"clockPairTrace").Rows[0].Cells[0];Need(Object.ReferenceEquals(applied,f.Snapshot),"View-only intermediate history");
                    C<ComboBox>(f,"clockPairSeed").SelectedIndex=1;C<ComboBox>(f,"clockPairProfile").SelectedIndex=4;Click(f,"clockPairReset");Need(f.Snapshot.Startup.Difficulty==level&&f.Snapshot.Startup.StartupSeed==731&&f.Snapshot.RecordIndex==0&&C<Label>(f,"clockPairPending").Text.Contains("pending"),"Reset applied level with pending raw3");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.Difficulty==3&&f.Snapshot.Startup.StartupSeed==0&&f.Snapshot.Startup.CopyWeights()[0]==4000,"Fresh edge loads previous raw3");
                    C<ComboBox>(f,"clockPairProfile").SelectedIndex=level+4;f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.Difficulty==3,"Held confirmation suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.Difficulty==level&&f.Snapshot.Startup.CopyWeights()[0]==(level==1?16000:8000),"Released edge loads intermediate level");f.StudyKey(Keys.Enter,false);
                    C<ComboBox>(f,"clockPairProfile").SelectedIndex=3;Click(f,"clockPairLoad");Need(f.Snapshot.Startup.Difficulty==0&&f.Snapshot.FrameLimit==1024,"Baseline cadence preserved");C<ComboBox>(f,"clockPairProfile").SelectedIndex=1;Click(f,"clockPairLoad");Need(f.Snapshot.FrameLimit==256&&f.Snapshot.Startup.Difficulty==0,"Old clock family preserved");
                }
            });
            check("Intermediate active Close Dispose queued ticks and null history produce no UI thread exception",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    foreach(int level in new[]{1,2})foreach(bool dispose in new[]{false,true})using(var f=new PracticePairedClockStudy(programs,true,level))
                    {
                        f.Show(owner);Application.DoEvents();Click(f,"clockPairPrepare");C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Assert intermediate active before exit");
                        if(dispose)f.Dispose();else Click(f,"clockPairClose");f.StudyTick();Application.DoEvents();Need(f.IsDisposed&&!f.IsPlaying,"Clean intermediate exit and queued tick");
                    }
                    using(var f=new PracticePairedClockStudy(programs,true,2)){f.Show(owner);Application.DoEvents();C<DataGridView>(f,"clockPairTrace").CurrentCell=null;f.Close();f.StudyTick();Need(f.IsDisposed,"Null history intermediate close");}
                    Need(errors==0,"No swallowed intermediate thread exception");
                }
                finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form f,string output,string name)
        {Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(Path.Combine(output,name+".png"),System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            try
            {
                Directory.CreateDirectory(output);foreach(int level in new[]{1,2})using(var f=new PracticePairedClockStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs"),true,level))
                {
                    string p="raw"+level+"-";f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,output,p+"01-initial");
                    Load(f,level,0);Play(f,"clockPair64");Save(f,output,p+"02-wait65");Play(f,"clockPair65");Save(f,output,p+"03-unaligned-equality");Play(f,"clockPair68");Save(f,output,p+"04-emission");Play(f,"clockPairMove");Save(f,output,p+"05-first-movement");
                    Load(f,level,1);Play(f,"clockPairNav");Save(f,output,p+"06-navigation");Play(f,"clockPairMove");Save(f,output,p+"07-detour");
                    f.ClientSize=new Size(960,650);C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,p+"08-minimum-top");
                    C<TextBox>(f,"clockPairDetails").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=new Point(0,C<Panel>(f,"clockPairScroll").VerticalScroll.Maximum);Save(f,output,p+"09-minimum-details");
                    f.ClientSize=new Size(1240,940);Play(f,"clockPairEnd");C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,p+"10-released1024");Load(f,level,1,1);Play(f,"clockPairMove");Save(f,output,p+"11-seed0-detour");f.Close();
                }
                return 0;
            }
            catch(Exception exception){File.WriteAllText(Path.Combine(output,"Error.txt"),exception.ToString());return 1;}
        }
    }
}
