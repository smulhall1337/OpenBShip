using System;
using System.Drawing;

namespace FleetLab
{
    internal sealed class PracticeFleetSelectionSnapshot
    {
        readonly byte[][] pools;
        internal readonly int Width,Counter,Target,Stage;
        internal readonly PracticeRosterSnapshot Prepared;
        internal readonly PracticeFleetSelection Selection;
        internal readonly PracticeFleetWeaponMenu Menu;
        internal readonly PracticeFleetWeaponChoice Choice;
        internal readonly PracticeCommandPaint InheritedPaint;
        internal readonly PracticeFleetScaleCall Scale;
        internal readonly int ScaleCalls;
        internal int ScaleX{get{return Scale==null?147:Scale.ScaleX;}}
        internal int ScaleY{get{return Scale==null?98:Scale.ScaleY;}}
        internal PracticeCommandLayout Layout{get{return Choice!=null?Choice.Layout:Menu!=null?Menu.Layout:Selection==null?null:Selection.Layout;}}
        internal int SourceHover{get{return Choice!=null?Choice.Release.Code:Menu==null?-4:Menu.ReleaseHit;}}
        internal int Opaque{get{return Menu==null?0:1;}}
        internal readonly PracticeRosterPaint Roster;
        internal readonly PracticeCommandPaint Panel;
        internal bool CanAdvance { get { return Stage<3; } }
        internal int Fleet { get { return Selection==null?91:Selection.Fleet; } }
        internal int Unit { get { return Selection==null?175:Selection.Unit; } }
        internal int Mode { get { return Choice!=null?9:Selection==null?9:Selection.Mode; } }
        internal int Popup { get { return Choice!=null?0:Selection==null?0:1; } }
        internal int DesiredZoom { get { return Choice!=null?Choice.DesiredZoom:Selection==null?27:Selection.DesiredZoom; } }
        internal int CameraX { get { return Selection==null?205:Selection.CameraX; } }
        internal int CameraY { get { return Selection==null?65:Selection.CameraY; } }
        internal int Weapon { get { return Choice==null?15:Choice.Weapon; } }
        internal short ReleaseIndex { get { return Choice!=null?Choice.Release.Index:(short)Fleet; } }
        internal byte[] Pixels { get { return(byte[])(Panel==null?Roster.Pixels:Panel.Pixels).Clone(); } }

        internal PracticeFleetSelectionSnapshot(int width,int counter,int target,int stage,PracticeRosterSnapshot prepared,
            PracticeFleetSelection selection,PracticeRosterPaint roster,PracticeCommandPaint panel,byte[][] data,PracticeFleetWeaponMenu menu,PracticeFleetWeaponChoice choice,PracticeCommandPaint inheritedPaint,PracticeFleetScaleCall scale,int scaleCalls)
        {Scale=scale;ScaleCalls=scaleCalls;Choice=choice;InheritedPaint=inheritedPaint;Menu=menu;Width=width;Counter=counter;Target=target;Stage=stage;Prepared=prepared;Selection=selection;Roster=roster;Panel=panel;pools=FleetSelectionPools.Clone(data);}
        internal byte[][] CopyPools(){return FleetSelectionPools.Clone(pools);}
        internal byte[] Copy(string name)
        {
            switch(name)
            {
                case "Roster":return(byte[])Roster.Roster.Clone();
                case "Latches":return(byte[])Roster.Latches.Clone();
                case "RosterSprites":return(byte[])Roster.Sprites.Clone();
                case "Pixels":return Pixels;
                case "PaintedPrimary":return Panel==null?FleetSelectionPools.Copy(pools,"Primary"):(byte[])Panel.Primary.Clone();
                default:return FleetSelectionPools.Copy(pools,name);
            }
        }
    }

