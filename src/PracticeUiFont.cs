using System;
using System.Drawing;
using System.Collections.Generic;
using System.IO;

namespace FleetLab
{
    // RIP B9A8...6A569:42B8E0 registration and4271A0/427660 measurement.
    // Registered bank9 is supplied explicitly;this does not initialize it.
    internal sealed class PracticeUiFont
    {
        readonly short[] widths = new short[564];
        readonly byte[] heights = new byte[564];

        internal PracticeUiFont(byte[] gameFont)
        {
            List<IndexedImage> frames = Assets.Sph(gameFont,new Color[256]);
            if(frames.Count!=567 || frames[566]!=null)
                throw new InvalidDataException("Compared GAMEFONT table required.");
            for(int i=0;i<564;i++)
            {
                IndexedImage frame=frames[i];
                if(frame==null || frame.Width<1 || frame.Width>255 || frame.Height<1 || frame.Height>255)
                    throw new InvalidDataException("Compared registered glyph metrics required.");
                widths[i]=(short)frame.Width;heights[i]=(byte)frame.Height;
            }
        }

        internal byte[] RegisterMetadata(byte[] original)
        {
            if(original==null || original.Length!=564*16)
                throw new ArgumentException("Exact 564-row metadata extent required.");
            byte[] result=(byte[])original.Clone();
            for(int i=0;i<564;i++)
            {
                BitConverter.GetBytes(widths[i]).CopyTo(result,i*16+10);
                result[i*16+12]=heights[i];
                BitConverter.GetBytes((short)i).CopyTo(result,i*16+14);
            }
            return result;
        }

        internal int Measure(string text,int style)
        {
            if(text==null)throw new ArgumentNullException("text");
            if(style<0 || style>5 || text.Length>512)
                throw new ArgumentOutOfRangeException("Compared style/text bounds required.");
            int width=0;
            foreach(char c in text)
            {
                if(c==' ')width+=widths[style*94+36];
                else
                {
                    if(c<33 || c>126)throw new NotSupportedException("Only printable ASCII compared.");
                    width+=widths[style*94+c-33]+(style==1?1:style==4?3:0);
                }
            }
            return width;
        }
    }
}
