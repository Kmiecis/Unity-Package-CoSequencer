using System;
using System.Collections;

namespace Common.Coroutines
{
    [Obsolete("Use CoSequence instead")]
    public interface ILink
    {
        IEnumerator Build();
    }
}