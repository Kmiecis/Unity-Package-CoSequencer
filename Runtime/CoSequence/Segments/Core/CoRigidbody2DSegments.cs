using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Move
    [Serializable, NamedReference("Towards/XY", SegmentPath.Rigidbody2DMove, CoSegmentGroup.Core)]
    public sealed class CoRigidbody2DMove : CoTowardsSegment<Rigidbody2D, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMove(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.Rigidbody2DMove, CoSegmentGroup.Core + 1)]
    public sealed class CoRigidbody2DMoveX : CoTowardsSegment<Rigidbody2D, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveX(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/Y", SegmentPath.Rigidbody2DMove, CoSegmentGroup.Core + 2)]
    public sealed class CoRigidbody2DMoveY : CoTowardsSegment<Rigidbody2D, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.Rigidbody2DMove, CoSegmentGroup.Core)]
    public sealed class CoRigidbody2DMoveBetween : CoBetweenSegment<Rigidbody2D, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMove(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.Rigidbody2DMove, CoSegmentGroup.Core + 1)]
    public sealed class CoRigidbody2DMoveXBetween : CoBetweenSegment<Rigidbody2D, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.Rigidbody2DMove, CoSegmentGroup.Core + 2)]
    public sealed class CoRigidbody2DMoveYBetween : CoBetweenSegment<Rigidbody2D, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveY(_start, _target, GetTimer());
    }
    #endregion

    #region Rotate
    [Serializable, NamedReference("Towards", SegmentPath.Rigidbody2DRotate, CoSegmentGroup.Core)]
    public sealed class CoRigidbody2DRotate : CoTowardsSegment<Rigidbody2D, float>
    {
        public override IEnumerator Build()
            => _component.CoRotate(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.Rigidbody2DRotate, CoSegmentGroup.Core)]
    public sealed class CoRigidbody2DRotateBetween : CoBetweenSegment<Rigidbody2D, float>
    {
        public override IEnumerator Build()
            => _component.CoRotate(_start, _target, GetTimer());
    }
    #endregion
}