using Common.Coroutines;
using System.Collections;
using UnityEditor;
using UnityEngine;

namespace CommonEditor.Coroutines
{
    public abstract class CoPreviewEditor : Editor
    {
        private bool _updating;

        protected abstract IEnumerator BuildPreview();

        public override void OnInspectorGUI()
        {
            TriggerEditorUpdate();

            if (GUILayout.Button("Play"))
            {
                if (Application.isPlaying)
                {
                    ((MonoBehaviour)target).StartCoroutine(BuildPreview());
                }
                else
                {
                    EditorCoroutines.StartCoroutine(BuildPreview());
                }
            }

            if (EditorCoroutines.IsPlaying)
            {
                if (GUILayout.Button("Stop All"))
                {
                    EditorCoroutines.StopAllCoroutines();
                }
            }

            base.OnInspectorGUI();
        }

        private void TriggerEditorUpdate()
        {
            if (!_updating)
            {
                EditorApplication.update += EditorApplication.QueuePlayerLoopUpdate;

                EditorApplication.QueuePlayerLoopUpdate();

                _updating = true;
            }
        }

        private void ClearEditorUpdate()
        {
            EditorApplication.update -= EditorApplication.QueuePlayerLoopUpdate;

            _updating = false;
        }

        protected virtual void OnDisable()
        {
            ClearEditorUpdate();
        }
    }
}
