using System;
using System.IO;

namespace FleetLab
{
    // Source415020 after the explicit queued-order refresh in2887/2888.
    // The pending kind15 case is a copied DWORD override,not weapon selection.
    internal sealed class PracticeQueuedCommandFlags
    {
        internal readonly byte[] Primary,Secondary;
        PracticeQueuedCommandFlags(byte[] p,byte[] s) { Primary=p;Secondary=s; }
        internal static PracticeQueuedCommandFlags Build(byte[] primary,byte[] secondary,
            byte[] unit,byte[] order,int options)
        {
            if(order==null||order.Length!=52||unit==null||unit.Length!=268)
                throw new ArgumentException("Exact selected unit and order records required.");
            int kind=BitConverter.ToInt32(order,0);
            if(options!=0||(kind!=15&&kind!=18)||BitConverter.ToInt32(unit,84)!=18||
                BitConverter.ToInt16(unit,232)!=30||BitConverter.ToInt32(order,4)!=12345||
                BitConverter.ToInt16(order,8)!=4||BitConverter.ToInt16(order,28)!=7||
                BitConverter.ToUInt32(order,48)!=0x4b47a0u+80*492)
                throw new NotSupportedException("Only compared pending15/18 at F80 local4,7 with selected18/stock30.");
            for(int n=1;n<10;n++)if(BitConverter.ToInt16(order,8+n*2)!=-1)
                throw new NotSupportedException("Only the compared one-coordinate pending queue.");
            // Baseline415020 registration scans the same unit first. Its only
            // additional active-order branch tests firstX and the pending kind.
            byte[] empty=(byte[])order.Clone();BitConverter.GetBytes((short)-1).CopyTo(empty,8);
            var baseline=PracticeCommandFlags.Build(primary,secondary,unit,empty,options);
            byte[] p=(byte[])baseline.Primary.Clone();
            p[(kind+24)*16+4]=(byte)(kind==18?0x87:0xc5);
            return new PracticeQueuedCommandFlags(p,(byte[])baseline.Secondary.Clone());
        }
    }
}
