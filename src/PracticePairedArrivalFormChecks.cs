using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace FleetLab
{
    internal static class PracticePairedArrivalFormChecks
    {
        static T C<T>(Form form,string name) where T:Control { return (T)form.Controls.Find(name,true)[0]; }
        static void Need(bool condition,string message) { if(!condition)throw new Exception(message); }
        static void Click(Form form,string name) { C<Button>(form,name).PerformClick();Application.DoEvents(); }
        internal static void Drive(PracticePairedArrivalStudy form)
        {
            int ticks=0;while(form.IsPlaying){form.StudyTick();if(++ticks>1100)throw new Exception("Paired playback exceeded bounded1100ticks");}
            Application.DoEvents();Need(!C<Label>(form,"arrivalStatus").Text.StartsWith("Study stopped:"),"No hidden study error");
        }
        static void Play(PracticePairedArrivalStudy form,string action) { Need(C<Button>(form,action).Enabled,"Playback action enabled: "+action);C<Button>(form,action).PerformClick();Drive(form); }
        static void SeedZero(PracticePairedArrivalStudy form) { C<ComboBox>(form,"arrivalSeed").SelectedIndex=1;Click(form,"arrivalLoad");Click(form,"arrivalPrepare");C<ComboBox>(form,"arrivalActor").SelectedIndex=1; }
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Two-fleet arrival has direct and collision-study entries and exposes actor17's independent grid",delegate
            {
                Need(owner.Controls.Find("openPairedArrivalStudy",true).Length==1,"Direct Recovered maps entry");
                using(var parent=new PracticePairedNavigationStudy(programs))using(var form=new PracticePairedArrivalStudy(programs))
                {
                    Need(parent.Controls.Find("pairNavArrival",true).Length==1,"Separate entry from paired collision study");form.Show(owner);Application.DoEvents();
                    Need(!C<Button>(form,"arrivalPlayEnd").Enabled,"Explicit preparation required");SeedZero(form);
                    Play(form,"arrivalPlayNavigation");Need(form.Snapshot.MotionPolls==2083&&form.Snapshot.Witness(17).Collision==2082&&
                        form.Snapshot.Fleet(17).NavigationFlag==1&&form.Snapshot.Fleet(17).Position==new Point(252,202)&&form.Snapshot.Fleet(17).FirstWaypoint==new Point(250,200),"Original actor17 route start");
                    Play(form,"arrivalPlayPosition");Need(form.Snapshot.MotionPolls==2617&&form.Snapshot.Fleet(17).Position==new Point(210,210)&&form.Snapshot.Fleet(17).NavigationFlag==1,"Actor17 arrival precedes retirement");
                    Play(form,"arrivalPlayQueue");Need(form.Snapshot.MotionPolls==2680&&form.Snapshot.Witness(17).NavigationClear==2618,"Actor17 navigation and queue retirement distinct");
                }
            });
            check("Actor17 paired wait holds exact equality before cached emission",delegate
            {
                using(var form=new PracticePairedArrivalStudy(programs))
                {
                    form.Show(owner);Application.DoEvents();SeedZero(form);Play(form,"arrivalPlayQueue");
                    Play(form,"arrivalPlayWait");Need(form.Snapshot.MotionPolls==2688&&form.Snapshot.Fleet(17).Goal==3&&form.Snapshot.Fleet(17).Deadline==183866,"Original actor17 wait");
                    Play(form,"arrivalPlayWait");Need(form.Snapshot.MotionPolls==3488&&form.Snapshot.World.Clock==183866&&form.Snapshot.Fleet(17).Goal==3,"Actor17 equality holds");
                    Play(form,"arrivalPlayWait");Need(form.Snapshot.MotionPolls==3520&&form.Snapshot.Fleet(17).Goal==4&&form.Snapshot.Fleet(17).FirstWaypoint==new Point(210,210),"Later actor17 cached emission");
                }
            });
            check("Default paired history preserves the earlier straight arrival and later fleet16 detour",delegate
            {
                using(var form=new PracticePairedArrivalStudy(programs))
                {
                    form.Show(owner);Application.DoEvents();Click(form,"arrivalPrepare");C<ComboBox>(form,"arrivalActor").SelectedIndex=1;
                    Need(!C<Button>(form,"arrivalPlayNavigation").Enabled,"No actor17 navigation in compared seed731");Play(form,"arrivalPlayPosition");
                    Need(form.Snapshot.MotionPolls==1546&&form.Snapshot.Fleet(17).Position==new Point(80,360)&&form.Snapshot.Witness(17).EmptyQueue==1546,"Straight actor17 position and queue");
                    C<ComboBox>(form,"arrivalActor").SelectedIndex=0;Play(form,"arrivalPlayPosition");
                    Need(form.Snapshot.MotionPolls==6775&&form.Snapshot.Fleet(16).NavigationFlag==1,"Fleet16 arrival");Play(form,"arrivalPlayQueue");
                    Need(form.Snapshot.MotionPolls==6838&&form.Snapshot.Witness(16).NavigationClear==6776,"Fleet16 queue and navigation retirement");
                }
            });
            check("Paired playback pause focus selector history pending reset and held Enter preserve applied state",delegate
            {
                using(var form=new PracticePairedArrivalStudy(programs))
                {
                    form.Show(owner);Application.DoEvents();Click(form,"arrivalPrepare");C<Button>(form,"arrivalPlayEnd").PerformClick();form.StudyTick();
                    Need(form.IsPlaying&&form.Snapshot.MotionPolls>0,"Accelerated playback advances");Click(form,"arrivalPause");int poll=form.Snapshot.MotionPolls;form.StudyTick();Need(!form.IsPlaying&&form.Snapshot.MotionPolls==poll,"Explicit pause");
                    C<Button>(form,"arrivalPlayEnd").PerformClick();form.PauseForFocusLoss();poll=form.Snapshot.MotionPolls;form.StudyTick();Need(!form.IsPlaying&&form.Snapshot.MotionPolls==poll,"No automatic focus resume");
                    C<Button>(form,"arrivalPlayEnd").PerformClick();C<ComboBox>(form,"arrivalActor").SelectedIndex=1;Need(!form.IsPlaying,"Actor edit stops target playback");
                    var applied=form.Snapshot;C<DataGridView>(form,"arrivalTrace").CurrentCell=C<DataGridView>(form,"arrivalTrace").Rows[0].Cells[0];
                    Need(Object.ReferenceEquals(applied,form.Snapshot)&&C<TextBox>(form,"arrivalDetails").Text.Contains("historical poll 0"),"History view does not rewind simulation");
                    C<Button>(form,"arrivalPlayEnd").PerformClick();C<ComboBox>(form,"arrivalSeed").SelectedIndex=1;Need(!form.IsPlaying,"Seed edit pauses");Click(form,"arrivalReset");
                    Need(form.Snapshot.Startup.StartupSeed==731&&form.Snapshot.RecordIndex==0&&C<Label>(form,"arrivalPending").Text.Contains("pending"),"Reset retains applied seed and pending edit");
                    form.StudyKey(Keys.Enter,false);form.StudyKey(Keys.Enter,true);Need(form.Snapshot.Startup.StartupSeed==0,"Enter loads pending seed");
                    C<ComboBox>(form,"arrivalSeed").SelectedIndex=0;form.StudyKey(Keys.Enter,true);Need(form.Snapshot.Startup.StartupSeed==0,"Held Enter does not repeat load");form.StudyKey(Keys.Enter,false);
                }
            });
            check("Paired long completion bounds history frees heap and keeps Pause Close visible through scrolling and disposal",delegate
            {
                using(var form=new PracticePairedArrivalStudy(programs))
                {
                    form.Show(owner);Application.DoEvents();SeedZero(form);Play(form,"arrivalPlayEnd");
                    Need(form.Snapshot.IsReleased&&form.Snapshot.MotionPolls==8192&&form.Snapshot.Startup.LiveAllocations==0&&form.Snapshot.Startup.FreedAllocations==16250,"Complete source paired lifecycle");
                    var trace=C<DataGridView>(form,"arrivalTrace");Need(trace.VirtualMode&&trace.RowCount==192&&!C<Button>(form,"arrivalPlayEnd").Enabled&&!C<Button>(form,"arrivalPause").Enabled,"Bounded192-state virtual inspection");
                    form.ClientSize=new Size(960,650);var details=C<TextBox>(form,"arrivalDetails");details.Focus();C<Panel>(form,"arrivalScroll").ScrollControlIntoView(details);Application.DoEvents();Need(details.ReadOnly&&details.Text.Contains("Fleet 17"),"Scrollable read-only inspection");
                    foreach(string name in new[]{"arrivalPause","arrivalClose"}){var button=C<Button>(form,name);Need(form.ClientRectangle.Contains(new Rectangle(form.PointToClient(button.PointToScreen(Point.Empty)),button.Size)),"Fixed footer "+name);}
                    Click(form,"arrivalReset");Click(form,"arrivalPrepare");C<Button>(form,"arrivalPlayEnd").PerformClick();form.StudyTick();trace.CurrentCell=null;
                    Click(form,"arrivalClose");form.StudyTick();Need(form.IsDisposed||!form.Visible,"Clean close during playback,including null history selection");
                }
            });
        }
        static void Save(Form form,string directory,string name)
        {
            Application.DoEvents();using(var bitmap=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new Rectangle(Point.Empty,form.Size));bitmap.Save(Path.Combine(directory,name+".png"),System.Drawing.Imaging.ImageFormat.Png);}
        }
        internal static int SavePreviews(string assets,string directory)
        {
            try
            {
                Directory.CreateDirectory(directory);
                using(var form=new PracticePairedArrivalStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs")))
                {
                    form.ShowInTaskbar=false;form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-20000,-20000);form.Show();Application.DoEvents();
                    Save(form,directory,"01-default-initial");SeedZero(form);Save(form,directory,"02-seed0-prepared");
                    for(int n=0;n<65;n++)Click(form,"arrival32");Click(form,"arrivalStep");Click(form,"arrivalStep");Save(form,directory,"03-actor17-collision2082");
                    Play(form,"arrivalPlayNavigation");Save(form,directory,"04-actor17-nav2083");Play(form,"arrivalPlayPosition");Save(form,directory,"05-position2617");
                    Play(form,"arrivalPlayQueue");Save(form,directory,"06-queue2680");Play(form,"arrivalPlayWait");Save(form,directory,"07-wait2688");
                    Play(form,"arrivalPlayWait");Save(form,directory,"08-equality3488");Play(form,"arrivalPlayWait");Save(form,directory,"09-emission3520");
                    form.ClientSize=new Size(960,650);C<TextBox>(form,"arrivalDetails").Focus();C<Panel>(form,"arrivalScroll").AutoScrollPosition=new Point(0,C<Panel>(form,"arrivalScroll").VerticalScroll.Maximum);Save(form,directory,"10-minimum-details");
                    form.ClientSize=new Size(1240,940);C<ComboBox>(form,"arrivalSeed").SelectedIndex=0;Click(form,"arrivalLoad");Click(form,"arrivalPrepare");C<ComboBox>(form,"arrivalActor").SelectedIndex=0;
                    Play(form,"arrivalPlayPosition");C<Button>(form,"arrivalClose").Focus();C<Panel>(form,"arrivalScroll").AutoScrollPosition=Point.Empty;Save(form,directory,"11-fleet16-arrival6775");
                    Play(form,"arrivalPlayEnd");Save(form,directory,"12-default-released");form.Close();
                }
                return 0;
            }
            catch(Exception exception){File.WriteAllText(Path.Combine(directory,"Error.txt"),exception.ToString());return 1;}
        }
    }
}
