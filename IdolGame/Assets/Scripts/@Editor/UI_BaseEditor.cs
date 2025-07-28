#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System;
using System.Collections;

[CustomEditor(typeof(UI_Base), true)]
public class UI_BaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var uiBase = (UI_Base)target;
        var objectsField = typeof(UI_Base).GetField("_objects", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.FlattenHierarchy);
        if (objectsField != null)
        {
            var dict = objectsField.GetValue(uiBase) as IDictionary;
            if (dict != null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("[디버그] _objects 딕셔너리 내용:", EditorStyles.boldLabel);
                foreach (DictionaryEntry kvp in dict)
                {
                    var type = kvp.Key as Type;
                    var arr = kvp.Value as UnityEngine.Object[];
                    EditorGUILayout.LabelField($"{type?.Name ?? "null"} : {arr?.Length ?? 0}개");
                    if (arr != null)
                    {
                        EditorGUI.indentLevel++;
                        for (int i = 0; i < arr.Length; i++)
                        {
                            var obj = arr[i];
                            string objName = obj == null ? "null" : obj.name;
                            EditorGUILayout.LabelField($"[{i}] {objName}");
                        }
                        EditorGUI.indentLevel--;
                    }
                }
            }
            else
            {
                EditorGUILayout.LabelField("_objects 딕셔너리: null");
            }
        }
        else
        {
            EditorGUILayout.LabelField("_objects 필드 찾기 실패");
        }
    }
}
#endif 