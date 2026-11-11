using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region Color
    [Serializable, NamedReference("Towards", SegmentPath.GraphicColor, CoSegmentGroup.UI)]
    public sealed class CoGraphicColor : CoTowardsSegment<Graphic, Color>
    {
        public CoGraphicColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.GraphicColor, CoSegmentGroup.UI)]
    public sealed class CoGraphicColorBetween : CoBetweenSegment<Graphic, Color>
    {
        public CoGraphicColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoColor(_start, _target, GetTimer());
    }
    #endregion

    #region Fade
    [Serializable, NamedReference("Towards", SegmentPath.GraphicFade, CoSegmentGroup.UI)]
    public sealed class CoGraphicFade : CoTowardsSegment<Graphic, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        
        public override IEnumerator Build()
            => _component.CoFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.GraphicFade, CoSegmentGroup.UI)]
    public sealed class CoGraphicFadeBetween : CoBetweenSegment<Graphic, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFade(_start, _target, GetTimer());
    }
    #endregion

    #region Gradient
    [Serializable, NamedReference("Gradient", SegmentPath.Graphic, CoSegmentGroup.UI)]
    public sealed class CoGraphicGradient : CoTowardsSegment<Graphic, Gradient>
    {
        public override IEnumerator Build()
            => _component.CoGradient(_target, GetTimer());
    }
    #endregion
}