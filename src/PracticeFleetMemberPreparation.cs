using System;
using System.IO;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
namespace FleetLab
{
    // B9A8...6A569: reached41D2B0/41D0D0/41D240 preparation paths.
    // Original527/independent528 establish768 controlled prefixes. State2 is
    // observable but NEVER executed. Caller comparison word0/1 is supplied:
    // the state1 path reads this stack local before a state0 path writes it.
    public sealed class PracticeFleetMemberPreparation
    {
        byte[] ships,fleets,task,metadata,ranges,combat,delays;
        PracticeFleetCandidates scan;
        int firstDeadline;
        int actor=16,scenario=1,activeOwner=1;bool scenarioFirstVisit;
        public int EquipmentProfile {get;private set;}
        public int EligibilityProfile {get;private set;}
        public int InitialTask {get;private set;}
        public int Difficulty {get;private set;}
        public bool PlayerOverride {get;private set;}
        public int ComparisonWord {get;private set;}
        public int Visits {get;private set;}
        public int Clock {get;private set;}
        public bool UsesProducedVisibility {get;private set;}
        public int VisibilityPreset {get;private set;}
        public int SelectedWaypoint {get;private set;}
        public int RouteUiRequests {get;private set;}
        public int TaskKind {get{return I(task,0);}}
        public bool HasScanned {get{return scan!=null;}}
        public bool FiringBoundary {get{for(int n=0;n<6;n++)if(I(task,212+n*4)==2)return true;return false;}}
        public bool CanAdvance {get{return !scenarioFirstVisit&&Visits<3&&!FiringBoundary;}}
        public int F2Delay {get{return I(delays,0)/(1<<Difficulty);}}
        public int F3Delay {get{return I(delays,4)/(1<<Difficulty);}}
        public int NextClock
        {
            get
            {
                if(!CanAdvance)throw new InvalidOperationException("The captured preparation prefix is complete.");if(Visits==0)return 12345;if(Visits==2)return firstDeadline;
                int due=int.MaxValue;for(int n=0;n<6;n++)if(I(task,212+n*4)==1)due=Math.Min(due,I(task,236+n*4));return due==int.MaxValue?12345:unchecked(due-1);
            }
        }
        public ReadOnlyCollection<int> Candidates {get{return scan==null?Array.AsReadOnly(new int[0]):scan.Candidates;}}
        public int MemberState(int member){Member(member);return I(task,212+member*4);}
        public int MemberDue(int member){Member(member);return I(task,236+member*4);}
        public int MemberTarget(int member){Member(member);return MemberState(member)==0?-1:I(task,260+member*4);}
        public int WeaponField(int member){Member(member);return I(ships,(30+member)*268+84);}
        static void Member(int member){if(member<0||member>1)throw new ArgumentOutOfRangeException("member","The captured source roster has two members.");}
        public byte[] CopyShipPool(){return (byte[])ships.Clone();}
        public byte[] CopyFleetPool(){return (byte[])fleets.Clone();}
        public byte[] CopyTaskRecord(){return (byte[])task.Clone();}
        public byte[] CopyScratchBytes(){if(scan==null)throw new InvalidOperationException("No scan has produced scratch data yet.");return scan.CopyScratchBytes();}
        internal byte[] CopyRawList(){if(scan==null)throw new InvalidOperationException("No scan has produced a list yet.");return scan.CopyRawList();}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static void I(byte[] b,int p,int v){BitConverter.GetBytes(v).CopyTo(b,p);}static void W(byte[] b,int p,int v){BitConverter.GetBytes((short)v).CopyTo(b,p);}
        static string Hash(byte[] b){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","");}
        static byte[] Table(string folder,string file,int length,string hash){var b=File.ReadAllBytes(Path.Combine(folder,file));if(b.Length!=length||Hash(b)!=hash)throw new InvalidDataException("Member preparation requires the supported table "+file);return b;}
        public static PracticeFleetMemberPreparation Create(string programs,PracticeMapStartup startup,int equipment,int eligibility,int initialTask,int difficulty,bool playerOverride,int comparisonWord)
        {
            if(startup==null)throw new ArgumentNullException("startup");if(startup.Seed!=731)throw new NotSupportedException("Member preparation admits BSSB202 seed731 only.");
            if(equipment<0||equipment>5)throw new ArgumentOutOfRangeException("equipment");if(eligibility<0||eligibility>3)throw new ArgumentOutOfRangeException("eligibility");if(initialTask!=0&&initialTask!=8)throw new ArgumentOutOfRangeException("initialTask");if(difficulty<0||difficulty>3)throw new ArgumentOutOfRangeException("difficulty");if(comparisonWord!=0&&comparisonWord!=1)throw new ArgumentOutOfRangeException("comparisonWord");
            var c=new PracticeFleetMemberPreparation{ships=startup.Stages[3].CopyShipPool(),fleets=startup.Stages[3].CopyFleetPool(),task=PracticeFleetServiceContext.CreateDiagnostic(16),EquipmentProfile=equipment,EligibilityProfile=eligibility,InitialTask=initialTask,Difficulty=difficulty,PlayerOverride=playerOverride,ComparisonWord=comparisonWord,Clock=12345,SelectedWaypoint=3};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");
            I(c.task,0,initialTask);
            if(equipment!=0)for(int member=0;member<2;member++)
            {
                int unit=30+member,length=W(c.ships,unit*268+14);if(length<=0||length>6)throw new InvalidDataException("Member preparation supplied length.");
                for(int n=0;n<length*4;n++)I(c.ships,unit*268+100+n*4,0);for(int n=0;n<35;n++)W(c.ships,unit*268+196+n*2,0);
                int weapon=equipment==2&&member==0||equipment==3?14:equipment==4?19:equipment==5?(member==0?14:19):0;if(weapon!=0){I(c.ships,unit*268+100,weapon);W(c.ships,unit*268+196+weapon*2,7);}
            }
            for(int slot=0;slot<250;slot++)if(I(c.fleets,slot*492)!=0)c.fleets[slot*492+467]=(byte)(eligibility==3||eligibility==1&&slot==14||eligibility==2&&(slot==14||slot==15)?1:0);
            return c;
        }
        public static PracticeFleetMemberPreparation CreateFromVisibility(string programs,PracticeMapStartup startup,PracticeVisibleCandidates joined,int initialTask,int difficulty,bool playerOverride,int comparisonWord)
        {
            if(joined==null)throw new ArgumentNullException("joined");
            if(joined.Visibility.Owner!=1||joined.Scan.Actor!=16)throw new NotSupportedException("The visibility-to-preparation continuation admits owner1 / surface actor16 only.");
            // Revalidate the captured real-map boundary, retaining the earlier
            // supplied-input factory and its request-continuation guards.
            var verified=PracticeVisibleCandidates.Create(programs,startup,joined.Visibility);
            var c=Create(programs,startup,0,0,initialTask,difficulty,playerOverride,comparisonWord);
            c.ships=verified.Scan.CopyShipPool();c.fleets=verified.Scan.CopyFleetPool();c.EligibilityProfile=-1;c.UsesProducedVisibility=true;c.VisibilityPreset=joined.Visibility.Preset;return c;
        }
        public PracticeFleetMemberPreparation Advance()
        {
            if(!CanAdvance)throw new InvalidOperationException(FiringBoundary?"Firing state reached;this preparation study stops before executing it.":"Three captured preparation visits are complete;reset this copy.");
            var next=(PracticeFleetMemberPreparation)MemberwiseClone();next.ships=(byte[])ships.Clone();next.fleets=(byte[])fleets.Clone();next.task=(byte[])task.Clone();next.Clock=NextClock;
            if(Visits==1)next.firstDeadline=unchecked(next.Clock+1);next.Visit();next.Visits++;return next;
        }
        internal PracticeFleetMemberPreparation CopyForRequests(int visibility)
        {
            if(Visits!=3||EquipmentProfile<3||EquipmentProfile>5||EligibilityProfile!=2||PlayerOverride||(Difficulty!=0&&Difficulty!=2)||visibility<1||visibility>3)throw new NotSupportedException("Choose a captured request continuation prefix.");
            var next=(PracticeFleetMemberPreparation)MemberwiseClone();next.ships=(byte[])ships.Clone();next.fleets=(byte[])fleets.Clone();next.task=(byte[])task.Clone();next.fleets[14*492+467]=next.fleets[15*492+467]=(byte)visibility;return next;
        }
        internal PracticeFleetMemberPreparation CopyForProducedRequests()
        {
            if(!CanCopyProducedRequests)throw new NotSupportedException("Choose a completed produced-visibility owner1 preparation: difficulty2,override0,comparison0,task0/8,original equipment;both members must reach state2.");
            var next=(PracticeFleetMemberPreparation)MemberwiseClone();next.ships=(byte[])ships.Clone();next.fleets=(byte[])fleets.Clone();next.task=(byte[])task.Clone();return next;
        }
        public bool CanCopyProducedRequests {get{return UsesProducedVisibility&&VisibilityPreset>=0&&VisibilityPreset<=1&&EquipmentProfile==0&&EligibilityProfile==-1&&Visits==3&&Difficulty==2&&!PlayerOverride&&ComparisonWord==0&&(InitialTask==0||InitialTask==8)&&MemberState(0)==2&&MemberState(1)==2&&MemberTarget(0)==15&&MemberTarget(1)==15&&fleets[15*492+467]==1&&WeaponField(0)==(InitialTask==0?18:22)&&WeaponField(1)==(InitialTask==0?17:22);}}
        internal PracticeFleetMemberPreparation ApplyRequestVisit(FleetMemberRequestSink sink,int globalWeapon)
        {
            bool admitted=UsesProducedVisibility?(globalWeapon==0||globalWeapon==17||globalWeapon==18||globalWeapon==22):(globalWeapon==0||globalWeapon==14||globalWeapon==19);
            if(sink==null||Visits!=3||!admitted)throw new InvalidOperationException("Choose one captured member request visit.");
            var next=(PracticeFleetMemberPreparation)MemberwiseClone();next.ships=(byte[])ships.Clone();next.fleets=(byte[])fleets.Clone();next.task=(byte[])task.Clone();next.Visit(sink,globalWeapon);next.Visits++;return next;
        }
        // First state-zero visit in the four pinned scenario205 histories only.
        internal static PracticeFleetMemberPreparation ScenarioFirstVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            for(int n=0;n<6;n++)if(I(task,212+n*4)!=0)throw new NotSupportedException("Only initial member state0 is admitted, no firing/state1 alias visit");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit();c.Visits=1;return c;
        }
        // New finite continuation; old state0-only factory above is unchanged.
        internal static PracticeFleetMemberPreparation ScenarioContinuedVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(phase!=0x13579c00||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the second aligned scenario owner visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>1)throw new NotSupportedException("Second scenario preparation stops before executing state2 requests");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit();c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioFifthWaitVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(phase!=0x13579c60||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the fifth aligned startup1000 scenario owner wait visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>1)throw new NotSupportedException("Fifth scenario preparation stops before executing state2 requests");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit();c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioEighthWaitVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(phase!=0x13579cc0||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the eighth aligned startup1000 scenario owner wait visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>1)throw new NotSupportedException("Eighth scenario preparation stops before executing state2 requests");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit();c.Visits=1;return c;
        }
        // Original2376 C40: all reached member states are0. Reuse the
        // existing zero-state leaf without admitting state1 or state2 here.
        internal static PracticeFleetMemberPreparation ScenarioSeventhWaitVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int participantKind,uint phase)
        {
            if(phase!=0x13579ca0||selectedWaypoint!=-1||participantKind<0||participantKind>2)throw new NotSupportedException("Only separately compared CA0 state-zero wait renewal.");
            return ScenarioFirstVisit(programs,ships,fleets,task,actor,clock,selectedWaypoint);
        }
        internal static PracticeFleetMemberPreparation ScenarioFourthWaitVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int participantKind,uint phase)
        {
            if(phase!=0x13579c40||selectedWaypoint!=-1||participantKind<0||participantKind>2)throw new NotSupportedException("Only compared C40 state-zero wait renewal.");
            return ScenarioFirstVisit(programs,ships,fleets,task,actor,clock,selectedWaypoint);
        }
        internal static PracticeFleetMemberPreparation ScenarioRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579c20||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the third aligned scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Third scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioSixthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579c80||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the sixth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Sixth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioNinthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579ce0||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the ninth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Ninth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioTenthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579d00||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the tenth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Tenth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioEleventhWaitVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(phase!=0x13579d20||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the eleventh aligned startup1000 scenario owner wait visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>1)throw new NotSupportedException("Eleventh scenario preparation stops before executing state2 requests");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit();c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioTwelfthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579d40||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the twelfth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Twelfth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioThirteenthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579d60||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the thirteenth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Thirteenth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioFourteenthWaitVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(phase!=0x13579d80||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the fourteenth aligned startup1000 scenario owner wait visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>1)throw new NotSupportedException("Fourteenth scenario preparation stops before executing state2 requests");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit();c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioFifteenthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579da0||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the fifteenth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Fifteenth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioSixteenthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579dc0||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the sixteenth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Sixteenth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,0);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioSeventeenthWaitVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase)
        {
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(phase!=0x13579de0||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the seventeenth aligned startup1000 scenario owner wait visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>1)throw new NotSupportedException("Seventeenth scenario preparation stops before executing state2 requests");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit();c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioEighteenthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            // Compared selected-weapon context: supplied cached command selects18 at RVA000FBC48.
            // 41D2B0 tests ammunition at this global weapon after request production.
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579e00||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the eighteenth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Eighteenth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,18);c.Visits=1;return c;
        }
        internal static PracticeFleetMemberPreparation ScenarioNineteenthRequestVisit(string programs,byte[] ships,byte[] fleets,byte[] task,int actor,int clock,int selectedWaypoint,int owningParticipantKind,uint phase,FleetMemberRequestSink requests)
        {
            // Compared selected-weapon context: supplied cached command selects18 at RVA000FBC48.
            // 41D2B0 tests ammunition at this global weapon after request production.
            if(ships==null||fleets==null||task==null||ships.Length!=402000||fleets.Length!=123000||task.Length!=312||actor<0||actor>=250||(W(fleets,actor*492+6)!=-1&&W(fleets,actor*492+6)!=1))throw new InvalidDataException("Compared neutral joined input");
            if(BitConverter.ToUInt32(task,204)!=0x4b47a0u+(uint)(actor*492)||W(fleets,actor*492+4)!=actor)throw new InvalidDataException("Scenario task and actor identity mismatch.");
            if(requests==null||phase!=0x13579e20||selectedWaypoint!=-1||owningParticipantKind<0||owningParticipantKind>2)throw new NotSupportedException("Only the nineteenth aligned startup1000 scenario owner request visit is compared");
            for(int n=0;n<6;n++)if(I(task,212+n*4)<0||I(task,212+n*4)>2)throw new NotSupportedException("Nineteenth scenario request visit admits states0/1/2 only");
            var c=new PracticeFleetMemberPreparation{ships=(byte[])ships.Clone(),fleets=(byte[])fleets.Clone(),task=(byte[])task.Clone(),actor=actor,scenario=5,activeOwner=W(fleets,actor*492+6),scenarioFirstVisit=true,PlayerOverride=W(fleets,actor*492+6)==-1||owningParticipantKind==1,Difficulty=3,Clock=clock,SelectedWaypoint=selectedWaypoint,ComparisonWord=0};
            c.metadata=Table(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");c.ranges=Table(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");c.combat=Table(programs,"CombatMath.seqbin",1152,"976F96563684FC08774653BADCC75AF765F781605E91B4DF270936DEE7E2C337");c.delays=Table(programs,"AiPreparationDelays.seqbin",8,"545F5A83A9D7ADDC56D100898BBFAE1FC223BEFCD1F091ED724FB225F4BA39FE");c.Visit(requests,18);c.Visits=1;return c;
        }
        void Visit(){Visit(null,0);}
        void Visit(FleetMemberRequestSink requests,int globalWeapon)
        {
            scan=PracticeFleetCandidates.Evaluate(ships,fleets,task,metadata,ranges,actor,scenario,activeOwner);ships=scan.CopyShipPool();fleets=scan.CopyFleetPool();task=scan.CopyTaskRecord();RouteUiRequests+=scan.RouteUiRequests;if(scan.RouteUiRequests>0)SelectedWaypoint=scan.SelectedWaypoint;
            if(scan.Candidates.Count==0){Array.Clear(task,212,24);return;}
            int cursor=0,comparison=ComparisonWord;
            for(int member=0;member<6;member++)
            {
                uint reference=BitConverter.ToUInt32(fleets,actor*492+16+member*4);if(reference==0)continue;long delta=(long)reference-0x4fc340;if(delta<0||delta>=402000||delta%268!=0)throw new InvalidDataException("Member preparation normalized roster.");int unit=(int)(delta/268),state=I(task,212+member*4);
                if(state==0){comparison=cursor;cursor=Choose(unit,cursor,member);}
                else if(state==1){if(PlayerOverride)I(task,236+member*4,2);if(I(task,236+member*4)<=Clock)I(task,212+member*4,2);}
                else if(state==2&&requests!=null)
                {
                    requests.Apply(ships,fleets,unit,I(task,260+member*4));I(task,212+member*4,W(ships,unit*268+196+globalWeapon*2)!=0&&scan.Candidates.Count>0?1:0);
                }
                else throw new NotSupportedException("Only member states0 and1 may execute in this study.");
                if(comparison!=cursor&&Difficulty<2)break;if(cursor>=scan.Candidates.Count)break;
            }
        }
        int Choose(int unit,int cursor,int member)
        {
            if(W(ships,unit*268+12)!=actor||cursor<0||cursor>=scan.Candidates.Count)throw new NotSupportedException("Member preparation parent context or target cursor is outside captured input.");int target=scan.Candidates[cursor];if(target<0||target>=250)throw new InvalidDataException("Member preparation target id.");int targetKind=I(fleets,target*492),length=W(ships,unit*268+14),best=0;if(targetKind<0||targetKind>=13||length>6)throw new NotSupportedException("Member preparation target kind or length.");
            for(int n=0;n<length*4;n++)
            {
                int weapon=I(ships,unit*268+100+n*4);if(weapon<0||weapon>=(scenarioFirstVisit?41:35)||unit*268+196+weapon*2+2>ships.Length)throw new NotSupportedException("Member preparation weapon/ammo field exceeds captured storage.");if(W(ships,unit*268+196+weapon*2)==0)continue;bool f3=I(task,0)==8||I(fleets,actor*492)==9&&I(task,0)==4;
                if(metadata[weapon]!=0xf2&&(!f3||metadata[weapon]!=0xf3))continue;if(unchecked((sbyte)combat[weapon*13+targetKind])>unchecked((sbyte)combat[best*13+targetKind]))best=weapon;
            }
            if(best!=0){I(ships,unit*268+84,best);I(task,260+member*4,target);I(task,212+member*4,1);I(task,236+member*4,unchecked(Clock+(metadata[best]==0xf3?F3Delay:F2Delay)));cursor++;}
            if(cursor>=scan.Candidates.Count&&Difficulty>1)cursor=0;return cursor;
        }
    }
}
