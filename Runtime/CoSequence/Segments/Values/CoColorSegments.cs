using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Color", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoColorValue : CoConsumerSegment<Color>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}