using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    public abstract class CoAnimatorWithLayerTowards<TValue> : CoTowardsSegment<Animator, TValue>
    {
        [SerializeField] protected int _layer;
    }

    public abstract class CoAnimatorWithLayerBetween<TValue> : CoBetweenSegment<Animator, TValue>
    {
        [SerializeField] protected int _layer;
    }

    public abstract class CoAnimatorWithIdTowards<TValue> : CoTowardsSegment<Animator, TValue>
    {
        [SerializeField] protected string _property;
        [SerializeField, HideInInspector] protected int _propertyId;

        public override void OnValidate()
            => _propertyId = Animator.StringToHash(_property);
    }

    public abstract class CoAnimatorWithIdBetween<TValue> : CoBetweenSegment<Animator, TValue>
    {
        [SerializeField] protected string _property;
        [SerializeField, HideInInspector] protected int _propertyId;

        public override void OnValidate()
            => _propertyId = Animator.StringToHash(_property);
    }

    #region FeetPivot
    [Serializable, NamedReference("Towards", SegmentPath.AnimatorFeetPivot, CoSegmentGroup.Core)]
    public sealed class CoAnimatorFeetPivot : CoTowardsSegment<Animator, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoFeetPivot(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AnimatorFeetPivot, CoSegmentGroup.Core)]
    public sealed class CoAnimatorFeetPivotBetween : CoBetweenSegment<Animator, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFeetPivot(_start, _target, GetTimer());
    }
    #endregion

    #region PlaybackTime
    [Serializable, NamedReference("Towards", SegmentPath.AnimatorPlaybackTime, CoSegmentGroup.Core)]
    public sealed class CoAnimatorPlaybackTime : CoTowardsSegment<Animator, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, _component.recorderStartTime, _component.recorderStopTime);

        public override IEnumerator Build()
            => _component.CoPlaybackTime(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AnimatorPlaybackTime, CoSegmentGroup.Core)]
    public sealed class CoAnimatorPlaybackTimeBetween : CoBetweenSegment<Animator, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, _component.recorderStartTime, _component.recorderStopTime);
            _target = Mathf.Clamp(_target, _component.recorderStartTime, _component.recorderStopTime);
        }

        public override IEnumerator Build()
            => _component.CoPlaybackTime(_start, _target, GetTimer());
    }
    #endregion

    #region RootMove
    [Serializable, NamedReference("Towards", SegmentPath.AnimatorRootMove, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootMove : CoTowardsSegment<Animator, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRootMove(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AnimatorRootMove, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootMoveBetween : CoBetweenSegment<Animator, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRootMove(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.AnimatorRootMove, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootMoveTo : CoTowardsSegment<Animator, Animator>
    {
        public override IEnumerator Build()
            => _component.CoRootMove(_target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.AnimatorRootMove, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootMoveBy : CoTowardsSegment<Animator, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRootMoveBy(_target, GetTimer());
    }
    #endregion

    #region RootRotate
    [Serializable, NamedReference("Towards", SegmentPath.AnimatorRootRotate, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootRotate : CoTowardsSegment<Animator, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRootRotate(Quaternion.Euler(_target), GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AnimatorRootRotate, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootRotateBetween : CoBetweenSegment<Animator, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRootRotate(Quaternion.Euler(_start), Quaternion.Euler(_target), GetTimer());
    }

    [Serializable, NamedReference("Target", SegmentPath.AnimatorRootRotate, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootRotateAs : CoTowardsSegment<Animator, Animator>
    {
        public override IEnumerator Build()
            => _component.CoRootRotate(_target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.AnimatorRootRotate, CoSegmentGroup.Core)]
    public sealed class CoAnimatorRootRotateBy : CoTowardsSegment<Animator, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoRootRotateBy(Quaternion.Euler(_target), GetTimer());
    }
    #endregion

    #region Speed
    [Serializable, NamedReference("Towards", SegmentPath.AnimatorSpeed, CoSegmentGroup.Core)]
    public sealed class CoAnimatorSpeed : CoTowardsSegment<Animator, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoSpeed(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AnimatorSpeed, CoSegmentGroup.Core)]
    public sealed class CoAnimatorSpeedBetween : CoBetweenSegment<Animator, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoSpeed(_start, _target, GetTimer());
    }
    #endregion

    #region Float
    [Serializable, NamedReference("Towards", SegmentPath.AnimatorFloat, CoSegmentGroup.Core)]
    public sealed class CoAnimatorFloat : CoAnimatorWithIdTowards<float>
    {
        public override IEnumerator Build()
            => _component.CoFloat(_propertyId, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AnimatorFloat, CoSegmentGroup.Core)]
    public sealed class CoAnimatorFloatBetween : CoAnimatorWithIdBetween<float>
    {
        public override IEnumerator Build()
            => _component.CoFloat(_propertyId, _start, _target, GetTimer());
    }
    #endregion

    #region LayerWeight
    [Serializable, NamedReference("Towards", SegmentPath.AnimatorLayerWeight, CoSegmentGroup.Core)]
    public sealed class CoAnimatorLayerWeight : CoAnimatorWithLayerTowards<float>
    {
        public override IEnumerator Build()
            => _component.CoLayerWeight(_layer, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.AnimatorLayerWeight, CoSegmentGroup.Core)]
    public sealed class CoAnimatorLayerWeightBetween : CoAnimatorWithLayerBetween<float>
    {
        public override IEnumerator Build()
            => _component.CoLayerWeight(_layer, _start, _target, GetTimer());
    }
    #endregion

    #region LookAtPosition
    [Serializable, NamedReference("Between", SegmentPath.AnimatorLookAtPosition, CoSegmentGroup.Core)]
    public sealed class CoAnimatorLookAtPositionBetween : CoBetweenSegment<Animator, Vector3>
    {
        public override IEnumerator Build()
            => _component.CoLookAtPosition(_start, _target, GetTimer());
    }
    #endregion

    #region LookAtWeight
    [Serializable, NamedReference("Between", SegmentPath.AnimatorLookAtWeight, CoSegmentGroup.Core)]
    public sealed class CoAnimatorLookAtWeightBetween : CoBetweenSegment<Animator, float>
    {
        public override IEnumerator Build()
            => _component.CoLookAtWeight(_start, _target, GetTimer());
    }
    #endregion
}