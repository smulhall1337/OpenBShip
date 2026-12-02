using System;using System.IO;using System.Collections.Generic;
namespace FleetLab {
 // Reconstruction,not original source. RIP B9A8...6A569 whole42B5A0 and
 // zero-kind/cleared-roster42CE70 continuation:original1612/independent1613.
 // Flags16,FleetFlags and Unknown10 are location/shape labels,not meanings.
 // Preserve opaque bytes:reset does NOT clear entire records or owner/XY/HP.
 internal sealed class PracticeWorldResetState {
  static readonly string[] RegionNames={"Flags16","FleetFlags","PrimaryOrders","SecondaryOrders","Fleets","Terrain","Unknown10","Ships","Timed","SecondaryObjects","Effects"};
  static readonly int[] Sizes={368,250,78000,78000,123000,246000,1480,402000,21440,61500,800};readonly Dictionary<string,byte[]> regions;
  internal PracticeWorldResetState(IDictionary<string,byte[]> input){if(input==null)throw new ArgumentNullException("input");if(input.Count!=RegionNames.Length)throw new InvalidDataException("World reset requires exactly the11 recovered pool regions.");regions=new Dictionary<string,byte[]>(StringComparer.Ordinal);for(int n=0;n<RegionNames.Length;n++){byte[] bytes;if(!input.TryGetValue(RegionNames[n],out bytes)||bytes==null||bytes.Length!=Sizes[n])throw new InvalidDataException("World reset region extent: "+RegionNames[n]);regions.Add(RegionNames[n],(byte[])bytes.Clone());}}
  internal byte[] CopyRegion(string name){byte[] b;if(name==null||!regions.TryGetValue(name,out b))throw new ArgumentException("Unknown reset region.","name");return(byte[])b.Clone();}
  static void Word(byte[] b,int at,int value){BitConverter.GetBytes(unchecked((short)value)).CopyTo(b,at);}static void Dword(byte[] b,int at,uint value){BitConverter.GetBytes(value).CopyTo(b,at);}
  internal PracticeWorldResetState Apply(uint gameMilliseconds){var next=new PracticeWorldResetState(regions);var r=next.regions;
   for(int n=0;n<16;n++)r["Flags16"][n*23]=0;Array.Clear(r["FleetFlags"],0,250);
   foreach(string name in new[]{"PrimaryOrders","SecondaryOrders"}){var b=r[name];for(int row=0;row<1500;row++){Dword(b,row*52+4,gameMilliseconds);for(int slot=0;slot<10;slot++)Word(b,row*52+8+slot*2,-1);}}
   var fleets=r["Fleets"];for(int row=0;row<250;row++){int at=row*492;Dword(fleets,at,0);Word(fleets,at+4,row);Word(fleets,at+8,0);Array.Clear(fleets,at+16,24);for(int slot=0;slot<5;slot++)Word(fleets,at+40+slot*2,-1);fleets[at+62]=0;Array.Clear(fleets,at+64,400);foreach(int field in new[]{467,468,480,481,483,485,486,490})fleets[at+field]=0;Array.Clear(fleets,at+472,8);fleets[at+482]=255;}
   foreach(string name in new[]{"Terrain","SecondaryObjects"}){var b=r[name];for(int row=0;row<b.Length/492;row++){Dword(b,row*492,0);Word(b,row*492+4,row);}}
   var unknown=r["Unknown10"];for(int row=0;row<10;row++){Dword(unknown,row*148,0);Dword(unknown,row*148+4,(uint)row);}
   var ships=r["Ships"];for(int row=0;row<1500;row++){int at=row*268;Dword(ships,at,0);Word(ships,at+4,row);Array.Clear(ships,at+56,16);ships[at+88]=ships[at+89]=0;}
   var timed=r["Timed"];for(int row=0;row<80;row++){Dword(timed,row*268,0);Word(timed,row*268+4,row);}
   var effects=r["Effects"];for(int row=0;row<40;row++)Word(effects,row*20,-1);return next;
  }
 }
}
