using System;
using System.IO;

namespace FleetLab
{
    // Original1422 / independent1423 / fresh1425. Prefix tasks now progress
    // under continuous source phase and body time, rather than six forced visits.
    internal sealed class PracticePairedClockOwner
    {
        readonly PracticeIntentPreparationRules rules;
        readonly PracticeOwnerVisibilityRules visibility;
        internal PracticePairedClockOwner(string programs)
        { rules=new PracticeIntentPreparationRules(programs); visibility=PracticeOwnerVisibilityRules.Load(programs); }
        static int I(byte[] b,int at) { return BitConverter.ToInt32(b,at); }
        static int W(byte[] b,int at) { return BitConverter.ToInt16(b,at); }
        static void Put(byte[] b,int at,int value) { BitConverter.GetBytes(value).CopyTo(b,at); }
        static void Word(byte[] b,int at,int value) { BitConverter.GetBytes(unchecked((short)value)).CopyTo(b,at); }
        internal sealed class Visit
        {
            readonly byte[] fleets,scratch;
            internal PracticeAiSharedBacking Backing { get; private set; }
            internal PracticeAiRouteGrid FirstGrid { get; private set; }
            internal PracticeAiRouteGrid SecondGrid { get; private set; }
            internal uint Random { get; private set; }
            internal int SelectedWaypoint { get; private set; }
            internal int UiRequests { get; private set; }
            internal Visit(byte[] fleets,PracticeAiSharedBacking backing,PracticeAiRouteGrid first,PracticeAiRouteGrid second,
                byte[] scratch,uint random,int selected,int ui)
            {this.fleets=fleets;Backing=backing;FirstGrid=first;SecondGrid=second;this.scratch=scratch;Random=random;SelectedWaypoint=selected;UiRequests=ui;}
            internal byte[] CopyFleetPool() { return (byte[])fleets.Clone(); }
            internal byte[] CopyCandidateScratch() { return (byte[])scratch.Clone(); }
        }

