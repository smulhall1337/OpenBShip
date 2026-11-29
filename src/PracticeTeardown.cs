using System;using System.IO;
namespace FleetLab
{
    // RIP B9A8...6A569:402DFD..402E44 allocation fragment and whole
    // 41B6B0/4030B0 cleanup, native1238/independent1239R2/fresh1241.
    // Normalized references describe an explicit diagnostic arena.
    public sealed class PracticeTeardown
    {
        readonly PracticeAiInitializationResult ai;
        public const int MapColumnCount=65,MapColumnBytes=25728;
        public int Mode{get;private set;}public byte DiagnosticFill{get;private set;}
        public int SourceControlWord{get;private set;}public bool IsReleased{get;private set;}
        public bool MapCleanupApplied{get{return IsReleased&&Mode!=0&&Mode!=20;}}
        public int AiAllocations{get{return 16250;}}public int AiFrees{get{return IsReleased?16250:0;}}
        public int AiLive{get{return AiAllocations-AiFrees;}}
        public int MapAllocations{get{return 66;}}public int MapFrees{get{return MapCleanupApplied?65:0;}}
        public int MapLive{get{return MapAllocations-MapFrees;}}
        public int CompactionRequests{get{return MapCleanupApplied?1:0;}}
        public uint NormalizedMapPointer{get{return MapCleanupApplied?0u:0x71000010u;}}
        PracticeTeardown(int mode,byte fill,int cw,bool released,PracticeAiInitializationResult ai)
        {Mode=mode;DiagnosticFill=fill;SourceControlWord=cw;IsReleased=released;this.ai=ai;}
        public static PracticeTeardown Create(int mode,byte fill,int sourceControlWord)
        {
            if(mode!=0&&mode!=20&&mode!=5&&mode!=-1)throw new NotSupportedException("Compared modes are 0,20,5 and -1.");
            if(sourceControlWord!=0x27f&&sourceControlWord!=0x37f)throw new NotSupportedException("Compared x87 control words are 027F and 037F.");
            var records=new byte[78000];for(int n=0;n<records.Length;n++)records[n]=0x6d;
            return new PracticeTeardown(mode,fill,sourceControlWord,false,PracticeAiInitialization.Apply(records,0,new[]{32000,10000,40000},fill));
        }
        public PracticeTeardown Release()
        {if(IsReleased)throw new InvalidOperationException("The copied source cleanup has already run. Reset before another visit.");return new PracticeTeardown(Mode,DiagnosticFill,SourceControlWord,true,ai);}
        public bool IsMapColumnReleased(int column)
        {if(column<0||column>=MapColumnCount)throw new ArgumentOutOfRangeException("column");return MapCleanupApplied&&column<64;}
        public uint NormalizedColumnPointer(int column)
        {if(column<0||column>=MapColumnCount)throw new ArgumentOutOfRangeException("column");return 0x71000000u+(uint)(308+column*(MapColumnBytes+32));}
        // Free-order lease IDs:1..64 are columns0..63;0 is the table.
        public int[] CopyMapFreeOrder(){var r=new int[MapFrees];for(int n=0;n<r.Length;n++)r[n]=n<64?n+1:0;return r;}
        public byte[] CopyRuntime(){return ai.CopyRuntime();}
        public byte[] CopyMapTable(){var r=new byte[260];for(int n=0;n<MapColumnCount;n++)BitConverter.GetBytes(NormalizedColumnPointer(n)).CopyTo(r,n*4);return r;}
        public byte[] CopyMapRows(){return new byte[MapColumnCount*MapColumnBytes];}
        internal void WritePacket(BinaryWriter w)
        {
            foreach(int n in new[]{AiAllocations,AiFrees,AiLive,1088000,1608000,MapAllocations,MapFrees,MapLive,CompactionRequests})w.Write(n);
            w.Write(NormalizedMapPointer);foreach(int n in ai.CopyWeights())w.Write(n);
            w.Write(ai.CopyRuntime());w.Write(ai.CopyTables());w.Write(ai.CopyRows());w.Write(CopyMapTable());w.Write(CopyMapRows());
            int[] order=CopyMapFreeOrder();w.Write(order.Length);foreach(int n in order)w.Write(n);
        }
    }
}
