using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
namespace FleetLab
{
 // Portable independent fixtures for OriginalPcxRle. No private research files,
 // assets or native executables are required: the original capture's seeded
 // generator is replayed here and the results are compared with digests of the
 // native case records.
 internal static class OriginalPcxRleChecks
 {
  static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}
  static string H(byte[] b){using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(b)).Replace("-","");}
  static bool Reject(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}catch(InvalidDataException){return true;}}
  static byte[] Stream(params int[] body){byte[] s=new byte[OriginalPcxRle.HeaderBytes+body.Length];for(int k=0;k<body.Length;k++)s[OriginalPcxRle.HeaderBytes+k]=(byte)body[k];return s;}
  internal static void Run(Action<string,Action> check)
  {
   check("PCX 422D20 decoder matches 3000 original seeded run-length streams",delegate{
    var inputs=new StringBuilder();var outputs=new StringBuilder();int[] paths=new int[4];
    for(int c=0;c<3000;c++)
    {
     // The capture's per-case generator; draws irrelevant to 422D20 are kept for order.
     uint rng=4328000u+(uint)c;
     Func<int,int> next=delegate(int m){rng=rng*1103515245u+12345u;return (int)((rng>>8)&0x7fffff)%m;};
     next(9);
     int n=next(10)==0?-next(3):next(301);
     var s=new List<byte>();for(int q=0;q<0x80;q++)s.Add((byte)next(256));
     int planned=0;
     while(planned<Math.Max(n,0)||s.Count<0x84)
     {
      int kind=next(8);
      if(kind<3){s.Add((byte)next(0xc0));planned++;}
      else if(kind==3){s.Add(0xc0);planned++;}
      else{int count=1+next(63);s.Add((byte)(0xc0+count));s.Add((byte)next(256));planned+=count;}
     }
     while(s.Count%4!=0)s.Add((byte)next(256));
     uint first=((uint)next(1<<16)<<16)|(uint)next(1<<16);
     byte[] source=s.ToArray(),destination=new byte[0x180];BitConverter.GetBytes(first).CopyTo(destination,0);
     int produced,end=OriginalPcxRle.Decode(destination,source,source.Length,n,out produced);
     inputs.Append(c).Append(',').Append(n).Append(',').Append(H(source)).Append("\r\n");
     outputs.Append(c).Append(',').Append(H(destination)).Append("\r\n");
     bool runs=false;for(int i=OriginalPcxRle.HeaderBytes;i<end;i++)if(source[i]>0xc0){runs=true;i++;}
     paths[n<=0?0:produced>n?3:runs?2:1]++;
     Need(n<=0?produced==0&&end==OriginalPcxRle.HeaderBytes:produced>=n&&produced-n<=OriginalPcxRle.MaximumOvershoot,"Produced span bounds");
    }
    Need(H(Encoding.ASCII.GetBytes(inputs.ToString()))==OriginalPcxRleGoldens.InputsSHA256,"Original seeded stream enumeration");
    Need(H(Encoding.ASCII.GetBytes(outputs.ToString()))==OriginalPcxRleGoldens.DestinationsSHA256,"Original destination bytes after 422D20");
    for(int k=0;k<4;k++)Need(paths[k]==OriginalPcxRleGoldens.Paths[k],"Original path count "+k);
   });
   check("PCX 422D20 literal 0xC0, final-run overshoot and strict boundaries",delegate{
    byte[] d=new byte[8+OriginalPcxRle.MaximumOvershoot];int produced;
    int end=OriginalPcxRle.Decode(d,Stream(1,0xc0,0xc2,7,9),5+OriginalPcxRle.HeaderBytes,3,out produced);
    Need(produced==4&&end==OriginalPcxRle.HeaderBytes+4&&d[0]==1&&d[1]==0xc0&&d[2]==7&&d[3]==7&&d[4]==0,"0xC0 is a literal; 0xC2 repeats the next byte twice past n");
    d=new byte[1+OriginalPcxRle.MaximumOvershoot];
    OriginalPcxRle.Decode(d,Stream(0xff,5),OriginalPcxRle.HeaderBytes+2,1,out produced);
    Need(produced==1+OriginalPcxRle.MaximumOvershoot&&d[produced-1]==5,"A 63-byte run at the last byte writes 0x3E bytes past n");
    d=new byte[4];d[0]=9;
    Need(OriginalPcxRle.Decode(d,Stream(1),OriginalPcxRle.HeaderBytes+1,0,out produced)==OriginalPcxRle.HeaderBytes&&produced==0&&d[0]==9,"n<=0 writes and reads nothing");
    Need(OriginalPcxRle.Decode(d,Stream(1),OriginalPcxRle.HeaderBytes+1,-2,out produced)==OriginalPcxRle.HeaderBytes&&produced==0,"Negative n");
    int rejected=0;
    if(Reject(delegate{OriginalPcxRle.Decode(null,Stream(1),OriginalPcxRle.HeaderBytes+1,1,out produced);}))rejected++;
    if(Reject(delegate{OriginalPcxRle.Decode(new byte[64],null,OriginalPcxRle.HeaderBytes+1,1,out produced);}))rejected++;
    if(Reject(delegate{OriginalPcxRle.Decode(new byte[64],Stream(1),OriginalPcxRle.HeaderBytes-1,1,out produced);}))rejected++;
    if(Reject(delegate{OriginalPcxRle.Decode(new byte[64],Stream(1),OriginalPcxRle.HeaderBytes+2,1,out produced);}))rejected++;
    if(Reject(delegate{OriginalPcxRle.Decode(new byte[2+OriginalPcxRle.MaximumOvershoot-1],Stream(1,2),OriginalPcxRle.HeaderBytes+2,2,out produced);}))rejected++;
    if(Reject(delegate{OriginalPcxRle.Decode(new byte[64],Stream(0xc3),OriginalPcxRle.HeaderBytes+1,1,out produced);}))rejected++;
    if(Reject(delegate{OriginalPcxRle.Decode(new byte[64],Stream(1,2),OriginalPcxRle.HeaderBytes+2,3,out produced);}))rejected++;
    if(Reject(delegate{OriginalPcxRle.Decode(new byte[0x200000],Stream(1),OriginalPcxRle.HeaderBytes+1,0x100001,out produced);}))rejected++;
    Need(rejected==8,"Eight strict boundaries");
   });
  }
 }
}
