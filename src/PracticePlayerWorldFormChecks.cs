using System;using System.IO;using System.Drawing;using System.Threading;using System.Windows.Forms;
namespace FleetLab {
    internal static class PracticePlayerWorldFormChecks {
        static void Need(bool b,string s){if(!b)throw new InvalidDataException(s);}static T C<T>(Form f,string n)where T:Control{return(T)f.Controls.Find(n,true)[0];}
        static void Click(Form f,string n){C<Button>(f,n).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner){
            var parent=PracticeScenarioAfterImpactState.Load(Path.Combine(Path.GetDirectoryName(assets),"Programs"),0).AdvanceTo(512).Caller;
            check("Player world study has a separate entry and rejects the original-position shot in the actual world update",delegate{
                using(var first=new PracticePlayerFireStudy(new PracticePlayerFireState(Path.Combine(Path.GetDirectoryName(assets),"Programs"),parent,false)))Need(first.Controls.Find("playerWorld",true).Length==1,"One separate world continuation entry");
                using(var f=new PracticePlayerWorldStudy(parent,false)){f.Show(owner);Application.DoEvents();Need(f.State.Visit==512&&f.State.CanAdvance&&C<ComboBox>(f,"worldView").Items.Count==1,"Queued512 start");Click(f,"worldStep");
                    Need(f.State.Visit==513&&f.State.Caller.Current.World.FlightFrame.Rejected==1&&C<Label>(f,"worldStatus").Text.Contains("stock 30")&&C<TextBox>(f,"worldDetails").Text.Contains("stock30 retained"),"Original rejection feedback");f.Close();}
            });
            check("Player world near shot uses actual RNG and reaches the compared544 AI boundary",delegate{
                using(var f=new PracticePlayerWorldStudy(parent,true)){f.Show(owner);Application.DoEvents();Click(f,"worldStep");Need(f.State.Visit==513&&f.State.Caller.Current.World.FlightFrame.Movie==3&&C<Label>(f,"worldStatus").Text.Contains("stock 29"),"Actual world shot");
                    Click(f,"worldLast");Need(f.State.Visit==544&&!f.State.CanAdvance&&f.State.Caller.Current.World.Random==1581022132u&&C<TextBox>(f,"worldDetails").Text.Contains("route callbacks 4"),"Near544 AI feedback");
                    Need(!C<Button>(f,"worldStep").Enabled&&!C<Button>(f,"worldLast").Enabled&&C<ComboBox>(f,"worldView").Items.Count==33,"Finite boundary with retained snapshots");var end=f.State;Click(f,"worldStep");Click(f,"worldLast");Need(Object.ReferenceEquals(end,f.State),"No endpoint repeat");f.Close();}
            });
            check("Player world history inspection cannot rewind or mutate the applied world",delegate{
                using(var f=new PracticePlayerWorldStudy(parent,true)){f.Show(owner);Application.DoEvents();Click(f,"worldLast");var end=f.State;var view=C<ComboBox>(f,"worldView");view.SelectedIndex=0;
                    Need(Object.ReferenceEquals(end,f.State)&&f.State.Visit==544&&C<Label>(f,"worldStatus").Text.Contains("viewing 512")&&C<Label>(f,"worldStatus").Text.Contains("stock 30"),"Earlier queued snapshot");
                    view.SelectedIndex=1;Need(C<TextBox>(f,"worldDetails").Text.Contains("movie3 selected")&&C<Label>(f,"worldStatus").Text.Contains("stock 29"),"513 retained launch");
                    view.SelectedIndex=32;Need(C<TextBox>(f,"worldDetails").Text.Contains("route callbacks 4")&&Object.ReferenceEquals(end,f.State),"Restore latest view without execution");f.Close();}
            });
            check("Player world reset and position changes retain the original immutable512 parent",delegate{
                using(var f=new PracticePlayerWorldStudy(parent,true)){f.Show(owner);Application.DoEvents();Click(f,"worldLast");Click(f,"worldReset");Need(f.State.Visit==512&&f.State.Near&&f.State.ComparedStates==0&&C<ComboBox>(f,"worldView").Items.Count==1,"Reset near queued history");
                    Click(f,"worldOriginal");Click(f,"worldLast");Need(!f.State.Near&&f.State.Visit==544&&f.State.Caller.Current.World.Random==2667736554u&&C<TextBox>(f,"worldDetails").Text.Contains("route callbacks 2"),"Original544 comparison");
                    Click(f,"worldNear");Need(f.State.Near&&f.State.Visit==512&&Object.ReferenceEquals(parent,f.State.Parent)&&parent.Current.World.Visit==512&&parent.Current.World.Random==1398644947u,"Parent preserved on reload");f.Close();}
            });
            check("Player world minimum layout keeps essential controls and complete details reachable",delegate{
                using(var f=new PracticePlayerWorldStudy(parent,false)){f.Show(owner);Application.DoEvents();f.ClientSize=new Size(980,690);Click(f,"worldActionsJump");
                    foreach(string n in new[]{"worldCanvas","worldStatus","worldOriginal","worldNear","worldStep","worldLast","worldReset","worldView","worldClose","worldActionsJump","worldDetailsJump"}){var c=C<Control>(f,n);Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(c.PointToScreen(Point.Empty)),c.Size)),"Visible "+n);}
                    Click(f,"worldDetailsJump");var scroll=C<FlowLayoutPanel>(f,"worldControls");var box=C<TextBox>(f,"worldDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(box.PointToScreen(Point.Empty)),box.Size)),"Full details reachable");
                    Click(f,"worldActionsJump");Need(scroll.AutoScrollPosition.Y==0&&!scroll.HorizontalScroll.Visible,"Action return without horizontal clipping");f.Close();}
            });
            check("Player world focus and held keys require new edges and close has no late control access",delegate{
                int errors=0;ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;
                try{using(var f=new PracticePlayerWorldStudy(parent,false)){f.Show(owner);Application.DoEvents();f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Visit==512,"Held Enter suppressed");
                        f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Visit==513,"Fresh Enter advances");f.StudyKey(Keys.Enter,true);Need(f.State.Visit==513,"Held repeat suppressed");
                        f.SynchronizeHeldKeys(true,false);f.StudyKey(Keys.Enter,true);Need(f.State.Visit==513,"Reactivated held input suppressed");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.State.Visit==514,"Fresh resumed edge");
                        f.SynchronizeHeldKeys(false,true);f.StudyKey(Keys.Escape,true);Need(!f.IsDisposed,"Held Escape suppressed");f.StudyKey(Keys.Escape,false);f.StudyKey(Keys.Escape,true);Need(f.IsDisposed,"Fresh Escape closes");f.StudyKey(Keys.Enter,true);}
                    Need(errors==0,"No late ThreadException");}finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form f,string path){f.PerformLayout();f.Refresh();Application.DoEvents();using(var warm=new Bitmap(f.Width,f.Height))f.DrawToBitmap(warm,new Rectangle(Point.Empty,f.Size));Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(path,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output){if(Directory.Exists(output))throw new IOException("Choose a fresh world preview directory.");Directory.CreateDirectory(output);
            var parent=PracticeScenarioAfterImpactState.Load(Path.Combine(Path.GetDirectoryName(assets),"Programs"),0).AdvanceTo(512).Caller;
            using(var owner=new Form{ShowInTaskbar=false})using(var f=new PracticePlayerWorldStudy(parent,false)){owner.Show();f.ShowInTaskbar=false;f.Show(owner);Application.DoEvents();Save(f,Path.Combine(output,"00-original-queued512.png"));
                Click(f,"worldStep");Save(f,Path.Combine(output,"01-original-rejected513.png"));Click(f,"worldLast");Save(f,Path.Combine(output,"02-original-ai544.png"));
                Click(f,"worldNear");Click(f,"worldStep");Save(f,Path.Combine(output,"03-near-created513.png"));Click(f,"worldLast");Save(f,Path.Combine(output,"04-near-ai544.png"));
                C<ComboBox>(f,"worldView").SelectedIndex=1;Save(f,Path.Combine(output,"05-near-history513.png"));C<ComboBox>(f,"worldView").SelectedIndex=32;
                f.ClientSize=new Size(980,690);Click(f,"worldActionsJump");Save(f,Path.Combine(output,"06-minimum-actions.png"));Click(f,"worldDetailsJump");Save(f,Path.Combine(output,"07-minimum-details.png"));f.Close();owner.Close();}return 0;
        }
    }
}
