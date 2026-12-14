using UnityEditor;
using UnityEngine;

namespace Hackathon
{
    [CustomEditor(typeof(LevelCatalog))]
    public sealed class LevelCatalogEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var levels = serializedObject.FindProperty("levels");
            if (levels.arraySize != LevelCatalog.Count) levels.arraySize = LevelCatalog.Count;
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("№", GUILayout.Width(24));
                GUILayout.Label("Префаб", EditorStyles.boldLabel, GUILayout.ExpandWidth(true));
                GUILayout.Label("Скриншот", EditorStyles.boldLabel, GUILayout.ExpandWidth(true));
            }
            for (int i = 0; i < levels.arraySize; i++)
            {
                var entry = levels.GetArrayElementAtIndex(i);
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label((i + 1).ToString(), GUILayout.Width(24));
                    Field(entry.FindPropertyRelative("prefab"), typeof(GameObject));
                    Field(entry.FindPropertyRelative("screenshot"), typeof(Texture2D));
                }
            }
            serializedObject.ApplyModifiedProperties();
        }

        static void Field(SerializedProperty property, System.Type type)
        {
            var rect = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight, GUILayout.MinWidth(60));
            EditorGUI.ObjectField(rect, property, type, GUIContent.none);
        }
    }
}
