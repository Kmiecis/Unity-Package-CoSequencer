using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region Position
    [Serializable, NamedReference("Towards", SegmentPath.ScrollRectPosition, CoSegmentGroup.UI)]
    public sealed class CoScrollRectPosition : CoTowardsSegment<ScrollRect, Vector2>
    {
        public override void OnValidate()
            => _target = new Vector2(Mathf.Clamp(_target.x, 0.0f, 1.0f), Mathf.Clamp(_target.y, 0.0f, 1.0f));
        
        public override IEnumerator Build()
            => _component.CoPosition(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ScrollRectPosition, CoSegmentGroup.UI)]
    public sealed class CoScrollRectPositionBetween : CoBetweenSegment<ScrollRect, Vector2>
    {
        public override void OnValidate()
        {
            _start = new Vector2(Mathf.Clamp(_start.x, 0.0f, 1.0f), Mathf.Clamp(_start.y, 0.0f, 1.0f));
            _target = new Vector2(Mathf.Clamp(_target.x, 0.0f, 1.0f), Mathf.Clamp(_target.y, 0.0f, 1.0f));
        }

        public override IEnumerator Build()
            => _component.CoPosition(_start, _target, GetTimer());
    }
    #endregion

    #region HorizontalPosition
    [Serializable, NamedReference("Towards", SegmentPath.ScrollRectHorizontalPosition, CoSegmentGroup.UI)]
    public sealed class CoScrollRectHorizontalPosition : CoTowardsSegment<ScrollRect, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        
        public override IEnumerator Build()
            => _component.CoHorizontalPosition(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ScrollRectHorizontalPosition, CoSegmentGroup.UI)]
    public sealed class CoScrollRectHorizontalPositionBetween : CoBetweenSegment<ScrollRect, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoHorizontalPosition(_start, _target, GetTimer());
    }
    #endregion

    #region VerticalPosition
    [Serializable, NamedReference("Towards", SegmentPath.ScrollRectVerticalPosition, CoSegmentGroup.UI)]
    public sealed class CoScrollRectVerticalPosition : CoTowardsSegment<ScrollRect, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        
        public override IEnumerator Build()
            => _component.CoVerticalPosition(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ScrollRectVerticalPosition, CoSegmentGroup.UI)]
    public sealed class CoScrollRectVerticalPositionBetween : CoBetweenSegment<ScrollRect, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoVerticalPosition(_start, _target, GetTimer());
    }
    #endregion

    #region Velocity
    [Serializable, NamedReference("Towards", SegmentPath.ScrollRectVelocity, CoSegmentGroup.UI)]
    public sealed class CoScrollRectVelocity : CoTowardsSegment<ScrollRect, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoVelocity(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ScrollRectVelocity, CoSegmentGroup.UI)]
    public sealed class CoScrollRectVelocityBetween : CoBetweenSegment<ScrollRect, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoVelocity(_start, _target, GetTimer());
    }
    #endregion

    #region HorizontalVelocity
    [Serializable, NamedReference("Towards", SegmentPath.ScrollRectHorizontalVelocity, CoSegmentGroup.UI)]
    public sealed class CoScrollRectHorizontalVelocity : CoTowardsSegment<ScrollRect, float>
    {
        public override IEnumerator Build()
            => _component.CoHorizontalVelocity(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ScrollRectHorizontalVelocity, CoSegmentGroup.UI)]
    public sealed class CoScrollRectHorizontalVelocityBetween : CoBetweenSegment<ScrollRect, float>
    {
        public override IEnumerator Build()
            => _component.CoHorizontalVelocity(_start, _target, GetTimer());
    }
    #endregion

    #region VerticalVelocity
    [Serializable, NamedReference("Towards", SegmentPath.ScrollRectVerticalVelocity, CoSegmentGroup.UI)]
    public sealed class CoScrollRectVerticalVelocity : CoTowardsSegment<ScrollRect, float>
    {
        public override IEnumerator Build()
            => _component.CoVerticalVelocity(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.ScrollRectVerticalVelocity, CoSegmentGroup.UI)]
    public sealed class CoScrollRectVerticalVelocityBetween : CoBetweenSegment<ScrollRect, float>
    {
        public override IEnumerator Build()
            => _component.CoVerticalVelocity(_start, _target, GetTimer());
    }
    #endregion
}