    // Independent copied preparation. Display calls never feed their mutated
    // close-rectangle metadata into the first/second press sequence. The third
    // FireWeapons press consumes the compared painted second endpoint.
    internal sealed class PracticeFleetSelectionStudyModel
    {
        readonly PracticeRosterStudyModel rosterModel;
        readonly PracticeRosterPainter rosterPainter;
        readonly PracticeCommandPainter panelPainter;
        readonly PracticeUiFont font;
        readonly string[] commands,names;
        internal readonly PracticeScenarioCallerState Parent;
        internal readonly Color[] Palette;
        internal PracticeFleetSelectionStudyModel(PracticeRosterStudyModel roster,byte[] icons,byte[] gameFont,
            byte[] radar,byte[] box,byte[] text,byte[] unitNames)
        {
            if(roster==null)throw new ArgumentNullException("roster");rosterModel=roster;Parent=roster.Parent;Palette=(Color[])roster.Palette.Clone();
            rosterPainter=new PracticeRosterPainter(icons);panelPainter=new PracticeCommandPainter(gameFont,radar,box);font=new PracticeUiFont(gameFont);
            commands=PracticeCommandResources.ReadTextRecords(text,48,96);names=PracticeCommandResources.ReadTextRecords(unitNames,26,13);
        }
        internal PracticeFleetSelectionSnapshot Create(int width,int counter,int target)
        {
            if((width!=420&&width!=640)||(counter!=0&&counter!=4)||(target!=91&&target!=92))
                throw new NotSupportedException("Only compared width420/640, counter0/4 and target91/92.");
            var prepared=rosterModel.Create(width,counter,0);var pools=new byte[7][];
            for(int n=0;n<7;n++)pools[n]=prepared.Copy(FleetSelectionPools.Names[n]);
            return Make(width,counter,target,0,prepared,null,pools,true);
        }
        internal PracticeFleetSelectionSnapshot Advance(PracticeFleetSelectionSnapshot state)
        {
            if(state==null)throw new ArgumentNullException("state");
            if(!state.CanAdvance)throw new InvalidOperationException("The three compared presses are complete. Reset to repeat.");
            if(state.Stage==2)
            {
                byte[][] painted=state.CopyPools();painted[4]=state.Copy("PaintedPrimary");
                var menu=PracticeFleetWeaponMenu.Apply(painted,state.Copy("Roster"),state.Fleet,state.Width,font,commands,names);
                return Make(state.Width,state.Counter,state.Target,3,state.Prepared,state.Selection,menu.CopyPools(),true,menu);
            }
            var selected=PracticeFleetSelection.Apply(state.CopyPools(),state.Prepared.Paint.Roster,state.Target,state.Width,
                state.Stage==1,font,commands,names);
            return Make(state.Width,state.Counter,state.Target,state.Stage+1,state.Prepared,selected,selected.CopyPools(),true);
        }
        internal PracticeFleetSelectionSnapshot ChooseWeapon(PracticeFleetSelectionSnapshot state,int weapon)
        {
            if(state==null)throw new ArgumentNullException("state");
            if(state.Stage!=3||state.Menu==null||state.Panel==null)throw new InvalidOperationException("Open the compared ship weapon controls first; reset after choosing.");
            byte[][] painted=state.CopyPools();painted[4]=state.Copy("PaintedPrimary");
            var choice=PracticeFleetWeaponChoice.Apply(painted,state.Copy("Roster"),state.Fleet,state.Width,weapon,font,commands,names);
            return Make(state.Width,state.Counter,state.Target,4,state.Prepared,state.Selection,choice.CopyPools(),true,state.Menu,choice,state.Panel);
        }
        internal PracticeFleetSelectionSnapshot ApplyScaleCall(PracticeFleetSelectionSnapshot state,int option)
        {
            if(state==null)throw new ArgumentNullException("state");
            if(state.Stage!=4||state.Choice==null)throw new InvalidOperationException("Select the compared stocked weapon first.");
            if(state.Scale!=null&&state.Scale.Option!=option)throw new InvalidOperationException("Reset the copied scale variant before changing its supplied option.");
            var scale=PracticeFleetScaleCall.Apply(state.ScaleX,state.ScaleY,state.DesiredZoom,option);
            return Make(state.Width,state.Counter,state.Target,4,state.Prepared,state.Selection,state.CopyPools(),true,state.Menu,state.Choice,state.InheritedPaint,scale,checked(state.ScaleCalls+1));
        }
        internal PracticeFleetPanStudyModel CreatePanStudy(PracticeFleetSelectionSnapshot state)
        {return new PracticeFleetPanStudyModel(this,state);}
        internal PracticeKeyHistoryModel CreateKeyHistoryStudy(PracticeFleetSelectionSnapshot state)
        {return new PracticeKeyHistoryModel(this,state);}
        internal PracticeScaleCommandModel CreateScaleCommandStudy(PracticeFleetSelectionSnapshot state)
        {return new PracticeScaleCommandModel(this,state,font,commands,names);}
        internal PracticeFleetSelectionSnapshot ResetScale(PracticeFleetSelectionSnapshot state)
        {
            if(state==null)throw new ArgumentNullException("state");
            if(state.Stage!=4||state.Choice==null)throw new InvalidOperationException("Select the compared stocked weapon first.");
            return Make(state.Width,state.Counter,state.Target,4,state.Prepared,state.Selection,state.CopyPools(),true,state.Menu,state.Choice,state.InheritedPaint);
        }
        PracticeFleetSelectionSnapshot Make(int width,int counter,int target,int stage,PracticeRosterSnapshot prepared,
            PracticeFleetSelection selection,byte[][] pools,bool pattern,PracticeFleetWeaponMenu menu=null,PracticeFleetWeaponChoice choice=null,PracticeCommandPaint inheritedPaint=null,PracticeFleetScaleCall scale=null,int scaleCalls=0)
        {
            byte[] background=new byte[width*480];if(pattern)for(int n=0;n<background.Length;n++)background[n]=unchecked((byte)(n*17+11));
            var roster=rosterPainter.PaintSelected(prepared.Paint.Roster,prepared.Paint.Latches,pools[0],pools[1],pools[2],
                width,counter,selection==null?91:selection.Fleet,background);
            PracticeCommandPaint panel=null;
            if(selection!=null)
            {
                byte[] unit=new byte[268],stock=new byte[42];Array.Copy(pools[0],selection.Unit*268,unit,0,268);
                Array.Copy(pools[0],175*268+224,stock,0,42);
                var bounds=PracticeCommandBounds.Profile(width==640?0:1);byte number=pools[1][selection.Fleet*492+484];
                panel=choice!=null?panelPainter.PaintClosedFleet(choice.Layout,commands,names,number,unit,inheritedPaint.Stock,bounds,choice.Release.Code,roster.Pixels,inheritedPaint.CursorX,inheritedPaint.CursorY):
                    menu==null?panelPainter.PaintRosterPanel(selection.Layout,commands,names,number,unit,stock,bounds,roster.Pixels):
                    panelPainter.PaintFleetUnitControls(menu.Layout,commands,names,number,unit,stock,bounds,menu.ReleaseHit,roster.Pixels);
            }
            return new PracticeFleetSelectionSnapshot(width,counter,target,stage,prepared,selection,roster,panel,pools,menu,choice,inheritedPaint,scale,scaleCalls);
        }
        internal PracticeRosterHit Probe(PracticeFleetSelectionSnapshot state,int x,int y,short previousIndex)
        {
            if(state==null)throw new ArgumentNullException("state");
            if(state.Stage==0)throw new InvalidOperationException("Apply the first compared selection before probing popup1.");
            return state.Scale!=null?PracticeFleetScaledPick.Resolve(state.Copy("PaintedPrimary"),state.Copy("Roster"),x,y,state.Fleet,state.DesiredZoom,state.ScaleX,state.ScaleY,previousIndex):
                state.Choice!=null?PracticeFleetHitTest.ResolveClosedWeapon(state.Copy("PaintedPrimary"),state.Copy("Roster"),x,y,state.Fleet,state.DesiredZoom,previousIndex):
                PracticeFleetHitTest.Resolve(state.Copy("PaintedPrimary"),state.Copy("Roster"),x,y,state.Fleet,state.Mode,previousIndex);
        }

        internal PracticeFleetSelectionSnapshot Display(PracticeFleetSelectionSnapshot state,bool pattern)
        {
            if(state==null)throw new ArgumentNullException("state");
            return Make(state.Width,state.Counter,state.Target,state.Stage,state.Prepared,state.Selection,state.CopyPools(),pattern,state.Menu,state.Choice,state.InheritedPaint,state.Scale,state.ScaleCalls);
        }
    }
}
