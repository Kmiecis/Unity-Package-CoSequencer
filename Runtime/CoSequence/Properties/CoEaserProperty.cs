using System;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Easer")]
    public class CoEaserProperty : ICoEaserProperty
    {
        [SerializeField] private AnimationCurve _easer = AnimationCurve.EaseInOut(0.0f, 0.0f, 1.0f, 1.0f);

        public IEnumerator<float> Ease(IEnumerator<float> coroutine)
        {
            return Yield.Into(coroutine, _easer.Evaluate);
        }
    }
}