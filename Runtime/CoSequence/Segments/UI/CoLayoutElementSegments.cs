using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Common.Coroutines
{
    #region FlexibleWidth
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementFlexibleWidth, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementFlexibleWidth : CoTowardsSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoFlexibleWidth(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementFlexibleWidth, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementFlexibleWidtBetweenh : CoBetweenSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoFlexibleWidth(_start, _target, GetTimer());
    }
    #endregion

    #region FlexibleHeight
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementFlexibleHeight, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementFlexibleHeight : CoTowardsSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoFlexibleHeight(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementFlexibleHeight, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementFlexibleHeightBetween : CoBetweenSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoFlexibleHeight(_start, _target, GetTimer());
    }
    #endregion

    #region FlexibleSize
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementFlexibleSize, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementFlexibleSize : CoTowardsSegment<LayoutElement, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoFlexibleSize(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementFlexibleSize, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementFlexibleSizeBetween : CoBetweenSegment<LayoutElement, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoFlexibleSize(_start, _target, GetTimer());
    }
    #endregion

    #region MinWidth
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementMinWidth, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementMinWidth : CoTowardsSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoMinWidth(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementMinWidth, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementMinWidthBetween : CoBetweenSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoMinWidth(_start, _target, GetTimer());
    }
    #endregion

    #region MinHeight
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementMinHeight, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementMinHeight : CoTowardsSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoMinHeight(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementMinHeight, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementMinHeightBetween : CoBetweenSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoMinHeight(_start, _target, GetTimer());
    }
    #endregion

    #region MinSize
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementMinSize, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementMinSize : CoTowardsSegment<LayoutElement, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMinSize(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementMinSize, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementMinSizeBetween : CoBetweenSegment<LayoutElement, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoMinSize(_start, _target, GetTimer());
    }
    #endregion

    #region PreferredWidth
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementPreferredWidth, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementPreferredWidth : CoTowardsSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoPreferredWidth(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementPreferredWidth, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementPreferredWidthBetween : CoBetweenSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoPreferredWidth(_start, _target, GetTimer());
    }
    #endregion

    #region PreferredHeight
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementPreferredHeight, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementPreferredHeight : CoTowardsSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoPreferredHeight(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementPreferredHeight, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementPreferredHeightBetween : CoBetweenSegment<LayoutElement, float>
    {
        public override IEnumerator Build()
            => _component.CoPreferredHeight(_start, _target, GetTimer());
    }
    #endregion

    #region PreferredSize
    [Serializable, NamedReference("Towards", SegmentPath.LayoutElementPreferredSize, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementPreferredSize : CoTowardsSegment<LayoutElement, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoPreferredSize(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.LayoutElementPreferredSize, CoSegmentGroup.UI)]
    public sealed class CoLayoutElementPreferredSizeBetween : CoBetweenSegment<LayoutElement, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoPreferredSize(_start, _target, GetTimer());
    }
    #endregion
}