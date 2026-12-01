using System;using System.IO;
namespace FleetLab
{
    internal sealed class PracticeMovingIntentVisit
    {
        readonly byte[] fleets,scratch;
        internal PracticeAiSharedBacking Backing{get;private set;}
        PracticeMovingIntentVisit(byte[] fleets,PracticeAiSharedBacking backing,byte[] scratch){this.fleets=fleets;Backing=backing;this.scratch=scratch;}
        internal byte[] CopyFleetPool(){return(byte[])fleets.Clone();}
        internal byte[] CopyCandidateScratch(){return(byte[])scratch.Clone();}
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        // Original1301/independent1302R3/fresh1304: only the carried first
        // waypoint, task2, reference-2 and no-target owner profile is admitted.
        // This does not widen the empty-route task intent/service factories.
        internal static PracticeMovingIntentVisit Evaluate(byte[] ships,byte[] fleetPool,PracticeAiSharedBacking backing,byte[] candidate,uint phase,int selectedFleet,int waypoint,PracticeIntentPreparationRules rules,PracticeOwnerVisibilityRules visibility)
        {
            if(ships==null||ships.Length!=402000||fleetPool==null||fleetPool.Length!=123000||backing==null||candidate==null||candidate.Length!=1184||rules==null||visibility==null)throw new InvalidDataException("Complete moving-owner context required.");
            if(phase<193||phase>320||selectedFleet!=14||waypoint!=-1)throw new NotSupportedException("Only the compared moving phase193..320 and source selection14/-1 are admitted.");
            var record=backing.CopyTaskRecord(16);int actor=16*492;
            if(I(record,0)!=2||(I(record,200)!=4&&I(record,200)!=2)||I(record,304)!=0||I(record,308)!=-2||I(fleetPool,actor+476)!=0||W(fleetPool,actor+40)!=I(record,8)||W(fleetPool,actor+50)!=I(record,12))throw new NotSupportedException("Moving intent requires its existing first waypoint, task2/goal2or4, nav0 and reference-2.");
            for(int slot=0;slot<250;slot++)
            {
                int at=slot*492;var task=backing.CopyTaskRecord(slot);
                if(I(fleetPool,at)!=(slot==16?1:0)||I(fleetPool,at+472)!=0||fleetPool[at+482]!=255||I(task,304)!=0||I(task,204)!=0x4b47a0+at)throw new NotSupportedException("Moving intent excludes unrelated fleets, state, contact and navigation.");
                foreach(int offset in new[]{464,465,466,467,480,481,486})if(fleetPool[at+offset]!=0)throw new NotSupportedException("Moving intent excludes visibility and active policy dependencies.");
            }
            for(int unit=0;unit<1500;unit++){int at=unit*268,kind=I(ships,at);if(kind<5||kind>7)continue;for(int n=0;n<4;n++)if(I(ships,at+56+n*4)!=0)throw new NotSupportedException("Moving intent excludes active carrier links.");}
            for(int n=1;n<5;n++)if(W(fleetPool,actor+40+n*2)!=-1)throw new NotSupportedException("Only the single existing waypoint is compared.");
            var pre=PracticePrephaseIdle.Evaluate(fleetPool,backing,0,waypoint);var fleets=pre.CopyFleetPool();var tasks=pre.Backing;var scratch=(byte[])candidate.Clone();
            if((phase&31)!=0)return new PracticeMovingIntentVisit(fleets,tasks,scratch);
            fleets=visibility.Apply(fleets,-1,0,0,0,selectedFleet).CopyFleetPool();fleets=visibility.Apply(fleets,1,0,0,0,selectedFleet).CopyFleetPool();
            // 41C690 calls task2's selector. Mode5/reference-2 takes its
            // existing-destination return. 41DA26 sets goal2; the nonempty
            // route is rewritten to those same coordinates before member scan.
            record=tasks.CopyTaskRecord(16);BitConverter.GetBytes(2).CopyTo(record,200);BitConverter.GetBytes((short)I(record,8)).CopyTo(fleets,actor+40);BitConverter.GetBytes((short)I(record,12)).CopyTo(fleets,actor+50);
            var scan=PracticeFleetCandidates.Evaluate(ships,fleets,record,rules.Metadata,rules.Ranges,16,1,1);
            if(!scan.EquipmentFound||scan.Candidates.Count!=0||scan.RouteUiRequests!=0)throw new NotSupportedException("An equipped moving actor with no target is required.");
            record=scan.CopyTaskRecord();Array.Clear(record,212,24);tasks=tasks.WithTaskRecord(16,record);scan.CopyScratchBytes().CopyTo(scratch,0);BitConverter.GetBytes(-1).CopyTo(scratch,176);
            return new PracticeMovingIntentVisit(scan.CopyFleetPool(),tasks,scratch);
        }
    }
}
