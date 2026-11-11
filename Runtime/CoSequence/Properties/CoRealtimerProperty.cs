using System;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Realtimer")]
    public class CoRealtimerProperty : ICoTimerProperty
    {
        [SerializeField] private float _duration;

        public IEnumerator<float> GetTimer()
        {
            return Yield.RealtimeNormalized(_duration);
        }
    }
}