using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region Value
    [Serializable, NamedReference("Towards", SegmentPath.SliderValue, CoSegmentGroup.UI)]
    public sealed class CoSliderValue : CoTowardsSegment<Slider, float>
    {
        public override IEnumerator Build()
            => _component.CoValue(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.SliderValue, CoSegmentGroup.UI)]
    public sealed class CoSliderValueBetween : CoBetweenSegment<Slider, float>
    {
        public override IEnumerator Build()
            => _component.CoValue(_start, _target, GetTimer());
    }
    #endregion

    #region NormalizedValue
    [Serializable, NamedReference("Towards", SegmentPath.SliderNormalizedValue, CoSegmentGroup.UI)]
    public sealed class CoSliderNormalizedValue : CoTowardsSegment<Slider, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        
        public override IEnumerator Build()
            => _component.CoNormalizedValue(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.SliderNormalizedValue, CoSegmentGroup.UI)]
    public sealed class CoSliderNormalizedValueBetween : CoBetweenSegment<Slider, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoNormalizedValue(_start, _target, GetTimer());
    }
    #endregion
}