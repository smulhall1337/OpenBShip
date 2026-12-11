using System;
namespace FleetLab
{
 // Supported RIP4229DC..422B8F inside the verified whole1699B keyboard body.
 // One keyboard call applies cached raw 0x0D (PracticeCachedRosterCycle) and
 // then 0x25, 0x27, 0x26 and 0x28 in source order. The step is read once:
 // 5 when desired>=27, otherwise 10. 0x25 adds it to both goal words, 0x27
 // subtracts it from both, 0x26 is X+/Y- and 0x28 is X-/Y+. Every direction
 // clamps BOTH words after its own update (<0 becomes 0, >=640 becomes 640),
 // so an edge result depends on key order. Raw state20 holds every byte.
 // X is 4F73C4, Y is 4F73C0 and the retained word is 4FBE64. Compared goals
 // lie in [-7,650] with desired 9/27; the network return of raw0x53, natural
 // key delivery/aging and the following camera call are outside this module.
 internal sealed class PracticeCachedKeyboardDirections
 {
  internal const int Cycle=1,Key25=2,Key27=4,Key26=8,Key28=16;
  readonly byte[] table;
  internal readonly int GoalX,GoalY,Desired,GameState;
  internal readonly short Retained;
  internal PracticeCachedKeyboardDirections(byte[] records,short retained,int goalX,int goalY,int desired,int rawGameState)
  {
   if(records==null)throw new ArgumentNullException("records");
   if(records.Length!=44)throw new ArgumentException("Exactly44 supplied bytes,including four adjacent bytes,are required.","records");
   if(rawGameState!=2&&rawGameState!=20)throw new NotSupportedException("Only compared raw states2/20.");
   if(desired!=9&&desired!=27)throw new NotSupportedException("Only compared desired zoom9/27.");
   if(goalX< -7||goalX>650||goalY< -7||goalY>650)throw new NotSupportedException("Only compared goal words in[-7,650].");
   table=(byte[])records.Clone();Retained=retained;GoalX=goalX;GoalY=goalY;Desired=desired;GameState=rawGameState;
  }
  PracticeCachedKeyboardDirections(PracticeCachedKeyboardDirections p,short retained,int x,int y)
  {table=p.table;Desired=p.Desired;GameState=p.GameState;Retained=retained;GoalX=x;GoalY=y;}
  static int Clamp(int v){return v<0?0:v>=640?640:v;}
  internal byte[] CopyRecords(){return(byte[])table.Clone();}
  internal PracticeCachedKeyboardDirections Next(int keys)
  {
   if(keys<0||keys>31)throw new ArgumentOutOfRangeException("keys");
   if(GameState==20)return new PracticeCachedKeyboardDirections(this,Retained,GoalX,GoalY);
   short retained=(keys&Cycle)!=0?new PracticeCachedRosterCycle(table,Retained,2,GameState).After:Retained;
   int x=GoalX,y=GoalY,step=Desired>=27?5:10;
   if((keys&Key25)!=0){x=Clamp(x+step);y=Clamp(y+step);}
   if((keys&Key27)!=0){x=Clamp(x-step);y=Clamp(y-step);}
   if((keys&Key26)!=0){x=Clamp(x+step);y=Clamp(y-step);}
   if((keys&Key28)!=0){x=Clamp(x-step);y=Clamp(y+step);}
   return new PracticeCachedKeyboardDirections(this,retained,x,y);
  }
 }
}
