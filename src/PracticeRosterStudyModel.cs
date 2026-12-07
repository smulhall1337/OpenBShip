using System;using System.IO;using System.Drawing;
namespace FleetLab
{
    internal sealed class PracticeRosterSnapshot
    {
        readonly byte[][] pools;
        internal readonly int Width,Counter,Status,StatusFleet;
        internal readonly bool Raw255;
        internal readonly byte[] BeforeRoster;
        internal readonly PracticeRosterPaint Paint;
        internal PracticeRosterSnapshot(int width,int counter,int status,int fleet,bool raw,byte[] before,PracticeRosterPaint paint,byte[][] data)
        {Width=width;Counter=counter;Status=status;StatusFleet=fleet;Raw255=raw;BeforeRoster=(byte[])before.Clone();Paint=paint;pools=data;}
        internal byte[] Copy(string name)
        {
            string[] names={"Ships","Fleets","PrimaryOrders","Timed","Primary","Secondary","Layout"};int n=Array.IndexOf(names,name);
            if(n>=0)return(byte[])pools[n].Clone();switch(name){case "RosterBefore":return(byte[])BeforeRoster.Clone();case "Roster":return(byte[])Paint.Roster.Clone();case "Latches":return(byte[])Paint.Latches.Clone();case "Sprites":return(byte[])Paint.Sprites.Clone();case "Pixels":return(byte[])Paint.Pixels.Clone();default:throw new ArgumentException("Choose a compared roster/world/UI region.");}
        }
        internal PracticeRosterHit Probe(int x,int y,short previousIndex)
        {return PracticeRosterHitTest.Resolve(pools[4],Paint.Roster,x,y,9,previousIndex);}
    }
    // Separate copied path:four input polls,weapon15 dispatch,explicitcount2
    // roster layout andone roster draw. No parent/world clock advancement.
    internal sealed class PracticeRosterStudyModel
    {
        readonly byte[][] source;
        readonly PracticeRosterPainter painter;
        readonly byte[] frameData=new byte[48];
        internal readonly PracticeScenarioCallerState Parent;
        internal readonly Color[] Palette;
        internal PracticeRosterStudyModel(PracticeWeaponStudyModel weapons,byte[] icons)
        {
            if(weapons==null)throw new ArgumentNullException("weapons");Parent=weapons.Parent;Palette=(Color[])weapons.Palette.Clone();painter=new PracticeRosterPainter(icons);
            var dispatch=weapons.Prepare(15,false,0,false,true,true).Dispatch();if(!dispatch.Admitted||dispatch.CameraX!=205||dispatch.CameraY!=65||dispatch.DesiredZoom!=27)throw new InvalidDataException("Compared original weapon15 preparation required.");
            source=new byte[7][];string[] names={"Ships","Fleets","PrimaryOrders","Timed","Primary","Secondary","Layout"};for(int n=0;n<7;n++)source[n]=dispatch.Copy(names[n]);
            // Original12DWORD kind->frame table at44DE98 in the pinned RIP.
            int[] frames={0,0,5,3,2,4,3,2,4,1,5,6};for(int n=0;n<frames.Length;n++)BitConverter.GetBytes(frames[n]).CopyTo(frameData,n*4);
        }
        internal PracticeRosterSnapshot Create(int width,int counter,int status)
        {return CreateCompared(width,counter,status,92,false);}
        internal PracticeRosterSnapshot CreateCompared(int width,int counter,int status,int statusFleet,bool raw255)
        {
            if((width!=420&&width!=640)||counter<0||counter>15||status<0||status>3)throw new NotSupportedException("Compared widths420/640,counter0..15 andstatus0..3.");
            if(statusFleet!=91&&statusFleet!=92||statusFleet==92&&raw255||statusFleet==91&&counter!=0&&counter!=4&&counter!=6&&counter!=14)throw new NotSupportedException("Uncaptured status/raw-flag comparison combination.");
            byte[][] pools=new byte[7][];for(int n=0;n<7;n++)pools[n]=(byte[])source[n].Clone();byte[] layout=PracticeFleetRosterLayout.Build(new byte[4000],pools[0],pools[1],frameData,2,width);
            if((status&1)!=0)BitConverter.GetBytes((short)3).CopyTo(pools[2],(statusFleet==91?175:179)*52+8);
            if((status&2)!=0)pools[1][statusFleet*492+483]=1;
            if(raw255)for(int n=0;n<250;n++)layout[n*16+4]=255;
            byte[] pattern=new byte[width*480];for(int n=0;n<pattern.Length;n++)pattern[n]=unchecked((byte)(n*17+11));var paint=painter.Paint(layout,new byte[250],pools[0],pools[1],pools[2],width,counter,pattern);
            return new PracticeRosterSnapshot(width,counter,status,statusFleet,raw255,layout,paint,pools);
        }
        internal PracticeRosterPaint Display(PracticeRosterSnapshot state)
        {
            if(state==null)throw new ArgumentNullException("state");return painter.Paint(state.BeforeRoster,new byte[250],state.Copy("Ships"),state.Copy("Fleets"),state.Copy("PrimaryOrders"),state.Width,state.Counter,new byte[state.Width*480]);
        }
    }
}
