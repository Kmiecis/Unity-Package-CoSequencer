using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    #region Color
    [Serializable, NamedReference("Towards", SegmentPath.SpriteRendererColor, CoSegmentGroup.Core)]
    public sealed class CoSpriteRendererColor : CoTowardsSegment<SpriteRenderer, Color>
    {
        public CoSpriteRendererColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoColor(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.SpriteRendererColor, CoSegmentGroup.Core)]
    public sealed class CoSpriteRendererColorBetween : CoBetweenSegment<SpriteRenderer, Color>
    {
        public CoSpriteRendererColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoColor(_start, _target, GetTimer());
    }
    #endregion

    #region Fade
    [Serializable, NamedReference("Towards", SegmentPath.SpriteRendererFade, CoSegmentGroup.Core)]
    public sealed class CoSpriteRendererFade : CoTowardsSegment<SpriteRenderer, float>
    {
        public override void OnValidate()
            => _target = Mathf.Clamp(_target, 0.0f, 1.0f);
    
        public override IEnumerator Build()
            => _component.CoFade(_target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.SpriteRendererFade, CoSegmentGroup.Core)]
    public sealed class CoSpriteRendererFadeBetween : CoBetweenSegment<SpriteRenderer, float>
    {
        public override void OnValidate()
        {
            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFade(_start, _target, GetTimer());
    }
    #endregion

    #region Gradient
    [Serializable, NamedReference("Gradient", SegmentPath.SpriteRenderer, CoSegmentGroup.Core)]
    public sealed class CoSpriteRendererGradient : CoTowardsSegment<SpriteRenderer, Gradient>
    {
        public override IEnumerator Build()
            => _component.CoGradient(_target, GetTimer());
    }
    #endregion

    #region Size
    [Serializable, NamedReference("Towards/XY", SegmentPath.SpriteRendererSize, CoSegmentGroup.Core)]
    public sealed class CoSpriteRendererSize : CoTowardsSegment<SpriteRenderer, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoSize(_target, GetTimer());
    }

    [Serializable, NamedReference("Towards/X", SegmentPath.SpriteRendererSize, CoSegmentGroup.Core + 1)]
    public sealed class CoSpriteRendererSizeX : CoTowardsSegment<SpriteRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeX(_target, GetTimer());
    }
    
    [Serializable, NamedReference("Towards/Y", SegmentPath.SpriteRendererSize, CoSegmentGroup.Core + 2)]
    public sealed class CoSpriteRendererSizeY : CoTowardsSegment<SpriteRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeY(_target, GetTimer());
    }

    [Serializable, NamedReference("Between/XY", SegmentPath.SpriteRendererSize, CoSegmentGroup.Core)]
    public sealed class CoSpriteRendererSizeBetween : CoBetweenSegment<SpriteRenderer, Vector2>
    {
        public override IEnumerator Build()
            => _component.CoSize(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/X", SegmentPath.SpriteRendererSize, CoSegmentGroup.Core + 1)]
    public sealed class CoSpriteRendererSizeXBetween : CoBetweenSegment<SpriteRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeX(_start, _target, GetTimer());
    }

    [Serializable, NamedReference("Between/Y", SegmentPath.SpriteRendererSize, CoSegmentGroup.Core + 2)]
    public sealed class CoSpriteRendererSizeYBetween : CoBetweenSegment<SpriteRenderer, float>
    {
        public override IEnumerator Build()
            => _component.CoSizeY(_start, _target, GetTimer());
    }
    #endregion
}