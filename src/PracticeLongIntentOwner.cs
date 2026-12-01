using System;using System.IO;
namespace FleetLab
{
    internal sealed class PracticeLongIntentOwner
    {
        readonly PracticeIntentPreparationRules rules;readonly PracticeOwnerVisibilityRules visibility;
        internal PracticeLongIntentOwner(string programs){rules=new PracticeIntentPreparationRules(programs);visibility=PracticeOwnerVisibilityRules.Load(programs);}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        internal sealed class Visit
        {
            readonly byte[] fleets,candidate;internal PracticeAiSharedBacking Backing{get;private set;}
            internal Visit(byte[] f,PracticeAiSharedBacking b,byte[] c){fleets=f;Backing=b;candidate=c;}
            internal byte[] CopyFleetPool(){return(byte[])fleets.Clone();}internal byte[] CopyCandidateScratch(){return(byte[])candidate.Clone();}
        }
        // Original1313 / independent1314 / fresh1316. This separate context
        // admits the proved empty-route wait and cached-goal4 branch. The
        // earlier 128-poll/nonempty-route APIs retain their narrower guards.
        internal Visit Advance(byte[] ships,byte[] fleetPool,PracticeAiSharedBacking backing,byte[] candidate,uint phase,int clock)
        {
            if(ships==null||ships.Length!=402000||fleetPool==null||fleetPool.Length!=123000||backing==null||candidate==null||candidate.Length!=1184)throw new InvalidDataException("Complete carried intent pools required.");
            if(phase<193||phase>8384||clock!=44346+(phase-192)*40)throw new NotSupportedException("Only the compared long phase/40ms-clock sequence is supported.");
            int actor=16*492;var record=backing.CopyTaskRecord(16);int goal=I(record,200),x=I(record,8),y=I(record,12);
            if(I(record,0)!=2||goal<2||goal>4||I(record,308)!=-2||x<0||x>630||y<0||y>630||x%10!=0||y%10!=0||I(fleetPool,actor+476)!=0||W(fleetPool,actor+60)!=3||fleetPool[actor+485]!=2||W(fleetPool,actor+6)!=1)throw new NotSupportedException("Only the carried task2/cached-destination/speed3/intent2 profile is compared.");
            for(int slot=0;slot<250;slot++){int at=slot*492;var r=backing.CopyTaskRecord(slot);if(I(fleetPool,at)!=(slot==16?1:0)||I(fleetPool,at+472)!=0||fleetPool[at+482]!=255||I(r,304)!=0||I(r,204)!=0x4b47a0+at||BitConverter.ToUInt32(r,208)!=0x70000000u+(uint)(slot*6432+16))throw new NotSupportedException("Carried intent excludes unrelated fleets, state, collision and navigation.");foreach(int offset in new[]{464,465,466,467,480,481,486})if(fleetPool[at+offset]!=0)throw new NotSupportedException("Carried intent excludes active policy/visibility dependencies.");}
            for(int unit=0;unit<1500;unit++){int at=unit*268,kind=I(ships,at);if(kind<5||kind>7)continue;for(int n=0;n<4;n++)if(I(ships,at+56+n*4)!=0)throw new NotSupportedException("Carried intent excludes active carrier links.");}
            for(int n=1;n<5;n++)if(W(fleetPool,actor+40+n*2)!=-1)throw new NotSupportedException("Only one cached waypoint is compared.");
            bool nonempty=W(fleetPool,actor+40)!=-1;if(nonempty&&(W(fleetPool,actor+40)!=x||W(fleetPool,actor+50)!=y))throw new NotSupportedException("The existing waypoint must match the cached destination.");
            var pre=PracticePrephaseIdle.Evaluate(fleetPool,backing,0,-1);var fleets=pre.CopyFleetPool();var tasks=pre.Backing;var scratch=(byte[])candidate.Clone();if((phase&31)!=0)return new Visit(fleets,tasks,scratch);
            fleets=visibility.Apply(fleets,-1,0,0,0,14).CopyFleetPool();fleets=visibility.Apply(fleets,1,0,0,0,14).CopyFleetPool();record=tasks.CopyTaskRecord(16);
            if(nonempty){BitConverter.GetBytes(2).CopyTo(record,200);BitConverter.GetBytes((short)x).CopyTo(fleets,actor+40);BitConverter.GetBytes((short)y).CopyTo(fleets,actor+50);}
            var scan=PracticeFleetCandidates.Evaluate(ships,fleets,record,rules.Metadata,rules.Ranges,16,1,1);if(!scan.EquipmentFound||scan.Candidates.Count!=0||scan.RouteUiRequests!=0)throw new NotSupportedException("Carried owner requires an equipped actor with no admitted target.");
            fleets=scan.CopyFleetPool();record=scan.CopyTaskRecord();Array.Clear(record,212,24);tasks=tasks.WithTaskRecord(16,record);scan.CopyScratchBytes().CopyTo(scratch,0);BitConverter.GetBytes(-1).CopyTo(scratch,176);
            if(!nonempty)
            {
                goal=I(record,200);
                if(goal==2){var delay=PracticeGoalDelay.Schedule(fleets,tasks,16,clock,32000);fleets=delay.CopyFleetPool();tasks=delay.Backing;}
                else if(goal==3){var emit=PracticeGoalDelay.EmitWhenDue(fleets,tasks,16,clock);fleets=emit.CopyFleetPool();tasks=emit.Backing;}
                else if(goal==4){BitConverter.GetBytes((short)x).CopyTo(fleets,actor+40);BitConverter.GetBytes((short)y).CopyTo(fleets,actor+50);}
                else throw new NotSupportedException("Only carried task2/goals2..4 are compared.");
            }
            return new Visit(fleets,tasks,scratch);
        }
    }
}
