using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Pitch
    [Serializable, NamedReference("Towards", SegmentPath.AudioSourcePitch, CoSegmentGroup.Core)]
    public sealed class CoAudioSourcePitch : CoTowardsSegment<AudioSource, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, -3.0f, 3.0f);

        public override IEnumerator Build()
            => _component.CoPitch(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AudioSourcePitch, CoSegmentGroup.Core)]
    public sealed class CoAudioSourcePitchBetween : CoBetweenSegment<AudioSource, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, -3.0f, 3.0f);
            _target = Mathf.Clamp(_target, -3.0f, 3.0f);
        }

        public override IEnumerator Build()
            => _component.CoPitch(_start, _target, GetTimer());
    }
    #endregion

    #region Volume
    [Serializable, NamedReference("Towards", SegmentPath.AudioSourceVolume, CoSegmentGroup.Core)]
    public sealed class CoAudioSourceVolume : CoTowardsSegment<AudioSource, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        
        public override IEnumerator Build()
            => _component.CoVolume(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AudioSourceVolume, CoSegmentGroup.Core)]
    public sealed class CoAudioSourceVolumeBetween : CoBetweenSegment<AudioSource, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoVolume(_start, _target, GetTimer());
    }
    #endregion
}