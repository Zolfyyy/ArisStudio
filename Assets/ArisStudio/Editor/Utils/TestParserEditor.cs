using ArisStudio.Utils;
using UnityEditor;
using UnityEngine;

namespace ArisStudio.Editors.Utils
{
    [CustomEditor(typeof(TestParser))]
    sealed class TestParserEditor : Editor
    {
        TestParser testParser => (TestParser)target;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            GUILayout.Space(5);

            if (GUILayout.Button("Test Out!"))
            {
                testParser.Test();
            }
        }
    }
}
