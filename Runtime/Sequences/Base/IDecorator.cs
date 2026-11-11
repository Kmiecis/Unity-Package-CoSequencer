using System;
using System.Collections;

namespace Common.Coroutines
{
    [Obsolete("Use CoSequence instead")]
    public interface IDecorator : ISegment
    {
        IEnumerator Build(ILink previous);
    }
}