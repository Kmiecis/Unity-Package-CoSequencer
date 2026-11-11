using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Common.Coroutines
{
    [Serializable]
    public abstract class CoSegment : ICoSegment
    {
        public abstract IEnumerator Build();

        public virtual void OnValidate()
        {
        }
    }

    [Serializable]
    public abstract class CoTimedSegment : CoSegment
    {
        [SerializeReference, SelectableReference]
        protected ICoSegmentProperty[] _properties = { new CoTimerProperty() };

        public ICoSegmentProperty[] Properties
        {
            get => _properties;
            set => _properties = value;
        }

        protected IEnumerator<float> GetTimer()
            => _properties.GetTimer();
    }

    public abstract class CoTowardsSegment<TComponent, TValue> : CoTimedSegment
    {
        [SerializeField] protected TComponent _component;
        [SerializeField] protected TValue _target;

        public TComponent Component
        {
            get => _component;
            set => _component = value;
        }

        public TValue Target
        {
            get => _target;
            set => _target = value;
        }
    }

    public abstract class CoBetweenSegment<TComponent, TValue> : CoTimedSegment
    {
        [SerializeField] protected TComponent _component;
        [SerializeField] protected TValue _start;
        [SerializeField] protected TValue _target;

        public TComponent Component
        {
            get => _component;
            set => _component = value;
        }

        public TValue Start
        {
            get => _start;
            set => _start = value;
        }

        public TValue Target
        {
            get => _target;
            set => _target = value;
        }
    }

    public abstract class CoConsumerSegment<TValue> : CoTimedSegment
    {
        [SerializeField] protected UnityEvent<TValue> _consumer = new UnityEvent<TValue>();
        [SerializeField] protected TValue _start;
        [SerializeField] protected TValue _target;

        public UnityEvent<TValue> Consumer
        {
            get => _consumer;
        }

        public TValue Start
        {
            get => _start;
            set => _start = value;
        }

        public TValue Target
        {
            get => _target;
            set => _target = value;
        }
    }
}
