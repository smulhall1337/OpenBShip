using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FleetLab
{
    internal sealed class PracticeCommandPaint
    {
        internal readonly byte[] Primary, Stock, Immediate, Sprites, Pixels;
        internal readonly byte[] SpriteQueue, TextQueue;
        internal readonly int SpriteCount, CursorX, CursorY;
        internal PracticeCommandPaint(byte[] primary, byte[] stock, byte[] immediate,
            byte[] sprites, byte[] pixels, byte[] spriteQueue, byte[] textQueue,
            int count, int cursorX, int cursorY)
        {
            Primary=primary; Stock=stock; Immediate=immediate; Sprites=sprites;
            Pixels=pixels; SpriteQueue=spriteQueue; TextQueue=textQueue;
            SpriteCount=count; CursorX=cursorX; CursorY=cursorY;
        }
    }

    // RIP B9A8...6A569:40AE80 command painter and software queues/flushes.
    // Bounded to the compared mode-6 selection and four explicit raw bounds.
    // Pixel indices are reconstructed; choosing a display palette is separate.
    internal sealed class PracticeCommandPainter
    {
        readonly List<IndexedImage> font, radar, box;
        readonly PracticeUiFont metrics;
        struct Sprite { internal int X,Y,Frame,Bank; }
        struct Text { internal int X,Y,Style; internal string Value; }

        internal PracticeCommandPainter(byte[] gameFont, byte[] newRadar, byte[] menuBox)
        {
            metrics=new PracticeUiFont(gameFont);
            font=Assets.Sph(gameFont,new Color[256]);
            radar=Assets.Sph(newRadar,new Color[256]);
            box=Assets.Sph(menuBox,new Color[256]);
            if(radar.Count<27 || box.Count<6)
                throw new InvalidDataException("Compared command sprite banks required.");
        }

        static int Word(byte[] b,int at) { return BitConverter.ToInt16(b,at); }
        static void Put(byte[] b,int at,int value)
        { BitConverter.GetBytes(checked((short)value)).CopyTo(b,at); }

        // Source420B50/420BA0 address a linear surface, without clipping.
        // Retain in-buffer row wrapping in the narrow diagnostic profile.
        // Reject any out-of-buffer address rather than corrupt managed memory.
        static void Horizontal(byte[] p,int stride,int x,int y,int length,byte color)
        {
            long at=(long)y*stride+x;
            if(length<0 || at<0 || at>p.Length || length>p.Length-at)
                throw new NotSupportedException("Source horizontal line leaves owned surface.");
            for(int k=0;k<length;k++) p[(int)at+k]=color;
        }
        static void Vertical(byte[] p,int stride,int x,int y,int length,byte color)
        {
            if(length<0) throw new NotSupportedException("Negative source line length.");
            for(int k=0;k<length;k++)
            {
                long at=(long)(y+k)*stride+x;
                if(at<0 || at>=p.Length)
                    throw new NotSupportedException("Source vertical line leaves owned surface.");
                p[(int)at]=color;
            }
        }
        static void Fill(byte[] p,int stride,int height,int x,int y,int width,int rows,byte color)
        {
            if(width<0) { x+=width; width=-width; }
            if(rows<0) { y+=rows; rows=-rows; }
            if(x<0) { width+=x; x=0; }
            if(y<0) { rows+=y; y=0; }
            if(x+width>=stride) width=stride-x;
            if(y+rows>=height) rows=height-y;
            if(rows<=0) return;
            if(width<0) throw new NotSupportedException("Uncompared clipped rectangle.");
            for(int yy=y;yy<y+rows;yy++) Horizontal(p,stride,x,yy,width,color);
        }
        static void Blit(byte[] p,int width,int height,IndexedImage frame,int x,int y)
        {
            if(frame==null) throw new InvalidDataException("Null source drawing frame.");
            // First two SPH header words are preserved by Assets.Sph. The
            // observed source blitter does not apply them as pivot offsets.
            for(int sy=Math.Max(0,-y);sy<Math.Min(frame.Height,height-y);sy++)
                for(int sx=Math.Max(0,-x);sx<Math.Min(frame.Width,width-x);sx++)
                {
                    int at=sy*frame.Width+sx;
                    if(frame.Visible[at] && frame.Pixels[at]!=0)
                        p[(y+sy)*width+x+sx]=frame.Pixels[at];
                }
        }
        static void AddSprite(List<Sprite> list,int x,int y,int frame,int bank)
        { list.Add(new Sprite { X=x,Y=y,Frame=frame,Bank=bank }); }
        static void AddText(List<Text> list,int x,int y,int style,string value)
        { list.Add(new Text { X=x,Y=y,Style=style,Value=value }); }

        static void Panel(byte[] p,int stride,int surfaceHeight,int x,int y,int width,int height)
        {
            Fill(p,stride,surfaceHeight,x,y,width+10,height,0);
            Horizontal(p,stride,x,y-4,width,134);
            Horizontal(p,stride,x,y-3,width,160);
            Horizontal(p,stride,x,y-2,width,187);
            Horizontal(p,stride,x,y-1,width,179);
            Fill(p,stride,surfaceHeight,x,y,width,12,187);
            Horizontal(p,stride,x,y+12,width,160);
            Fill(p,stride,surfaceHeight,x,y+13,width,3,134);
            Fill(p,stride,surfaceHeight,x,y+height,width,4,134);
            Horizontal(p,stride,x,y+height+4,width,160);
            Horizontal(p,stride,x,y+height+5,width,187);
            Horizontal(p,stride,x,y+height+6,width,179);
            Horizontal(p,stride,x,y+height+7,width,187);
            Horizontal(p,stride,x,y+height+8,width,187);
            Horizontal(p,stride,x,y+height+9,width,160);
            Horizontal(p,stride,x,y+height+10,width,134);
            byte[] shades={134,160,187,179,187,187,160,134};
            for(int k=0;k<8;k++)
            {
                Vertical(p,stride,x-8+k,y+16,height-16,shades[k]);
                Vertical(p,stride,x+width+10+k,y+16,height-16,shades[k]);
            }
        }

        internal PracticeCommandPaint Paint(PracticeCommandLayout layout,string[] commands,
            string[] unitNames,byte fleetNumber,byte[] unit,byte[] stockCache,
            PracticeCommandBounds bounds,bool popupVisible,bool gate,int hover,byte[] background)
        { return PaintCore(layout,commands,unitNames,fleetNumber,unit,stockCache,bounds,popupVisible,gate,hover,background,false,0,false,false,0,0); }

        internal PracticeCommandPaint PaintQueued(PracticeCommandLayout layout,string[] commands,
            string[] unitNames,byte fleetNumber,byte[] unit,byte[] stockCache,
            PracticeCommandBounds bounds,bool popupVisible,bool gate,int hover,byte[] background,uint presentationCounter)
        {
            if(layout==null||unit==null||unit.Length!=268)
                throw new ArgumentException("Compared queued layout/unit required.");
            if(gate||bounds==null||bounds.Width!=640||bounds.Height!=480||
                layout.X!=420||layout.Y!=333||BitConverter.ToInt32(unit,84)!=18||
                BitConverter.ToInt16(unit,232)!=30)
                throw new NotSupportedException("Only compared queued mode6 baseline bounds and selection.");
            int blinking=0;
            for(int i=0;i<96;i++)if((layout.Primary[i*16+4]&4)!=0)
            {
                int flags=layout.Primary[i*16+4];
                if(!(i==39&&flags==0xc5||i==42&&flags==0x87))
                    throw new NotSupportedException("Uncompared blinking command flags.");
                blinking++;
            }
            if(blinking!=1)throw new NotSupportedException("One compared pending row required.");
            // Source40B6F6 tests bit2 of4B4220. This method reads the
            // supplied counter; it neither increments it nor supplies timing.
            return PaintCore(layout,commands,unitNames,fleetNumber,unit,stockCache,bounds,popupVisible,gate,hover,background,true,presentationCounter,false,false,0,0);
        }

        // Captures3018/3025: placed weapon or fleet-order panel after a
        // roster press. This entry does not widen ordinary/queued domains.
        internal PracticeCommandPaint PaintRosterPanel(PracticeCommandLayout layout,string[] commands,
            string[] names,byte fleetNumber,byte[] unit,byte[] stock,PracticeCommandBounds bounds,byte[] background)
        { return PaintCore(layout,commands,names,fleetNumber,unit,stock,bounds,true,false,-4,background,false,0,true,false,0,0); }

        internal PracticeCommandPaint PaintFleetUnitControls(PracticeCommandLayout layout,string[] commands,string[] names,byte number,byte[] unit,byte[] stock,PracticeCommandBounds bounds,int hover,byte[] background)
        {return PaintCore(layout,commands,names,number,unit,stock,bounds,true,false,hover,background,false,0,true,true,0,0);}

        internal PracticeCommandPaint PaintClosedFleet(PracticeCommandLayout layout,string[] commands,string[] names,byte number,byte[] unit,byte[] stock,PracticeCommandBounds bounds,int hover,byte[] background,int cursorX,int cursorY)
        {
            if(cursorX<0||cursorX>640||cursorY<0||cursorY>480)throw new NotSupportedException("Only inherited compared on-surface fontcursor.");
            return PaintCore(layout,commands,names,number,unit,stock,bounds,false,false,hover,background,false,0,true,false,cursorX,cursorY);
        }

        PracticeCommandPaint PaintCore(PracticeCommandLayout layout,string[] commands,
            string[] unitNames,byte fleetNumber,byte[] unit,byte[] stockCache,
            PracticeCommandBounds bounds,bool popupVisible,bool gate,int hover,byte[] background,bool queuedBlink,uint presentationCounter,bool rosterPanel,bool unitControls,int initialCursorX,int initialCursorY)
        {
            if(layout==null || commands==null || commands.Length!=96 || unitNames==null ||
                unitNames.Length!=13 || unit==null || unit.Length!=268 || stockCache==null ||
                stockCache.Length!=42 || bounds==null || background==null ||
                background.Length!=bounds.Width*bounds.Height || hover< (rosterPanel?-4:-1) || hover>=96)
                throw new ArgumentException("Exact compared command paint inputs required.");
            if(unitControls)
            {
                bool first=Word(unit,4)==175&&Word(unit,12)==91&&BitConverter.ToInt32(unit,0)==1&&Word(unit,14)==5;
                bool second=Word(unit,4)==179&&Word(unit,12)==92&&BitConverter.ToInt32(unit,0)==4&&Word(unit,14)==2;
                if(!(first||second)||bounds.Height!=480||(bounds.Width!=420&&bounds.Width!=640)||layout.Secondary[5*40]!=1||layout.Secondary[18*40]!=1||layout.Secondary[0]!=0)
                    throw new NotSupportedException("Only compared selected unit-control panels.");
            }
            else if(rosterPanel)
            {
                bool first=Word(unit,4)==175&&Word(unit,12)==91&&
                    (layout.Width==136&&layout.Height==82||layout.Width==145&&layout.Height==212);
                bool second=Word(unit,4)==179&&Word(unit,12)==92&&
                    (layout.Width==123&&layout.Height==60||layout.Width==145&&layout.Height==212);
                if(!(first||second)||bounds.Height!=480||(bounds.Width!=420&&bounds.Width!=640))
                    throw new NotSupportedException("Only compared roster-selected weapon/fleet panels.");
            }
            else if(layout.Width!=136 || layout.Height!=136 || Word(unit,4)!=175 || Word(unit,12)!=91)
                throw new NotSupportedException("Only compared U175/F91 command panel.");
            int width=bounds.Width,height=bounds.Height,x=layout.X,y=layout.Y;
            byte[] p=(byte[])layout.Primary.Clone(),stock=(byte[])stockCache.Clone();
            byte[] pixels=(byte[])background.Clone();
            var sprites=new List<Sprite>(); var texts=new List<Text>();
            bool visible=popupVisible && !gate;
            if(visible)
            {
                Put(p,83*16+6,x+layout.Width); Put(p,83*16+8,y);
                Put(p,83*16+10,10); p[83*16+12]=10;
                Array.Copy(unit,224,stock,0,42);
                AddSprite(sprites,x-8,y-4,0,36);
                AddSprite(sprites,x+layout.Width,y-4,1,36);
                AddSprite(sprites,x-8,y+layout.Height,2,36);
                AddSprite(sprites,x+layout.Width,y+layout.Height,3,36);
                Panel(pixels,width,height,x,y,layout.Width,layout.Height);
            }
            int label=0,cursorX=initialCursorX,cursorY=initialCursorY;
            for(int i=0;i<96;i++)
            {
                if(visible) while(label<22 && Word(layout.Secondary,label*40+8)==i)
                {
                    if(layout.Secondary[label*40]!=0)
                    {
                        string template=PracticeCommandResources.ReadText(layout.Secondary,label*40+10,30);
                        string value; int style;
                        cursorX=Word(layout.Secondary,label*40+2);
                        cursorY=Word(layout.Secondary,label*40+4);
                        if(label==5 && template=="FLEET %d, %s")
                        { value="FLEET "+fleetNumber+", "+unitNames[unitControls?BitConverter.ToInt32(unit,0):1]; style=5; }
                        else if(rosterPanel && label==0 && template=="FLEET %d:")
                        { value="FLEET "+fleetNumber+":";style=5; }
                        else if((label==10 || label==18 || rosterPanel&&(label==7||label==16||label==17||label==20)) && template.IndexOf('%')<0)
                        { value=template; style=0; cursorY+=5; }
                        else throw new NotSupportedException("Uncompared active caption branch.");
                        AddText(texts,cursorX,cursorY,style,value);
                    }
                    label++;
                }
                int flags=p[i*16+4];
                if((flags&1)==0 || (!visible && (flags&8)==0) || i==82 || i==83) continue;
                if((flags&32)!=0)
                    throw new NotSupportedException("Percent drawing not compared.");
                if((flags&4)!=0)
                {
                    if(!queuedBlink)throw new NotSupportedException("Blink drawing requires the compared queued entry.");
                    if((presentationCounter&4)==0)continue;
                }
                int cx=Word(p,i*16+6),cy=Word(p,i*16+8),cw=Word(p,i*16+10);
                if(i>=73 && i<=84) AddSprite(sprites,cx,cy,Word(p,i*16+14),23);
                else
                {
                    cursorX=cx+16; cursorY=cy;
                    AddText(texts,cursorX,cursorY,5,commands[i]);
                    if((flags&128)!=0)
                    {
                        if(i<38 || i>58) throw new NotSupportedException("Stock cache index outside compared span.");
                        int value=Word(stock,(i-38)*2);
                        if(value<0 || value>999) throw new NotSupportedException("Only three-column nonnegative stock compared.");
                        string digits=value.ToString(CultureInfo.InvariantCulture).PadLeft(3);
                        int start=x+layout.Width-metrics.Measure("000",5),advance=metrics.Measure("0",5);
                        // Source40BC20 queues each character separately. A space
                        // has a different proportional advance from this column.
                        for(int k=0;k<3;k++) AddText(texts,start+k*advance,cy,5,digits[k].ToString());
                    }
                    if((flags&2)!=0) AddSprite(sprites,cx+3,cy+2,5,36);
                    if((flags&64)!=0) AddSprite(sprites,cx+3,cy+2,4,36);
                }
                if((flags&16)!=0) Fill(pixels,width,height,cx,cy,cw+10,11,12);
            }
            if(visible && hover>=0 && (p[hover*16+4]&16)==0 && !(hover>=73 && hover<=84))
                Fill(pixels,width,height,Word(p,hover*16+6),Word(p,hover*16+8),Word(p,hover*16+10)+10,11,244);
            byte[] immediate=(byte[])pixels.Clone(),spriteQueue,textQueue;
            using(var stream=new MemoryStream()) using(var writer=new BinaryWriter(stream))
            {
                foreach(Sprite sprite in sprites)
                {
                    writer.Write(0); writer.Write(sprite.X); writer.Write(sprite.Y);
                    writer.Write(sprite.Frame); writer.Write(sprite.Bank); writer.Write(0); writer.Write(100);
                    var bank=sprite.Bank==23?radar:box;
                    if(sprite.Frame<0 || sprite.Frame>=bank.Count) throw new InvalidDataException("Sprite outside bank.");
                    Blit(pixels,width,height,bank[sprite.Frame],sprite.X,sprite.Y);
                }
                spriteQueue=stream.ToArray();
            }
            byte[] spritePixels=(byte[])pixels.Clone();
            using(var stream=new MemoryStream()) using(var writer=new BinaryWriter(stream))
            {
                foreach(Text text in texts)
                {
                    writer.Write(checked((short)text.X)); writer.Write(checked((short)text.Y));
                    writer.Write(checked((short)text.Style)); writer.Write(Encoding.ASCII.GetBytes(text.Value)); writer.Write((byte)0);
                    metrics.Measure(text.Value,text.Style); int tx=text.X;
                    foreach(char c in text.Value)
                    {
                        if(c==' ') tx+=font[text.Style*94+36].Width;
                        else
                        {
                            IndexedImage glyph=font[text.Style*94+c-33];
                            Blit(pixels,width,height,glyph,tx,text.Y);
                            tx+=glyph.Width+(text.Style==1?1:text.Style==4?3:0);
                        }
                    }
                }
                textQueue=stream.ToArray();
            }
            if(sprites.Count>270 || textQueue.Length>1004)
                throw new NotSupportedException("Source queue capacity exceeded.");
            return new PracticeCommandPaint(p,stock,immediate,spritePixels,pixels,
                spriteQueue,textQueue,sprites.Count,cursorX,cursorY);
        }
    }
}
