using System;
namespace FleetLab
{
 // Supported RIP422959..4229DB inside the verified whole1699B keyboard body.
 // Retained index WORD only. Ten four-byte slots plus four
 // adjacent bytes are supplied explicitly; their broader role is not assigned.
 // No selected fleet/unit transition.
 internal sealed class PracticeCachedRosterCycle
 {
  readonly byte[] table;
  internal readonly short Before,After;
  internal readonly byte Cache;
  internal readonly int GameState;
  internal PracticeCachedRosterCycle(byte[] records,short retained,byte cache,int rawGameState)
  {
   if(records==null)throw new ArgumentNullException("records");
   if(records.Length!=44)throw new ArgumentException("Exactly44 supplied bytes,including four adjacent bytes,are required.","records");
   if(rawGameState!=2&&rawGameState!=20)throw new NotSupportedException("Only compared raw states2/20.");
   table=(byte[])records.Clone();Before=retained;Cache=cache;GameState=rawGameState;After=retained;
   if(cache==0||rawGameState==20)return;
   int start=0;
   while(start<10&&Entry(start)!=-1&&Entry(start)!=retained)start++;
   if(Entry(start)==-1)start=0;
   for(int step=1;step<=10;step++){
    short candidate=Entry((start+step)%10);
    if(candidate!=-1){After=candidate;break;}
   }
  }
  short Entry(int n){return BitConverter.ToInt16(table,n*4);}
  internal byte[] CopyRecords(){return(byte[])table.Clone();}
 }
}
