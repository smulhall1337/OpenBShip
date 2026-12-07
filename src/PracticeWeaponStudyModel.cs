using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    internal sealed class PracticeWeaponPrepared
    {
        readonly byte[] ships,fleets,orders,timed;
        readonly string[] commands,names;readonly PracticeUiFont font;
        internal readonly bool Near,Queued,StockPresent,Popup;
        internal readonly int Weapon,PixelX,PixelY;
        internal readonly short Opaque,Hit;
        internal readonly PracticeCommandLayout Layout;
        internal readonly PracticeCommandPaint Paint,Display;
        internal PracticeWeaponPrepared(byte[] ships,byte[] fleets,byte[] orders,byte[] timed,
            PracticeCommandLayout layout,PracticeCommandPaint paint,PracticeCommandPaint display,PracticeUiFont font,string[] commands,string[] names,
            bool near,bool queued,int weapon,bool stock,bool popup,short opaque)
        {
            this.ships=(byte[])ships.Clone();this.fleets=(byte[])fleets.Clone();this.orders=(byte[])orders.Clone();this.timed=(byte[])timed.Clone();
            Layout=layout;Paint=paint;Display=display;this.font=font;this.commands=commands;this.names=names;Near=near;Queued=queued;Weapon=weapon;StockPresent=stock;Popup=popup;Opaque=opaque;
            int at=(weapon+24)*16;PixelX=BitConverter.ToInt16(paint.Primary,at+6)+BitConverter.ToInt16(paint.Primary,at+10)/2;
            PixelY=BitConverter.ToInt16(paint.Primary,at+8)+paint.Primary[at+12]/2;
            Hit=PracticeCommandHitTest.Resolve(paint.Primary,PixelX,PixelY,popup,2).Code;
        }
        internal byte[] CopyBefore(string name)
        {switch(name){case "Ships":return(byte[])ships.Clone();case "Fleets":return(byte[])fleets.Clone();case "PrimaryOrders":return(byte[])orders.Clone();case "Timed":return(byte[])timed.Clone();case "Primary":return(byte[])Paint.Primary.Clone();case "Secondary":return(byte[])Layout.Secondary.Clone();case "Layout":return(byte[])Layout.Header.Clone();default:throw new ArgumentException("Choose a compared pool/UI block.");}}
        internal PracticeWeaponSelection Dispatch()
        {return PracticeWeaponSelection.Apply(ships,fleets,orders,timed,Paint.Primary,Layout.Secondary,Layout.Header,Weapon,Popup,Opaque,font,commands,names);}
    }

    // Rebuild the comparison's preparation through four maintained input polls,
    // then the explicit copied pool/stock/UI substitutions used in capture2929.
    internal sealed class PracticeWeaponStudyModel
    {
        readonly PracticeInputUiState[] endpoints=new PracticeInputUiState[2];
        readonly byte[] emptyOrders,pattern=new byte[640*480];
        readonly string[] commands,names;readonly PracticeUiFont font;readonly PracticeCommandPainter painter;
        internal readonly PracticeScenarioCallerState Parent;internal readonly Color[] Palette;
        internal PracticeWeaponStudyModel(PracticeInputStudyModel input,byte[] sourceOrders,byte[] gameFont,byte[] radar,byte[] box,byte[] text,byte[] unitNames)
        {
            if(input==null)throw new ArgumentNullException("input");
            Parent=input.Parent;Palette=input.Palette;emptyOrders=(byte[])sourceOrders.Clone();
            font=new PracticeUiFont(gameFont);painter=new PracticeCommandPainter(gameFont,radar,box);
            commands=PracticeCommandResources.ReadTextRecords(text,48,96);names=PracticeCommandResources.ReadTextRecords(unitNames,26,13);
            for(int n=0;n<pattern.Length;n++)pattern[n]=unchecked((byte)(n*17+11));
            for(int near=0;near<2;near++){var state=input.Create(near!=0,2,true);for(int n=0;n<4;n++)state=state.Advance();endpoints[near]=state;}
        }
        internal PracticeWeaponPrepared Prepare(int weapon,bool near,short opaque,bool queued,bool stock,bool popup)
        {
            PracticeWeaponSelection.Parameter(weapon);
            if(opaque!=0&&opaque!=1)throw new NotSupportedException("Only compared opaque WORD0/1.");
            if(!(stock&&popup)&&(near||opaque!=0||queued||!stock&&!popup))
                throw new NotSupportedException("Rejected-row comparisons use original positions, opaque0, empty queue and one rejection cause.");
            var endpoint=endpoints[near?1:0];byte[] ships=endpoint.Copy("Ships"),fleets=endpoint.Copy("Fleets"),timed=endpoint.Copy("Timed"),orders=queued?endpoint.Copy("PrimaryOrders"):(byte[])emptyOrders.Clone();
            if(!stock)BitConverter.GetBytes((short)0).CopyTo(ships,175*268+196+weapon*2);
            byte[] unit=new byte[268],order=new byte[52];Array.Copy(ships,175*268,unit,0,268);Array.Copy(orders,175*52,order,0,52);
            byte[] p,s;
            if(queued){var flags=PracticeQueuedCommandFlags.Build(endpoint.Paint.Primary,endpoint.Layout.Secondary,unit,order,0);p=flags.Primary;s=flags.Secondary;}
            else{var flags=PracticeCommandFlags.Build(endpoint.Paint.Primary,endpoint.Layout.Secondary,unit,order,0);p=flags.Primary;s=flags.Secondary;}
            var layout=PracticeCommandLayout.Build(p,s,commands,names,fleets[91*492+484],font,PracticeCommandBounds.Profile(0));
            var paint=queued?painter.PaintQueued(layout,commands,names,fleets[91*492+484],unit,endpoint.Paint.Stock,PracticeCommandBounds.Profile(0),popup,false,-1,pattern,4):
                painter.Paint(layout,commands,names,fleets[91*492+484],unit,endpoint.Paint.Stock,PracticeCommandBounds.Profile(0),popup,false,-1,pattern);
            // The numeric reference keeps its exact captured pattern. The form
            // supplies a blank inspection background through the same painter.
            byte[] blank=new byte[640*480];var display=queued?painter.PaintQueued(layout,commands,names,fleets[91*492+484],unit,endpoint.Paint.Stock,PracticeCommandBounds.Profile(0),popup,false,-1,blank,4):
                painter.Paint(layout,commands,names,fleets[91*492+484],unit,endpoint.Paint.Stock,PracticeCommandBounds.Profile(0),popup,false,-1,blank);
            return new PracticeWeaponPrepared(ships,fleets,orders,timed,layout,paint,display,font,commands,names,near,queued,weapon,stock,popup,opaque);
        }
    }
}
