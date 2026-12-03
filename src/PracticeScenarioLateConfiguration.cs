using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
namespace FleetLab
{
    internal sealed class PracticeScenarioCarrierAllocation
    {
        public readonly int ParentUnit, ParentFleet, Equipment, DestinationFleet, Kind, Link;
        internal PracticeScenarioCarrierAllocation(int parent,int fleet,int equipment,int destination,int kind,int link)
        {
            ParentUnit=parent;ParentFleet=fleet;Equipment=equipment;DestinationFleet=destination;Kind=kind;Link=link;
        }
    }
    internal sealed class PracticeScenarioLateResult
    {
        readonly byte[] ships,fleets;
        readonly ReadOnlyCollection<PracticeScenarioCarrierAllocation> allocations;
        readonly ReadOnlyCollection<int> cleared;
        public int NextInactiveFleet { get; private set; }
        public int NumberedMapObjects { get; private set; }
        public ReadOnlyCollection<PracticeScenarioCarrierAllocation> CarrierGroups { get { return allocations; } }
        public ReadOnlyCollection<int> ClearedMarkerUnits { get { return cleared; } }
        internal PracticeScenarioLateResult(byte[] s,byte[] f,int next,int numbered,List<PracticeScenarioCarrierAllocation> groups,List<int> markers)
        {
            ships=s;fleets=f;NextInactiveFleet=next;NumberedMapObjects=numbered;allocations=groups.AsReadOnly();cleared=markers.AsReadOnly();
        }
        public byte[] CopyShipPool(){return (byte[])ships.Clone();}
        public byte[] CopyFleetPool(){return (byte[])fleets.Clone();}
    }
    // RIP SHA B9A8AEFD1E5CED839670DF69B47C596175F38A3C99E33E584FFDD32D2006A569.
    // Compared2101/2110/2142:42C100 data pass;explicit neutral word22 supplied by caller.
    // Only pinned BSSB205 cold profiles;callback is separately composed by checker.
    // Complete copied pools; offscreen aircraft factories only. No inventory
    // startup, callback/button layout, selection, rendering, AI or mission flow.
    internal static class PracticeScenarioLateConfiguration
    {
        static int I(byte[] b,int p){return BitConverter.ToInt32(b,p);}
        static int W(byte[] b,int p){return BitConverter.ToInt16(b,p);}
        static int Unit(uint reference)
        {
            long at=(long)reference-0x4fc340;
            if(at<0||at>=402000||at%268!=0)throw new InvalidDataException("Late configuration reached an invalid normalized unit reference.");
            return (int)(at/268);
        }
        static int Next(byte[] fleets,int start)
        {
            for(int slot=start;slot<250;slot++)if(I(fleets,slot*492)==0)return slot;
            throw new InvalidDataException("Late configuration has no admitted next inactive fleet; no copied result was published.");
        }
        public static PracticeScenarioLateResult ApplyOffscreen(PracticeUnitCatalog catalog,byte[] shipPool,byte[] fleetPool,short localOwner,ushort neutralWord)
        {
            if(localOwner!=-2)throw new NotSupportedException("Only the compared supplied offscreen local owner-2 is admitted");
            if(catalog==null)throw new ArgumentNullException("catalog");
            if(shipPool==null||shipPool.Length!=402000||fleetPool==null||fleetPool.Length!=123000)throw new InvalidDataException("Late configuration requires complete unit and fleet pools.");
            var ships=(byte[])shipPool.Clone();var fleets=(byte[])fleetPool.Clone();
            int next=Next(fleets,0),numbered=0;var counters=new int[]{1,1,1,1};
            var groups=new List<PracticeScenarioCarrierAllocation>();var markers=new List<int>();
            for(int fleet=0;fleet<250;fleet++)
            {
                int at=fleet*492;
                if(I(fleets,at)==11)
                {
                    int owner=W(fleets,at+6);
                    if(owner< -1||owner>3)throw new InvalidDataException("Late map-object owner outside compared stack table/spill");
                    if(owner==-1){fleets[at+484]=unchecked((byte)neutralWord);neutralWord=unchecked((ushort)(neutralWord+1));}else fleets[at+484]=(byte)counters[owner]++;numbered++;
                }
                for(int member=0;member<6;member++)
                {
                    uint reference=BitConverter.ToUInt32(fleets,at+16+member*4);
                    if(reference==0)continue;
                    int unit=Unit(reference),u=unit*268,type=I(ships,u);
                    if(type<5||type>7)continue;
                    int length=W(ships,u+14);
                    if(length<0||length>6)throw new InvalidDataException("Late carrier equipment is outside the admitted six-row extent.");
                    for(int row=0;row<length;row++)for(int column=0;column<4;column++)
                    {
                        int equipment=I(ships,u+100+(row*4+column)*4);
                        if(equipment<35||equipment>38)continue;
                        if(W(ships,u+4)!=unit)throw new InvalidDataException("Late carrier unit ID does not match its normalized reference.");
                        int kind=equipment==35?6:7,link=equipment-35,destination=next;
                        var result=PracticeAircraftFactory.CreateOffscreen(catalog,ships,fleets,unit,fleet,destination,kind,link,localOwner);
                        ships=result.CopyShipPool();fleets=result.CopyFleetPool();
                        groups.Add(new PracticeScenarioCarrierAllocation(unit,fleet,equipment,destination,kind,link));
                        // The source searches again even after its last creation.
                        next=Next(fleets,next);
                    }
                }
            }
            for(int fleet=0;fleet<250;fleet++)for(int member=0;member<6;member+=2)
            {
                uint reference=BitConverter.ToUInt32(fleets,fleet*492+16+member*4);
                if(reference==0)continue;
                int unit=Unit(reference),at=unit*268,type=I(ships,at);
                if(type==22||type==23){BitConverter.GetBytes(0).CopyTo(ships,at);markers.Add(unit);}
            }
            return new PracticeScenarioLateResult(ships,fleets,next,numbered,groups,markers);
        }
    }
}