        internal Visit Advance(byte[] ships,byte[] fleets,byte[] terrain,PracticeAiSharedBacking backing,
            PracticeAiRouteGrid first,PracticeAiRouteGrid second,byte[] candidate,uint phase,int clock,uint random,
            int selectedWaypoint,int frame,PracticePairedClockProfile profile)
        {
            if(ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||terrain==null||terrain.Length!=246000||
                backing==null||candidate==null||candidate.Length!=1184)throw new InvalidDataException("Complete clocked pair pools/backing required.");
            if(PracticePairedClock.SourcePauseAt(profile,frame)!=0||phase!=31+PracticePairedClock.SourceActiveAt(profile,frame)||
                clock!=PracticePairedClock.SourceSampleAt(profile,frame)||selectedWaypoint!=4&&selectedWaypoint!=-1)
                throw new NotSupportedException("Only the compared active clock/phase/frame sequence is admitted.");
            if(first==null||second==null||first.TaskSlot!=16||second.TaskSlot!=17)throw new InvalidDataException("Initialized pair grids16/17 required.");
            int delayWeight=profile==PracticePairedClockProfile.Difficulty1Cadence?16000:profile==PracticePairedClockProfile.Difficulty2Cadence?8000:profile==PracticePairedClockProfile.Difficulty3Cadence?4000:32000;
            for(int slot=0;slot<250;slot++)
            {
                int at=slot*492;var task=backing.CopyTaskRecord(slot);bool actor=slot==16||slot==17;
                if(I(fleets,at)!=(actor?1:0)||I(fleets,at+472)!=0||I(task,204)!=0x4b47a0+at||
                    BitConverter.ToUInt32(task,208)!=0x70000010u+(uint)(slot*6432)||
                    (slot!=16&&(I(task,304)!=0||fleets[at+482]!=255)))
                    throw new NotSupportedException("Clocked pair retains only initialized actors16/17,with navigation16 only.");
                foreach(int offset in new[]{464,465,466,467,480,481,486})if(fleets[at+offset]!=0)
                    throw new NotSupportedException("Uncompared policy or visibility dependency.");
                if(actor)
                {
                    int goal=I(task,200),nav=I(task,304);
                    if(W(fleets,at+4)!=slot||W(fleets,at+6)!=1||W(fleets,at+60)!=(slot==16?3:5)||fleets[at+485]!=2||
                        I(fleets,at+476)!=0||goal<0||goal>4||I(task,0)!=(goal==0?0:2)||
                        I(task,308)!=(goal<=1?-1:-2)||(nav!=0&&nav!=1)||(fleets[at+482]!=254&&fleets[at+482]!=255))
                        throw new NotSupportedException("Clocked pair retains original owner1/task0→2/goals0..4/rosters/speed words.");
                }
            }
            for(int unit=0;unit<1500;unit++)
            {
                int at=unit*268,kind=I(ships,at);
                if(kind>=5&&kind<=7)for(int n=0;n<4;n++)if(I(ships,at+56+n*4)!=0)
                    throw new NotSupportedException("Clocked comparison excludes active carrier links.");
            }

            for(int slot=0;slot<250;slot++)
            {
                if(slot==16&&(I(backing.CopyTaskRecord(slot),304)!=0||fleets[slot*492+482]!=255))
                {
                    var nav=(profile==PracticePairedClockProfile.Difficulty1Cadence||profile==PracticePairedClockProfile.Difficulty2Cadence)?PracticeQueuedNavigation.EvaluateForIntermediateDifficultyPair(first,fleets,terrain,backing,clock,profile==PracticePairedClockProfile.Difficulty1Cadence?1:2):profile==PracticePairedClockProfile.Difficulty3Cadence?PracticeQueuedNavigation.EvaluateForDifficultyPair(first,fleets,terrain,backing,clock):profile==PracticePairedClockProfile.Cadence40Milliseconds?PracticeQueuedNavigation.EvaluateForCadencedPair(first,fleets,terrain,backing,clock):PracticeQueuedNavigation.EvaluateForClockedPair(first,fleets,terrain,backing,clock);
                    fleets=nav.CopyFleetPool();backing=nav.Backing;first=nav.Grid;
                }
                else backing=PracticeNavigationGate.Evaluate(fleets,backing,slot).Backing;
            }
            var scratch=(byte[])candidate.Clone();int selected=selectedWaypoint,ui=0;
            if((phase&31)!=0)return new Visit(fleets,backing,first,second,scratch,random,selected,ui);
            fleets=visibility.Apply(fleets,-1,0,0,0,14).CopyFleetPool();fleets=visibility.Apply(fleets,1,0,0,0,14).CopyFleetPool();
            foreach(int slot in new[]{16,17})
            {
                int at=slot*492;var record=backing.CopyTaskRecord(slot);
                if(W(fleets,at+40)!=-1&&I(record,304)==0&&I(fleets,at+476)!=2)
                {
                    int count=0;while(count<5&&W(fleets,at+40+count*2)!=-1)count++;
                    Put(record,200,2);Word(fleets,at+40+(count-1)*2,I(record,8));Word(fleets,at+50+(count-1)*2,I(record,12));
                }
                var scan=PracticeFleetCandidates.Evaluate(ships,fleets,record,rules.Metadata,rules.Ranges,slot,1,1);
                if(!scan.EquipmentFound||scan.Candidates.Count!=0||scan.RouteUiRequests!=0)
                    throw new NotSupportedException("Compared equipped pair requires no admitted target.");
                fleets=scan.CopyFleetPool();record=scan.CopyTaskRecord();Array.Clear(record,212,24);
                scan.CopyScratchBytes().CopyTo(scratch,0);Put(scratch,176,-1);backing=backing.WithTaskRecord(slot,record);
                if(W(fleets,at+40)==-1)
                {
                    int goal=I(record,200);
                    if(goal==0)
                    {Array.Copy(record,0,record,20,180);Array.Clear(record,0,20);Put(record,0,2);Put(record,200,1);selected=-1;ui++;backing=backing.WithTaskRecord(slot,record);}
                    else if(goal==1)
                    {
                        random=unchecked(random*214013u+2531011u);int x=(int)((random>>16)&32767u)%64*10;
                        random=unchecked(random*214013u+2531011u);int y=(int)((random>>16)&32767u)%64*10;
                        Put(record,8,x);Put(record,12,y);Put(record,308,-2);Put(record,200,2);fleets[at+485]=2;
                        backing=backing.WithTaskRecord(slot,record);
                    }
                    else if(goal==2&&I(record,304)==1)
                    {
                        if(slot!=16)throw new NotSupportedException("Only clocked actor16 navigation was compared.");
                        var route=PracticeGoalRoute.BuildForInitializedIntent(first,fleets,terrain,backing,clock,false,(profile==PracticePairedClockProfile.Cadence40Milliseconds||profile==PracticePairedClockProfile.Difficulty3Cadence||profile==PracticePairedClockProfile.Difficulty1Cadence||profile==PracticePairedClockProfile.Difficulty2Cadence)?1024:256,profile==PracticePairedClockProfile.Difficulty1Cadence?PracticeNavigationProfile.DifficultyOnePairedTask2:profile==PracticePairedClockProfile.Difficulty2Cadence?PracticeNavigationProfile.DifficultyTwoPairedTask2:profile==PracticePairedClockProfile.Difficulty3Cadence?PracticeNavigationProfile.DifficultyPairedTask2:profile==PracticePairedClockProfile.Cadence40Milliseconds?PracticeNavigationProfile.CadencedPairedTask2:PracticeNavigationProfile.ClockedPairedTask2);
                        backing=route.Backing;first=route.Grid;
                    }
                    else if(goal==2||goal==3)
                    {
                        var delay=goal==2?PracticeGoalDelay.Schedule(fleets,backing,slot,clock,delayWeight):PracticeGoalDelay.EmitWhenDue(fleets,backing,slot,clock);
                        fleets=delay.CopyFleetPool();backing=delay.Backing;
                    }
                    else if(goal==4){Word(fleets,at+40,I(record,8));Word(fleets,at+50,I(record,12));}
                    else throw new NotSupportedException("Uncompared clocked task transition.");
                }
            }
            return new Visit(fleets,backing,first,second,scratch,random,selected,ui);
        }
    }
}
