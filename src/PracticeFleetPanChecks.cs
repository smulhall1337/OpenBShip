using System;using System.IO;using System.Text;
namespace FleetLab
{
    internal static class PracticeFleetPanChecks
    {
        static string H(byte[] b){return PracticeInputUiState.Hash(b);}static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}static bool Reject(Action a){try{a();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}}
        internal static PracticeFleetSelectionSnapshot Settled(PracticeFleetSelectionStudyModel m,int width,int counter,int fleet,int weapon)
        {var s=m.Create(width,counter,fleet);for(int n=0;n<3;n++)s=m.Advance(s);return m.ApplyScaleCall(m.ChooseWeapon(s,weapon),0);}
        internal static void Run(Action<string,Action> check,string assets)
        {
            PracticeFleetSelectionStudyModel model=null;Func<PracticeFleetSelectionStudyModel> load=delegate{if(model==null)model=PracticeInputStudyModel.Load(assets).CreateFleetSelectionStudy();return model;};
            check("Fleet pan and explicit camera match6720 original supplied cases including every projected plane and retained index",delegate
            {
                int contexts=0,total=0;
                foreach(string line in PracticeFleetPanGoldens.Contexts)
                {
                    string[] v=line.Split(',');var m=load();var s=Settled(m,int.Parse(v[1]),int.Parse(v[2]),int.Parse(v[3]),int.Parse(v[4]));byte[] p=s.Copy("PaintedPrimary"),roster=s.Copy("Roster");short index=s.ReleaseIndex;int id=0;
                    var queries=new StringBuilder("Case,PixelX,PixelY,CameraX,CameraY,WorldX,WorldY,Hit,RosterIndex,NearX,NearY,MiddleX,MiddleY,FarX,FarY\n");var goals=new StringBuilder("Case,GoalX,GoalY,CameraX,CameraY,PreviousMask\n");
                    for(int g=0;g<5;g++)for(int pixel=0;pixel<14;pixel++)foreach(int mask in new[]{0,1,2,3})
                    {
                        var step=PracticeFleetPanStep.Apply(p,roster,s.Fleet,s.Width,s.Weapon,g,pixel,mask,index);var q=step.Pick;index=q.Index;
                        goals.Append(id).Append(',').Append(step.GoalX).Append(',').Append(step.GoalY).Append(',').Append(step.CameraX).Append(',').Append(step.CameraY).Append(',').Append(step.PreviousMask).Append('\n');
                        queries.Append(id).Append(',').Append(step.PixelX).Append(',').Append(step.PixelY).Append(',').Append(step.CameraX).Append(',').Append(step.CameraY).Append(',').Append(q.WorldX).Append(',').Append(q.WorldY).Append(',').Append(q.Code).Append(',').Append(q.Index).Append(',').Append(q.NearX).Append(',').Append(q.NearY).Append(',').Append(q.WorldX).Append(',').Append(q.WorldY).Append(',').Append(q.FarX).Append(',').Append(q.FarY).Append('\n');id++;total++;
                    }
                    Need(id==280&&id==int.Parse(v[5])&&H(Encoding.UTF8.GetBytes(queries.ToString()))==v[6]&&H(Encoding.UTF8.GetBytes(goals.ToString()))==v[7],"Complete original pan/camera/query digest "+v[0]);contexts++;
                }
                Need(contexts==24&&total==6720,"Numeric cases, not gameplay scenarios");
            });
            check("Fleet pan corner order clamps each branch and mask2 suppresses edges while world and parent remain held",delegate
            {
                var m=load();int history=m.Parent.History.Count;var s=Settled(m,640,4,92,23);string[] before=new string[7];for(int n=0;n<7;n++)before[n]=H(s.Copy(FleetSelectionPools.Names[n]));var copy=m.CreatePanStudy(s);
                var leftTop=copy.Apply(1,11,0);Need(leftTop.GoalX==10&&leftTop.GoalY==0&&leftTop.CameraX==10&&leftTop.CameraY==0,"Original sequential left clamp before top");var rightBottom=copy.Apply(2,12,0);Need(rightBottom.GoalX==630&&rightBottom.GoalY==640,"Original sequential right clamp before bottom");
                var blocked=copy.Apply(0,4,2);Need(blocked.GoalX==185&&blocked.GoalY==495&&blocked.PreviousMask==2,"Right bit suppresses edge branch");var leftBit=copy.Apply(0,4,1);Need(leftBit.GoalX==195&&leftBit.GoalY==505,"Tail alone does not dispatch left button command");var pending=copy.Apply(1,4,2);Need(pending.GoalX==0&&pending.GoalY==0&&pending.CameraX==0&&pending.CameraY==0,"Explicit camera still copies supplied goal when edges blocked");
                var slow=m.CreatePanStudy(Settled(m,420,0,91,15)).Apply(1,11,0);Need(slow.GoalX==2&&slow.GoalY==0&&slow.Step==2&&leftTop.Step==10,"Desired27 threshold changes source step");
                for(int n=0;n<7;n++)Need(H(s.Copy(FleetSelectionPools.Names[n]))==before[n]&&H(copy.Copy(FleetSelectionPools.Names[n]))==before[n],"Immutable complete world/UI "+n);
                byte[] defensive=copy.Copy("Ships");defensive[0]^=255;Need(H(defensive)!=H(copy.Copy("Ships")),"Defensive child pools");Need(m.Parent.History.Count==history&&m.Parent.Current.World.Visit==512,"Parent512 held");
            });
            check("Fleet pan rejects unsupported entry phases scales presets masks and malformed records",delegate
            {
                var m=load();var s=m.Create(640,0,92);Need(Reject(delegate{m.CreatePanStudy(s);})&&Reject(delegate{m.CreatePanStudy(null);}),"Waiting/null rejected");for(int n=0;n<3;n++)s=m.Advance(s);s=m.ChooseWeapon(s,23);Need(Reject(delegate{m.CreatePanStudy(s);}),"Unsettled selected copy rejected");var settled=m.ApplyScaleCall(s,0);var copy=m.CreatePanStudy(settled);
                foreach(int g in new[]{-1,5})Need(Reject(delegate{copy.Apply(g,0,0);}),"Unsupported goal");foreach(int p in new[]{-1,14})Need(Reject(delegate{copy.Apply(0,p,0);}),"Unsupported pointer");foreach(int mask in new[]{-1,4})Need(Reject(delegate{copy.Apply(0,0,mask);}),"Unsupported mask");
                Need(Reject(delegate{PracticeFleetPanStep.Apply(null,settled.Copy("Roster"),92,640,23,0,0,0,92);})&&Reject(delegate{PracticeFleetPanStep.Apply(settled.Copy("PaintedPrimary"),new byte[3999],92,640,23,0,0,0,92);}),"Malformed records");
                Need(Reject(delegate{PracticeFleetPanStep.Apply(settled.Copy("PaintedPrimary"),settled.Copy("Roster"),92,640,16,0,0,0,92);})&&Reject(delegate{PracticeFleetCameraPick.Resolve(settled.Copy("PaintedPrimary"),settled.Copy("Roster"),300,480,92,9,147,98,185,495,92);}),"Unsupported ship weapon/unsettled pan projection");
            });
        }
    }
}
