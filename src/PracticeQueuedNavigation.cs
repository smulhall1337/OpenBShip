using System;
using System.IO;

namespace FleetLab
{
    public enum PracticeQueuedNavigationOutcome { Started, CompletedGoal, Waiting, ReachedWaypoint, Replanned }
    public sealed class PracticeQueuedNavigationResult
    {
        readonly byte[] fleets;
        public PracticeAiSharedBacking Backing { get; private set; }
        public PracticeAiRouteGrid Grid { get; private set; }
        public int SelectedFleet { get; private set; }
        public int SelectedWaypoint { get; private set; }
        public PracticeQueuedNavigationOutcome Outcome { get; private set; }
        public PracticeGoalRouteResult StartRoute { get; private set; }
        public PracticeGoalWaypointResult Waypoint { get; private set; }
        public PracticeGoalRouteResult CollisionRoute { get; private set; }
        public PracticeGoalWaypointResult SecondWaypoint { get; private set; }
        public int WaypointFunctionVisits {get{return (Waypoint==null?0:1)+(SecondWaypoint==null?0:1);}}
        public int GridFunctionVisits {get{return (StartRoute==null?0:1)+(CollisionRoute==null?0:1)+(Waypoint!=null&&Waypoint.Route!=null?1:0)+(SecondWaypoint!=null&&SecondWaypoint.Route!=null?1:0);}}
        public int NavigationVisits { get { return 250; } }
        internal PracticeQueuedNavigationResult(byte[] f, PracticeAiSharedBacking b, PracticeAiRouteGrid g,
            int selectedFleet, int selectedPoint, PracticeQueuedNavigationOutcome outcome,
            PracticeGoalRouteResult route, PracticeGoalWaypointResult waypoint, PracticeGoalRouteResult collisionRoute = null, PracticeGoalWaypointResult secondWaypoint = null)
        { fleets=(byte[])f.Clone(); Backing=b; Grid=g; SelectedFleet=selectedFleet; SelectedWaypoint=selectedPoint; Outcome=outcome; StartRoute=route; Waypoint=waypoint; CollisionRoute=collisionRoute; SecondWaypoint=secondWaypoint; }
        public byte[] CopyFleetPool() { return (byte[])fleets.Clone(); }
    }

    // Supported RIP B9A8...6A569. Original839 compares
    // 216 two-visit histories through41FCC0/41F920. Explicit offline profile:
    // actor16 owner1 kind1/9 task11; all policy/idle callbacks dormant; no
    // other navigation, network callback, movement or clock increment.
    // This is a start and its compared follow-up, not an indefinite world loop.
    public static class PracticeQueuedNavigation
    {
        static void Put(byte[] b,int at,int value) { BitConverter.GetBytes(value).CopyTo(b,at); }
        static void Word(byte[] b,int at,int value) { BitConverter.GetBytes(unchecked((short)value)).CopyTo(b,at); }
        public static PracticeQueuedNavigationResult EvaluateOffline(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] secondary, PracticeAiSharedBacking backing, int selectedFleet, int selectedPoint,
            int sourceClock, int delayWeight, int ownerPolicy)
        { return EvaluateCore(grid,fleets,secondary,backing,selectedFleet,selectedPoint,sourceClock,delayWeight,ownerPolicy,false); }

