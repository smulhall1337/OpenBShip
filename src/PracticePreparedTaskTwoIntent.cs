using System;using System.IO;using System.Security.Cryptography;
namespace FleetLab
{
    internal sealed class PracticeIntentPreparationRules
    {
        internal readonly byte[] Metadata,Ranges;
        internal PracticeIntentPreparationRules(string programs)
        {
            Metadata=Read(programs,"EquipmentDispatchKinds.seqbin",41,"02CE3E390AC8866AD1F584102B9D10011B3D62663642AF1B117DE8A8D5A63A74");
            Ranges=Read(programs,"AiCandidateRawRanges.seqbin",82,"BAD7B5737AE23238DF5F15E582D54426208E9A226AFF78F48696198B702DB68F");
        }
        static byte[] Read(string folder,string name,int bytes,string hash)
        {
            var b=File.ReadAllBytes(Path.Combine(folder,name));using(var h=SHA256.Create())if(b.Length!=bytes||BitConverter.ToString(h.ComputeHash(b)).Replace("-","")!=hash)throw new InvalidDataException("Unrecognized intent preparation table "+name);return b;
        }
    }
    // A prepared context cannot be supplied by asserting a boolean. The source
    // six-handler inert profile and actual equipment/no-target scan must pass.
    internal sealed class PracticePreparedTaskTwoIntent
    {
        readonly byte[] fleets,record,scratch;
        internal uint RandomState{get;private set;}internal int SelectedWaypoint{get;private set;}
        PracticePreparedTaskTwoIntent(byte[] f,byte[] r,byte[] c,uint random,int waypoint)
        {fleets=f;record=r;scratch=c;RandomState=random;SelectedWaypoint=waypoint;}
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
        internal static PracticePreparedTaskTwoIntent Prepare(byte[] ships,byte[] fleets,byte[] record,byte[] scratch,uint random,int waypoint,PracticeIntentPreparationRules rules)
        {
            if(ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000||record==null||record.Length!=312||scratch==null||scratch.Length!=1184||rules==null)throw new InvalidDataException("Complete intent preparation inputs required.");
            for(int unit=0;unit<1500;unit++){int at=unit*268,kind=I(ships,at);if(kind<5||kind>7)continue;for(int n=0;n<4;n++)if(I(ships,at+56+n*4)!=0)throw new NotSupportedException("Intent preparation excludes active carrier links.");}
            for(int slot=0;slot<250;slot++)
            {
                int at=slot*492;if(I(fleets,at)!=(slot==16?1:0)||I(fleets,at+472)!=0||fleets[at+482]!=255)throw new NotSupportedException("Only the copied single-fleet/no-contact intent profile is compared.");
                foreach(int p in new[]{464,465,466,467,480,481,486})if(fleets[at+p]!=0)throw new NotSupportedException("Visibility/policy/controller dependencies are outside this intent profile.");
            }
            int goal=I(record,200);if(goal<0||goal>3||I(record,0)!=(goal==0?0:2)||I(record,304)!=0||BitConverter.ToInt16(fleets,16*492+40)!=-1)throw new NotSupportedException("Compared inert task0 or task2/goals1..3 with empty first waypoint required.");
            // 41C160/1E0/360/440/590/690 all return under these conditions.
            // The existing service dispatcher retains its narrower API.
            var scan=PracticeFleetCandidates.Evaluate(ships,fleets,record,rules.Metadata,rules.Ranges,16,1,1);
            if(!scan.EquipmentFound||scan.Candidates.Count!=0||scan.RouteUiRequests!=0)throw new NotSupportedException("An equipped actor with no admitted target is required before task intent selection.");
            var r=scan.CopyTaskRecord();Array.Clear(r,212,24);var c=(byte[])scratch.Clone();scan.CopyScratchBytes().CopyTo(c,0);BitConverter.GetBytes(-1).CopyTo(c,176);
            return new PracticePreparedTaskTwoIntent(scan.CopyFleetPool(),r,c,random,waypoint);
        }
        internal byte[] CopyFleetPool(){return(byte[])fleets.Clone();}internal byte[] CopyTaskRecord(){return(byte[])record.Clone();}internal byte[] CopyCandidateScratch(){return(byte[])scratch.Clone();}
    }
}
