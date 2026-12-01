using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeVisibleOwnerFormChecks
    {
        static T C<T>(Form f,string id)where T:Control{return(T)f.Controls.Find(id,true)[0];}static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Click(Form f,string id){C<Button>(f,id).PerformClick();Application.DoEvents();}
        static void Play(PracticeVisibleOwnerStudy f,string id)
        {Need(C<Button>(f,id).Enabled,"Enabled visible action "+id);C<Button>(f,id).PerformClick();int ticks=0;while(f.IsPlaying){f.StudyTick();if(++ticks>40)throw new Exception("Visible playback exceeds closed prefix");}Application.DoEvents();Need(!C<Label>(f,"visibleOwnerStatus").Text.StartsWith("Study stopped:"),"No hidden visible prefix error");}
        static void Load(PracticeVisibleOwnerStudy f,int level,int seed=0){C<ComboBox>(f,"visibleOwnerLevel").SelectedIndex=level;C<ComboBox>(f,"visibleOwnerSeed").SelectedIndex=seed;Click(f,"visibleOwnerLoad");Click(f,"visibleOwnerPrepare");}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Visible owner direct entry and all four levels display source tasks members and readiness without firing",delegate
            {
                Need(owner.Controls.Find("openVisibleOwnerStudy",true).Length==1,"Direct visible owner entry");using(var f=new PracticeVisibleOwnerStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Need(f.Snapshot.Level==3&&!f.Snapshot.Prepared&&!f.IsPlaying,"Initial independent raw3 copy without playback");
                    foreach(int level in new[]{0,1,2,3})
                    {
                        Load(f,level);Need(C<Label>(f,"visibleOwnerStatus").Text.Contains("target placed"),"Placement prompt follows applied state");Click(f,"visibleOwnerStep");Need(C<Label>(f,"visibleOwnerStatus").Text=="Source frame 1 processed.","Manual step prompt follows source frame");var rows=C<DataGridView>(f,"visibleOwnerMembers").Rows;Need(rows.Count==4&&rows[0].Cells[3].Value.ToString()=="18"&&rows[0].Cells[4].Value.ToString()=="1"&&rows[1].Cells[4].Value.ToString()==(level<2?"0":"1")&&rows[3].Cells[3].Value.ToString()=="15","Original weapon/state table");
                        Need(f.Snapshot.Fleet(16).TaskKind==4&&f.Snapshot.Fleet(16).Goal==2&&f.Snapshot.Fleet(17).TaskKind==2&&C<TextBox>(f,"visibleOwnerDetails").Text.Contains("F17 contact: 0"),"Tracking and shared visibility feedback");
                        Play(f,"visibleOwnerSecond");Need(f.Snapshot.WorldFrames==33&&f.Snapshot.MemberValue(16,0,212)==(level==3?2:1)&&f.Snapshot.MemberValue(17,1,212)==(level==3?2:1),"Readiness transition on aligned second visit");
                        Play(f,"visibleOwnerEnd");Need(f.Snapshot.IsReleased&&f.Snapshot.Startup.LiveAllocations==0&&f.Snapshot.Startup.FreedAllocations==16250&&C<DataGridView>(f,"visibleOwnerTrace").Rows.Count==36&&!C<Button>(f,"visibleOwnerStep").Enabled,"Release instead of firing with complete bounded history");
                    }
                    Load(f,3,1);Play(f,"visibleOwnerSecond");Need(f.Snapshot.Seed==0&&f.Snapshot.Fleet(16).Destination==new Point(250,200),"Second copied original seed");
                }
            });
            check("Visible settings reset focus history and Enter retain applied inputs and suppress held confirmation",delegate
            {
                using(var f=new PracticeVisibleOwnerStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Click(f,"visibleOwnerPrepare");C<Button>(f,"visibleOwnerSecond").PerformClick();f.StudyTick();Need(f.IsPlaying,"Assert active before reset");Click(f,"visibleOwnerReset");Need(!f.IsPlaying&&f.Snapshot.RecordIndex==0&&!f.Snapshot.Prepared,"Explicit reset stops active playback");Click(f,"visibleOwnerPrepare");C<Button>(f,"visibleOwnerSecond").PerformClick();f.StudyTick();Need(f.IsPlaying,"Assert active before focus loss");f.PauseForFocusLoss();int frame=f.Snapshot.WorldFrames;f.StudyTick();Need(!f.IsPlaying&&f.Snapshot.WorldFrames==frame,"Focus does not autoresume");
                    var applied=f.Snapshot;C<ComboBox>(f,"visibleOwnerActor").SelectedIndex=1;C<DataGridView>(f,"visibleOwnerTrace").CurrentCell=C<DataGridView>(f,"visibleOwnerTrace").Rows[0].Cells[0];Need(Object.ReferenceEquals(applied,f.Snapshot)&&C<Label>(f,"visibleOwnerViewed").Text.Contains("Applied copy remains at frame 1"),"History is view-only");
                    C<ComboBox>(f,"visibleOwnerSeed").SelectedIndex=1;C<ComboBox>(f,"visibleOwnerLevel").SelectedIndex=0;Click(f,"visibleOwnerReset");Need(f.Snapshot.Level==3&&f.Snapshot.Seed==731&&f.Snapshot.RecordIndex==0&&C<Label>(f,"visibleOwnerPending").Text.Contains("pending"),"Reset retains applied visible inputs");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Level==0&&f.Snapshot.Seed==0,"Released edge loads selected context");C<ComboBox>(f,"visibleOwnerLevel").SelectedIndex=3;f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Level==0,"Held Enter suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.Snapshot.Level==3,"Fresh edge loads raw3");f.StudyKey(Keys.Enter,false);
                }
            });
            check("Visible prefix minimum layout keeps footer reachable and inspection controls scroll without changing state",delegate
            {
                using(var f=new PracticeVisibleOwnerStudy(programs))
                {
                    f.Show(owner);Application.DoEvents();Load(f,3);Play(f,"visibleOwnerSecond");var applied=f.Snapshot;f.ClientSize=new Size(960,650);C<TextBox>(f,"visibleOwnerDetails").Focus();C<Panel>(f,"visibleOwnerScroll").ScrollControlIntoView(C<TextBox>(f,"visibleOwnerDetails"));Application.DoEvents();
                    foreach(string id in new[]{"visibleOwnerPause","visibleOwnerClose"}){var c=C<Button>(f,id);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Fixed visible footer "+id);}
                    Need(C<Panel>(f,"visibleOwnerScroll").VerticalScroll.Visible&&C<DataGridView>(f,"visibleOwnerMembers").Columns.Count==7&&Object.ReferenceEquals(applied,f.Snapshot),"Scrollable read-only inspection");
                    C<ComboBox>(f,"visibleOwnerActor").SelectedIndex=1;Need(Object.ReferenceEquals(applied,f.Snapshot),"Local map choice leaves source selection/state unchanged");
                }
            });
            check("Visible active Close Dispose null history and queued ticks do not raise a UI thread exception",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try
                {
                    foreach(bool dispose in new[]{false,true})using(var f=new PracticeVisibleOwnerStudy(programs))
                    {f.Show(owner);Application.DoEvents();Click(f,"visibleOwnerPrepare");C<Button>(f,"visibleOwnerSecond").PerformClick();f.StudyTick();Need(f.IsPlaying,"Assert active immediately before exit");if(dispose)f.Dispose();else Click(f,"visibleOwnerClose");f.StudyTick();f.PauseForFocusLoss();Application.DoEvents();Need(f.IsDisposed&&!f.IsPlaying,"Clean visible close and queued tick");}
                    using(var f=new PracticeVisibleOwnerStudy(programs)){f.Show(owner);Application.DoEvents();C<DataGridView>(f,"visibleOwnerTrace").CurrentCell=null;f.Close();f.StudyTick();Need(f.IsDisposed,"Null history exit");}Need(errors==0,"No swallowed visible UI exception");
                }
                finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form f,string output,string name){Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(Path.Combine(output,name+".png"),System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            try
            {
                Directory.CreateDirectory(output);using(var f=new PracticeVisibleOwnerStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs")))
                {
                    f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,output,"01-initial");Click(f,"visibleOwnerPrepare");Save(f,output,"02-placed-target");Play(f,"visibleOwnerFirst");Save(f,output,"03-first-owner-raw3");
                    while(f.Snapshot.WorldFrames<32)Click(f,"visibleOwnerStep");Save(f,output,"04-before-second-owner");Play(f,"visibleOwnerSecond");Save(f,output,"05-ready-at33");
                    f.ClientSize=new Size(960,650);C<Button>(f,"visibleOwnerClose").Focus();C<Panel>(f,"visibleOwnerScroll").AutoScrollPosition=Point.Empty;Save(f,output,"06-minimum-top");var d=C<TextBox>(f,"visibleOwnerDetails");d.Focus();C<Panel>(f,"visibleOwnerScroll").ScrollControlIntoView(d);d.Select(0,0);Save(f,output,"07-minimum-details");
                    f.ClientSize=new Size(1200,900);Play(f,"visibleOwnerEnd");C<Button>(f,"visibleOwnerClose").Focus();C<Panel>(f,"visibleOwnerScroll").AutoScrollPosition=Point.Empty;Save(f,output,"08-released");Load(f,0);Play(f,"visibleOwnerSecond");Save(f,output,"09-raw0-waiting");Load(f,2);Play(f,"visibleOwnerFirst");Save(f,output,"10-raw2-both-prepared");Load(f,3,1);Play(f,"visibleOwnerSecond");Save(f,output,"11-seed0-ready");f.Close();
                }
                return 0;
            }
            catch(Exception e){File.WriteAllText(Path.Combine(output,"Error.txt"),e.ToString());return 1;}
        }
    }
}
