using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace FleetLab
{
    // Original2328R2: future C21..C3F only. The copied core's caller duration
    // is explicitly supplied as40 at4AE824. Source4FB3D0 timing scale stays0.
    internal sealed class PracticeScenarioFlightFrame
    {
        internal const uint PriorDelta=40;
        internal readonly int TimingScale;
        readonly Dictionary<string,byte[]> regions;
        internal readonly uint Random;
        internal readonly int Expired,Created,Consumed,Rejected,ImpactRandomCalls,MediaRandomCalls;
        internal readonly int LastTarget,LaunchSignal,Movie,Effects,RemainingCells,ActiveTimed;
        internal readonly PracticeImpactOutcome? Outcome;
        internal readonly int Victim,ScatterAttempts;

        internal static PracticeScenarioFlightFrame Apply(string programs,PracticeScenarioCycleRecord old,
            byte[] fleets,byte[] ships,uint clock,uint phase)
        {return ApplyProfile(programs,old,fleets,ships,clock,phase,0);}
        internal static PracticeScenarioFlightFrame ApplyStartupRate(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {return ApplyProfile(programs,old,fleets,ships,clock,phase,1000);}
        internal static PracticeScenarioFlightFrame ApplyAfterFourthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=95||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c3f||old.Cursor!=12||old.Cycles!=3||clock!=old.Clock+40||phase!=0x13579c40||orders==null||orders.Length!=78000)
                throw new NotSupportedException("Only one compared startup-rate C40 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterFifthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=127||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c5f||old.Cursor!=16||old.Cycles!=4||clock!=old.Clock+40||phase!=0x13579c60||orders==null||orders.Length!=78000)
                throw new NotSupportedException("Only one compared startup-rate C60 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyFourthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<96||old.Visit>=127||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c41||phase>0x13579c5f)throw new NotSupportedException("Only compared startup1000 cores97..127.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterSeventhAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=191||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c9f||old.Cursor!=24||old.Cycles!=6||clock!=old.Clock+40||phase!=0x13579ca0||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 CA0 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterEighthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=223||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579cbf||old.Cursor!=28||old.Cycles!=7||clock!=old.Clock+40||phase!=0x13579cc0||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 CC0 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplySeventhCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<192||old.Visit>=223||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579ca1||phase>0x13579cbf)throw new NotSupportedException("Only separately compared scenario cores193..223.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyEighthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<224||old.Visit>=255||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579cc1||phase>0x13579cdf)throw new NotSupportedException("Only separately compared scenario cores225..255.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplySixthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<165||old.Visit>=191||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c86||phase>0x13579c9f)throw new NotSupportedException("Only separately compared startup1000 cores166..191.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterSixthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=159||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579c7f||old.Cursor!=20||old.Cycles!=5||clock!=old.Clock+40||phase!=0x13579c80||orders==null||orders.Length!=78000)
                throw new NotSupportedException("Only one compared startup-rate C80 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyFifthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<128||old.Visit>=159||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c61||phase>0x13579c7f)throw new NotSupportedException("Only compared startup1000 cores129..159.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyFiringWindow(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<160||old.Visit>=165||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579c81||phase>0x13579c85)throw new NotSupportedException("Only compared startup1000 firing-boundary cores161..165.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterNinthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=255||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579cdf||old.Cursor!=32||old.Cycles!=8||clock!=old.Clock+40||phase!=0x13579ce0||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 CE0 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyNinthCycle(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<256||old.Visit>=266||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579ce1||phase>0x13579cea)throw new NotSupportedException("Only separately compared scenario cores257..266.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyNinthTail(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<266||old.Visit>=287||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579ceb||phase>0x13579cff)throw new NotSupportedException("Only separately compared scenario cores267..287.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterTenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=287||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579cff||old.Cursor!=36||old.Cycles!=9||clock!=old.Clock+40||phase!=0x13579d00||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 D00 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterEleventhAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=319||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579d1f||old.Cursor!=40||old.Cycles!=10||clock!=old.Clock+40||phase!=0x13579d20||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 D20 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterTwelfthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=351||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579d3f||old.Cursor!=44||old.Cycles!=11||clock!=old.Clock+40||phase!=0x13579d40||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 D40 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyComparedLate(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<288||old.Visit>=365||old.Visit==319||old.Visit==351||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579d01||phase>0x13579d4d)throw new NotSupportedException("Only separately compared late365 range.");
            bool equality=old.Visit==363&&clock==827906;
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,null,null,equality);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterThirteenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=383||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579d5f||old.Cursor!=48||old.Cycles!=12||clock!=old.Clock+40||phase!=0x13579d60||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 D60 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyPostExpiry(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<365||old.Visit>=400||old.Visit==383||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579d4e||phase>0x13579d70)throw new NotSupportedException("Only separately compared366..400 unaligned continuation.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,null,null,false,true);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterFourteenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=415||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579d7f||old.Cursor!=52||old.Cycles!=13||clock!=old.Clock+40||phase!=0x13579d80||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 D80 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterFifteenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=447||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579d9f||old.Cursor!=56||old.Cycles!=14||clock!=old.Clock+40||phase!=0x13579da0||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 DA0 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterSixteenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=479||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579dbf||old.Cursor!=60||old.Cycles!=15||clock!=old.Clock+40||phase!=0x13579dc0||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 DC0 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyLaterImpact(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<400||old.Visit>=480||old.Visit==415||old.Visit==447||old.Visit==479||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579d71||phase>0x13579dbf)throw new NotSupportedException("Only separately compared401..479 unaligned continuation.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,null,null,false,false,true);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterImpact(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase)
        {
            if(old==null||old.Visit<480||old.Visit>=511||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||clock!=old.Clock+40||phase!=old.Phase+1||phase<0x13579dc1||phase>0x13579ddf)throw new NotSupportedException("Only separately compared481..511 unaligned continuation.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,null,null,false,false,false,true);
        }
        internal static PracticeScenarioFlightFrame ApplyPlayerWorld(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase) {
            if(old==null||old.Visit!=512||old.Phase!=0x13579de0||old.Clock!=854826||old.Random!=1398644947u||old.Cursor!=72||old.Cycles!=16||clock!=854866||phase!=0x13579de1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000)
                throw new NotSupportedException("Compared player supplied513 player world flight/consumer only.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,null,null,false,false,false,false,true);
        }
        internal static PracticeScenarioFlightFrame ApplyPlayerFollow(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase) {
            if(old==null||old.Visit<513||old.Visit>=543||old.Phase!=0x13579be0u+(uint)old.Visit||old.Clock!=834346u+(uint)old.Visit*40||clock!=old.Clock+40||phase!=old.Phase+1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000)
                throw new NotSupportedException("Compared player continuation supplied514..543 preimpact core only.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000);
        }
        internal static PracticeScenarioFlightFrame ApplyPlayerTail(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase) {
            if(old==null||old.Visit<544||old.Visit>=559||old.Phase!=0x13579be0u+(uint)old.Visit||old.Clock!=834346u+(uint)old.Visit*40||clock!=old.Clock+40||phase!=old.Phase+1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000)
                throw new NotSupportedException("Compared player continuation supplied545..559 preimpact core only.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,playerTail:true);
        }
        internal static PracticeScenarioFlightFrame ApplyPlayerImpact(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase) {
            if(old==null||old.Visit<559||old.Visit>=603||old.Visit==575||old.Phase!=0x13579be0u+(uint)old.Visit||old.Clock!=834346u+(uint)old.Visit*40||clock!=old.Clock+40||phase!=old.Phase+1||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000)
                throw new NotSupportedException("Compared player continuation supplied560..603except576 preimpact core only.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,playerImpact:true);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterSeventeenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=511||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579ddf||old.Cursor!=64||old.Cycles!=16||clock!=old.Clock+40||phase!=0x13579de0||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 DE0 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterEighteenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=543||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579dff||old.Cursor!=68||old.Cycles!=17||clock!=old.Clock+40||phase!=0x13579e00||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 E00 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        internal static PracticeScenarioFlightFrame ApplyAfterNineteenthAI(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,uint random,byte[] orders)
        {
            if(old==null||old.Visit!=575||old.FlightFrame==null||old.FlightFrame.TimingScale!=1000||old.Phase!=0x13579e1f||old.Cursor!=72||old.Cycles!=18||clock!=old.Clock+40||phase!=0x13579e20||orders==null||orders.Length!=78000)throw new NotSupportedException("Only one separately compared startup1000 E20 core.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,1000,random,orders);
        }
        static PracticeScenarioFlightFrame ApplyProfile(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,int timingScale)
        {
            if(old==null||clock!=unchecked(old.Clock+40)||old.Visit<64||old.Visit>=95||phase!=old.Phase+1||phase<0x13579c21||phase>0x13579c3f)
                throw new NotSupportedException("Only compared future cores65..95 with explicit40ms prior duration.");
            return new PracticeScenarioFlightFrame(programs,old,fleets,ships,clock,phase,timingScale);
        }
        PracticeScenarioFlightFrame(string programs,PracticeScenarioCycleRecord old,byte[] fleets,byte[] ships,uint clock,uint phase,int timingScale,uint? randomOverride=null,byte[] orderOverride=null,bool observedEquality=false,bool postExpiry=false,bool laterImpact=false,bool afterImpact=false,bool playerWorld=false,bool playerTail=false,bool playerImpact=false)
        {
            TimingScale=timingScale;
            byte[] oldTimed=old.CopyRegion("Timed");
            int due=0;if(timingScale==1000)for(int at=0;at<oldTimed.Length;at+=268)if(BitConverter.ToInt32(oldTimed,at)!=0&&unchecked((int)(BitConverter.ToUInt32(oldTimed,at+24)-clock))<=0){due++;
                bool equality=observedEquality&&old.Visit==363&&phase==0x13579d4c&&clock==827906&&at==0&&BitConverter.ToInt32(oldTimed,at)==18&&BitConverter.ToInt16(oldTimed,at+16)==323&&BitConverter.ToInt16(oldTimed,at+12)==60&&BitConverter.ToUInt32(oldTimed,at+24)==clock&&old.Random==1890975023&&old.LaunchSignalWord==1;
                bool after=postExpiry&&old.Visit==395&&phase==0x13579d6c&&clock==850186&&at==0&&BitConverter.ToInt32(oldTimed,at)==18&&BitConverter.ToInt16(oldTimed,at+16)==328&&BitConverter.ToInt16(oldTimed,at+12)==80&&BitConverter.ToUInt32(oldTimed,at+24)==850174&&old.Random==2706869736&&old.LaunchSignalWord==1;
                bool mapHit=laterImpact&&old.Visit==454&&phase==0x13579da7&&clock==831546&&at==268&&BitConverter.ToInt32(oldTimed,at)==18&&BitConverter.ToInt16(oldTimed,at+16)==323&&BitConverter.ToInt16(oldTimed,at+12)==60&&BitConverter.ToUInt32(oldTimed,at+24)==831517&&old.Random==1716600938&&old.LaunchSignalWord==1;
                bool lateMiss=afterImpact&&old.Visit==489&&phase==0x13579dca&&clock==853946&&at==268&&BitConverter.ToInt32(oldTimed,at)==18&&BitConverter.ToInt16(oldTimed,at+16)==328&&BitConverter.ToInt16(oldTimed,at+12)==80&&BitConverter.ToInt16(oldTimed,at+18)==4&&BitConverter.ToInt16(oldTimed,at+20)==7&&BitConverter.ToUInt32(oldTimed,at+24)==853928&&old.Random==1773941803&&old.LaunchSignalWord==1&&BitConverter.ToInt32(fleets,80*492+64+(4*10+7)*4)==0;
                // Compared AI expiry: existing AI projectile2, not the newer player projectile1.
                bool tailMiss=playerTail&&old.Visit==558&&phase==0x13579e0f&&clock==856706&&at==536&&BitConverter.ToInt32(oldTimed,at)==18&&BitConverter.ToInt16(oldTimed,at+16)==328&&BitConverter.ToInt16(oldTimed,at+12)==80&&BitConverter.ToInt16(oldTimed,at+18)==2&&BitConverter.ToInt16(oldTimed,at+20)==0&&BitConverter.ToUInt32(oldTimed,at+24)==856683&&(old.Random==2667736554u||old.Random==1581022132u)&&old.LaunchSignalWord==1&&BitConverter.ToInt32(fleets,80*492+64+20*4)==0;
                // Compared player expiry: near player's original-comparison expiry29ms late.
                bool playerMiss=playerImpact&&old.Visit==602&&phase==0x13579e3b&&clock==858466&&at==268&&BitConverter.ToInt32(oldTimed,at)==18&&BitConverter.ToInt16(oldTimed,at+16)==175&&BitConverter.ToInt16(oldTimed,at+12)==80&&BitConverter.ToInt16(oldTimed,at+18)==4&&BitConverter.ToInt16(oldTimed,at+20)==7&&BitConverter.ToUInt32(oldTimed,at+24)==858437&&old.Random==2441608063u&&old.LaunchSignalWord==1&&BitConverter.ToInt32(fleets,80*492+64+47*4)==0;
                if(!playerMiss&&!tailMiss&&!equality&&!after&&!mapHit&&!lateMiss)throw new NotSupportedException("Uncompared startup-rate expiry; only observed364equality or396late12ms admitted.");}
            if(observedEquality&&due!=1)throw new NotSupportedException("Exactly one captured364equality expected.");
            byte[] visuals=File.ReadAllBytes(Path.Combine(programs,"ClassicVisuals.seqbin"));
            var units=PracticeUnitCatalog.Load(programs);
            var impactState=new PracticeTimedImpactState(units,PracticeDefenseTables.Load(programs),visuals,
                oldTimed,ships,fleets,old.CopyRegion("Effects"),old.CopyRegion("Participants"),
                randomOverride.HasValue?randomOverride.Value:old.Random,null,old.LaunchSignalWord);
            var impact=laterImpact&&due>0?impactState.AdvanceWithScenarioMapDamage(clock,PriorDelta):timingScale==1000&&!observedEquality&&!(postExpiry&&due>0)?impactState.Advance(clock,PriorDelta):impactState.AdvanceWithScenarioMapDefense(clock,PriorDelta);
            Expired=impact.ExpiryCallbacks;ImpactRandomCalls=impact.RandomCalls;
            Outcome=impact.LastImpactOutcome;Victim=impact.LastVictimShip;ScatterAttempts=impact.LastScatterAttempts;
            var weapons=PracticeTimedWeaponCatalog.Load(programs);
            var objects=new PracticeTimedCreationState(weapons,impact.State.CopyTimedPool(),
                impact.State.CopyShipPool(),impact.State.CopyFleetPool(),old.LastTargetFleet);
            var ranges=PracticeFiringRangeTable.Load(programs);var visibility=PracticeVisibility.Load(programs);var rates=PracticeFiringRateTable.Load(programs);
            var mediaRandom=new NativeRandom(impact.State.RandomState);int playerMovie=0,playerMedia=0;
            Action<int,int> playerLaunch=delegate(int source,int weapon){
                if(source!=175||weapon!=18||playerMedia!=0)throw new NotSupportedException("Compared player one compared local movie request only.");
                playerMovie=ClassicWeapons.Movie(1,weapon,mediaRandom.Next());playerMedia++;
            };
            var consumer=playerWorld
                ?PracticeFiringOrders.AdvancePlayerWorld(ranges,visibility,rates,weapons,units,objects,orderOverride??old.CopyRegion("PrimaryOrders"),clock,0,0,playerLaunch)
                :timingScale==1000
                ?PracticeFiringOrders.AdvanceWithLaunch(ranges,visibility,rates,weapons,units,objects,orderOverride??old.CopyRegion("PrimaryOrders"),clock,0,0)
                :PracticeFiringOrders.AdvanceScenarioContinuation(ranges,visibility,rates,weapons,units,objects,orderOverride??old.CopyRegion("PrimaryOrders"),clock,0,0,phase);
            Created=consumer.CreatedObjects;Consumed=consumer.ConsumedOrders;Rejected=consumer.RejectedOrders;
            LastTarget=consumer.Objects.LastTargetFleet;
            if(playerWorld){Random=mediaRandom.State;Movie=playerMovie;LaunchSignal=playerMedia>0?1:old.LaunchSignalWord;MediaRandomCalls=playerMedia;}else Random=phase==0x13579c80?PracticeScenarioRequestCore.SelectC80LaunchMedia(impact.State.RandomState,consumer,old.LaunchSignalWord,phase,out Movie,out LaunchSignal,out MediaRandomCalls):phase==0x13579ce5?PracticeScenarioRequestCore.SelectRepeated328Media(impact.State.RandomState,consumer,old.LaunchSignalWord,phase,out Movie,out LaunchSignal,out MediaRandomCalls):phase==0x13579d4a?PracticeScenarioRequestCore.SelectD4ARepeated328Media(impact.State.RandomState,consumer,old.LaunchSignalWord,phase,out Movie,out LaunchSignal,out MediaRandomCalls):phase==0x13579daf?PracticeScenarioRequestCore.SelectDAFRepeated328Media(impact.State.RandomState,consumer,old.LaunchSignalWord,phase,out Movie,out LaunchSignal,out MediaRandomCalls):PracticeScenarioRequestCore.SelectLaunchMedia(impact.State.RandomState,consumer,
                old.LaunchSignalWord,out Movie,out LaunchSignal,out MediaRandomCalls);
            var effects=new PracticeVisualPool(impact.State.CopyEffectPool(),visuals).Advance();Effects=effects.Count;
            byte[] timed=consumer.Objects.CopyTimedPool(),orders=consumer.CopyOrderPool();
            for(int at=0;at<timed.Length;at+=268)if(BitConverter.ToInt32(timed,at)!=0)ActiveTimed++;
            for(int unit=0;unit<1500;unit++)RemainingCells+=PracticeScenarioRequestCore.Cells(orders,unit);
            regions=new Dictionary<string,byte[]>
            {
                {"Fleets",consumer.Objects.CopyFleetPool()},{"Ships",consumer.Objects.CopyShipPool()},
                {"Timed",timed},{"PrimaryOrders",orders},{"Effects",effects.CopyEffectPool()},
                {"Participants",impact.State.CopyScoreRegion()}
            };
        }
        internal byte[] CopyRegion(string name)
        {
            byte[] bytes;if(name==null||!regions.TryGetValue(name,out bytes))throw new ArgumentException("Unknown flight-frame pool.","name");
            return (byte[])bytes.Clone();
        }
        internal string Describe()
        {
            var text=new StringBuilder();
            text.AppendLine("CONTINUING VOLLEY: "+Expired+" expiry callback(s), "+Created+" new timed object(s), "+RemainingCells+" queued cells.");
            text.AppendLine("Impact "+(Outcome.HasValue?Outcome.Value.ToString():"none")+" / victim "+Victim+
                " / scatter attempts "+ScatterAttempts+" / impact RNG draws "+ImpactRandomCalls+" / firing-media draws "+MediaRandomCalls+".");
            text.AppendLine("Active timed "+ActiveTimed+" / effects "+Effects+" / last target "+LastTarget+" / launch signal "+LaunchSignal+".");
            text.AppendLine(TimingScale==0?"Supplied prior-frame duration40ms; retained source timing scale0. No natural frame clock or turn movie runs.":"Caller-derived prior-frame40ms; explicit startup-instruction timing scale1000. No natural frame pacing or turn movie runs.");
            return text.ToString();
        }
    }
}
