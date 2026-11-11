using System;
using System.Collections;

namespace Common.Coroutines.Segments
{
    [Serializable]
    [SegmentMenu("Behaviour", SegmentPath.Utility, SegmentGroup.Utility)]
    [Obsolete("Use CoSequence instead")]
    public class BehaviourSegment : Segment
    {
        public SegmentBehaviour behaviour;

        public override IEnumerator Build()
            => behaviour.Build();
    }
}