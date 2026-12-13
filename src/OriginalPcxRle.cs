using System;using System.IO;
namespace FleetLab {
 // Bs.exe B9A8...A569 422D20(dst, src, n), the run-length decoder of the two
 // picture loaders (call sites 422DDC/422EA5). Reading starts at src+0x80, past
 // the 128-byte PCX header; writing starts at dst+0. A byte above 0xC0 is a run
 // of (byte-0xC0) copies of the next byte; any other byte, 0xC0 included, is one
 // literal pixel. The loop repeats while fewer than n bytes are written, so the
 // final run may write up to 0x3E bytes past n; n<=0 writes nothing.
 // Native4328R3/reader4329/model4330/fresh4333 compare 3000 seeded streams.
 // The eax return is not used by the maintained loader and is not modelled.
 // Modern guard: the original has no source bound; reading at or beyond
 // sourceEnd is rejected instead of reading past the supplied file.
 public static class OriginalPcxRle {
  public const int HeaderBytes=0x80,MaximumOvershoot=0x3E;
  // Returns the source index after the consumed stream; produced is >= n.
  public static int Decode(byte[] destination,byte[] source,int sourceEnd,int n,out int produced){
   if(destination==null||source==null)throw new ArgumentNullException(destination==null?"destination":"source");
   if(sourceEnd<HeaderBytes||sourceEnd>source.Length)throw new ArgumentException("The source end must lie between the 0x80-byte header and the supplied length");
   if(n>0x100000)throw new NotSupportedException("Only decoded spans below 0x100000 bytes are supported");
   if(n>0&&destination.Length<n+MaximumOvershoot)throw new ArgumentException("The destination must hold n+0x3E bytes for a final run");
   int i=HeaderBytes,j=0;produced=0;if(n<=0)return i;
   do{
    if(i>=sourceEnd)throw new InvalidDataException("Truncated PCX RLE stream");
    int b=source[i++];
    if(b>0xc0){
     if(i>=sourceEnd)throw new InvalidDataException("Truncated PCX RLE stream");
     byte v=source[i++];int count=b-0xc0;for(int k=0;k<count;k++)destination[j+k]=v;j+=count;
    }else destination[j++]=(byte)b;
   }while(j<n);
   produced=j;return i;
  }
 }
}
