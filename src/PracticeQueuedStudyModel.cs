using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    internal sealed class PracticeQueuedView
    {
        internal readonly int Kind,PixelX,PixelY;
        internal readonly uint Counter;
        internal readonly bool Popup,Probe,Pattern;
        internal readonly PracticeCommandLayout Layout;
        internal readonly PracticeCommandPaint Paint;
        internal readonly PracticeCommandHit Hit;
        internal PracticeQueuedView(int kind,uint counter,bool popup,bool probe,bool pattern,int x,int y,
            PracticeCommandLayout layout,PracticeCommandPaint paint,PracticeCommandHit hit)
        {Kind=kind;Counter=counter;Popup=popup;Probe=probe;Pattern=pattern;PixelX=x;PixelY=y;Layout=layout;Paint=paint;Hit=hit;}
    }

    // Explicit queued refresh, compared2887/2888/2900 and fresh2907. The
    // counter prefix is a separate operation; no natural frame is implied.
    internal sealed class PracticeQueuedStudyModel
    {
        readonly PracticeCommandLayout[,] layouts=new PracticeCommandLayout[2,2];
        readonly byte[][] stocks=new byte[2][],orders=new byte[2][];
        readonly byte[] unit=new byte[268],pattern=new byte[640*480];
        readonly string[] commands,names;readonly byte fleetNumber;
        readonly PracticeCommandPainter painter;
        internal readonly PracticeScenarioCallerState Parent;
        internal readonly Color[] Palette;
        static int KindIndex(int kind){if(kind==18)return 0;if(kind==15)return 1;throw new NotSupportedException("Only compared pending kinds18 and15.");}
        internal PracticeQueuedStudyModel(PracticeInputStudyModel input,byte[] font,byte[] radar,byte[] box,byte[] text,byte[] unitNames)
        {
            if(input==null)throw new ArgumentNullException("input");Parent=input.Parent;Palette=input.Palette;
            commands=PracticeCommandResources.ReadTextRecords(text,48,96);names=PracticeCommandResources.ReadTextRecords(unitNames,26,13);
            var metrics=new PracticeUiFont(font);painter=new PracticeCommandPainter(font,radar,box);
            for(int n=0;n<pattern.Length;n++)pattern[n]=unchecked((byte)(n*17+11));
            for(int popup=0;popup<2;popup++)
            {
                var state=input.Create(false,0,popup!=0);for(int n=0;n<4;n++)state=state.Advance();
                byte[] ships=state.Copy("Ships"),fleets=state.Copy("Fleets");Array.Copy(ships,175*268,unit,0,268);fleetNumber=fleets[91*492+484];stocks[popup]=state.Paint.Stock;
                foreach(int kind in new[]{18,15})
                {
                    int k=KindIndex(kind);byte[] pool=state.Copy("PrimaryOrders");BitConverter.GetBytes(kind).CopyTo(pool,175*52);
                    if(popup==0)orders[k]=pool;
                    else if(PracticeInputUiState.Hash(pool)!=PracticeInputUiState.Hash(orders[k]))throw new InvalidDataException("Popup must not alter queued pool.");
                    byte[] order=new byte[52];Array.Copy(pool,175*52,order,0,52);
                    var flags=PracticeQueuedCommandFlags.Build(state.Paint.Primary,state.Layout.Secondary,unit,order,0);
                    layouts[k,popup]=PracticeCommandLayout.Build(flags.Primary,flags.Secondary,commands,names,fleetNumber,metrics,PracticeCommandBounds.Profile(0));
                }
            }
        }
        internal byte[] CopyOrderPool(int kind){return(byte[])orders[KindIndex(kind)].Clone();}
        internal byte[] CopySelectedUnit(){return(byte[])unit.Clone();}
        internal PracticeQueuedView Build(int kind,uint counter,bool popup,bool probe,bool capturedPattern)
        {
            int k=KindIndex(kind),p=popup?1:0,command=kind+24;var layout=layouts[k,p];
            int x=probe?BitConverter.ToInt16(layout.Primary,command*16+6)+BitConverter.ToInt16(layout.Primary,command*16+10)/2:0;
            int y=probe?BitConverter.ToInt16(layout.Primary,command*16+8)+layout.Primary[command*16+12]/2:0;
            var hit=PracticeCommandHitTest.Resolve(layout.Primary,x,y,popup,0);
            var paint=painter.PaintQueued(layout,commands,names,fleetNumber,unit,stocks[p],PracticeCommandBounds.Profile(0),popup,false,hit.Code,capturedPattern?pattern:new byte[640*480],counter);
            return new PracticeQueuedView(kind,counter,popup,probe,capturedPattern,x,y,layout,paint,hit);
        }
    }
}
