using ArisStudio.Utils.UI;
using UnityEditor;

namespace ArisStudio.Editors.UI
{
    [CustomEditor(typeof(AspectRatioAwareLayoutGroupAdjuster))]
    sealed class AspectRatioAwareLayoutGroupAdjusterEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AspectRatioAwareLayoutGroupAdjuster.minAspectRatio)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AspectRatioAwareLayoutGroupAdjuster.maxAspectRatio)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AspectRatioAwareLayoutGroupAdjuster.layoutGroupProperty)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AspectRatioAwareLayoutGroupAdjuster.minValue)));
            EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(AspectRatioAwareLayoutGroupAdjuster.maxValue)));

            serializedObject.ApplyModifiedProperties();
        }
    }
}
