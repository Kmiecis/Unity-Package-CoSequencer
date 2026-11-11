using System;
namespace Common.Coroutines
{
    [Obsolete("Use CoSequence instead")]
    public static class SegmentGroup
    {
        public const int Core = 1000;
        public const int UI = 2000;
        public const int Value = 3000;
        public const int Utility = 4000;
        public const int Custom = 10000;
    }
}