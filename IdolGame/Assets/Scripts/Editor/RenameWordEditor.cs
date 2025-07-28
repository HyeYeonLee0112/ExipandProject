using UnityEditor;
using UnityEngine;

public class RenameWithParentAndCustomWordEditor : EditorWindow
{
    string customWord = "Text";
    string removeWord = "remove"; // 떼야 하는 단어

    [MenuItem("Tools/오브젝트 일괄 이름 변경")]
    public static void ShowWindow()
    {
        GetWindow<RenameWithParentAndCustomWordEditor>("이름 변경");
    }

    void OnGUI()
    {
        GUILayout.Label("부모이름+커스텀단어", EditorStyles.boldLabel);
        customWord = EditorGUILayout.TextField("붙일 단어", customWord);
        removeWord = EditorGUILayout.TextField("떼야 하는 단어", removeWord);

        if (GUILayout.Button("이름 변경 실행"))
        {
            foreach (GameObject go in Selection.gameObjects)
            {
                if (go.transform.parent == null) continue;
                Undo.RecordObject(go, "이름 변경");
                string parentName = go.transform.parent.name.Replace(removeWord, "");
                go.name = $"{parentName}_{customWord}";
            }
        }
    }
} 