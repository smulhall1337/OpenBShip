namespace FleetLab
{
    // RIP B9A8...6A569, source410D40..410D5A. This is only the original
    // frame prefix, not a complete frame or a real-time pacing mechanism.
    internal sealed class PracticePresentationPrefix
    {
        internal readonly uint Counter,SpriteCount;
        internal readonly short Pause;
        internal PracticePresentationPrefix(uint counter,short pause,uint spriteCount)
        { Counter=counter;Pause=pause;SpriteCount=spriteCount; }
        internal PracticePresentationPrefix Advance()
        { return new PracticePresentationPrefix(Pause==0?unchecked(Counter+1u):Counter,Pause,0); }
    }
}
