using ArisStudio.Utils;
using UnityEditor;
using UnityEngine;

namespace ArisStudio.Editors.Utils
{
    [CustomEditor(typeof(ScreenshotUtility))]
    sealed class ScreenshotUtilityEditor : Editor
    {
        ScreenshotUtility screenshotUtility => (ScreenshotUtility)target;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            GUILayout.Space(5);

            if (GUILayout.Button("Take Screenshot"))
            {
                screenshotUtility.TakeScreenshot();
            }
        }
    }
}
