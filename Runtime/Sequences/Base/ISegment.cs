using System;
namespace Common.Coroutines
{
    [Obsolete("Use CoSequence instead")]
    public interface ISegment : ILink
    {
        void OnValidate();
    }
}