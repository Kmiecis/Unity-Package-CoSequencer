using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region EffectColor
    [Serializable, NamedReference("Towards", SegmentPath.ShadowEffectColor, CoSegmentGroup.UI)]
    public sealed class CoShadowEffectColor : CoTowardsSegment<Shadow, Color>
    {
        public CoShadowEffectColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoEffectColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ShadowEffectColor, CoSegmentGroup.UI)]
    public sealed class CoShadowEffectColorBetween : CoBetweenSegment<Shadow, Color>
    {
        public CoShadowEffectColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoEffectColor(_start, _target, GetTimer());
    }
    #endregion

    #region EffectFade
    [Serializable, NamedReference("Towards", SegmentPath.ShadowEffectFade, CoSegmentGroup.UI)]
    public sealed class CoShadowEffectFade : CoTowardsSegment<Shadow, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoEffectFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ShadowEffectFade, CoSegmentGroup.UI)]
    public sealed class CoShadowEffectFadeBetween : CoBetweenSegment<Shadow, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoEffectFade(_start, _target, GetTimer());
    }
    #endregion

    #region EffectGradient
    [Serializable, NamedReference("Effect Gradient", SegmentPath.Shadow, CoSegmentGroup.UI)]
    public sealed class CoShadowEffectGradient : CoTowardsSegment<Shadow, Gradient>
    {
        public override IEnumerator Build()
            => _component.CoEffectGradient(_target, GetTimer());
    }
    #endregion
}