using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable]
    public abstract class CoWrapperSegment : CoSegment
    {
        [SerializeReference, SelectableReference] protected ICoSegment _segment;

        public override void OnValidate()
        {
            _segment?.OnValidate();
        }
    }

    [Serializable, NamedReference("Repeat", SegmentPath.Utility, CoSegmentGroup.Utility)]
    public sealed class CoRepeat : CoWrapperSegment
    {
        [SerializeField] private int _repeats = 1;

        public int Repeats
        {
            get => _repeats;
            set => _repeats = value;
        }

        public override IEnumerator Build()
            => Yield.Repeat(_segment.Build, _repeats);
    }

    [Serializable, NamedReference("Repeat Infinitely", SegmentPath.Utility, CoSegmentGroup.Utility)]
    public sealed class CoRepeatInfinitely : CoWrapperSegment
    {
        public override IEnumerator Build()
            => Yield.Infinitely(_segment.Build);
    }
}
