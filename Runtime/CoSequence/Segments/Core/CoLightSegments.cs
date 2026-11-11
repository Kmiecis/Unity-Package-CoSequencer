using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Color
    [Serializable, NamedReference("Towards", SegmentPath.LightColor, CoSegmentGroup.Core)]
    public sealed class CoLightColor : CoTowardsSegment<Light, Color>
    {
        public CoLightColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LightColor, CoSegmentGroup.Core)]
    public sealed class CoLightColorBetween : CoBetweenSegment<Light, Color>
    {
        public CoLightColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoColor(_start, _target, GetTimer());
    }
    #endregion

    #region Intensity
    [Serializable, NamedReference("Towards", SegmentPath.LightIntensity, CoSegmentGroup.Core)]
    public sealed class CoLightIntensity : CoTowardsSegment<Light, float>
    {
        public override void OnValidate()
            => _target = Mathf.Max(_target, 0.0f);

        public override IEnumerator Build()
            => _component.CoIntensity(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LightIntensity, CoSegmentGroup.Core)]
    public sealed class CoLightIntensityBetween : CoBetweenSegment<Light, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Max(_start, 0.0f);
            _target = Mathf.Max(_target, 0.0f);
        }

        public override IEnumerator Build()
            => _component.CoIntensity(_start, _target, GetTimer());
    }
    #endregion

    #region Range
    [Serializable, NamedReference("Towards", SegmentPath.LightRange, CoSegmentGroup.Core)]
    public sealed class CoLightRange : CoTowardsSegment<Light, float>
    {
        public override IEnumerator Build()
            => _component.CoRange(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LightRange, CoSegmentGroup.Core)]
    public sealed class CoLightRangeBetween : CoBetweenSegment<Light, float>
    {
        public override IEnumerator Build()
            => _component.CoRange(_start, _target, GetTimer());
    }
    #endregion

    #region ShadowStrength
    [Serializable, NamedReference("Towards", SegmentPath.LightShadowStrength, CoSegmentGroup.Core)]
    public sealed class CoLightShadowStrength : CoTowardsSegment<Light, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoShadowStrength(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LightShadowStrength, CoSegmentGroup.Core)]
    public sealed class CoLightShadowStrengthBetween : CoBetweenSegment<Light, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoShadowStrength(_start, _target, GetTimer());
    }
    #endregion
}