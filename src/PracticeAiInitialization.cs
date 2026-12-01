using System;using System.IO;
namespace FleetLab
{
    public sealed class PracticeAiInitializationResult
    {
        readonly byte[] records,tables,rows;readonly int[] weights;
        public const int ContextCount=250,ContextBytes=312,TableRows=64;
        public int AllocationCount{get{return 16250;}}public int RequestedBytes{get{return 1088000;}}
        public int DiagnosticArenaBytes{get{return 1608000;}}
        internal PracticeAiInitializationResult(byte[] r,byte[] t,byte[] p,int[] w){records=r;tables=t;rows=p;weights=w;}
        public byte[] CopyRuntime(){return(byte[])records.Clone();}public byte[] CopyTables(){return(byte[])tables.Clone();}public byte[] CopyRows(){return(byte[])rows.Clone();}public int[] CopyWeights(){return(int[])weights.Clone();}
        internal PracticeAiInitializationResult WithComparedRouteGrid(PracticeAiRouteGrid grid)
        {
            if(grid==null||grid.TaskSlot!=16)throw new InvalidDataException("Only actor16 route rows were compared in the initialized composition.");
            byte[] cells=grid.CopyCells();int start=16*4096;bool changed=false;
            for(int n=0;n<4096;n++)if(rows[start+n]!=cells[n]){changed=true;break;}
            if(!changed)return this;var copy=(byte[])rows.Clone();cells.CopyTo(copy,start);
            return new PracticeAiInitializationResult(records,tables,copy,weights);
        }
        internal PracticeAiInitializationResult WithPairedArrivalGrids(PracticeAiRouteGrid first, PracticeAiRouteGrid second)
        {
            if (first == null || second == null || first.TaskSlot != 16 || second.TaskSlot != 17)
                throw new InvalidDataException("Paired arrival requires exactly initialized grids16/17.");
            var a = first.CopyCells(); var b = second.CopyCells(); bool changed = false;
            for (int n = 0; n < 4096; n++)
                if (rows[16 * 4096 + n] != a[n] || rows[17 * 4096 + n] != b[n]) { changed = true; break; }
            if (!changed) return this;
            var copy = (byte[])rows.Clone(); a.CopyTo(copy, 16 * 4096); b.CopyTo(copy, 17 * 4096);
            return new PracticeAiInitializationResult(records,tables,copy,weights);
        }
        internal void WriteHeap(BinaryWriter w){w.Write(tables.Length);w.Write(tables);w.Write(rows.Length);w.Write(rows);}
    }
    // RIP B9A8...6A569:whole41B5C0. Original51 lifecycle contexts and the
    // composed1210/1211R2 corpus. 0x70000000 references describe the supplied
    // guarded comparison arena,never host pointers or a recovered CRT heap.
    public static class PracticeAiInitialization
    {
        public static PracticeAiInitializationResult Apply(byte[] before,int difficulty,int[] initialWeights,byte diagnosticFill)
        {
            if(before==null||before.Length!=78000)throw new InvalidDataException("Expected250 complete312-byte AI records.");
            if(difficulty<0||difficulty>3)throw new ArgumentOutOfRangeException("difficulty");if(initialWeights==null||initialWeights.Length!=3)throw new InvalidDataException("Three source weights required.");if(diagnosticFill!=0xcd&&diagnosticFill!=0x73)throw new NotSupportedException("Compared diagnostic row fills are CD and73.");
            var r=(byte[])before.Clone();var tables=new byte[64000];var rows=new byte[1024000];var weights=new int[3];for(int n=0;n<3;n++){if(initialWeights[n]<-1000000||initialWeights[n]>1000000)throw new ArgumentOutOfRangeException("initialWeights");weights[n]=initialWeights[n]/(1<<difficulty);}for(int n=0;n<rows.Length;n++)rows[n]=diagnosticFill;
            for(int fleet=0;fleet<250;fleet++)
            {
                int at=fleet*312;for(int slot=0;slot<10;slot++){int p=at+slot*20;Put(r,p,0);Put(r,p+4,0);Put(r,p+8,-1);Put(r,p+12,-1);Put(r,p+16,0);}
                Put(r,at+200,0);Put(r,at+204,0x4b47a0+fleet*492);Put(r,at+208,unchecked((int)(0x70000000u+(uint)(fleet*6432+16))));
                for(int n=0;n<6;n++){Put(r,at+212+n*4,0);Put(r,at+236+n*4,0);}for(int p=296;p<=304;p+=4)Put(r,at+p,0);Put(r,at+308,-1);
                // The intervening36bytes at260..295 retain the supplied input.
                for(int row=0;row<64;row++)Put(tables,(fleet*64+row)*4,unchecked((int)(0x70000000u+(uint)(fleet*6432+304+row*96))));
            }
            return new PracticeAiInitializationResult(r,tables,rows,weights);
        }
        static void Put(byte[] b,int p,int value){BitConverter.GetBytes(value).CopyTo(b,p);}
    }
}

