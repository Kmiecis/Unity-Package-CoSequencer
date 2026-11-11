using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Quaternion", SegmentPath.Value, CoSegmentGroup.Value)]
    public class CoQuaternionValue : CoConsumerSegment<Quaternion>
    {
        public override IEnumerator Build()
            => Yield.Value(_start, _target, GetTimer()).Into(_consumer);
    }
}