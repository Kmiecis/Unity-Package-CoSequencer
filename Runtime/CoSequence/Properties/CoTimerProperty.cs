using System;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Timer")]
    public class CoTimerProperty : ICoTimerProperty
    {
        [SerializeField] private float _duration = 1.0f;

        public IEnumerator<float> GetTimer()
        {
            return Yield.TimeNormalized(_duration);
        }
    }
}