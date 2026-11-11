using Common.Coroutines;
using System.Collections;
using UnityEditor;

namespace CommonEditor.Coroutines
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(CoSequenceBase), true)]
    public class CoSequenceBaseEditor : CoPreviewEditor
    {
        protected override IEnumerator BuildPreview()
            => ((CoSequenceBase)target).Build();
    }
}
