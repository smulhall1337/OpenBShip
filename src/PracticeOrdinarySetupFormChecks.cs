using System;using System.IO;using System.Drawing;using System.Windows.Forms;
namespace FleetLab
{
    internal static class PracticeOrdinarySetupFormChecks
    {
        static T C<T>(Form f,string name)where T:Control{return(T)f.Controls.Find(name,true)[0];}
        static void Need(bool ok,string text){if(!ok)throw new Exception(text);}
        static void Click(Form f,string name){C<Button>(f,name).PerformClick();Application.DoEvents();}
        internal static void Run(Action<string,Action> check,string assets,Form owner)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            check("Ordinary setup direct entry follows first supplied and second stages for all four compared seeds",delegate
            {
                if(owner is MainForm)Need(owner.Controls.Find("openOrdinarySetupStudy",true).Length==1,"One direct entry");
                using(var f=new PracticeOrdinarySetupStudy(programs)){f.Show(owner);Application.DoEvents();for(int index=0;index<4;index++)
                {
                    C<ComboBox>(f,"ordinarySeed").SelectedIndex=index;Click(f,"ordinaryLoad");Need(f.Stage==0&&f.First.FirstFreeFleet==23&&!C<Button>(f,"ordinarySecond").Enabled,"First source returned");
                    Click(f,"ordinaryPrepare");Need(f.Stage==1&&f.Second==null&&C<Button>(f,"ordinarySecond").Enabled&&C<Label>(f,"ordinaryViewed").Text.Contains("NOT run"),"Explicit supplied input");
                    Click(f,"ordinarySecond");Need(f.Stage==2&&f.Second.IsRepeated&&!C<Button>(f,"ordinarySecond").Enabled&&BitConverter.ToInt16(f.Second.CopyRegion("Ships"),1499*268+16)==0x1234&&C<Label>(f,"ordinarySummary").Text.Contains("HP field 4660"),"Repeated source retention");
                    Need(C<TextBox>(f,"ordinaryDetails").Text.Contains("does not allocate native map leases")&&C<TextBox>(f,"ordinaryDetails").Text.Contains("no kind5"),"Original observation and zero-kind5 limits");
                }}
            });
            check("Ordinary setup pending seed reset viewed input and held Enter keep applied state distinct",delegate
            {
                using(var f=new PracticeOrdinarySetupStudy(programs)){f.Show(owner);Application.DoEvents();C<ComboBox>(f,"ordinarySeed").SelectedIndex=1;Click(f,"ordinaryReset");Need(f.First.FirstSeed==0&&C<Label>(f,"ordinaryPending").Text.Contains("pending"),"Reset keeps applied seed");
                    f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.First.FirstSeed==731,"Fresh Enter loads");C<ComboBox>(f,"ordinarySeed").SelectedIndex=2;f.StudyKey(Keys.Enter,true);Need(f.First.FirstSeed==731,"Held Enter ignored");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);f.StudyKey(Keys.Enter,false);Need(f.First.FirstSeed==0xffffffff,"Release then fresh Enter");
                    Click(f,"ordinaryPrepare");Click(f,"ordinarySecond");var first=f.First;var second=f.Second;C<ComboBox>(f,"ordinaryView").SelectedIndex=0;Need(Object.ReferenceEquals(first,f.First)&&Object.ReferenceEquals(second,f.Second)&&f.Stage==2&&C<Label>(f,"ordinaryViewed").Text.Contains("does not rewind"),"View is not a rewind");C<ComboBox>(f,"ordinaryView").SelectedIndex=1;Need(Object.ReferenceEquals(second,f.Second),"Input view is not another reset");
                    C<ComboBox>(f,"ordinarySeed").SelectedIndex=0;Click(f,"ordinaryReset");Need(f.Stage==0&&f.First.FirstSeed==0xffffffff&&f.Second==null&&C<Label>(f,"ordinaryPending").Text.Contains("pending"),"Reset returns applied first setup");
                }
            });
            check("Ordinary setup comparison and source observations scroll at minimum size with a fixed close action",delegate
            {
                using(var f=new PracticeOrdinarySetupStudy(programs)){f.Show(owner);Application.DoEvents();Click(f,"ordinaryPrepare");Click(f,"ordinarySecond");f.ClientSize=new Size(920,650);var scroll=C<Panel>(f,"ordinaryScroll");scroll.AutoScrollPosition=Point.Empty;Application.DoEvents();var action=C<Button>(f,"ordinarySecond");Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(action.PointToScreen(Point.Empty)),action.Size)),"Actions fit minimum top");Click(f,"ordinaryObservations");f.PerformLayout();Application.DoEvents();var notes=C<TextBox>(f,"ordinaryDetails");Need(scroll.ClientRectangle.Contains(new Rectangle(scroll.PointToClient(notes.PointToScreen(Point.Empty)),notes.Size)),"Source observations fully reachable");Need(notes.SelectionStart==0&&notes.SelectionLength==0,"Notes begin at the first line without select-all");var close=C<Button>(f,"ordinaryClose");Need(f.ClientRectangle.Contains(new Rectangle(f.PointToClient(close.PointToScreen(Point.Empty)),close.Size)),"Fixed close reachable");Need(scroll.VerticalScroll.Visible&&C<DataGridView>(f,"ordinaryFields").Columns.Count==6&&C<DataGridView>(f,"ordinaryFields").Rows.Count==24,"Complete comparison scrolls");}
            });
            check("Ordinary setup close disposal null cells and late keys raise no UI thread exceptions",delegate
            {
                int errors=0;System.Threading.ThreadExceptionEventHandler handler=delegate{errors++;};Application.ThreadException+=handler;try{using(var f=new PracticeOrdinarySetupStudy(programs)){f.Show(owner);Application.DoEvents();Click(f,"ordinaryPrepare");C<DataGridView>(f,"ordinaryFields").CurrentCell=null;Click(f,"ordinaryClose");f.StudyKey(Keys.Enter,false);f.StudyKey(Keys.Enter,true);Need(f.IsDisposed,"Close from prepared input");}var disposed=new PracticeOrdinarySetupStudy(programs);disposed.Dispose();disposed.StudyKey(Keys.Escape,true);Need(errors==0,"No UI exception");}finally{Application.ThreadException-=handler;}
            });
        }
        static void Save(Form form,string path){using(var bitmap=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new Rectangle(Point.Empty,form.Size));bitmap.Save(path,System.Drawing.Imaging.ImageFormat.Png);}}
        internal static int SavePreviews(string assets,string output)
        {
            Directory.CreateDirectory(output);try{using(var f=new PracticeOrdinarySetupStudy(Path.Combine(Path.GetDirectoryName(assets),"Programs"))){f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-20000,-20000);f.Show();Application.DoEvents();Save(f,Path.Combine(output,"00-first.png"));Click(f,"ordinaryPrepare");Save(f,Path.Combine(output,"01-input.png"));Click(f,"ordinarySecond");Save(f,Path.Combine(output,"02-second.png"));Click(f,"ordinaryCompare");C<DataGridView>(f,"ordinaryFields").FirstDisplayedScrollingRowIndex=C<DataGridView>(f,"ordinaryFields").Rows.Count-1;Application.DoEvents();Save(f,Path.Combine(output,"03-fields.png"));C<Panel>(f,"ordinaryScroll").AutoScrollPosition=Point.Empty;C<ComboBox>(f,"ordinaryView").SelectedIndex=0;Application.DoEvents();Save(f,Path.Combine(output,"04-first-history.png"));C<ComboBox>(f,"ordinarySeed").SelectedIndex=1;Click(f,"ordinaryLoad");Click(f,"ordinaryPrepare");Click(f,"ordinarySecond");Save(f,Path.Combine(output,"05-seed731.png"));f.ClientSize=new Size(920,650);C<Panel>(f,"ordinaryScroll").AutoScrollPosition=Point.Empty;Application.DoEvents();Save(f,Path.Combine(output,"06-minimum-top.png"));Click(f,"ordinaryObservations");Application.DoEvents();Save(f,Path.Combine(output,"07-minimum-bottom.png"));}return 0;}catch(Exception e){File.WriteAllText(Path.Combine(output,"Error.txt"),e.ToString());return 1;}
        }
    }
}
