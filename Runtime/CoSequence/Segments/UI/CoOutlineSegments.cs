using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region Shadow
    [Serializable, NamedReference("Towards", SegmentPath.OutlineEffectColor, CoSegmentGroup.UI)]
    public sealed class CoOutlineEffectColor : CoTowardsSegment<Outline, Color>
    {
        public CoOutlineEffectColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoEffectColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.OutlineEffectColor, CoSegmentGroup.UI)]
    public sealed class CoOutlineEffectColorBetween : CoBetweenSegment<Outline, Color>
    {
        public CoOutlineEffectColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoEffectColor(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.OutlineEffectFade, CoSegmentGroup.UI)]
    public sealed class CoOutlineEffectFade : CoTowardsSegment<Outline, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoEffectFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.OutlineEffectFade, CoSegmentGroup.UI)]
    public sealed class CoOutlineEffectFadeBetween : CoBetweenSegment<Outline, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoEffectFade(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Effect Gradient", SegmentPath.Outline, CoSegmentGroup.UI)]
    public sealed class CoOutlineEffectGradient : CoTowardsSegment<Outline, Gradient>
    {
        public override IEnumerator Build()
            => _component.CoEffectGradient(_target, GetTimer());
    }
    #endregion
}