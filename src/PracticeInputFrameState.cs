using System;
namespace FleetLab {
    // Compared caller slice410EAA..410F64 under counted/no-op operation bodies.
    // Earlier hover/cache/producer phases and later camera scroll are excluded.
    internal sealed class PracticeInputFrameState {
        internal readonly uint PreviousMask;
        internal readonly string Calls;
        internal PracticeInputFrameState(uint previous){PreviousMask=previous;Calls="";}
        PracticeInputFrameState(uint previous,string calls){PreviousMask=previous;Calls=calls;}
        internal PracticeInputFrameState Apply(short gateWord,int participantKind,uint current) {
            if(gateWord!=0||participantKind==1)return new PracticeInputFrameState(PreviousMask,"");
            string calls="";
            bool now=(current&1)!=0,before=(PreviousMask&1)!=0;
            if(now){if(!before)calls+="P";calls+="H";}else if(before)calls+="R";
            now=(current&2)!=0;before=(PreviousMask&2)!=0;
            if(now){if(!before)calls+="p";calls+="h";}else if(before)calls+="r";
            return new PracticeInputFrameState(current,calls);
        }
    }
}
