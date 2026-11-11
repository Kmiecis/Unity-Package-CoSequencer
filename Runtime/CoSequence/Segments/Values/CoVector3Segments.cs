using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Vector3", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoVector3Value : CoConsumerSegment<Vector3>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}