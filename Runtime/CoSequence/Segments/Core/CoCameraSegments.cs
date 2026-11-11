using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Aspect
    [Serializable, NamedReference("Towards", SegmentPath.CameraAspect, CoSegmentGroup.Core)]
    public sealed class CoCameraAspect : CoTowardsSegment<Camera, float>
    {
        public override IEnumerator Build()
            => _component.CoAspect(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraAspect, CoSegmentGroup.Core)]
    public sealed class CoCameraAspectBetween : CoBetweenSegment<Camera, float>
    {
        public override IEnumerator Build()
            => _component.CoAspect(_start, _target, GetTimer());
    }
    #endregion

    #region Color
    [Serializable, NamedReference("Towards", SegmentPath.CameraBackgroundColor, CoSegmentGroup.Core)]
    public sealed class CoCameraBackgroundColor : CoTowardsSegment<Camera, Color>
    {
        public CoCameraBackgroundColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoBackgroundColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraBackgroundColor, CoSegmentGroup.Core)]
    public sealed class CoCameraBackgroundColorBetween : CoBetweenSegment<Camera, Color>
    {
        public CoCameraBackgroundColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoBackgroundColor(_start, _target, GetTimer());
    }
    #endregion

    #region ClipPlane
    [Serializable, NamedReference("Towards", SegmentPath.CameraNearClipPlane, CoSegmentGroup.Core)]
    public sealed class CoCameraNearClipPlane : CoTowardsSegment<Camera, float>
    {
        public CoCameraNearClipPlane()
            => _target = 0.3f;

        public override void OnValidate()
            => _target = Mathf.Max(_target, 1e-02f);
        
        public override IEnumerator Build()
            => _component.CoNearClipPlane(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraNearClipPlane, CoSegmentGroup.Core)]
    public sealed class CoCameraNearClipPlaneBetween : CoBetweenSegment<Camera, float>
    {
        public CoCameraNearClipPlaneBetween()
            => _target = 0.3f;

        public override void OnValidate()
            => _target = Mathf.Max(_target, 1e-02f);

        public override IEnumerator Build()
            => _component.CoNearClipPlane(_start, _target, GetTimer());
    }
    #endregion

    #region FarClipPlane
    [Serializable, NamedReference("Towards", SegmentPath.CameraFarClipPlane, CoSegmentGroup.Core)]
    public sealed class CoCameraFarClipPlane : CoTowardsSegment<Camera, float>
    {
        public override IEnumerator Build()
            => _component.CoFarClipPlane(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraFarClipPlane, CoSegmentGroup.Core)]
    public sealed class CoCameraFarClipPlaneBetween : CoBetweenSegment<Camera, float>
    {
        public override IEnumerator Build()
            => _component.CoFarClipPlane(_start, _target, GetTimer());
    }
    #endregion

    #region FieldOfView
    [Serializable, NamedReference("Towards", SegmentPath.CameraFieldOfView, CoSegmentGroup.Core)]
    public sealed class CoCameraFieldOfView : CoTowardsSegment<Camera, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 1e-05f, 180.0f - 1e-05f);

        public override IEnumerator Build()
            => _component.CoFieldOfView(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraFieldOfView, CoSegmentGroup.Core)]
    public sealed class CoCameraFieldOfViewBetween : CoBetweenSegment<Camera, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 1e-05f, 180.0f - 1e-05f);

        public override IEnumerator Build()
            => _component.CoFieldOfView(_start, _target, GetTimer());
    }
    #endregion

    #region OrthographicSize
    [Serializable, NamedReference("Towards", SegmentPath.CameraOrthographicSize, CoSegmentGroup.Core)]
    public sealed class CoCameraOrthographicSize : CoTowardsSegment<Camera, float>
    {
        public override IEnumerator Build()
            => _component.CoOrthographicSize(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraOrthographicSize, CoSegmentGroup.Core)]
    public sealed class CoCameraOrthographicSizeBetween : CoBetweenSegment<Camera, float>
    {
        public override IEnumerator Build()
            => _component.CoOrthographicSize(_start, _target, GetTimer());
    }
    #endregion

    #region PixelRect
    [Serializable, NamedReference("Towards", SegmentPath.CameraPixelRect, CoSegmentGroup.Core)]
    public sealed class CoCameraPixelRect : CoTowardsSegment<Camera, Rect>
    {
        public CoCameraPixelRect()
            => _target = new Rect(0.0f, 0.0f, 1.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoPixelRect(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraPixelRect, CoSegmentGroup.Core)]
    public sealed class CoCameraPixelRectBetween : CoBetweenSegment<Camera, Rect>
    {
        public CoCameraPixelRectBetween()
            => _target = new Rect(0.0f, 0.0f, 1.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoPixelRect(_start, _target, GetTimer());
    }
    #endregion

    #region Rect
    [Serializable, NamedReference("Towards", SegmentPath.CameraRect, CoSegmentGroup.Core)]
    public sealed class CoCameraRect : CoTowardsSegment<Camera, Rect>
    {
        public CoCameraRect()
            => _target = new Rect(0.0f, 0.0f, 1.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoRect(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.CameraRect, CoSegmentGroup.Core)]
    public sealed class CoCameraRectBetween : CoBetweenSegment<Camera, Rect>
    {
        public CoCameraRectBetween()
            => _target = new Rect(0.0f, 0.0f, 1.0f, 1.0f);

        public override IEnumerator Build()
            => _component.CoRect(_start, _target, GetTimer());
    }
    #endregion
}