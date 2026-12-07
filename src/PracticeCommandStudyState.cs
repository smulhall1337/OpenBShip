using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    internal sealed class PracticeCommandView
    {
        internal readonly PracticeCommandLayout Layout;
        internal readonly PracticeCommandPaint Paint;
        internal readonly PracticeCommandBounds Bounds;
        internal readonly int Profile,Options,BoundsIndex;
        internal readonly bool Popup,Gate,Pattern;
        internal PracticeCommandView(PracticeCommandLayout layout,PracticeCommandPaint paint,
            PracticeCommandBounds bounds,int profile,int options,int boundsIndex,bool popup,bool gate,bool pattern)
        { Layout=layout;Paint=paint;Bounds=bounds;Profile=profile;Options=options;BoundsIndex=boundsIndex;Popup=popup;Gate=gate;Pattern=pattern; }
    }

    // Original software UI, supplied active U175/F91 selection after core512.
    // This separate copy never advances the parent world or dispatches a hit.
    internal sealed class PracticeCommandStudyState
    {
        readonly byte[] primary,secondary,unit,order;
        readonly string[] names,commands;
        readonly byte fleetNumber;
        readonly PracticeUiFont font;
        readonly PracticeCommandPainter painter;
        internal readonly PracticeScenarioCallerState Parent;
        internal readonly Color[] Palette;

        static byte[] Require(string file,int length,string hash)
        {
            byte[] data=File.ReadAllBytes(file);
            if(data.Length!=length || PracticeScenarioResources.Hash(data)!=hash)
                throw new InvalidDataException("Command study resource differs: "+Path.GetFileName(file)+". Rerun Setup with the supported original folder.");
            return data;
        }
        internal static PracticeCommandStudyState Load(string assets)
        {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");
            return new PracticeCommandStudyState(assets,PracticePlayerFireState.Load(programs));
        }
        internal PracticeCommandStudyState(string assets,PracticePlayerFireState original)
        {
            if(original==null) throw new ArgumentNullException("original");
            Parent=original.Parent;
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs"),graphics=Path.Combine(assets,"Graphics");
            byte[] source=Require(Path.Combine(programs,"CommandControls.seqbin"),1536,"AEED58C58BC5B1150E3B6C702CA805E212B6C584EB6F25BCD17331AF04B24516");
            secondary=Require(Path.Combine(programs,"CommandCaptions.seqbin"),880,"1DA9F4F0A5C3A60BF9A761FE62329DA140DD9BF553C47D679C856E9DADABB497");
            commands=PracticeCommandResources.ReadTextRecords(Require(Path.Combine(programs,"CommandText.seqbin"),4608,"64A785C57800A007752DF53758F86BEC562CFF01B585B8A568CAC986E23FFD15"),48,96);
            names=PracticeCommandResources.ReadTextRecords(File.ReadAllBytes(Path.Combine(programs,"MessageShipNames.seqbin")),26,13);
            byte[] gameFont=Require(Path.Combine(graphics,"GAMEFONT.SPH"),61710,"4BB32B7678CEBE96935D0C509CC76F121AD92BE022F6BC4E94E606AE07103527");
            byte[] radar=Require(Path.Combine(graphics,"NEWRAD.SPH"),65663,"391353CA82740E29F058B15FC046D7E35BB0F3B3131EBC28CA7CC82CBE0A1F40");
            primary=PracticeCommandResources.Register(source,Require(Path.Combine(graphics,"BIGICONS.SPH"),63490,"B0FE061FE2DB934869C589D8D8D3AF8E69A447974B503D24267704548FB59A90"),radar);
            painter=new PracticeCommandPainter(gameFont,radar,Require(Path.Combine(graphics,"MENUBOX.SPH"),1422,"55D25E84BBED5279554F2CA9E3793206BA6FAF8B0A926A7E3E9E13E48FB9B7DD"));
            font=new PracticeUiFont(gameFont);
            byte[] ships=original.Copy("Ships",true),orders=original.Copy("PrimaryOrders",true),fleets=original.Copy("Fleets",true);
            unit=new byte[268];order=new byte[52];Array.Copy(ships,175*268,unit,0,268);Array.Copy(orders,175*52,order,0,52);
            fleetNumber=fleets[91*492+484];
            Palette=ClassicPalette.Gameplay(File.ReadAllBytes(Path.Combine(graphics,"ISLAND.COL")));
        }
        internal string CommandName(int code)
        { return code>=0&&code<96?commands[code]:code== -2?"target fleet grid":"no command"; }
        internal PracticeCommandView Build(int profile,int options,int boundsIndex,bool popup,bool gate,int hover,bool pattern)
        {
            if(profile<0 || profile>2) throw new ArgumentOutOfRangeException("profile");
            byte[] selected=(byte[])unit.Clone();
            if(profile==1) BitConverter.GetBytes((short)0).CopyTo(selected,232);
            if(profile==2) BitConverter.GetBytes(15).CopyTo(selected,84);
            var flags=PracticeCommandFlags.Build(primary,secondary,selected,order,options);
            var bounds=PracticeCommandBounds.Profile(boundsIndex);
            var layout=PracticeCommandLayout.Build(flags.Primary,flags.Secondary,commands,names,fleetNumber,font,bounds);
            byte[] background=new byte[bounds.Width*bounds.Height];
            if(pattern) for(int i=0;i<background.Length;i++) background[i]=unchecked((byte)(i*17+11));
            var paint=painter.Paint(layout,commands,names,fleetNumber,selected,new byte[42],bounds,popup,gate,hover,background);
            return new PracticeCommandView(layout,paint,bounds,profile,options,boundsIndex,popup,gate,pattern);
        }
        internal PracticeCommandHit Probe(PracticeCommandView view,int px,int py,int scale)
        {
            if(view==null) throw new ArgumentNullException("view");
            // Picker visibility uses the restored input popup byte. The paint
            // gate temporarily hides it only while drawing. They are distinct.
            return PracticeCommandHitTest.Resolve(view.Paint.Primary,px,py,view.Popup,scale);
        }
    }
}
