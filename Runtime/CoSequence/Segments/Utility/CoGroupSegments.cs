using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable]
    public abstract class CoGroupSegment : CoSegment
    {
        [SerializeReference, SelectableReference] protected ICoSegment[] _sequences = new ICoSegment[0];

        public ICoSegment[] Sequences
        {
            get => _sequences;
            set => _sequences = value;
        }

        public override void OnValidate()
        {
            if (_sequences != null)
            {
                foreach (var sequence in _sequences)
                {
                    sequence?.OnValidate();
                }
            }
        }
    }

    [Serializable, NamedReference("Sequential", SegmentPath.Utility, CoSegmentGroup.Utility)]
    public sealed class CoSequential : CoGroupSegment
    {
        public override IEnumerator Build()
        {
            var providers = new List<Func<IEnumerator>>();
            if (_sequences != null)
            {
                foreach (var sequence in _sequences)
                {
                    if (sequence != null)
                    {
                        providers.Add(sequence.Build);
                    }
                }
            }
            return Yield.Sequence(providers.ToArray());
        }
    }

    [Serializable, NamedReference("Parallel", SegmentPath.Utility, CoSegmentGroup.Utility)]
    public sealed class CoParallel : CoGroupSegment
    {
        public override IEnumerator Build()
        {
            var coroutines = new List<IEnumerator>();
            if (_sequences != null)
            {
                foreach (var sequence in _sequences)
                {
                    if (sequence != null)
                    {
                        coroutines.Add(sequence.Build());
                    }
                }
            }
            return Yield.Parallel(coroutines.ToArray());
        }
    }
}
