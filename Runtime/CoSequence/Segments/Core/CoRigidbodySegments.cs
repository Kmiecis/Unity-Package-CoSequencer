using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Move
    [Serializable, NamedReference("Towards/XYZ", SegmentPath.RigidbodyMove, CoSegmentGroup.Core)]
    public sealed class CoRigidbodyMove : CoTowardsSegment<Rigidbody, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoMove(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/X", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 1)]
    public sealed class CoRigidbodyMoveX : CoTowardsSegment<Rigidbody, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 2)]
    public sealed class CoRigidbodyMoveY : CoTowardsSegment<Rigidbody, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveY(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Z", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 3)]
    public sealed class CoRigidbodyMoveZ : CoTowardsSegment<Rigidbody, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XY", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 4)]
    public sealed class CoRigidbodyMoveXY : CoTowardsSegment<Rigidbody, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXY(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/YZ", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 6)]
    public sealed class CoRigidbodyMoveYZ : CoTowardsSegment<Rigidbody, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveYZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XZ", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 5)]
    public sealed class CoRigidbodyMoveXZ : CoTowardsSegment<Rigidbody, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XYZ", SegmentPath.RigidbodyMove, CoSegmentGroup.Core)]
    public sealed class CoRigidbodyMoveBetween : CoBetweenSegment<Rigidbody, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoMove(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 1)]
    public sealed class CoRigidbodyMoveXBetween : CoBetweenSegment<Rigidbody, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 2)]
    public sealed class CoRigidbodyMoveYBetween : CoBetweenSegment<Rigidbody, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Z", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 3)]
    public sealed class CoRigidbodyMoveZBetween : CoBetweenSegment<Rigidbody, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 4)]
    public sealed class CoRigidbodyMoveXYBetween : CoBetweenSegment<Rigidbody, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/YZ", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 6)]
    public sealed class CoRigidbodyMoveYZBetween : CoBetweenSegment<Rigidbody, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveYZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XZ", SegmentPath.RigidbodyMove, CoSegmentGroup.Core + 5)]
    public sealed class CoRigidbodyMoveXZBetween : CoBetweenSegment<Rigidbody, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXZ(_start, _target, GetTimer());
    }
    #endregion

    #region Rotate
    [Serializable, NamedReference("Towards", SegmentPath.RigidbodyRotate, CoSegmentGroup.Core)]
    public sealed class CoRigidbodyRotate : CoTowardsSegment<Rigidbody, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRotate(Quaternion.Euler(_target), GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.RigidbodyRotate, CoSegmentGroup.Core)]
    public sealed class CoRigidbodyRotateBetween : CoBetweenSegment<Rigidbody, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRotate(Quaternion.Euler(_start), Quaternion.Euler(_target), GetTimer());
    }
    #endregion
}