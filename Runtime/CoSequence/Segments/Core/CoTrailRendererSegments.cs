using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Color
    [Serializable, NamedReference("Towards", SegmentPath.TrailRendererStartColor, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererStartColor : CoTowardsSegment<TrailRenderer, Color>
    {
        public CoTrailRendererStartColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoStartColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TrailRendererStartColor, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererStartColorBetween : CoBetweenSegment<TrailRenderer, Color>
    {
        public CoTrailRendererStartColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoStartColor(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.TrailRendererEndColor, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererEndColor : CoTowardsSegment<TrailRenderer, Color>
    {
        public CoTrailRendererEndColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoEndColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TrailRendererEndColor, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererEndColorBetween : CoBetweenSegment<TrailRenderer, Color>
    {
        public CoTrailRendererEndColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoEndColor(_start, _target, GetTimer());
    }
    #endregion

    #region Fade
    [Serializable, NamedReference("Towards", SegmentPath.TrailRendererStartFade, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererStartFade : CoTowardsSegment<TrailRenderer, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoStartFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TrailRendererStartFade, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererStartFadeBetween : CoBetweenSegment<TrailRenderer, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoStartFade(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.TrailRendererEndFade, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererEndFade : CoTowardsSegment<TrailRenderer, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoEndFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TrailRendererEndFade, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererEndFadeBetween : CoBetweenSegment<TrailRenderer, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoEndFade(_start, _target, GetTimer());
    }
    #endregion

    #region Time
    [Serializable, NamedReference("Towards", SegmentPath.TrailRendererTime, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererTime : CoTowardsSegment<TrailRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoTime(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TrailRendererTime, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererTimeBetween : CoBetweenSegment<TrailRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoTime(_start, _target, GetTimer());
    }
    #endregion

    #region Width
    [Serializable, NamedReference("Towards", SegmentPath.TrailRendererStartWidth, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererStartWidth : CoTowardsSegment<TrailRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoStartWidth(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TrailRendererStartWidth, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererStartWidthBetween : CoBetweenSegment<TrailRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoStartWidth(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.TrailRendererEndWidth, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererEndWidth : CoTowardsSegment<TrailRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoEndWidth(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TrailRendererEndWidth, CoSegmentGroup.Core)]
    public sealed class CoTrailRendererEndWidthBetween : CoBetweenSegment<TrailRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoEndWidth(_start, _target, GetTimer());
    }
    #endregion
}