using System;
using System.Collections.Generic;
namespace FleetLab
{
 internal sealed class PracticeRosterCandidate
 {
  internal readonly short Fleet,Margin;
  internal PracticeRosterCandidate(short fleet,short margin){Fleet=fleet;Margin=margin;}
 }
 // RIP413F90 producer +413ED0 return policy. Local player0 and compared
 // zoom9/15/27/projected planes only; no selected-pointer commit or frame.
 internal sealed class PracticeRosterCandidates
 {
  readonly byte[] records;
  readonly PracticeRosterCandidate[] entries;
  internal int Count{get{return entries.Length;}}
  internal PracticeRosterCandidates(byte[] fleets,int desired,int[] planes,byte[] previousRecords)
  {
   if(fleets==null||fleets.Length!=123000)throw new ArgumentException("Complete250-record fleet pool required.","fleets");
   if(previousRecords==null||previousRecords.Length!=44)throw new ArgumentException("Ten four-byte slots plus four preserved adjacent bytes required.","previousRecords");
   if(planes==null||planes.Length!=6)throw new ArgumentException("Complete near/middle/far X/Y planes required.","planes");
   if(desired!=9&&desired!=15&&desired!=27)throw new NotSupportedException("Compared desired zoom9/15/27 only.");
   foreach(int coordinate in planes)if(coordinate< -10000||coordinate>10000)throw new ArgumentOutOfRangeException("planes","Compared supplied projection range only.");
   records=(byte[])previousRecords.Clone();for(int n=0;n<10;n++)BitConverter.GetBytes((short)-1).CopyTo(records,n*4);
   var found=new List<PracticeRosterCandidate>();
   foreach(int margin in desired<27?new[]{0,15}:new[]{0}){
    for(int fleet=0;fleet<250;fleet++){
     int at=fleet*492,kind=BitConverter.ToInt32(fleets,at);if(kind==0||kind==6||kind==7||kind==8)continue;
     if(BitConverter.ToInt16(fleets,at+6)!=0&&kind!=2&&fleets[at+467]==0)continue;
     if(kind!=1&&kind!=2&&kind!=9&&kind!=11)throw new NotSupportedException("Eligible fleet kind outside the compared copied worlds.");
     int height=unchecked((sbyte)fleets[at+63]);if(height< -1||height>1)throw new NotSupportedException("Eligible height outside three compared source planes.");
     int x=BitConverter.ToInt16(fleets,at+12),y=BitConverter.ToInt16(fleets,at+14),px=planes[(height+1)*2],py=planes[(height+1)*2+1];
     if(x-margin<=px&&px<x+margin+10&&y-margin<=py&&py<y+margin+10){
      int slot=found.Count;found.Add(new PracticeRosterCandidate((short)fleet,(short)margin));BitConverter.GetBytes((short)fleet).CopyTo(records,slot*4);BitConverter.GetBytes((short)margin).CopyTo(records,slot*4+2);if(found.Count==10)break;
     }
    }
    if(found.Count==10)break;
   }
   entries=found.ToArray();
  }
  internal short Resolve(short retained){
   foreach(var entry in entries)if(entry.Margin==0&&entry.Fleet==retained)return retained;
   foreach(var entry in entries)if(entry.Margin==0)return entry.Fleet;
   foreach(var entry in entries)if(entry.Fleet==retained)return retained;
   return entries.Length==0?(short)-1:entries[0].Fleet;
  }
  // This is the separately verified raw0x0D command, not a pointer commit.
  internal short Cycle(short retained){return new PracticeCachedRosterCycle(records,retained,2,2).After;}
  internal byte[] CopyRecords(){return(byte[])records.Clone();}
  internal PracticeRosterCandidate[] CopyEntries(){return(PracticeRosterCandidate[])entries.Clone();}
 }
}
