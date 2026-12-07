using System;
using System.IO;
using System.Security.Cryptography;

namespace FleetLab
{
    // Bounded composition2880/2882: one supplied mode6 click at F80 local4,7.
    // Four manual input polls; no world/consumer clock advances. Only the
    // command's sound request is counted. Actual UI refresh ordering is kept.
    internal sealed class PracticeInputUiState
    {
        readonly byte[] ships,fleets,timed,unit,background;
        byte[] orders;
        readonly string[] commands,names;
        readonly byte fleetNumber;
        readonly PracticeUiFont font;
        readonly PracticeCommandPainter painter;
        PracticeInputFrameState inputFrame;
        PracticeCommandLayout layout;
        internal readonly bool Near,Popup;
        internal readonly int Scale;
        internal int NextStep { get; private set; }
        internal bool CanAdvance { get { return NextStep<4; } }
        internal uint CurrentMask { get; private set; }
        internal uint PreviousMask { get { return inputFrame.PreviousMask; } }
        internal int RawDownFlag { get; private set; }
        internal int PixelX { get; private set; }
        internal int PixelY { get; private set; }
        internal byte Latch { get; private set; }
        internal short OpaqueUiWord { get; private set; }
        internal int AudioRequests { get; private set; }
        internal int UiRefreshRequests { get; private set; }
        internal string Calls { get; private set; }
        internal PracticeCommandHit Hit { get; private set; }
        internal PracticeCommandPaint Paint { get; private set; }
        internal PracticeCommandLayout Layout { get { return layout; } }
        internal int PreparedPixelX { get { return new[]{322,324,346}[Scale]; } }
        internal int PreparedPixelY { get { return new[]{243,245,289}[Scale]; } }
        internal const uint Clock=854826,Random=0xbadc0ffe;

