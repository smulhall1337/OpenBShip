using System;

namespace FleetLab
{
    // RIP B9A8...6A569:414380 mode6,414C40,415020,stopping at40A900.
    // True primary recordbase44AAE0,flags+4;22secondary records at44C350.
    // Preserve unknown bytes;this module changes only the compared fields.
    internal sealed class PracticeCommandFlags
    {
        internal readonly byte[] Primary, Secondary;

        PracticeCommandFlags(byte[] primary, byte[] secondary)
        { Primary = (byte[])primary.Clone(); Secondary = (byte[])secondary.Clone(); }

        void Flag(int address, byte value) { Primary[address - 0x44aae0] = value; }
        void Icon(int address, short value)
        { BitConverter.GetBytes(value).CopyTo(Primary, address - 0x44aae0); }

        internal static PracticeCommandFlags Build(byte[] primary, byte[] secondary,
            byte[] unit, byte[] order, int rawOptions)
        { return BuildCore(primary,secondary,unit,order,rawOptions,false); }

        // Source415020 also compared on U179/F92,kind4,length2. Legacy Build
        // retains its original U175 guard; only roster selection uses this entry.
        internal static PracticeCommandFlags BuildRosterUnit(byte[] primary,byte[] secondary,
            byte[] unit,byte[] order)
        { return BuildCore(primary,secondary,unit,order,0,true); }

        static PracticeCommandFlags BuildCore(byte[] primary,byte[] secondary,
            byte[] unit,byte[] order,int rawOptions,bool rosterUnit)
        {
            if (primary == null || primary.Length != 96 * 16 ||
                secondary == null || secondary.Length != 22 * 40 ||
                unit == null || unit.Length != 268 || order == null || order.Length != 52)
                throw new ArgumentException("Exact record boundaries required.");
            bool first=BitConverter.ToInt32(unit,0)==1 && BitConverter.ToInt16(unit,4)==175 &&
                BitConverter.ToInt16(unit,12)==91 && BitConverter.ToInt16(unit,14)==5;
            bool second=rosterUnit && BitConverter.ToInt32(unit,0)==4 && BitConverter.ToInt16(unit,4)==179 &&
                BitConverter.ToInt16(unit,12)==92 && BitConverter.ToInt16(unit,14)==2;
            if (!BitConverter.IsLittleEndian || !(first||second) || BitConverter.ToInt16(order,8) != -1 ||
                (rawOptions != 0 && rawOptions != 1))
                throw new NotSupportedException("Only compared active U175/F91,empty order and raw option0/1.");

            var ui = new PracticeCommandFlags(primary,secondary);
            for (int i=0; i<96; i++) ui.Primary[i*16+4]=0;
            for (int i=0; i<22; i++) ui.Secondary[i*40]=0;
            ui.Flag(0x44b014,9);
            int[] icons={0x44af7e,0x44af8e,0x44af9e,0x44afae,0x44afbe,
                0x44afce,0x44afde,0x44afee,0x44affe,0x44b02e};
            short[] values={16,15,14,13,12,23,24,25,26,22};
            for(int i=0;i<icons.Length;i++) ui.Icon(icons[i],values[i]);
            ui.Flag(0x44af84,9);

            // Compared raw global4D4718=1,level55E820=4 and two supplied
            // masks7/31;their broader UI semantics are not assigned here.
            if(rawOptions==1)
            {
                foreach(int address in new[]{0x44af94,0x44afa4,0x44afb4,0x44afc4,
                    0x44afd4,0x44afe4,0x44aff4,0x44b024}) ui.Flag(address,9);
                int[] changed={0x44af7e,0x44af9e,0x44afae,0x44afbe,0x44afce,
                    0x44afde,0x44afee,0x44affe,0x44b02e};
                short[] changedValues={10,8,7,6,18,19,20,21,17};
                for(int i=0;i<changed.Length;i++) ui.Icon(changed[i],changedValues[i]);
            }
            foreach(int address in new[]{0x44ab14,0x44b0c4,0x44b034,0x44b044}) ui.Flag(address,1);

            // Actual415020 walks four weapon cells per ship segment. Unit
            // weapon+84 supplies the selected bit;per-weapon stock+196 is
            // signed WORD. Empty stock sets bit4 and clears bit6.
            bool hasWeapon=false;
            for(int row=0;row<BitConverter.ToInt16(unit,14);row++) for(int column=0;column<4;column++)
            {
                int weapon=BitConverter.ToInt32(unit,100+row*16+column*4);
                if(weapon<14||weapon>=35) continue;
                int at=0x44ac64+weapon*16-0x44aae0;
                if(ui.Primary[at]==0) { ui.Primary[at]=0xc1; hasWeapon=true; }
                if(BitConverter.ToInt32(unit,84)==weapon) ui.Primary[at]|=2;
                if(BitConverter.ToInt16(unit,196+weapon*2)==0)
                    ui.Primary[at]=(byte)((ui.Primary[at]|16)&0xbf);
            }
            foreach(int address in new[]{0x44c418,0x44c620}) ui.Secondary[address-0x44c350]=1;
            if(hasWeapon) ui.Secondary[0x44c4e0-0x44c350]=1;
            // Source also leaves DWORD4E3848 and4E3898 atFFFFFFFF. The
            // standalone comparison checks those globals separately.
            return ui;
        }
    }
}
