using System;
using System.Collections;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Int", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoIntValue : CoConsumerSegment<int>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}