        internal static string Hash(byte[] data)
        { using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-",""); }
        static void Require(byte[] b,int bytes,string hash)
        { if(b==null||b.Length!=bytes||Hash(b)!=hash)throw new InvalidDataException("Exact compared original512 input required."); }

        internal PracticeInputUiState(byte[] sourceShips,byte[] sourceFleets,byte[] sourceOrders,byte[] sourceTimed,
            byte[] sourcePrimary,byte[] sourceSecondary,byte[] sourceText,byte[] sourceNames,
            byte[] gameFont,byte[] icons,byte[] radar,byte[] box,bool near,int scale,bool popup)
        {
            Require(sourceShips,402000,"6FD592FA9A524EF1188D997265F473C1C1146723E3CF26CB38F1AD102EF51F04");
            Require(sourceFleets,123000,"DB4EFA660419985E6078B12F3DFC94738881CA82AB86814F2392974238500001");
            Require(sourceOrders,78000,"E77BEF0CB88F786C9A79F30434BC94F104227D4305C353EC75FD31A8DF76B937");
            Require(sourceTimed,21440,"A614596A7DE3213F52051D9D5385A8F04A791B56465465AF1EC3B67E91BFB8A8");
            if(scale<0||scale>2)throw new ArgumentOutOfRangeException("scale");
            Near=near;Scale=scale;Popup=popup;ships=(byte[])sourceShips.Clone();fleets=(byte[])sourceFleets.Clone();orders=(byte[])sourceOrders.Clone();timed=(byte[])sourceTimed.Clone();
            if(near){BitConverter.GetBytes((short)370).CopyTo(fleets,91*492+12);BitConverter.GetBytes((short)380).CopyTo(fleets,91*492+14);}
            unit=new byte[268];Array.Copy(ships,175*268,unit,0,268);fleetNumber=fleets[91*492+484];
            commands=PracticeCommandResources.ReadTextRecords(sourceText,48,96);names=PracticeCommandResources.ReadTextRecords(sourceNames,26,13);
            font=new PracticeUiFont(gameFont);painter=new PracticeCommandPainter(gameFont,radar,box);
            Refresh(PracticeCommandResources.Register(sourcePrimary,icons,radar),sourceSecondary,orders);
            background=new byte[640*480];for(int i=0;i<background.Length;i++)background[i]=unchecked((byte)(i*17+11));
            inputFrame=new PracticeInputFrameState(0);Latch=1;OpaqueUiWord=0x5a5a;Calls="";Hit=new PracticeCommandHit(394,387,-1);
            Paint=painter.Paint(layout,commands,names,fleetNumber,unit,new byte[42],PracticeCommandBounds.Profile(0),Popup,false,-1,background);
        }
        void Refresh(byte[] primary,byte[] secondary,byte[] callbackOrders)
        {
            byte[] order=new byte[52];Array.Copy(callbackOrders,175*52,order,0,52);
            var flags=PracticeCommandFlags.Build(primary,secondary,unit,order,0);
            layout=PracticeCommandLayout.Build(flags.Primary,flags.Secondary,commands,names,fleetNumber,font,PracticeCommandBounds.Profile(0));
        }
        internal PracticeInputUiState Advance()
        { return AdvanceAt(PreparedPixelX,PreparedPixelY); }
        internal PracticeInputUiState AdvanceAt(int pixelX,int pixelY)
        {
            if(!CanAdvance)throw new InvalidOperationException("Four compared input polls are complete. Reset to inspect again.");
            int[,] xs={{322,323},{324,325},{346,369}},ys={{243,243},{245,244},{289,289}};
            bool target=(pixelX==xs[Scale,0]&&pixelY==ys[Scale,0])||(pixelX==xs[Scale,1]&&pixelY==ys[Scale,1]);
            if(!target&&!(NextStep>=2&&pixelX==488&&pixelY==404))
                throw new NotSupportedException("Only compared target pixels and held/release GUI route.");
            var n=(PracticeInputUiState)MemberwiseClone();int step=NextStep;n.NextStep=step+1;
            n.PixelX=pixelX;n.PixelY=pixelY;n.AudioRequests=0;n.UiRefreshRequests=0;
            // Source mouse messages: MOVE preserves the current mask; DOWN
            // sets its low bit and raw down flag; UP clears only the low bit.
            if(step==1){n.CurrentMask=CurrentMask|1;n.RawDownFlag=1;}
            else if(step==3)n.CurrentMask=CurrentMask&~1u;
            n.Hit=PracticeCommandHitTest.Resolve(Paint.Primary,n.PixelX,n.PixelY,Popup,Scale);
            if(step<2&&(n.Hit.Code!= -2||n.Hit.WorldX!=394||n.Hit.WorldY!=387))
                throw new NotSupportedException("Only compared F80 local4,7 target-pixel sequence.");
            n.inputFrame=inputFrame.Apply(0,0,n.CurrentMask);n.Calls=n.inputFrame.Calls;
            if(n.Calls=="PH")
            {
                var command=PracticeCachedFireCommand.Apply(ships,fleets,orders,175,80,n.Hit.WorldX,n.Hit.WorldY,0,18);
                if(command.InvalidateRequests!=0||command.SelectedUiRefreshRequests!=1||command.AudioRequests!=1)
                    throw new NotSupportedException("Command left the compared queue-clear callback branch.");
                // Source416250 tail-calls414380 before4162A0 writes the new
                // coordinates. Clearing this already empty queue leaves all
                // its X words at -1. Refresh from that callback state, then
                // commit the queued coordinate. Do not refresh again here.
                n.Refresh(Paint.Primary,layout.Secondary,PracticeFireQueue.Clear(orders,175));
                n.orders=command.CopyOrderPool();n.OpaqueUiWord=0;n.Latch=0;
                n.AudioRequests=command.AudioRequests;n.UiRefreshRequests=command.SelectedUiRefreshRequests;
            }
            else if(n.Calls!=""&&n.Calls!="H"&&n.Calls!="R")
                throw new NotSupportedException("Only compared neutral,press+held,held,release sequence.");
            // Held and release handlers preserve the queued order in this
            // context. Rendering consumes the retained UI, not a new rebuild
            // of flags from the now occupied queue.
            // Hit retains raw world event -2. The painter takes a command
            // index or -1;2882 confirms both negative values draw no hover.
            n.Paint=painter.Paint(n.layout,commands,names,fleetNumber,unit,Paint.Stock,PracticeCommandBounds.Profile(0),Popup,false,n.Hit.Code<0?-1:n.Hit.Code,background);
            return n;
        }
        internal PracticeCommandPaint RenderOnBackground(byte[] pixels)
        { return painter.Paint(layout,commands,names,fleetNumber,unit,Paint.Stock,PracticeCommandBounds.Profile(0),Popup,false,Hit.Code<0?-1:Hit.Code,pixels); }
        internal byte[] Copy(string name)
        {
            switch(name){case "Ships":return(byte[])ships.Clone();case "Fleets":return(byte[])fleets.Clone();case "PrimaryOrders":return(byte[])orders.Clone();case "Timed":return(byte[])timed.Clone();default:throw new NotSupportedException("Choose one of four compared pools.");}
        }
    }
}
