using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticePairedDifficultyFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool condition,string message){if(!condition)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Play(PracticePairedClockStudy f,string name)
        {
            Need(C<Button>(f,name).Enabled,"Enabled difficulty action "+name);C<Button>(f,name).PerformClick();int ticks=0;
            while(f.IsPlaying){f.StudyTick();if(++ticks>140)throw new Exception("Bounded difficulty playback exceeded140ticks");}
            Application.DoEvents();Need(!C<Label>(f,"clockPairStatus").Text.StartsWith("Study stopped:"),"No hidden difficulty error");
        }
        static void Load(PracticePairedClockStudy f,int terrain,int seed=0)
        {C<ComboBox>(f,"clockPairSeed").SelectedIndex=seed;C<ComboBox>(f,"clockPairTerrain").SelectedIndex=terrain;C<ComboBox>(f,"clockPairProfile").SelectedIndex=4;Click(f,"clockPairLoad");Click(f,"clockPairPrepare");}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Difficulty direct entry exposes copied original weights and distinguishes unaligned equality from owner emission",delegate
            {
                Need(owner.Controls.Find("openPairedDifficultyStudy",true).Length==1&&owner.Controls.Find("openPairedCadenceStudy",true).Length==1,"Both rawdifficulty and baseline entries");
                using(var f=new PracticePairedClockStudy(programs,true,3))
                {
                    f.Show(owner);Application.DoEvents();Need(f.Snapshot.WorldFrames==0&&f.Snapshot.Startup.Difficulty==3&&!f.IsPlaying&&C<ComboBox>(f,"clockPairProfile").SelectedIndex==4,"Prepared raw3 without playback");
                    Load(f,0);Need(C<Button>(f,"clockPair64").Text=="Watch to frame 65"&&C<Button>(f,"clockPair65").Text=="Watch to frame 165","Raw3 milestones");
                    Play(f,"clockPair64");Need(f.Snapshot.WorldFrames==65&&f.Snapshot.Fleet(16).Deadline==18905&&C<Label>(f,"clockPairSummary").Text.Contains("4000 / 1250 / 5000"),"Source-scaled wait weights readable");
                    Play(f,"clockPairOwner");Play(f,"clockPairOwner");Play(f,"clockPairOwner");Need(f.Snapshot.WorldFrames==161&&f.Snapshot.Fleet(16).Goal==3&&f.Snapshot.PhaseCounter%32==0,"Aligned before deadline");
                    Play(f,"clockPair65");Need(f.Snapshot.WorldFrames==165&&f.Snapshot.BodyClock.GameMilliseconds==18905&&f.Snapshot.PhaseCounter%32!=0&&f.Snapshot.Fleet(16).Goal==3,"Unaligned equality held");
                    Play(f,"clockPair68");Need(f.Snapshot.WorldFrames==193&&f.Snapshot.Fleet(16).Goal==4&&f.Snapshot.Fleet(16).Position==new Point(230,420)&&f.Snapshot.Fleet(17).Position==new Point(230,250),"Emission before movement");
                    Play(f,"clockPairMove");Need(f.Snapshot.WorldFrames==223&&f.Snapshot.Fleet(16).Position==new Point(230,418)&&f.Snapshot.Fleet(17).Position==new Point(227,252),"Actual later scheduler visit");
                }
            });
            check("Raw3 copied obstacle reaches scaled route deadline and first detour then preserves bounded released history",delegate
            {
                foreach(int seed in new[]{0,1})using(var f=new PracticePairedClockStudy(programs,true,3))
                {
                    f.Show(owner);Application.DoEvents();Load(f,1,seed);Play(f,"clockPairNav");Need(f.Snapshot.WorldFrames==224&&f.Snapshot.Fleet(16).NavigationFlag==1&&f.Snapshot.Fleet(16).Deadline==25265,"Scaled route starts224");
                    Play(f,"clockPairMove");Need(f.Snapshot.WorldFrames==255&&f.Snapshot.Fleet(16).Position==(seed==0?new Point(232,420):new Point(242,200)),"Original first raw3 detour for seed");
                    Play(f,"clockPairEnd");Need(f.Snapshot.WorldFrames==1024&&f.Snapshot.IsReleased&&f.Snapshot.Startup.Difficulty==3&&f.Snapshot.Startup.LiveAllocations==0&&f.Snapshot.Startup.FreedAllocations==16250&&C<DataGridView>(f,"clockPairTrace").RowCount==192,"Released raw3 cap and bounded history");
                    f.ClientSize=new Size(960,650);var details=C<TextBox>(f,"clockPairDetails");details.Focus();C<Panel>(f,"clockPairScroll").ScrollControlIntoView(details);Application.DoEvents();
                    foreach(string id in new[]{"clockPairPause","clockPairClose"}){var c=C<Button>(f,id);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Fixed difficulty footer "+id);}
                }
            });
            check("Difficulty profile edits focus history reset and Enter keep applied weights separate from pending inputs",delegate
            {
                using(var f=new PracticePairedClockStudy(programs,true,3))
                {
                    f.Show(owner);Application.DoEvents();Click(f,"clockPairPrepare");C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Raw3 active playback");f.PauseForFocusLoss();int frame=f.Snapshot.WorldFrames;f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.WorldFrames==frame,"No focus autoresume");
                    var applied=f.Snapshot;C<ComboBox>(f,"clockPairActor").SelectedIndex=1;C<DataGridView>(f,"clockPairTrace").CurrentCell=C<DataGridView>(f,"clockPairTrace").Rows[0].Cells[0];Need(Object.ReferenceEquals(applied,f.Snapshot),"View-only raw3 history");
                    C<ComboBox>(f,"clockPairSeed").SelectedIndex=1;C<ComboBox>(f,"clockPairProfile").SelectedIndex=3;Click(f,"clockPairReset");Need(f.Snapshot.Startup.Difficulty==3&&f.Snapshot.Startup.StartupSeed==731&&f.Snapshot.RecordIndex==0&&C<Label>(f,"clockPairPending").Text.Contains("pending"),"Reset retains applied raw3 and pending raw0");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.Difficulty==0&&f.Snapshot.Startup.StartupSeed==0&&f.Snapshot.Startup.CopyWeights()[0]==32000&&C<Button>(f,"clockPair65").Text=="Watch to frame 865","Explicit load restores raw0 clock contract");
                    C<ComboBox>(f,"clockPairProfile").SelectedIndex=4;f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.Difficulty==0,"Held confirmation suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Startup.Difficulty==3&&f.Snapshot.Startup.CopyWeights()[0]==4000,"New edge applies raw3");f.StudyKey(Keys.Enter,false);
                    C<ComboBox>(f,"clockPairProfile").SelectedIndex=1;Click(f,"clockPairLoad");Need(f.Snapshot.FrameLimit==256&&f.Snapshot.Startup.Difficulty==0,"Old repeated-sample family remains separate");
                }
            });
            check("Difficulty active Close Dispose queued ticks and null history remain safe without UI thread exceptions",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    foreach(bool dispose in new[]{false,true})using(var f=new PracticePairedClockStudy(programs,true,3))
                    {
                        f.Show(owner);Application.DoEvents();Click(f,"clockPairPrepare");C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Assert raw3 active immediately before exit");
                        if(dispose)f.Dispose();else Click(f,"clockPairClose");f.StudyTick();Application.DoEvents();Need(f.IsDisposed&&!f.IsPlaying,"Clean difficulty exit and queued tick");
                    }
                    using(var f=new PracticePairedClockStudy(programs,true,3)){f.Show(owner);Application.DoEvents();C<DataGridView>(f,"clockPairTrace").CurrentCell=null;f.Close();f.StudyTick();Need(f.IsDisposed,"Null history difficulty close");}
                    Need(errors==0,"No swallowed difficulty UI thread exception");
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
                Directory.CreateDirectory(output);using(var f=new PracticePairedClockStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs"),true,3))
                {
                    f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,output,"01-raw3-initial");
                    Load(f,0);Play(f,"clockPair64");Save(f,output,"02-wait65");Play(f,"clockPairOwner");Play(f,"clockPairOwner");Play(f,"clockPairOwner");Save(f,output,"03-aligned161-before-deadline");
                    Play(f,"clockPair65");Save(f,output,"04-unaligned-equality165");Play(f,"clockPair68");Save(f,output,"05-emission193");Play(f,"clockPairMove");Save(f,output,"06-first-movement223");
                    Load(f,1);Play(f,"clockPairNav");Save(f,output,"07-navigation224");Play(f,"clockPairMove");Save(f,output,"08-detour255");
                    f.ClientSize=new Size(960,650);C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,"09-minimum-top");
                    C<TextBox>(f,"clockPairDetails").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=new Point(0,C<Panel>(f,"clockPairScroll").VerticalScroll.Maximum);Save(f,output,"10-minimum-details");
                    f.ClientSize=new Size(1240,940);Play(f,"clockPairEnd");C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,"11-released1024");Load(f,1,1);Play(f,"clockPairMove");Save(f,output,"12-seed0-detour255");f.Close();
                }
                return 0;
            }
            catch(Exception exception){File.WriteAllText(Path.Combine(output,"Error.txt"),exception.ToString());return 1;}
        }
    }
}
