using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Vector3Int", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoVector3IntValue : CoConsumerSegment<Vector3Int>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}