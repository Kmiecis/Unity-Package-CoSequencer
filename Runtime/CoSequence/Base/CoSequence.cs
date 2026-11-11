using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    [AddComponentMenu(nameof(Common) + "/" + nameof(Coroutines) + "/Co Sequence")]
    public class CoSequence : CoSequenceBase
    {
        [SerializeReference, SelectableReference] private ICoSegment _segment;

        public ICoSegment Segment
        {
            get => _segment;
            set => _segment = value;
        }

        public override IEnumerator Build()
        {
            return _segment.Build();
        }

        public override void OnValidate()
        {
            _segment?.OnValidate();
        }
    }
}
