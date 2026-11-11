using System.Collections;

namespace Common.Coroutines
{
    public interface ICoSegment
    {
        IEnumerator Build();

        void OnValidate();
    }
}
