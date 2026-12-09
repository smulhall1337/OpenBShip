using System;
namespace FleetLab {
// Supplied key-message and outer-loop visits only. GameState2/20, four raw key
// indices and the compared parent contexts. Does not schedule Windows input,
// run the original world renderer, or establish a natural complete frame.
internal sealed class PracticeKeyMessageState {
 readonly byte[] primary,roster,cache,held;readonly int fleet,width,weapon;
 static readonly int[] Keys={0x25,0x27,0x26,0x28};
 internal int Stage{get;private set;}internal int CompletedVisits{get;private set;}internal int GameState{get;private set;}internal int GoalX{get;private set;}internal int GoalY{get;private set;}internal int CameraX{get;private set;}internal int CameraY{get;private set;}internal int Desired{get;private set;}internal short Hit{get;private set;}internal short RosterIndex{get;private set;}internal PracticeRosterHit Pick{get;private set;}
 internal PracticeKeyMessageState(byte[] commands,byte[] rosterRecords,int selected,int sourceWidth,int stockedWeapon,int goalProfile,int state,short previousIndex,short previousHit){
  if(commands==null||commands.Length!=1536||rosterRecords==null||rosterRecords.Length!=4000)throw new ArgumentException("Complete compared command/roster records required.");if(sourceWidth!=420&&sourceWidth!=640)throw new NotSupportedException("Compared widths420/640 only.");if(!(selected==91&&(stockedWeapon==15||stockedWeapon==16||stockedWeapon==18||stockedWeapon==22)||selected==92&&(stockedWeapon==15||stockedWeapon==23)))throw new NotSupportedException("Compared stocked ship matrix only.");if(goalProfile<0||goalProfile>1)throw new NotSupportedException("Message sequences compare selected centre and0,0 goals only.");if(state!=2&&state!=20)throw new NotSupportedException("Message sequences compare raw game states2/20 only.");if(previousIndex<0||previousIndex>=250||previousHit< -4||previousHit>95)throw new ArgumentOutOfRangeException("previousIndex");
  primary=(byte[])commands.Clone();roster=(byte[])rosterRecords.Clone();cache=new byte[256];held=new byte[256];fleet=selected;width=sourceWidth;weapon=stockedWeapon;GameState=state;Desired=PracticeFleetWeaponChoice.Zoom(weapon);int[] goal=PracticeFleetPanStep.Goal(goalProfile,fleet);GoalX=goal[0];GoalY=goal[1];CameraX=fleet==91?205:185;CameraY=fleet==91?65:495;RosterIndex=previousIndex;Hit=previousHit;
 }
 PracticeKeyMessageState(PracticeKeyMessageState a){primary=a.primary;roster=a.roster;cache=(byte[])a.cache.Clone();held=(byte[])a.held.Clone();fleet=a.fleet;width=a.width;weapon=a.weapon;Stage=a.Stage;CompletedVisits=a.CompletedVisits;GameState=a.GameState;GoalX=a.GoalX;GoalY=a.GoalY;CameraX=a.CameraX;CameraY=a.CameraY;Desired=a.Desired;Hit=a.Hit;RosterIndex=a.RosterIndex;Pick=a.Pick;}
 void Require(int stage){if(Stage!=stage)throw new InvalidOperationException("Message visits require messages -> age -> keyboard -> camera -> diagnostic pick.");}
 internal byte[] CopyCache(){return(byte[])cache.Clone();}internal byte[] CopyHeld(){return(byte[])held.Clone();}
 internal byte Cache(int key){if(key<0||key>255)throw new ArgumentOutOfRangeException("key");return cache[key];}internal byte Held(int key){if(key<0||key>255)throw new ArgumentOutOfRangeException("key");return held[key];}
 internal static byte[] AgeBytes(byte[] source){if(source==null||source.Length!=256)throw new ArgumentException("Complete256-byte cached-key vector required.");var result=(byte[])source.Clone();for(int n=0;n<256;n++)if(result[n]>0&&result[n]<128)result[n]--;return result;}
 internal PracticeKeyMessageState Message(int key,bool down,bool repeat){Require(0);if(Array.IndexOf(Keys,key)<0||!down&&repeat)throw new NotSupportedException("Compared direction key messages only;keyup has no repeat variant.");var s=new PracticeKeyMessageState(this);if(down){s.cache[key]=2;if(!repeat)s.held[key]=1;}else s.held[key]=0;return s;}
 internal PracticeKeyMessageState Age(){Require(0);var s=new PracticeKeyMessageState(this);AgeBytes(s.cache).CopyTo(s.cache,0);s.Stage=1;return s;}
 static int Clamp(int n){return Math.Min(640,Math.Max(0,n));}
 internal PracticeKeyMessageState Keyboard(){Require(1);for(int n=0;n<256;n++)if(cache[n]!=0&&Array.IndexOf(Keys,n)<0)throw new NotSupportedException("Other cached keys are outside this bounded dispatch.");var s=new PracticeKeyMessageState(this);if(GameState!=20){int step=Desired>=27?5:10;int[] dx={1,-1,1,-1},dy={1,-1,-1,1};for(int n=0;n<4;n++)if(cache[Keys[n]]!=0){s.GoalX=Clamp(s.GoalX+dx[n]*step);s.GoalY=Clamp(s.GoalY+dy[n]*step);}}s.Stage=2;return s;}
 internal PracticeKeyMessageState Camera(){Require(2);var s=new PracticeKeyMessageState(this);s.CameraX=s.GoalX;s.CameraY=s.GoalY;s.Stage=3;return s;}
 internal PracticeKeyMessageState Query(){Require(3);var s=new PracticeKeyMessageState(this);s.Pick=PracticeFleetCameraPick.Resolve(primary,roster,320,240,fleet,Desired,Desired,Desired*2/3,CameraX,CameraY,RosterIndex);s.Hit=s.Pick.Code;s.RosterIndex=s.Pick.Index;s.Stage=4;s.CompletedVisits++;return s;}
 internal PracticeKeyMessageState BeginNextVisit(){Require(4);var s=new PracticeKeyMessageState(this);s.Stage=0;return s;}
}
}
