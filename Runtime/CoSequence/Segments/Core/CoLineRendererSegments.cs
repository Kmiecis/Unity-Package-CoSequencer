using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Color
    [Serializable, NamedReference("Towards", SegmentPath.LineRendererStartColor, CoSegmentGroup.Core)]
    public sealed class CoLineRendererStartColor : CoTowardsSegment<LineRenderer, Color>
    {
        public CoLineRendererStartColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoStartColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LineRendererStartColor, CoSegmentGroup.Core)]
    public sealed class CoLineRendererStartColorBetween : CoBetweenSegment<LineRenderer, Color>
    {
        public CoLineRendererStartColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoStartColor(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.LineRendererEndColor, CoSegmentGroup.Core)]
    public sealed class CoLineRendererEndColor : CoTowardsSegment<LineRenderer, Color>
    {
        public CoLineRendererEndColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoEndColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LineRendererEndColor, CoSegmentGroup.Core)]
    public sealed class CoLineRendererEndColorBetween : CoBetweenSegment<LineRenderer, Color>
    {
        public CoLineRendererEndColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoEndColor(_start, _target, GetTimer());
    }
    #endregion

    #region Fade
    [Serializable, NamedReference("Towards", SegmentPath.LineRendererStartFade, CoSegmentGroup.Core)]
    public sealed class CoLineRendererStartFade : CoTowardsSegment<LineRenderer, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoStartFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LineRendererStartFade, CoSegmentGroup.Core)]
    public sealed class CoLineRendererStartFadeBetween : CoBetweenSegment<LineRenderer, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoStartFade(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.LineRendererEndFade, CoSegmentGroup.Core)]
    public sealed class CoLineRendererEndFade : CoTowardsSegment<LineRenderer, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoEndFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LineRendererEndFade, CoSegmentGroup.Core)]
    public sealed class CoLineRendererEndFadeBetween : CoBetweenSegment<LineRenderer, float>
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

    #region Width
    [Serializable, NamedReference("Towards", SegmentPath.LineRendererStartWidth, CoSegmentGroup.Core)]
    public sealed class CoLineRendererStartWidth : CoTowardsSegment<LineRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoStartWidth(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LineRendererStartWidth, CoSegmentGroup.Core)]
    public sealed class CoLineRendererStartWidthBetween : CoBetweenSegment<LineRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoStartWidth(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.LineRendererEndWidth, CoSegmentGroup.Core)]
    public sealed class CoLineRendererEndWidth : CoTowardsSegment<LineRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoEndWidth(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LineRendererEndWidth, CoSegmentGroup.Core)]
    public sealed class CoLineRendererEndWidthBetween : CoBetweenSegment<LineRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoEndWidth(_start, _target, GetTimer());
    }
    #endregion
}