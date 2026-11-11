using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Reference", SegmentPath.Utility, CoSegmentGroup.Utility)]
    public sealed class CoReference : CoSegment
    {
        [SerializeField] private CoSequenceBase _sequence;

        public override IEnumerator Build()
            => _sequence.Build();
    }

    [Serializable, NamedReference("Event", SegmentPath.Utility, CoSegmentGroup.Utility)]
    public sealed class CoEvent : CoSegment
    {
        [SerializeField] private UnityEvent _action = new UnityEvent();

        public UnityEvent Action
        {
            get => _action;
        }

        public override IEnumerator Build()
            => Yield.Invoke(_action);
    }

    #region Wait
    [Serializable, NamedReference("Time", SegmentPath.Wait, CoSegmentGroup.Utility)]
    public sealed class CoWaitTime : CoSegment
    {
        [SerializeField] private float _duration = 1.0f;

        public float Duration
        {
            get => _duration;
            set => _duration = value;
        }

        public override IEnumerator Build()
            => Yield.Time(_duration);
    }

    [Serializable, NamedReference("Realtime", SegmentPath.Wait, CoSegmentGroup.Utility)]
    public sealed class CoWaitRealtime : CoSegment
    {
        [SerializeField] private float _duration = 1.0f;

        public float Duration
        {
            get => _duration;
            set => _duration = value;
        }

        public override IEnumerator Build()
            => Yield.Realtime(_duration);
    }

    [Serializable, NamedReference("Frames", SegmentPath.Wait, CoSegmentGroup.Utility)]
    public sealed class CoWaitFrames : CoSegment
    {
        [SerializeField] private int _frames = 1;

        public int Frames
        {
            get => _frames;
            set => _frames = value;
        }

        public override IEnumerator Build()
            => Yield.Frames(_frames);
    }
    #endregion

    #region Debug
    [Serializable]
    public abstract class CoDebugSegment : CoSegment
    {
        [SerializeField] protected string _message;

        public string Message
        {
            get => _message;
            set => _message = value;
        }
    }

    [Serializable, NamedReference("Log", SegmentPath.Debug, CoSegmentGroup.Utility)]
    public sealed class CoDebugLog : CoDebugSegment
    {
        public override IEnumerator Build()
        {
            Debug.Log(_message);
            yield return null;
        }
    }

    [Serializable, NamedReference("Warning", SegmentPath.Debug, CoSegmentGroup.Utility)]
    public sealed class CoDebugWarning : CoDebugSegment
    {
        public override IEnumerator Build()
        {
            Debug.LogWarning(_message);
            yield return null;
        }
    }

    [Serializable, NamedReference("Error", SegmentPath.Debug, CoSegmentGroup.Utility)]
    public sealed class CoDebugError : CoDebugSegment
    {
        public override IEnumerator Build()
        {
            Debug.LogError(_message);
            yield return null;
        }
    }
    #endregion

    #region Time
    [Serializable, NamedReference("Scale", SegmentPath.Time, CoSegmentGroup.Utility)]
    public sealed class CoTimeScale : CoTimedSegment
    {
        [SerializeField] private float _target = 1.0f;

        public float Target
        {
            get => _target;
            set => _target = value;
        }

        public override IEnumerator Build()
            => Yield.TimeScale(_target, GetTimer());
    }
    #endregion
}
