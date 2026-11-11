using System.Collections.Generic;

namespace Common.Coroutines
{
    public interface ICoTimerProperty : ICoSegmentProperty
    {
        IEnumerator<float> GetTimer();
    }
}