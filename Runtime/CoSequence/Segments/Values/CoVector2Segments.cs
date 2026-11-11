using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Vector2", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoVector2Value : CoConsumerSegment<Vector2>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}