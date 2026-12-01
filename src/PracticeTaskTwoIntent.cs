using System;using System.IO;
namespace FleetLab
{
    // Composed with original initialized startup and full256-packet corpus1283.
    // RIP B9A8...6A569:closed equipped/no-target kind1/owner1/mode5 profile.
    // The caller separately establishes owner admission and member preparation.
    // This component owns task intent only; it never advances world positions.
    public sealed class PracticeTaskTwoIntent
    {
        readonly byte[] fleets,record;
        public uint RandomState{get;private set;}public int SelectedWaypoint{get;private set;}
        public int RouteUiRequests{get;private set;}public int Goal{get{return I(record,200);}}
        public int TaskKind{get{return I(record,0);}}public bool CanAdvance{get{return Goal<4;}}
        public const int Actor=16;
        internal PracticeTaskTwoIntent(PracticePreparedTaskTwoIntent prepared)
        {
            if(prepared==null)throw new ArgumentNullException("prepared");
            byte[] fleetPool=prepared.CopyFleetPool(),taskRecord=prepared.CopyTaskRecord();uint random=prepared.RandomState;int selectedWaypoint=prepared.SelectedWaypoint;
            if(fleetPool==null||fleetPool.Length!=123000||taskRecord==null||taskRecord.Length!=312)throw new InvalidDataException("Complete fleet pool and312-byte task record required.");
            if(selectedWaypoint!=4&&selectedWaypoint!=-1)throw new NotSupportedException("Compared selected-waypoint values are4and-1.");
            fleets=(byte[])fleetPool.Clone();record=(byte[])taskRecord.Clone();RandomState=random;SelectedWaypoint=selectedWaypoint;Validate();
        }
        PracticeTaskTwoIntent(PracticeTaskTwoIntent source)
        {fleets=(byte[])source.fleets.Clone();record=(byte[])source.record.Clone();RandomState=source.RandomState;SelectedWaypoint=source.SelectedWaypoint;}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}static void Put(byte[] b,int p,int n){BitConverter.GetBytes(n).CopyTo(b,p);}
        void Validate()
        {
            int at=Actor*492;if(I(record,204)!=0x4b47a0+at||BitConverter.ToUInt32(record,208)!=0x70000000u+(uint)(Actor*6432+16))throw new InvalidDataException("Normalized initialized task identities required.");
            for(int f=0;f<250;f++){int p=f*492;if(I(fleets,p)!=(f==Actor?1:0)||fleets[p+480]!=0||fleets[p+482]!=255||fleets[p+486]!=0||I(fleets,p+472)!=0)throw new NotSupportedException("Single fleet16/no-contact/no-policy profile required.");}
            if(W(fleets,at+4)!=Actor||W(fleets,at+6)!=1||I(record,304)!=0||Goal<0||Goal>4||TaskKind!=(Goal==0?0:2))throw new NotSupportedException("Compared initialized task0 or task2/goals1..4/nav0 required.");
            if(fleets[at+485]!=0&&fleets[at+485]!=2)throw new NotSupportedException("Compared intent byte is0or2.");
            if(SelectedWaypoint!=(Goal==0?4:-1))throw new NotSupportedException("Selected-waypoint state must match the compared intent stage.");
            for(int n=Goal==4?1:0;n<5;n++)if(W(fleets,at+40+n*2)!=-1)throw new NotSupportedException("Unrelated queued waypoints are outside the compared profile.");
            if(Goal>=2){int x=I(record,8),y=I(record,12);if(x<0||x>630||y<0||y>630||x%10!=0||y%10!=0||I(record,308)!=-2||fleets[at+485]!=2)throw new NotSupportedException("Compared selected destination requires quantized coordinates/reference-2/intent2.");if(Goal==4&&(W(fleets,at+40)!=x||W(fleets,at+50)!=y))throw new NotSupportedException("Final first waypoint must match the selected destination.");}
        }
        // A filtered/unaligned source visit has no intent effects and clears
        // this visit's request counter. Admission belongs to the caller.
        public PracticeTaskTwoIntent Hold(){return new PracticeTaskTwoIntent(this);}
        public PracticeTaskTwoIntent Advance(int sourceClock)
        {
            Validate();if(!CanAdvance)throw new InvalidOperationException("First waypoint already emitted;reset or hand off to a separately validated movement system.");
            if(sourceClock!=12345&&sourceClock!=44345&&sourceClock!=44346)throw new NotSupportedException("This study admits the compared clock visits only.");
            var next=new PracticeTaskTwoIntent(this);
            if(Goal==0)
            {
                Array.Copy(next.record,0,next.record,20,180);Array.Clear(next.record,0,20);Put(next.record,0,2);Put(next.record,200,1);
                // The closed profile already has all five X slots empty.
                for(int n=0;n<5;n++)if(W(next.fleets,Actor*492+40+n*2)!=-1)throw new NotSupportedException("Queue push requires the compared empty route.");
                next.SelectedWaypoint=-1;next.RouteUiRequests=1;
            }
            else if(Goal==1)
            {
                if(I(record,308)!=-1)throw new NotSupportedException("Only first random destination selection is compared here.");
                next.RandomState=unchecked(next.RandomState*214013u+2531011u);int x=(int)((next.RandomState>>16)&32767u)%64*10;
                next.RandomState=unchecked(next.RandomState*214013u+2531011u);int y=(int)((next.RandomState>>16)&32767u)%64*10;
                Put(next.record,8,x);Put(next.record,12,y);Put(next.record,308,-2);Put(next.record,200,2);next.fleets[Actor*492+485]=2;
            }
            else
            {
                var pool=new byte[78560];next.record.CopyTo(pool,Actor*312);var backing=new PracticeAiSharedBacking(pool);
                var result=Goal==2?PracticeGoalDelay.Schedule(next.fleets,backing,Actor,sourceClock,32000):PracticeGoalDelay.EmitWhenDue(next.fleets,backing,Actor,sourceClock);
                Array.Copy(result.CopyFleetPool(),next.fleets,next.fleets.Length);Array.Copy(result.Backing.CopyTaskRecord(Actor),next.record,312);
            }
            return next;
        }
        public byte[] CopyFleetPool(){return(byte[])fleets.Clone();}public byte[] CopyTaskRecord(){return(byte[])record.Clone();}
    }
}
