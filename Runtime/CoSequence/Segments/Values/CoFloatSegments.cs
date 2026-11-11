using System;
using System.Collections;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Float", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoFloatValue : CoConsumerSegment<float>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}