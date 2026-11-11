using System.Collections.Generic;

namespace Common.Coroutines
{
    public interface ICoEaserProperty : ICoSegmentProperty
    {
        IEnumerator<float> Ease(IEnumerator<float> timer);
    }
}