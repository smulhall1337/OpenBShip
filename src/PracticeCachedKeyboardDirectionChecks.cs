using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
namespace FleetLab
{
 // Portable independent endpoint fixtures. No private research files, assets
 // or native executables are required. The actual parents' ten retained slots
 // are the captured prepared table; three supplied variants follow seed%4.
 internal static class PracticeCachedKeyboardDirectionChecks
 {
  static void Need(bool b,string why){if(!b)throw new InvalidDataException(why);}
  static string H(byte[] b){return PracticeInputUiState.Hash(b);}
  static bool Reject(Action action){try{action();return false;}catch(ArgumentException){return true;}catch(NotSupportedException){return true;}}
  static byte[] Hex(string text){byte[] b=new byte[text.Length/2];for(int n=0;n<b.Length;n++)b[n]=Convert.ToByte(text.Substring(n*2,2),16);return b;}
  static readonly int[] Keys={0x0d,0x25,0x27,0x26,0x28};
  static byte[] Variant(byte[] prepared,int variant,out short retained,short fleet)
  {
   byte[] t=(byte[])prepared.Clone();retained=fleet;if(variant==0)return t;
   ushort[] s=new ushort[10];for(int k=0;k<10;k++)s[k]=0xffff;
   if(variant==1){s[0]=3;s[1]=7;retained=7;}else if(variant==2){s[1]=4;retained=9;}else retained=5;
   for(int k=0;k<10;k++)BitConverter.GetBytes(s[k]).CopyTo(t,k*4);return t;
  }
  static void Diff(StringBuilder w,int c,int v,int rva,byte[] a,byte[] b){for(int i=0;i<a.Length;i++)if(a[i]!=b[i])w.Append(c).Append(',').Append(v).Append(',').Append((rva+i).ToString("X8")).Append(',').Append(a[i]).Append(',').Append(b[i]).Append(",1\r\n");}
  internal static void Run(Action<string,Action> check,string assets)
  {
   check("Cached direction keys match4864 original whole-call clamp and retained-cycle cases",delegate{
    byte[] prepared=Hex(PracticeCachedCommandGoldens.PreparedTableHex);Need(prepared.Length==44,"Captured prepared table");int total=0;
    foreach(string line in PracticeCachedKeyboardDirectionGoldens.Contexts)
    {
     string[] c=line.Split(',');short fleet=short.Parse(c[1]);int id=0;
     var inputs=new StringBuilder("Case,KeyMask,Seed,SeedX,SeedY,Desired,GameState,Variant,ListSHA256,CacheSHA256\r\n");
     var states=new StringBuilder("Case,Visit,GoalX,GoalY,Retained,Desired,GameState,Mode,ListSHA256\r\n");var writes=new StringBuilder("Case,Visit,RVA,Before,After,Classified\r\n");
     for(int seed=0;seed<PracticeCachedKeyboardDirectionGoldens.Seeds.Length;seed++)foreach(int desired in new[]{27,9})foreach(int game in new[]{2,20})for(int mask=0;mask<32;mask++)
     {
      short retained;byte[] table=Variant(prepared,seed%4,out retained,fleet);byte[] list=new byte[40];Array.Copy(table,list,40);string lh=H(list);
      byte[] cache=new byte[256];for(int k=0;k<5;k++)if((mask>>k&1)!=0)cache[Keys[k]]=2;int sx=PracticeCachedKeyboardDirectionGoldens.Seeds[seed][0],sy=PracticeCachedKeyboardDirectionGoldens.Seeds[seed][1];
      inputs.Append(id).Append(',').Append(mask).Append(',').Append(seed).Append(',').Append(sx).Append(',').Append(sy).Append(',').Append(desired).Append(',').Append(game).Append(',').Append(seed%4).Append(',').Append(lh).Append(',').Append(H(cache)).Append("\r\n");
      var s=new PracticeCachedKeyboardDirections(table,retained,sx,sy,desired,game);
      for(int visit=1;visit<=3;visit++)
      {
       var p=s;int px=p.GoalX,py=p.GoalY;short pr=p.Retained;s=s.Next(mask);Need(p.GoalX==px&&p.GoalY==py&&p.Retained==pr&&!Object.ReferenceEquals(p,s),"Previous immutable state held");
       Diff(writes,id,visit,0xf73c0,BitConverter.GetBytes(p.GoalY),BitConverter.GetBytes(s.GoalY));Diff(writes,id,visit,0xf73c4,BitConverter.GetBytes(p.GoalX),BitConverter.GetBytes(s.GoalX));Diff(writes,id,visit,0xfbe64,BitConverter.GetBytes(p.Retained),BitConverter.GetBytes(s.Retained));
       states.Append(id).Append(',').Append(visit).Append(',').Append(s.GoalX).Append(',').Append(s.GoalY).Append(',').Append((ushort)s.Retained).Append(',').Append(desired).Append(',').Append(game).Append(",9,").Append(lh).Append("\r\n");
      }
      id++;
     }
     Need(id==2432,"2432 cases per parent");
     Need(H(Encoding.ASCII.GetBytes(inputs.ToString()))==c[2],"Original supplied-input enumeration "+c[0]);
     Need(H(Encoding.ASCII.GetBytes(states.ToString()))==c[3],"Independent whole-call endpoints "+c[0]);
     Need(H(Encoding.ASCII.GetBytes(writes.ToString()))==c[4],"Independent net image writes "+c[0]);total+=id;
    }
    Need(total==4864,"4864 compared cases");
   });
   check("Cached direction keys clamp after each key and keep strict compared boundaries",delegate{
    byte[] prepared=Hex(PracticeCachedCommandGoldens.PreparedTableHex);
    var edge=new PracticeCachedKeyboardDirections(prepared,91,637,3,27,2).Next(PracticeCachedKeyboardDirections.Key25|PracticeCachedKeyboardDirections.Key27);
    Need(edge.GoalX==635&&edge.GoalY==3,"0x25 clamps 642 to 640 before 0x27 subtracts 5");
    var below=new PracticeCachedKeyboardDirections(prepared,91,3,3,9,2).Next(PracticeCachedKeyboardDirections.Key27|PracticeCachedKeyboardDirections.Key26);
    Need(below.GoalX==10&&below.GoalY==0,"Step10: 0x27 clamps both words to0 before 0x26 gives10/0,not summed3/0");
    var held=new PracticeCachedKeyboardDirections(prepared,91,-7,650,27,2).Next(PracticeCachedKeyboardDirections.Cycle);
    Need(held.GoalX==-7&&held.GoalY==650&&held.Retained==0,"No direction leaves out-of-range goals; actual table cycles retained91 to slot1");
    var frozen=new PracticeCachedKeyboardDirections(prepared,91,320,320,27,20).Next(31);Need(frozen.GoalX==320&&frozen.GoalY==320&&frozen.Retained==91,"Raw state20 holds every byte");
    byte[] copy=edge.CopyRecords();copy[0]^=255;Need(edge.CopyRecords()[0]==prepared[0],"Defensive table copy");
    int rejected=0;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(null,0,0,0,27,2);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(new byte[43],0,0,0,27,2);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(prepared,0,0,0,27,3);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(prepared,0,0,0,26,2);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(prepared,0,0,0,147,2);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(prepared,0,-8,0,27,2);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(prepared,0,0,651,27,2);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(prepared,0,0,0,27,2).Next(32);}))rejected++;
    if(Reject(delegate{new PracticeCachedKeyboardDirections(prepared,0,0,0,27,2).Next(-1);}))rejected++;
    Need(rejected==9,"Nine strict boundaries");
   });
  }
 }
}
