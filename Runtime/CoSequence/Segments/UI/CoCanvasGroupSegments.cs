using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Fade
    [Serializable, NamedReference("Towards", SegmentPath.CanvasGroupFade, CoSegmentGroup.UI)]
    public sealed class CoCanvasGroupFade : CoTowardsSegment<CanvasGroup, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        
        public override IEnumerator Build()
            => _component.CoFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CanvasGroupFade, CoSegmentGroup.UI)]
    public sealed class CoCanvasGroupFadeBetween : CoBetweenSegment<CanvasGroup, float>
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
}