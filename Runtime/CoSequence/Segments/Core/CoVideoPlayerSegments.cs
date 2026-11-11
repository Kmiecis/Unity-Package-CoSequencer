using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

namespace Common.Coroutines
{
    public abstract class CoVideoPlayerWithTrackIndexTowards<T> : CoTowardsSegment<VideoPlayer, T>
    {
        [SerializeField] protected ushort _trackIndex;
    }

    public abstract class CoVideoPlayerWithTrackIndexBetween<T> : CoBetweenSegment<VideoPlayer, T>
    {
        [SerializeField] protected ushort _trackIndex;
    }

    #region Volume
    [Serializable, NamedReference("Towards", SegmentPath.VideoPlayerVolume, CoSegmentGroup.Core)]
    public sealed class CoVideoPlayerVolume : CoVideoPlayerWithTrackIndexTowards<float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoVolume(_trackIndex, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.VideoPlayerVolume, CoSegmentGroup.Core)]
    public sealed class CoVideoPlayerVolumeBetween : CoVideoPlayerWithTrackIndexBetween<float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoVolume(_trackIndex, _start, _target, GetTimer());
    }
    #endregion
}