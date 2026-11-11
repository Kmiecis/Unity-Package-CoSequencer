using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Move
    [Serializable, NamedReference("Towards/XYZ", SegmentPath.TransformMove, CoSegmentGroup.Core)]
    public sealed class CoTransformMove : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoMove(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.TransformMove, CoSegmentGroup.Core + 1)]
    public sealed class CoTransformMoveX : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveX(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/Y", SegmentPath.TransformMove, CoSegmentGroup.Core + 2)]
    public sealed class CoTransformMoveY : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveY(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/Z", SegmentPath.TransformMove, CoSegmentGroup.Core + 3)]
    public sealed class CoTransformMoveZ : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XY", SegmentPath.TransformMove, CoSegmentGroup.Core + 4)]
    public sealed class CoTransformMoveXY : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXY(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/YZ", SegmentPath.TransformMove, CoSegmentGroup.Core + 6)]
    public sealed class CoTransformMoveYZ : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveYZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XZ", SegmentPath.TransformMove, CoSegmentGroup.Core + 5)]
    public sealed class CoTransformMoveXZ : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XYZ", SegmentPath.TransformMove, CoSegmentGroup.Core)]
    public sealed class CoTransformMoveBetween : CoBetweenSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoMove(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.TransformMove, CoSegmentGroup.Core + 1)]
    public sealed class CoTransformMoveBetweenX : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.TransformMove, CoSegmentGroup.Core + 2)]
    public sealed class CoTransformMoveBetweenY : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Z", SegmentPath.TransformMove, CoSegmentGroup.Core + 3)]
    public sealed class CoTransformMoveBetweenZ : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoMoveZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.TransformMove, CoSegmentGroup.Core + 4)]
    public sealed class CoTransformMoveBetweenXY : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/YZ", SegmentPath.TransformMove, CoSegmentGroup.Core + 6)]
    public sealed class CoTransformMoveBetweenYZ : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveYZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XZ", SegmentPath.TransformMove, CoSegmentGroup.Core + 5)]
    public sealed class CoTransformMoveBetweenXZ : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMoveXZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.TransformMove, CoSegmentGroup.Core)]
    public sealed class CoTransformMoveTo : CoTowardsSegment<Transform, Transform>
    {
        public override IEnumerator Build()
            => _component.CoMove(_target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.TransformMove, CoSegmentGroup.Core)]
    public sealed class CoTransformMoveBy : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoMoveBy(_target, GetTimer());
    }
    #endregion

    #region Rotate
    [Serializable, NamedReference("Towards", SegmentPath.TransformRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformRotate : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRotate(Quaternion.Euler(_target), GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TransformRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformRotateBetween : CoBetweenSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRotate(Quaternion.Euler(_start), Quaternion.Euler(_target), GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.TransformRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformRotateAs : CoTowardsSegment<Transform, Transform>
    {
        public override IEnumerator Build()
            => _component.CoRotate(_target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.TransformRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformRotateBy : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRotateBy(Quaternion.Euler(_target), GetTimer());
    }
    #endregion

    #region LocalMove
    [Serializable, NamedReference("Towards/XYZ", SegmentPath.TransformLocalMove, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalMove : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalMove(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 1)]
    public sealed class CoTransformLocalMoveX : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 2)]
    public sealed class CoTransformLocalMoveY : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveY(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Z", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 3)]
    public sealed class CoTransformLocalMoveZ : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XY", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 4)]
    public sealed class CoTransformLocalMoveXY : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveXY(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/YZ", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 6)]
    public sealed class CoTransformLocalMoveYZ : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveYZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XZ", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 5)]
    public sealed class CoTransformLocalMoveXZ : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveXZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XYZ", SegmentPath.TransformLocalMove, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalMoveBetween : CoBetweenSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalMove(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 1)]
    public sealed class CoTransformLocalMoveBetweenX : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 2)]
    public sealed class CoTransformLocalMoveBetweenY : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Z", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 3)]
    public sealed class CoTransformLocalMoveBetweenZ : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 4)]
    public sealed class CoTransformLocalMoveBetweenXY : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveXY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/YZ", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 6)]
    public sealed class CoTransformLocalMoveBetweenYZ : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveYZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XZ", SegmentPath.TransformLocalMove, CoSegmentGroup.Core + 5)]
    public sealed class CoTransformLocalMoveBetweenXZ : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveXZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.TransformLocalMove, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalMoveTo : CoTowardsSegment<Transform, Transform>
    {
        public override IEnumerator Build()
            => _component.CoLocalMove(_target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.TransformLocalMove, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalMoveBy : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalMoveBy(_target, GetTimer());
    }
    #endregion

    #region LocalRotate
    [Serializable, NamedReference("Towards", SegmentPath.TransformLocalRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalRotate : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalRotate(Quaternion.Euler(_target), GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.TransformLocalRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalRotateBetween : CoBetweenSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalRotate(Quaternion.Euler(_start), Quaternion.Euler(_target), GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.TransformLocalRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalRotateAs : CoTowardsSegment<Transform, Transform>
    {
        public override IEnumerator Build()
            => _component.CoLocalRotate(_target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.TransformLocalRotate, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalRotateBy : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalRotateBy(Quaternion.Euler(_target), GetTimer());
    }
    #endregion

    #region LocalScale
    [Serializable, NamedReference("Towards/XYZ", SegmentPath.TransformLocalScale, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalScale : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalScale(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 1)]
    public sealed class CoTransformLocalScaleX : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleX(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/Y", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 2)]
    public sealed class CoTransformLocalScaleY : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleY(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/Z", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 3)]
    public sealed class CoTransformLocalScaleZ : CoTowardsSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XY", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 4)]
    public sealed class CoTransformLocalScaleXY : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleXY(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/YZ", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 6)]
    public sealed class CoTransformLocalScaleYZ : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleYZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/XZ", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 5)]
    public sealed class CoTransformLocalScaleXZ : CoTowardsSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleXZ(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XYZ", SegmentPath.TransformLocalScale, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalScaleBetween : CoBetweenSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalScale(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 1)]
    public sealed class CoTransformLocalScaleBetweenX : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 2)]
    public sealed class CoTransformLocalScaleBetweenY : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Z", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 3)]
    public sealed class CoTransformLocalScaleBetweenZ : CoBetweenSegment<Transform, float>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 4)]
    public sealed class CoTransformLocalScaleBetweenXY : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleXY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/YZ", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 6)]
    public sealed class CoTransformLocalScaleBetweenYZ : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleYZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/XZ", SegmentPath.TransformLocalScale, CoSegmentGroup.Core + 5)]
    public sealed class CoTransformLocalScaleBetweenXZ : CoBetweenSegment<Transform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleXZ(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.TransformLocalScale, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalScaleAs : CoTowardsSegment<Transform, Transform>
    {
        public override IEnumerator Build()
            => _component.CoLocalScale(_target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.TransformLocalScale, CoSegmentGroup.Core)]
    public sealed class CoTransformLocalScaleBy : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLocalScaleBy(_target, GetTimer());
    }
    #endregion

    #region LookAt
    [Serializable, NamedReference("Position", SegmentPath.TransformLookAt, CoSegmentGroup.Core)]
    public sealed class CoTransformLookAtPosition : CoTowardsSegment<Transform, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLookAt(_target, GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.TransformLookAt, CoSegmentGroup.Core)]
    public sealed class CoTransformLookAtTransform : CoTowardsSegment<Transform, Transform>
    {
        public override IEnumerator Build()
            => _component.CoLookAt(_target, GetTimer());
    }
    #endregion
}