        // Original884: active/unreached FE or stationary slot30 collision in the
        // coupled movement profile. Do not broaden the public839 entry point.
        internal static PracticeQueuedNavigationResult EvaluateForMovement(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] terrain, PracticeAiSharedBacking backing, int selectedFleet, int selectedPoint,
            int sourceClock, int delayWeight, int ownerPolicy)
        { return EvaluateCore(grid,fleets,terrain,backing,selectedFleet,selectedPoint,sourceClock,delayWeight,ownerPolicy,true); }

        internal static PracticeQueuedNavigationResult EvaluateForInitializedIntent(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] terrain, PracticeAiSharedBacking backing, int clock, int maximumPolls = 320)
        {
            PracticeInitializedNavigationContext.Validate(grid,fleets,backing,clock,maximumPolls);
            return EvaluateCore(grid,fleets,terrain,backing,14,-1,clock,32000,2,true,PracticeNavigationProfile.InitializedTask2,maximumPolls);
        }
        internal static PracticeQueuedNavigationResult EvaluateForPairedArrival(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] terrain, PracticeAiSharedBacking backing, int clock)
        {
            PracticeInitializedNavigationContext.ValidatePaired(grid,fleets,backing,clock,8192);
            return EvaluateCore(grid,fleets,terrain,backing,14,-1,clock,32000,2,true,PracticeNavigationProfile.PairedInitializedTask2,8192);
        }
        internal static PracticeQueuedNavigationResult EvaluateForClockedPair(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] terrain, PracticeAiSharedBacking backing, int bodyClock)
        {
            PracticeInitializedNavigationContext.ValidateClockedPair(grid,fleets,backing,bodyClock,256);
            return EvaluateCore(grid,fleets,terrain,backing,14,-1,bodyClock,32000,2,true,PracticeNavigationProfile.ClockedPairedTask2,256);
        }
        internal static PracticeQueuedNavigationResult EvaluateForCadencedPair(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] terrain, PracticeAiSharedBacking backing, int bodyClock)
        {
            PracticeInitializedNavigationContext.ValidateCadencedPair(grid,fleets,backing,bodyClock,1024);
            return EvaluateCore(grid,fleets,terrain,backing,14,-1,bodyClock,32000,2,true,PracticeNavigationProfile.CadencedPairedTask2,1024);
        }
        internal static PracticeQueuedNavigationResult EvaluateForDifficultyPair(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] terrain, PracticeAiSharedBacking backing, int bodyClock)
        {
            PracticeInitializedNavigationContext.ValidateDifficultyPair(grid,fleets,backing,bodyClock,1024);
            return EvaluateCore(grid,fleets,terrain,backing,14,-1,bodyClock,4000,2,true,PracticeNavigationProfile.DifficultyPairedTask2,1024);
        }
        internal static PracticeQueuedNavigationResult EvaluateForIntermediateDifficultyPair(PracticeAiRouteGrid grid,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,int bodyClock,int rawDifficulty)
        {
            if(rawDifficulty!=1&&rawDifficulty!=2)throw new NotSupportedException("Only compared intermediate difficulty is admitted.");
            PracticeInitializedNavigationContext.ValidateIntermediateDifficultyPair(grid,fleets,backing,bodyClock,1024);
            var profile=rawDifficulty==1?PracticeNavigationProfile.DifficultyOnePairedTask2:PracticeNavigationProfile.DifficultyTwoPairedTask2;
            return EvaluateCore(grid,fleets,terrain,backing,14,-1,bodyClock,PracticeInitializedNavigationContext.DelayFor(profile),2,true,profile,1024);
        }        static PracticeQueuedNavigationResult EvaluateCore(PracticeAiRouteGrid grid, byte[] fleets,
            byte[] secondary, PracticeAiSharedBacking backing, int selectedFleet, int selectedPoint,
            int sourceClock, int delayWeight, int ownerPolicy, bool movementCollision, PracticeNavigationProfile profile = PracticeNavigationProfile.LegacyTask11, int maximumPolls = 320)
        {
            if(grid==null||backing==null) throw new ArgumentNullException("grid");
            bool paired = profile == PracticeNavigationProfile.PairedInitializedTask2;
            if (paired ? grid.TaskSlot != 16 && grid.TaskSlot != 17 : grid.TaskSlot != 16)
                throw new NotSupportedException("Queued navigation actor lies outside its explicit comparison profile.");
            if(fleets==null||fleets.Length!=123000||secondary==null||secondary.Length!=246000)
                throw new InvalidDataException("Queued navigation requires complete primary and secondary fleet pools.");
            if((ownerPolicy!=0&&ownerPolicy!=2)||delayWeight!=PracticeInitializedNavigationContext.DelayFor(profile))
                throw new NotSupportedException("The start histories use owner policy0/2 and delay weight32000.");
            if(profile!=PracticeNavigationProfile.LegacyTask11 ? selectedFleet!=14||selectedPoint!=-1 : selectedFleet!=16&&selectedFleet!=249)
                throw new NotSupportedException("The compared selected fleet is actor16 or dormant249.");
            if(BitConverter.ToInt16(fleets,selectedFleet*492+4)!=selectedFleet)
                throw new InvalidDataException("Selected fleet identity does not agree with its slot.");
            for(int slot=0;slot<250;slot++)
            {
                int at=slot*492; var record=backing.CopyTaskRecord(slot);
                if(BitConverter.ToUInt32(record,204)!=0x4b47a0u+(uint)at)
                    throw new InvalidDataException("Every navigation context must reference its compared fleet slot.");
                if(fleets[at+486]!=0||BitConverter.ToInt32(fleets,at+472)!=0||
                    ((paired ? slot!=16&&slot!=17 : slot!=16)&&(BitConverter.ToInt32(record,304)!=0||fleets[at+482]!=255)))
                    throw new NotSupportedException("Queued navigation requires dormant policy/idle and only actor16 navigation.");
            }
            int actorSlot=grid.TaskSlot,actor=actorSlot*492,kind=BitConverter.ToInt32(fleets,actor); var task=backing.CopyTaskRecord(actorSlot);
            int goal=BitConverter.ToInt32(task,200),nav=BitConverter.ToInt32(task,304);
            if((kind!=1&&kind!=9)||BitConverter.ToInt16(fleets,actor+4)!=actorSlot||BitConverter.ToInt16(fleets,actor+6)!=1||
                BitConverter.ToInt32(task,0)!=(profile!=PracticeNavigationProfile.LegacyTask11?2:11)||BitConverter.ToUInt32(task,208)!=grid.NormalizedTableReference)
                throw new NotSupportedException("Queued navigation requires the compared owner1 task11 kind1/9 identity.");
            int x=BitConverter.ToInt16(fleets,actor+12),y=BitConverter.ToInt16(fleets,actor+14);
            if(x<0||x>630||y<0||y>630) throw new NotSupportedException("Compared world coordinates lie in0..630.");
            var after=(byte[])fleets.Clone();
            if(nav==0)
            {
                if((goal!=2&&!(profile!=PracticeNavigationProfile.LegacyTask11&&goal==4))||fleets[actor+482]!=254||BitConverter.ToInt16(fleets,actor+40)==-1||
                    (selectedFleet==249&&selectedPoint!=4)||(selectedFleet==actorSlot&&selectedPoint!=4&&selectedPoint!=-1))
                    throw new NotSupportedException("The initial start requires queued goal2/collisionFE and a compared selection context.");
                Put(task,304,1);
                for(int n=4;n>0;n--)
                {
                    Word(after,actor+40+n*2,BitConverter.ToInt16(after,actor+40+(n-1)*2));
                    Word(after,actor+50+n*2,BitConverter.ToInt16(after,actor+50+(n-1)*2));
                }
                int nextSelection=selectedFleet==actorSlot&&selectedPoint!=-1?unchecked((short)(selectedPoint+1)):selectedPoint;
                Put(task,296,BitConverter.ToInt16(after,actor+40)); Put(task,300,BitConverter.ToInt16(after,actor+50));
                var route=profile!=PracticeNavigationProfile.LegacyTask11 ? PracticeGoalRoute.BuildForInitializedIntent(grid,after,secondary,backing.WithTaskRecord(actorSlot,task),sourceClock,true,maximumPolls,profile) : PracticeGoalRoute.BuildForQueuedNavigation(grid,after,secondary,backing.WithTaskRecord(actorSlot,task),sourceClock,delayWeight,ownerPolicy);
                Word(after,actor+40,x/10*10); Word(after,actor+50,y/10*10); after[actor+482]=255;
                return new PracticeQueuedNavigationResult(after,route.Backing,route.Grid,selectedFleet,nextSelection,
                    PracticeQueuedNavigationOutcome.Started,route,null);
            }
            if(nav!=1||(goal!=2&&goal!=4)||(!movementCollision&&fleets[actor+482]!=255)||
                (selectedFleet==249&&selectedPoint!=4)||(selectedFleet==actorSlot&&selectedPoint!=5&&selectedPoint!=-1))
                throw new NotSupportedException("The captured follow-up requires nav1, goal2/4, collisionFF and retained selection.");
            if(movementCollision&&fleets[actor+482]!=255&&fleets[actor+482]!=254&&fleets[actor+482]!=30)
                throw new NotSupportedException("Coupled navigation compares terrainFE or stationary slot30 collisions only.");
            if(BitConverter.ToInt32(task,296)==x&&BitConverter.ToInt32(task,300)==y)
            {
                Put(task,304,0);
                return new PracticeQueuedNavigationResult(after,backing.WithTaskRecord(actorSlot,task),grid,selectedFleet,selectedPoint,
                    PracticeQueuedNavigationOutcome.CompletedGoal,null,null);
            }
            if(after[actor+482]!=255)
            {
                int firstX=BitConverter.ToInt16(after,actor+40),firstY=BitConverter.ToInt16(after,actor+50);
                bool currentOrEmpty=firstX==-1||(firstX==x&&firstY==y);
                if((profile!=PracticeNavigationProfile.LegacyTask11 ? selectedFleet!=14||selectedPoint!=-1 : selectedFleet!=249||selectedPoint!=4)||kind!=1||(currentOrEmpty&&(goal!=4||after[actor+482]!=254))||
                    (after[actor+482]==30&&BitConverter.ToInt32(after,30*492)!=11))
                    throw new NotSupportedException("Collision replan requires a compared kind1 waypoint/collision and selected-other context.");
                var route=profile!=PracticeNavigationProfile.LegacyTask11 ? PracticeGoalRoute.BuildForInitializedIntent(grid,after,secondary,backing,sourceClock,true,maximumPolls,profile) : PracticeGoalRoute.BuildForQueuedNavigation(grid,after,secondary,backing,sourceClock,delayWeight,ownerPolicy);
                var waypoint=profile!=PracticeNavigationProfile.LegacyTask11 ? PracticeGoalWaypoint.EvaluateForInitializedIntent(route.Grid,after,secondary,route.Backing,sourceClock,true,maximumPolls,profile) : PracticeGoalWaypoint.EvaluateAfterCollision(route.Grid,after,secondary,route.Backing,sourceClock,delayWeight,ownerPolicy);
                after=waypoint.CopyFleetPool();after[actor+482]=255;var nextBacking=waypoint.Backing;var nextGrid=waypoint.Grid;PracticeGoalWaypointResult second=null;
                if(BitConverter.ToInt16(after,actor+40)==x&&BitConverter.ToInt16(after,actor+50)==y)
                {
                    if(goal!=4||fleets[actor+482]!=254||!currentOrEmpty)
                        throw new NotSupportedException("The counted repeated callback requires the compared goal4/current-or-empty terrainFE input.");
                    // Original900 counts this ONE extra call,including contexts
                    // where a future deadline makes its output idempotent.
                    second=profile!=PracticeNavigationProfile.LegacyTask11 ? PracticeGoalWaypoint.EvaluateForInitializedIntent(nextGrid,after,secondary,nextBacking,sourceClock,true,maximumPolls,profile) : PracticeGoalWaypoint.EvaluateAfterCollision(nextGrid,after,secondary,nextBacking,sourceClock,delayWeight,ownerPolicy);
                    after=second.CopyFleetPool();nextBacking=second.Backing;nextGrid=second.Grid;
                }
                return new PracticeQueuedNavigationResult(after,nextBacking,nextGrid,selectedFleet,selectedPoint,
                    PracticeQueuedNavigationOutcome.Replanned,null,waypoint,route,second);
            }
            if(BitConverter.ToInt16(after,actor+40)==x&&BitConverter.ToInt16(after,actor+50)==y)
            {
                var next=profile!=PracticeNavigationProfile.LegacyTask11 ? PracticeGoalWaypoint.EvaluateForInitializedIntent(grid,after,secondary,backing,sourceClock,false,maximumPolls,profile) : PracticeGoalWaypoint.EvaluateAfterQueuedNavigation(grid,after,secondary,backing,sourceClock,delayWeight,ownerPolicy);
                return new PracticeQueuedNavigationResult(next.CopyFleetPool(),next.Backing,next.Grid,selectedFleet,selectedPoint,
                    PracticeQueuedNavigationOutcome.ReachedWaypoint,null,next);
            }
            return new PracticeQueuedNavigationResult(after,backing,grid,selectedFleet,selectedPoint,
                PracticeQueuedNavigationOutcome.Waiting,null,null);
        }
    }
}


