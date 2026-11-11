using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region FontSize
    [Serializable, NamedReference("Towards", SegmentPath.TextFontSize, CoSegmentGroup.UI)]
    public sealed class CoTextFontSize : CoTowardsSegment<Text, int>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0, 300);

        public override IEnumerator Build()
            => _component.CoFontSize(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TextFontSize, CoSegmentGroup.UI)]
    public sealed class CoTextFontSizeBetween : CoBetweenSegment<Text, int>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0, 300);

        public override IEnumerator Build()
            => _component.CoFontSize(_start, _target, GetTimer());
    }
    #endregion

    #region Text
    [Serializable, NamedReference("Unwind", SegmentPath.TextText, CoSegmentGroup.UI)]
    public sealed class CoTextText : CoTowardsSegment<Text, string>
    {
        public override IEnumerator Build()
            => _component.CoText(_target, GetTimer());
    }
    #endregion

    #region Graphic
    [Serializable, NamedReference("Towards", SegmentPath.TextColor, CoSegmentGroup.UI)]
    public sealed class CoTextColor : CoTowardsSegment<Text, Color>
    {
        public CoTextColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TextColor, CoSegmentGroup.UI)]
    public sealed class CoTextColorBetween : CoBetweenSegment<Text, Color>
    {
        public CoTextColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoColor(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Towards", SegmentPath.TextFade, CoSegmentGroup.UI)]
    public sealed class CoTextFade : CoTowardsSegment<Text, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TextFade, CoSegmentGroup.UI)]
    public sealed class CoTextFadeBetween : CoBetweenSegment<Text, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFade(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Gradient", SegmentPath.Text, CoSegmentGroup.UI)]
    public sealed class CoTextGradient : CoTowardsSegment<Text, Gradient>
    {
        public override IEnumerator Build()
            => _component.CoGradient(_target, GetTimer());
    }
    #endregion
}