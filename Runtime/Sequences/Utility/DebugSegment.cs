using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines.Segments
{
    [Serializable]
    [Obsolete("Use CoSequence instead")]
    public abstract class DebugSegment : Segment
    {
        public string message;
    }

    [SegmentMenu("Log", SegmentPath.Debug, SegmentGroup.Utility)]
    [Obsolete("Use CoSequence instead")]
    public class DebugLogSegment : DebugSegment
    {
        public override IEnumerator Build()
        {
            Debug.Log(message);
            yield return null;
        }
    }

    [SegmentMenu("Warning", SegmentPath.Debug, SegmentGroup.Utility)]
    [Obsolete("Use CoSequence instead")]
    public class DebugWarningSegment : DebugSegment
    {
        public override IEnumerator Build()
        {
            Debug.LogWarning(message);
            yield return null;
        }
    }

    [SegmentMenu("Error", SegmentPath.Debug, SegmentGroup.Utility)]
    [Obsolete("Use CoSequence instead")]
    public class DebugErrorSegment : DebugSegment
    {
        public override IEnumerator Build()
        {
            Debug.LogError(message);
            yield return null;
        }
    }
}