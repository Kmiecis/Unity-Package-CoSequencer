using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Vector2Int", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoVector2IntValue : CoConsumerSegment<Vector2Int>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}