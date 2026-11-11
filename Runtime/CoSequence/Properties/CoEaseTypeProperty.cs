using System;
using System.Collections.Generic;
using UnityEngine;

namespace Common.Coroutines
{
    [Serializable, NamedReference("Ease Type")]
    public class CoEaseTypeProperty : ICoEaserProperty
    {
        [SerializeField] private EEaserType _type = EEaserType.InOutSine;

        public IEnumerator<float> Ease(IEnumerator<float> coroutine)
        {
            return Yield.Into(coroutine, _type.ToEaser());
        }
    }
}