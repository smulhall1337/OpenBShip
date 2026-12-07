using System;
using System.IO;
using System.Text;

namespace FleetLab
{
    // Source42B270 only reads SPH frame headers here. Payload decoding is a
    // separate operation;unknown table bytes are copied without alteration.
    internal static class PracticeCommandResources
    {
        static int Count(byte[] bank)
        {
            if(bank==null || bank.Length<6)throw new InvalidDataException("SPH header truncated.");
            int count=BitConverter.ToUInt16(bank,0);
            if(count<1 || count>4096 || 2+count*4>bank.Length)
                throw new InvalidDataException("SPH offset table boundary.");
            return count;
        }

        internal static byte[] Register(byte[] source,byte[] icons,byte[] radar)
        {
            if(source==null || source.Length!=96*16)
                throw new ArgumentException("Exact primary command table required.");
            int normalCount=Count(icons),radarCount=Count(radar);
            byte[] table=(byte[])source.Clone();
            for(int i=0;i<96;i++)
            {
                int frame=BitConverter.ToInt16(table,i*16+14);
                bool isRadar=i>=73 && i<=84;
                byte[] bank=isRadar?radar:icons;int count=isRadar?radarCount:normalCount;
                if(frame<0)throw new NotSupportedException("Negative icon frames are outside the comparison.");
                if(frame>=count)continue;
                if(frame>=96)throw new InvalidDataException("Source icon indirection outside command table.");
                int index=BitConverter.ToInt32(table,frame*16);
                if(index<0 || index>=count)throw new InvalidDataException("SPH frame index outside bank.");
                uint offset=BitConverter.ToUInt32(bank,2+index*4);
                if(offset<2+count*4 || offset>(uint)bank.Length-8)
                    throw new InvalidDataException("SPH frame header boundary.");
                ushort width=BitConverter.ToUInt16(bank,(int)offset+4);
                BitConverter.GetBytes(width).CopyTo(table,i*16+10);
                table[i*16+12]=isRadar?bank[(int)offset+6]:(byte)12;
                BitConverter.GetBytes((short)frame).CopyTo(table,i*16+14);
            }
            return table;
        }

        internal static string[] ReadTextRecords(byte[] data,int stride,int count)
        {
            if(data==null || stride<1 || count<1 || data.Length!=stride*count)
                throw new ArgumentException("Exact text-record boundaries required.");
            var result=new string[count];
            for(int i=0;i<count;i++)result[i]=ReadText(data,i*stride,stride);
            return result;
        }

        internal static string ReadText(byte[] data,int at,int bytes)
        {
            if(data==null || at<0 || bytes<1 || at>data.Length-bytes)
                throw new ArgumentException("Text span outside table.");
            int n=0;
            while(n<bytes && data[at+n]!=0)
            {
                if(data[at+n]<32 || data[at+n]>126)
                    throw new NotSupportedException("Only source printable ASCII records compared.");
                n++;
            }
            if(n==bytes)throw new InvalidDataException("Unterminated source text record.");
            return Encoding.ASCII.GetString(data,at,n);
        }
    }
}
