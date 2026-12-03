using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Security.Cryptography;
using FleetLab;

namespace FleetLab
{
    // Bounded ordinary game-state5 branch of403570. Not a complete resource loader.
    internal sealed class PracticeScenarioExtraFleets
    {
        internal byte[] Ships, Fleets, Presets;
        internal uint RandomState;
        internal int FirstFree, NeutralCounter, RandomCalls;
        static int I(byte[] b,int at){return BitConverter.ToInt32(b,at);}
        static int W(byte[] b,int at){return BitConverter.ToInt16(b,at);}
        static void W(byte[] b,int at,int value){BitConverter.GetBytes(unchecked((short)value)).CopyTo(b,at);}
        static void I(byte[] b,int at,int value){BitConverter.GetBytes(value).CopyTo(b,at);}
        internal static PracticeScenarioExtraFleets Apply(PracticeUnitCatalog catalog,byte[] ships,byte[] fleets,byte[] file,uint seed,int neutralCounter)
        {
            if(catalog==null||ships==null||ships.Length!=402000||fleets==null||fleets.Length!=123000)throw new InvalidDataException("Complete supplied primary pools required");
            if(file==null||file.Length!=20137)throw new NotSupportedException("Compared WORLDDOM packet required");
            using(var h=SHA256.Create())if(BitConverter.ToString(h.ComputeHash(file)).Replace("-","")!="DB37974B1A6A343D4534EB769F5069B01457CA04DAB8AC8C7E15C103B4F588C5")throw new NotSupportedException("Compared WORLDDOM identity required");
            var parsed=PracticeFormationPresets.Read(file);
            if(parsed.LoadedRecordCount!=40||parsed.VisitedSlots!=40)throw new NotSupportedException("Compared contiguous40-slot WORLDDOM only");
            var state=new PracticeScenarioExtraFleets{Ships=(byte[])ships.Clone(),Fleets=(byte[])fleets.Clone(),NeutralCounter=neutralCounter,Presets=new byte[40*402]};
            Array.Copy(parsed.CopyTable(),state.Presets,state.Presets.Length);
            var random=new NativeRandom(seed);
            int[,] rows={{36,23,1},{40,31,1},{31,40,1},{24,36,1},{32,37,4},{32,28,4}};
            int marker=Array.IndexOf(catalog.Markers,(byte)8)+1;
            if(marker==0)throw new InvalidDataException("Type14 marker missing");
            for(int row=0;row<6;row++)
            {
                int fleet=0;while(fleet<250&&(BitConverter.ToInt32(state.Fleets,fleet*492)!=0||state.Fleets[fleet*492+490]!=0))fleet++;
                if(fleet==250)throw new InvalidDataException("No bounded free fleet");
                int unit=0;while(unit<1500&&BitConverter.ToInt32(state.Ships,unit*268)!=0)unit++;
                if(unit==1500)throw new InvalidDataException("No bounded free unit");
                bool neutral=rows[row,2]==4;int slot=-1,count=0;
                byte[] payload=new byte[400];for(int n=0;n<100;n++)payload[n*4]=1;
                if(neutral)
                {
                    count=random.Next()%5+1;
                    for(int n=0;n<count;n++)payload[n*40]=(byte)marker;
                }
                else
                {
                    for(int attempt=0;attempt<10000;attempt++){slot=random.Next()%40;if(state.Presets[slot*402]==9)break;slot=-1;}
                    if(slot<0)throw new InvalidDataException("Preset rejection limit;no partial result returned");
                    Array.Copy(state.Presets,slot*402+2,payload,0,400);
                }
                var part=PracticeFleetSnapshot.CreateDeployment(catalog,payload,0,new Point((rows[row,0]-1)*10,(rows[row,1]-1)*10),(uint)(neutral?0:state.NeutralCounter),1,fleet,unit,true);
                byte[] record=part.CopyFleetRecord(), newShips=part.CopyShipPool();
                W(record,6,-1);
                foreach(var member in part.Units)W(newShips,member.Slot*268+6,-1);
                Array.Copy(newShips,unit*268,state.Ships,unit*268,part.Units.Count*268);
                if(neutral)
                {
                    for(int n=0;n<count;n++)I(record,16+n*4,0x4fc340+(unit+count-1-n)*268);
                }
                else
                {
                    Array.Copy(part.CopyConsumedPayload(),0,state.Presets,slot*402+2,400);state.NeutralCounter++;
                }
                Array.Copy(record,0,state.Fleets,fleet*492,492);
                if(neutral)
                {
                    var placement=PracticeFormationPlacement.Apply(state.Ships,state.Fleets,fleet,random.State);
                    state.Ships=placement.CopyShipPool();state.Fleets=placement.CopyFleetPool();
                    state.RandomCalls+=random.Calls+placement.RandomCalls;random=new NativeRandom(placement.RandomState);
                    state.FirstFree=fleet;
                }
                else state.FirstFree=fleet+1;
            }
            state.RandomCalls+=random.Calls;state.RandomState=random.State;return state;
        }
        internal static PracticeScenarioExtraFleets AppendFixed(PracticeUnitCatalog catalog,byte[] inputShips,byte[] inputFleets,uint seed,int neutralCounter)
            {
                var ships=(byte[])inputShips.Clone();var fleets=(byte[])inputFleets.Clone();var random=new NativeRandom(seed);int fleet=0;while(fleet<250&&I(fleets,fleet*492)!=0)fleet++;if(fleet==250)throw new InvalidDataException("No fixed-fleet slot");int[,] units={{1,2,5},{3,4,7},{3,7,2},{4,5,3},{4,6,6},{4,9,7}};byte[] record=null;int speed=0;
                int[] types={0,12,1,7,3,2,6,5,14,4,11};
                for(int n=0;n<6;n++){
                    int unit=0;while(unit<1500&&I(ships,unit*268)!=0)unit++;
                    if(unit==1500)throw new InvalidDataException("No fixed-fleet unit slot.");
                    byte[] payload=new byte[400];for(int cell=0;cell<100;cell++)payload[cell*4]=1;int marker=0;for(int k=0;k<catalog.Markers.Length;k++)if(catalog.Markers[k]<types.Length&&types[catalog.Markers[k]]==units[n,0]){marker=k+1;break;}if(marker==0)throw new InvalidDataException("Fixed fleet marker");
                    payload[(units[n,1]*10+units[n,2])*4]=(byte)marker;
                    var part=PracticeFleetSnapshot.CreateDeployment(catalog,payload,0,new Point(360,310),(uint)neutralCounter,1,fleet,unit,true);byte[] created=part.CopyShipPool();
                    BitConverter.GetBytes((short)-1).CopyTo(created,unit*268+6);Array.Copy(created,unit*268,ships,unit*268,268);
                    if(record==null){record=part.CopyFleetRecord();BitConverter.GetBytes((short)-1).CopyTo(record,6);for(int cell=0;cell<100;cell++)BitConverter.GetBytes(0).CopyTo(record,64+cell*4);}
                    BitConverter.GetBytes(0x4fc340+unit*268).CopyTo(record,16+n*4);int unitSpeed=W(created,unit*268+72);if(speed==0||speed>unitSpeed)speed=unitSpeed;
                    int length=W(created,unit*268+14);for(int cell=0;cell<length;cell++)BitConverter.GetBytes(2).CopyTo(record,64+(units[n,1]*10+units[n,2]+cell)*4);
                }
                BitConverter.GetBytes((short)speed).CopyTo(record,60);Array.Copy(record,0,fleets,fleet*492,492);neutralCounter++;
                var placed=PracticeFormationPlacement.Apply(ships,fleets,fleet,random.State);ships=placed.CopyShipPool();fleets=placed.CopyFleetPool();return new PracticeScenarioExtraFleets{Ships=placed.CopyShipPool(),Fleets=placed.CopyFleetPool(),NeutralCounter=neutralCounter,RandomCalls=placed.RandomCalls,RandomState=placed.RandomState,FirstFree=fleet+1};
            }
    }
}
