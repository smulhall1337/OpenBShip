using System;using System.IO;using System.Text;
namespace FleetLab
{
    internal static class PracticeFleetChoiceChecks
    {
        static string H(byte[] b){return PracticeInputUiState.Hash(b);}
        static void Need(bool c,string why){if(!c)throw new InvalidDataException(why);}
        static bool Reject(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}}
        static PracticeFleetSelectionSnapshot Third(PracticeFleetSelectionStudyModel m,int width,int counter,int fleet)
        {var s=m.Create(width,counter,fleet);for(int n=0;n<3;n++)s=m.Advance(s);return s;}
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeFleetSelectionStudyModel model=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return model;};
            check("Fleet stocked weapon choice matches24 original fourth endpoints complete pools and retained closed drawing",delegate
            {
                int count=0;
                foreach(string line in PracticeFleetChoiceGoldens.Endpoints)
                {
                    string[] v=line.Split(',');var m=load();var before=Third(m,int.Parse(v[1]),int.Parse(v[2]),int.Parse(v[3]));var s=m.ChooseWeapon(before,int.Parse(v[4]));
                    Need(s.Stage==4&&s.Mode==9&&s.Popup==0&&s.Opaque==1&&s.Weapon==int.Parse(v[4])&&s.DesiredZoom==int.Parse(v[5])&&s.SourceHover==int.Parse(v[6])&&s.ReleaseIndex==int.Parse(v[7]),"Original fourth scalar endpoint "+v[0]);
                    for(int n=0;n<7;n++)Need(H(s.Copy(FleetSelectionPools.Names[n]))==v[8+n],"Complete original fourth pool/UI "+v[0]+" "+n);
                    byte[][] painted={s.Roster.Roster,s.Roster.Latches,s.Roster.Sprites,s.Panel.Primary,s.Panel.Stock,s.Panel.SpriteQueue,s.Panel.TextQueue,s.Panel.Immediate,s.Panel.Sprites,s.Panel.Pixels};
                    for(int n=0;n<painted.Length;n++)Need(H(painted[n])==v[15+n],"Original fourth source-order draw "+v[0]+" "+n);
                    Need(s.Panel.CursorX==int.Parse(v[25])&&s.Panel.CursorY==int.Parse(v[26])&&s.Panel.SpriteCount==1&&s.Panel.TextQueue.Length==0,"Inherited font cursor / one radar / no text");count++;
                }
                Need(count==24,"24 numeric contexts, not gameplay scenarios");
            });
            check("Fleet closed popup picker matches every original query plane hit and retained index in24 contexts",delegate
            {
                int contexts=0,total=0;
                foreach(string line in PracticeFleetChoiceGoldens.Queries)
                {
                    string[] v=line.Split(',');var m=load();var s=m.ChooseWeapon(Third(m,int.Parse(v[1]),int.Parse(v[2]),int.Parse(v[3])),int.Parse(v[4]));
                    byte[] primary=s.Copy("PaintedPrimary"),roster=s.Copy("Roster");Need(H(primary)==v[7]&&H(roster)==v[8],"Closed draw/query join "+v[0]);
                    var text=new StringBuilder("Query,PixelX,PixelY,WorldX,WorldY,Hit,RosterIndex,NearX,NearY,MiddleX,MiddleY,FarX,FarY,CurrentMask,PreviousMask\n");short index=s.ReleaseIndex;int count=0;
                    foreach(long key in PracticeFleetContinuationChecks.Points(primary,roster,s.Fleet))
                    {
                        int x=(int)(key>>16)-32768,y=(int)(key&65535)-32768;var hit=m.Probe(s,x,y,index);index=hit.Index;
                        text.Append(count).Append(',').Append(x).Append(',').Append(y).Append(',').Append(hit.WorldX).Append(',').Append(hit.WorldY).Append(',').Append(hit.Code).Append(',').Append(index).Append(',').Append(hit.NearX).Append(',').Append(hit.NearY).Append(',').Append(hit.WorldX).Append(',').Append(hit.WorldY).Append(',').Append(hit.FarX).Append(',').Append(hit.FarY).Append(",0,0\n");count++;
                    }
                    Need(count==int.Parse(v[5])&&H(Encoding.UTF8.GetBytes(text.ToString()))==v[6],"Every closed query exact "+v[0]);contexts++;total+=count;
                }
                Need(contexts==24&&total>0,"24 nonempty original boundary contexts");
            });
            check("Fleet choosing changes only selected weapon DWORD and preserves stock parent cursor and earlier snapshots",delegate
            {
                var m=load();int history=m.Parent.History.Count;var third=Third(m,640,0,92);byte[] before=third.Copy("Ships");string original=H(before);var fourth=m.ChooseWeapon(third,23);byte[] expected=(byte[])before.Clone();BitConverter.GetBytes(23).CopyTo(expected,179*268+84);
                Need(H(expected)==H(fourth.Copy("Ships"))&&H(third.Copy("Ships"))==original,"Only chosen weapon changes; no ammunition spent");
                foreach(string n in new[]{"Fleets","PrimaryOrders","Timed"})Need(H(third.Copy(n))==H(fourth.Copy(n)),"Held "+n);
                Need(m.Probe(third,300,480,92).Code==-1&&m.Probe(fourth,300,480,92).Code==-2,"Original outside-cell rejection changes with desired147->9");
                Need(m.Probe(fourth,fourth.Layout.X+fourth.Layout.Width+5,fourth.Layout.Y+5,92).Code==83,"Invisible close83 remains eligible");
                Need(H(fourth.Panel.Stock)==H(third.Panel.Stock)&&fourth.Panel.CursorX==third.Panel.CursorX&&fourth.Panel.CursorY==third.Panel.CursorY,"Closed subset retains cache/font cursor");
                var blank=m.Display(fourth,false);Need(H(blank.Copy("Primary"))==H(fourth.Copy("Primary"))&&H(blank.Panel.Stock)==H(fourth.Panel.Stock)&&H(blank.Panel.TextQueue)==H(fourth.Panel.TextQueue),"Display preserves action and retained cache");
                Need(m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512,"Parent held");
            });
            check("Fleet stocked choices reject unsupported phase ship weapon and malformed input",delegate
            {
                var m=load();var third=Third(m,420,4,92);Need(Reject(delegate{m.ChooseWeapon(null,23);})&&Reject(delegate{m.ChooseWeapon(m.Create(420,4,92),23);})&&Reject(delegate{m.ChooseWeapon(m.Advance(m.Create(420,4,92)),23);}),"Early/null states rejected");
                Need(Reject(delegate{m.ChooseWeapon(third,16);})&&Reject(delegate{m.ChooseWeapon(third,25);})&&Reject(delegate{m.ChooseWeapon(m.ChooseWeapon(third,23),23);}),"Unsupported/repeated choice");
                Need(PracticeFleetWeaponChoice.Zoom(15)==27&&PracticeFleetWeaponChoice.Zoom(16)==15&&PracticeFleetWeaponChoice.Zoom(18)==9&&PracticeFleetWeaponChoice.Zoom(22)==9&&PracticeFleetWeaponChoice.Zoom(23)==9,"Pinned per-weapon parameters");
                byte[][] bad=third.CopyPools();bad[4]=third.Copy("PaintedPrimary");BitConverter.GetBytes((short)0).CopyTo(bad[0],179*268+196+23*2);
                Need(Reject(delegate{PracticeFleetWeaponChoice.Apply(bad,third.Copy("Roster"),92,420,23,null,null,null);}),"Malformed font rejected");
                var fourth=m.ChooseWeapon(third,15);Need(Reject(delegate{PracticeFleetHitTest.ResolveClosedWeapon(fourth.Copy("PaintedPrimary"),fourth.Copy("Roster"),300,480,92,147,92);}),"Unsupported closed desired");
                byte[] defensive=fourth.Choice.Copy("Ships");defensive[0]^=255;Need(H(defensive)!=H(fourth.Choice.Copy("Ships")),"Defensive choice copy");
            });
        }
    }
}
