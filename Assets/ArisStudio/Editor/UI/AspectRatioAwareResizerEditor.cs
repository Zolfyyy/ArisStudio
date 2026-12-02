using ArisStudio.Utils.UI;
using UnityEditor;
using UnityEngine;

namespace ArisStudio.Editors.UI
{
    [CustomEditor(typeof(AspectRatioAwareResizer))]
    sealed class AspectRatioAwareResizerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AspectRatioAwareResizer.minAspectRatio)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AspectRatioAwareResizer.maxAspectRatio)));

            var sizeDeltaAxis = serializedObject.FindProperty(nameof(AspectRatioAwareResizer.sizeDeltaAxis));
            EditorGUILayout.PropertyField(sizeDeltaAxis);
            DrawSizeDelta(nameof(AspectRatioAwareResizer.minSizeDelta), "Min Size", sizeDeltaAxis.enumValueIndex);
            DrawSizeDelta(nameof(AspectRatioAwareResizer.maxSizeDelta), "Max Size", sizeDeltaAxis.enumValueIndex);

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawSizeDelta(string propertyName, string label, int axis)
        {
            var sizeDelta = serializedObject.FindProperty(propertyName);

            if (axis == 0 || axis == 1)
            {
                var component = sizeDelta.FindPropertyRelative(axis == 0 ? "x" : "y");
                EditorGUILayout.PropertyField(component, new GUIContent($"{label} {(axis == 0 ? "X" : "Y")}"));
                return;
            }

            EditorGUILayout.PropertyField(sizeDelta, new GUIContent(label));
        }
    }
}
