using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Vector4", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoVector4Value : CoConsumerSegment<Vector4>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}