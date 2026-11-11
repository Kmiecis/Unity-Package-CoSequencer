using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region FillAmount
    [Serializable, NamedReference("Towards", SegmentPath.ImageFillAmount, CoSegmentGroup.UI)]
    public sealed class CoImageFillAmount : CoTowardsSegment<Image, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        
        public override IEnumerator Build()
            => _component.CoFillAmount(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ImageFillAmount, CoSegmentGroup.UI)]
    public sealed class CoImageFillAmountBetween : CoBetweenSegment<Image, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFillAmount(_start, _target, GetTimer());
    }
    #endregion

    #region Graphic
    [Serializable, NamedReference("Towards", SegmentPath.ImageColor, CoSegmentGroup.UI)]
    public sealed class CoImageColor : CoTowardsSegment<Image, Color>
    {
        public CoImageColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ImageColor, CoSegmentGroup.UI)]
    public sealed class CoImageColorBetween : CoBetweenSegment<Image, Color>
    {
        public CoImageColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoColor(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.ImageFade, CoSegmentGroup.UI)]
    public sealed class CoImageFade : CoTowardsSegment<Image, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ImageFade, CoSegmentGroup.UI)]
    public sealed class CoImageFadeBetween : CoBetweenSegment<Image, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFade(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Gradient", SegmentPath.Image, CoSegmentGroup.UI)]
    public sealed class CoImageGradient : CoTowardsSegment<Image, Gradient>
    {
        public override IEnumerator Build()
            => _component.CoGradient(_target, GetTimer());
    }
    #endregion
}