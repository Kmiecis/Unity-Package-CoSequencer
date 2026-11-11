using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Rect", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoRectValue : CoConsumerSegment<Rect>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}