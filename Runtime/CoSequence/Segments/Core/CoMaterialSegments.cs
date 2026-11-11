using System;
using System.Collections;
using UnityEngine;

namespace Common.Coroutines
{
    public abstract class CoMaterialTowards<T> : CoTowardsSegment<Material, T>
    {
        [SerializeField] protected string _property;

        protected int PropertyId
            => Shader.PropertyToID(_property);
    }

    public abstract class CoMaterialBetween<T> : CoBetweenSegment<Material, T>
    {
        [SerializeField] protected string _property;

        protected int PropertyId
            => Shader.PropertyToID(_property);
    }

    #region Color
    [Serializable, NamedReference("Towards", SegmentPath.MaterialColor, CoSegmentGroup.Core)]
    public sealed class CoMaterialColor : CoMaterialTowards<Color>
    {
        public CoMaterialColor()
            => _target = Color.white;

        public override IEnumerator Build()
            => _component.CoColor(PropertyId, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.MaterialColor, CoSegmentGroup.Core)]
    public sealed class CoMaterialColorBetween : CoMaterialBetween<Color>
    {
        public CoMaterialColorBetween()
        {
            _start = Color.white;
            _target = Color.white;
        }

        public override IEnumerator Build()
            => _component.CoColor(PropertyId, _start, _target, GetTimer());
    }
    #endregion

    #region Fade
    [Serializable, NamedReference("Towards", SegmentPath.MaterialFade, CoSegmentGroup.Core)]
    public sealed class CoMaterialFade : CoMaterialTowards<float>
    {
        public override void OnValidate()
        {
            base.OnValidate();

            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFade(PropertyId, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.MaterialFade, CoSegmentGroup.Core)]
    public sealed class CoMaterialFadeBetween : CoMaterialBetween<float>
    {
        public override void OnValidate()
        {
            base.OnValidate();

            _start = Mathf.Clamp(_start, 0.0f, 1.0f);
            _target = Mathf.Clamp(_target, 0.0f, 1.0f);
        }

        public override IEnumerator Build()
            => _component.CoFade(PropertyId, _start, _target, GetTimer());
    }
    #endregion

    #region Gradient
    [Serializable, NamedReference("Gradient", SegmentPath.Material, CoSegmentGroup.Core)]
    public sealed class CoMaterialGradient : CoMaterialTowards<Gradient>
    {
        public override IEnumerator Build()
            => _component.CoGradient(PropertyId, _target, GetTimer());
    }
    #endregion

    #region Float
    [Serializable, NamedReference("Towards", SegmentPath.MaterialFloat, CoSegmentGroup.Core)]
    public sealed class CoMaterialFloat : CoMaterialTowards<float>
    {
        public override IEnumerator Build()
            => _component.CoFloat(PropertyId, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.MaterialFloat, CoSegmentGroup.Core)]
    public sealed class CoMaterialFloatBetween : CoMaterialBetween<float>
    {
        public override IEnumerator Build()
            => _component.CoFloat(PropertyId, _start, _target, GetTimer());
    }
    #endregion

    #region Tiling
    [Serializable, NamedReference("Towards", SegmentPath.MaterialTiling, CoSegmentGroup.Core)]
    public sealed class CoMaterialTiling : CoMaterialTowards<Vector2>
    {
        public override IEnumerator Build()
            => _component.CoTiling(PropertyId, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.MaterialTiling, CoSegmentGroup.Core)]
    public sealed class CoMaterialTilingBetween : CoMaterialBetween<Vector2>
    {
        public override IEnumerator Build()
            => _component.CoTiling(PropertyId, _start, _target, GetTimer());
    }
    #endregion

    #region Offset
    [Serializable, NamedReference("Towards", SegmentPath.MaterialOffset, CoSegmentGroup.Core)]
    public sealed class CoMaterialOffset : CoMaterialTowards<Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffset(PropertyId, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.MaterialOffset, CoSegmentGroup.Core)]
    public sealed class CoMaterialOffsetBetween : CoMaterialBetween<Vector2>
    {
        public override IEnumerator Build()
            => _component.CoOffset(PropertyId, _start, _target, GetTimer());
    }
    #endregion

    #region Vector
    [Serializable, NamedReference("Towards", SegmentPath.MaterialVector, CoSegmentGroup.Core)]
    public sealed class CoMaterialVector : CoMaterialTowards<Vector4>
    {
        public override IEnumerator Build()
            => _component.CoVector(PropertyId, _target, GetTimer());
    }

    [Serializable, NamedReference("Between", SegmentPath.MaterialVector, CoSegmentGroup.Core)]
    public sealed class CoMaterialVectorBetween : CoMaterialBetween<Vector4>
    {
        public override IEnumerator Build()
            => _component.CoVector(PropertyId, _start, _target, GetTimer());
    }
    #endregion
}