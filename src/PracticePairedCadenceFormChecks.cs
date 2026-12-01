using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticePairedCadenceFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool condition,string message){if(!condition)throw new Exception(message);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        static void Play(PracticePairedClockStudy f,string name)
        {
            Need(C<Button>(f,name).Enabled,"Enabled cadence action "+name);C<Button>(f,name).PerformClick();int ticks=0;
            while(f.IsPlaying){f.StudyTick();if(++ticks>140)throw new Exception("Cadence playback exceeded bounded ticks");}
            Application.DoEvents();Need(!C<Label>(f,"clockPairStatus").Text.StartsWith("Study stopped:"),"No hidden cadence error");
        }
        static void Load(PracticePairedClockStudy f,int terrain,int seed=0)
        {C<ComboBox>(f,"clockPairSeed").SelectedIndex=seed;C<ComboBox>(f,"clockPairTerrain").SelectedIndex=terrain;C<ComboBox>(f,"clockPairProfile").SelectedIndex=3;Click(f,"clockPairLoad");Click(f,"clockPairPrepare");}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("40ms direct entry preserves initial copy then exposes equality emission and later movement separately",delegate
            {
                Need(owner.Controls.Find("openPairedCadenceStudy",true).Length==1&&owner.Controls.Find("openPairedClockStudy",true).Length==1,"Separate direct entries retained");
                using(var f=new PracticePairedClockStudy(programs,true))
                {
                    f.Show(owner);Application.DoEvents();Need(f.Snapshot.FrameLimit==1024&&f.Snapshot.WorldFrames==0&&!f.IsPlaying&&C<ComboBox>(f,"clockPairProfile").SelectedIndex==3,"No automatic cadence playback");
                    Load(f,0);Need(C<Button>(f,"clockPair65").Text=="Watch to frame 865","Applied dynamic milestone");
                    Play(f,"clockPair64");Need(f.Snapshot.WorldFrames==864&&f.Snapshot.Fleet(16).Goal==3,"Before aligned equality");
                    Play(f,"clockPair65");Need(f.Snapshot.WorldFrames==865&&f.Snapshot.BodyClock.GameMilliseconds==46905&&f.Snapshot.Fleet(16).Goal==3,"Strict equality held");
                    Play(f,"clockPair68");Need(f.Snapshot.WorldFrames==897&&f.Snapshot.Fleet(16).Goal==4&&f.Snapshot.Fleet(16).FirstWaypoint==new Point(250,0)&&
                        f.Snapshot.Fleet(16).Position==new Point(230,420)&&f.Snapshot.Fleet(17).Position==new Point(230,250),"Emitted without movement");
                    Play(f,"clockPairMove");Need(f.Snapshot.WorldFrames==916&&f.Snapshot.Fleet(16).Position==new Point(230,418)&&f.Snapshot.Fleet(17).Position==new Point(227,252),"Later scheduler visit");
                }
            });
            check("40ms copied obstacle reaches replan and first detour for both seeds then releases bounded1024 history",delegate
            {
                foreach(int seed in new[]{0,1})using(var f=new PracticePairedClockStudy(programs,true))
                {
                    f.Show(owner);Application.DoEvents();Load(f,1,seed);Play(f,"clockPairNav");
                    Need(f.Snapshot.WorldFrames==917&&f.Snapshot.Fleet(16).NavigationFlag==1,"First source navigation change");
                    Play(f,"clockPairMove");Need(f.Snapshot.WorldFrames==948,"First obstacle detour movement");
                    Need(f.Snapshot.Fleet(16).Position==(seed==0?new Point(232,420):new Point(242,200)),"Original seed-specific detour position");
                    Play(f,"clockPairEnd");Need(f.Snapshot.WorldFrames==1024&&f.Snapshot.IsReleased&&f.Snapshot.Startup.LiveAllocations==0&&
                        f.Snapshot.Startup.FreedAllocations==16250&&C<DataGridView>(f,"clockPairTrace").RowCount==192,"Finite released cadence history");
                    f.ClientSize=new Size(960,650);var details=C<TextBox>(f,"clockPairDetails");details.Focus();C<Panel>(f,"clockPairScroll").ScrollControlIntoView(details);Application.DoEvents();
                    foreach(string id in new[]{"clockPairPause","clockPairClose"}){var c=C<Button>(f,id);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Fixed cadence footer "+id);}
                }
            });
            check("40ms focus pause history pending edits reset and profile switching retain the applied contract",delegate
            {
                using(var f=new PracticePairedClockStudy(programs,true))
                {
                    f.Show(owner);Application.DoEvents();Load(f,1);C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Cadence actively playing");f.PauseForFocusLoss();int frame=f.Snapshot.WorldFrames;f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.WorldFrames==frame,"No focus autoresume");
                    var applied=f.Snapshot;C<ComboBox>(f,"clockPairActor").SelectedIndex=1;C<DataGridView>(f,"clockPairTrace").CurrentCell=C<DataGridView>(f,"clockPairTrace").Rows[0].Cells[0];
                    Need(Object.ReferenceEquals(applied,f.Snapshot)&&C<Label>(f,"clockPairViewed").Text.Contains("historical frame 0"),"History is view-only");
                    C<Button>(f,"clockPairEnd").PerformClick();C<ComboBox>(f,"clockPairSeed").SelectedIndex=1;C<ComboBox>(f,"clockPairProfile").SelectedIndex=1;Need(!f.IsPlaying,"Pending edits pause");Click(f,"clockPairReset");
                    Need(f.Snapshot.FrameLimit==1024&&f.Snapshot.Startup.StartupSeed==731&&C<Label>(f,"clockPairPending").Text.Contains("pending"),"Reset retains applied40ms/pending edits");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.FrameLimit==256&&f.Snapshot.Startup.StartupSeed==0&&C<Button>(f,"clockPair65").Text=="Watch to frame 65","Explicit load restores older profile contract");
                    C<ComboBox>(f,"clockPairProfile").SelectedIndex=3;f.StudyKey(Keys.Enter,true);Need(f.Snapshot.FrameLimit==256,"Held Enter suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.FrameLimit==1024,"New Enter edge applies cadence");f.StudyKey(Keys.Enter,false);
                }
            });
            check("40ms active Close and Dispose ignore queued ticks and null history without UI thread exceptions",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    foreach(bool dispose in new[]{false,true})using(var f=new PracticePairedClockStudy(programs,true))
                    {
                        f.Show(owner);Application.DoEvents();Click(f,"clockPairPrepare");C<Button>(f,"clockPairEnd").PerformClick();f.StudyTick();Need(f.IsPlaying,"Assert active immediately before cadence exit");
                        if(dispose)f.Dispose();else Click(f,"clockPairClose");f.StudyTick();Application.DoEvents();Need(f.IsDisposed&&!f.IsPlaying,"Clean cadence exit/queuedtick");
                    }
                    using(var f=new PracticePairedClockStudy(programs,true)){f.Show(owner);Application.DoEvents();C<DataGridView>(f,"clockPairTrace").CurrentCell=null;f.Close();f.StudyTick();Need(f.IsDisposed,"Null history cadence exit");}
                    Need(errors==0,"No swallowed UI thread exception");
                }
                finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form form,string output,string name)
        {Application.DoEvents();using(var b=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(b,new Rectangle(Point.Empty,form.Size));b.Save(Path.Combine(output,name+".png"),System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            try
            {
                Directory.CreateDirectory(output);using(var f=new PracticePairedClockStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs"),true))
                {
                    f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,output,"01-cadence-initial");
                    Load(f,0);Play(f,"clockPair64");Save(f,output,"02-before-equality864");Play(f,"clockPair65");Save(f,output,"03-equality865");Play(f,"clockPair68");Save(f,output,"04-emission897-no-movement");
                    Play(f,"clockPairMove");Save(f,output,"05-first-clear-movement916");Load(f,1);Play(f,"clockPairNav");Save(f,output,"06-obstacle-navigation917");Play(f,"clockPairMove");Save(f,output,"07-first-detour948");
                    f.ClientSize=new Size(960,650);C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,"08-minimum-top");
                    C<TextBox>(f,"clockPairDetails").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=new Point(0,C<Panel>(f,"clockPairScroll").VerticalScroll.Maximum);Save(f,output,"09-minimum-details");
                    f.ClientSize=new Size(1240,940);Play(f,"clockPairEnd");C<Button>(f,"clockPairClose").Focus();C<Panel>(f,"clockPairScroll").AutoScrollPosition=Point.Empty;Save(f,output,"10-released1024");
                    Load(f,1,1);Play(f,"clockPairMove");Save(f,output,"11-seed0-detour948");f.Close();
                }
                return 0;
            }
            catch(Exception exception){File.WriteAllText(Path.Combine(output,"Error.txt"),exception.ToString());return 1;}
        }
    }
}
