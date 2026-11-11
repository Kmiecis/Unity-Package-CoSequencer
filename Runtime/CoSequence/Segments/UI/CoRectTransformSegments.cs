using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region AnchorMin
    [Serializable, NamedReference("Towards/XY", SegmentPath.RectTransformAnchorMin, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMin : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMin(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.RectTransformAnchorMin, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformAnchorMinX : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMinX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RectTransformAnchorMin, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformAnchorMinY : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMinY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RectTransformAnchorMin, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMinBetween : CoBetweenSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMin(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RectTransformAnchorMin, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformAnchorMinXBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMinX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RectTransformAnchorMin, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformAnchorMinYBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMinY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.RectTransformAnchorMin, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMinBy : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMinBy(_target, GetTimer());
    }
    #endregion

    #region AnchorMax
    [Serializable, NamedReference("Towards/XY", SegmentPath.RectTransformAnchorMax, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMax : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMax(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.RectTransformAnchorMax, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformAnchorMaxX : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMaxX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RectTransformAnchorMax, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformAnchorMaxY : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMaxY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RectTransformAnchorMax, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMaxBetween : CoBetweenSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMax(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RectTransformAnchorMax, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformAnchorMaxXBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMaxX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RectTransformAnchorMax, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformAnchorMaxYBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMaxY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.RectTransformAnchorMax, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMaxBy : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMaxBy(_target, GetTimer());
    }
    #endregion

    #region AnchorMove
    [Serializable, NamedReference("Towards/XY", SegmentPath.RectTransformAnchorMove, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMove : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMove(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.RectTransformAnchorMove, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformAnchorMoveX : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMoveX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RectTransformAnchorMove, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformAnchorMoveY : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMoveY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RectTransformAnchorMove, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMoveBetween : CoBetweenSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMove(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RectTransformAnchorMove, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformAnchorMoveXBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMoveX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RectTransformAnchorMove, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformAnchorMoveYBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMoveY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.RectTransformAnchorMove, CoSegmentGroup.UI)]
    public sealed class CoRectTransformAnchorMoveBy : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoAnchorMoveBy(_target, GetTimer());
    }
    #endregion

    #region OffsetMin
    [Serializable, NamedReference("Towards/XY", SegmentPath.RectTransformOffsetMin, CoSegmentGroup.UI)]
    public sealed class CoRectTransformOffsetMin : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMin(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.RectTransformOffsetMin, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformOffsetMinX : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMinX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RectTransformOffsetMin, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformOffsetMinY : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMinY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RectTransformOffsetMin, CoSegmentGroup.UI)]
    public sealed class CoRectTransformOffsetMinBetween : CoBetweenSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMin(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RectTransformOffsetMin, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformOffsetMinXBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMinX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RectTransformOffsetMin, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformOffsetMinYBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMinY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.RectTransformOffsetMin, CoSegmentGroup.UI)]
    public sealed class CoRectTransformOffsetMinBy : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMinBy(_target, GetTimer());
    }
    #endregion

    #region OffsetMax
    [Serializable, NamedReference("Towards/XY", SegmentPath.RectTransformOffsetMax, CoSegmentGroup.UI)]
    public sealed class CoRectTransformOffsetMax : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMax(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.RectTransformOffsetMax, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformOffsetMaxX : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMaxX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RectTransformOffsetMax, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformOffsetMaxY : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMaxY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RectTransformOffsetMax, CoSegmentGroup.UI)]
    public sealed class CoRectTransformOffsetMaxBetween : CoBetweenSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMax(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RectTransformOffsetMax, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformOffsetMaxXBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMaxX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RectTransformOffsetMax, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformOffsetMaxYBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMaxY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.RectTransformOffsetMax, CoSegmentGroup.UI)]
    public sealed class CoRectTransformOffsetMaxBy : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffsetMaxBy(_target, GetTimer());
    }
    #endregion

    #region Pivot
    [Serializable, NamedReference("Towards/XY", SegmentPath.RectTransformPivot, CoSegmentGroup.UI)]
    public sealed class CoRectTransformPivot : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoPivot(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.RectTransformPivot, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformPivotX : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoPivotX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RectTransformPivot, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformPivotY : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoPivotY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RectTransformPivot, CoSegmentGroup.UI)]
    public sealed class CoRectTransformPivotBetween : CoBetweenSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoPivot(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RectTransformPivot, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformPivotXBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoPivotX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RectTransformPivot, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformPivotYBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoPivotY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.RectTransformPivot, CoSegmentGroup.UI)]
    public sealed class CoRectTransformPivotBy : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoPivotBy(_target, GetTimer());
    }
    #endregion

    #region SizeDelta
    [Serializable, NamedReference("Towards/XY", SegmentPath.RectTransformSizeDelta, CoSegmentGroup.UI)]
    public sealed class CoRectTransformSizeDelta : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoSizeDelta(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.RectTransformSizeDelta, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformSizeDeltaX : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeDeltaX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.RectTransformSizeDelta, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformSizeDeltaY : CoTowardsSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeDeltaY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.RectTransformSizeDelta, CoSegmentGroup.UI)]
    public sealed class CoRectTransformSizeDeltaBetween : CoBetweenSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoSizeDelta(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.RectTransformSizeDelta, CoSegmentGroup.UI + 1)]
    public sealed class CoRectTransformSizeDeltaXBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeDeltaX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.RectTransformSizeDelta, CoSegmentGroup.UI + 2)]
    public sealed class CoRectTransformSizeDeltaYBetween : CoBetweenSegment<RectTransform, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeDeltaY(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("By", SegmentPath.RectTransformSizeDelta, CoSegmentGroup.UI)]
    public sealed class CoRectTransformSizeDeltaBy : CoTowardsSegment<RectTransform, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoSizeDeltaBy(_target, GetTimer());
    }
    #endregion
}