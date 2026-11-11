using Common.Coroutines;
using System;
using System.Collections;
using UnityEditor;

namespace CommonEditor.Coroutines
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(SegmentBehaviour))]
    [Obsolete("Use CoSequence instead")]
    public class SegmentBehaviourEditor : CoPreviewEditor
    {
        protected override IEnumerator BuildPreview()
            => ((SegmentBehaviour)target).Build();
    }
}