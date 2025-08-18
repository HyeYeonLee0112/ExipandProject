using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class RenameWithParentAndCustomWordEditor : EditorWindow
{
    // V1 변수들
    string customWord = "Text";
    string removeWord = "remove"; // 떼야 하는 단어
    bool useParentNameV1 = true; // V1에서 부모이름 사용 여부
    
    // V2 변수들
    string[] prefixArray = { "UI", "Button", "Text" }; // 기본 배열
    int currentIndex = 0; // 현재 사용할 배열 인덱스
    string suffixWord = "Text"; // 뒤에 붙일 단어
    bool useParentNameV2 = true; // V2에서 부모이름 사용 여부
    
    // UI 상태
    bool showV2 = false; // V2 모드 표시 여부

    [MenuItem("Tools/오브젝트 일괄 이름 변경")]
    public static void ShowWindow()
    {
        GetWindow<RenameWithParentAndCustomWordEditor>("이름 변경");
    }

    void OnGUI()
    {
        GUILayout.Label("오브젝트 일괄 이름 변경 도구", EditorStyles.boldLabel);
        
        // 버전 선택
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("V1: 단일 단어", GUILayout.Width(120)))
        {
            showV2 = false;
        }
        if (GUILayout.Button("V2: 배열 접두사", GUILayout.Width(120)))
        {
            showV2 = true;
        }
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space();
        
        if (!showV2)
        {
            DrawV1UI();
        }
        else
        {
            DrawV2UI();
        }
    }
    
    void DrawV1UI()
    {
        GUILayout.Label("V1: 부모이름+커스텀단어", EditorStyles.boldLabel);
        useParentNameV1 = EditorGUILayout.Toggle("부모이름 사용", useParentNameV1);
        
        if (useParentNameV1)
        {
            removeWord = EditorGUILayout.TextField("떼야 하는 단어", removeWord);
        }
        
        customWord = EditorGUILayout.TextField("붙일 단어", customWord);

        if (GUILayout.Button("V1 이름 변경 실행"))
        {
            foreach (GameObject go in Selection.gameObjects)
            {
                if (go.transform.parent == null && useParentNameV1) continue;
                
                Undo.RecordObject(go, "이름 변경 V1");
                
                string newName;
                if (useParentNameV1)
                {
                    string parentName = go.transform.parent.name;
                    if (!string.IsNullOrEmpty(removeWord))
                    {
                        parentName = parentName.Replace(removeWord, "");
                    }
                    newName = $"{parentName}_{customWord}";
                }
                else
                {
                    newName = customWord;
                }
                
                go.name = newName;
            }
        }
    }
    
    void DrawV2UI()
    {
        GUILayout.Label("V2: 배열 접두사 + 부모이름", EditorStyles.boldLabel);
        
        // 배열 크기 설정
        int newSize = EditorGUILayout.IntField("배열 크기", prefixArray.Length);
        if (newSize != prefixArray.Length)
        {
            System.Array.Resize(ref prefixArray, newSize);
            // 배열 크기가 줄어들면 currentIndex 조정
            if (currentIndex >= prefixArray.Length)
            {
                currentIndex = 0;
            }
        }
        
        // 배열 요소들 입력
        GUILayout.Label("접두사 배열:");
        for (int i = 0; i < prefixArray.Length; i++)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label($"[{i}]", GUILayout.Width(30));
            prefixArray[i] = EditorGUILayout.TextField(prefixArray[i]);
            EditorGUILayout.EndHorizontal();
        }
        
        useParentNameV2 = EditorGUILayout.Toggle("부모이름 사용", useParentNameV2);
        
        if (useParentNameV2)
        {
            removeWord = EditorGUILayout.TextField("떼야 하는 단어", removeWord);
        }
        
        suffixWord = EditorGUILayout.TextField("뒤에 붙일 단어", suffixWord);
        
        // 현재 인덱스 표시
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label($"현재 인덱스: {currentIndex}");
        if (GUILayout.Button("다음 인덱스", GUILayout.Width(100)))
        {
            if (prefixArray.Length > 0)
            {
                currentIndex = (currentIndex + 1) % prefixArray.Length;
            }
        }
        EditorGUILayout.EndHorizontal();
        
        // 미리보기
        if (Selection.gameObjects.Length > 0 && prefixArray.Length > 0)
        {
            GUILayout.Label("미리보기:", EditorStyles.boldLabel);
            foreach (GameObject go in Selection.gameObjects)
            {
                if (useParentNameV2 && go.transform.parent == null) continue;
                
                string newName;
                if (useParentNameV2)
                {
                    string parentName = go.transform.parent.name;
                    if (!string.IsNullOrEmpty(removeWord))
                    {
                        parentName = parentName.Replace(removeWord, "");
                    }
                    newName = $"{prefixArray[currentIndex]}_{parentName}_{suffixWord}";
                }
                else
                {
                    newName = $"{prefixArray[currentIndex]}_{suffixWord}";
                }
                GUILayout.Label($"{go.name} → {newName}");
            }
        }
        
        EditorGUILayout.Space();
        
        // 실행 버튼들
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("현재 인덱스로 변경"))
        {
            RenameWithCurrentIndex();
        }
        if (GUILayout.Button("순차적으로 변경"))
        {
            RenameSequentially();
        }
        EditorGUILayout.EndHorizontal();
        
        if (GUILayout.Button("랜덤으로 변경"))
        {
            RenameRandomly();
        }
    }
    
    void RenameWithCurrentIndex()
    {
        if (prefixArray.Length == 0) return;
        
        foreach (GameObject go in Selection.gameObjects)
        {
            if (useParentNameV2 && go.transform.parent == null) continue;
            
            Undo.RecordObject(go, "이름 변경 V2");
            
            string newName;
            if (useParentNameV2)
            {
                string parentName = go.transform.parent.name;
                if (!string.IsNullOrEmpty(removeWord))
                {
                    parentName = parentName.Replace(removeWord, "");
                }
                newName = $"{prefixArray[currentIndex]}_{parentName}_{suffixWord}";
            }
            else
            {
                newName = $"{prefixArray[currentIndex]}_{suffixWord}";
            }
            
            go.name = newName;
        }
    }
    
    void RenameSequentially()
    {
        if (prefixArray.Length == 0) return;
        
        int index = 0;
        foreach (GameObject go in Selection.gameObjects)
        {
            if (useParentNameV2 && go.transform.parent == null) continue;
            
            Undo.RecordObject(go, "이름 변경 V2");
            
            string newName;
            if (useParentNameV2)
            {
                string parentName = go.transform.parent.name;
                if (!string.IsNullOrEmpty(removeWord))
                {
                    parentName = parentName.Replace(removeWord, "");
                }
                newName = $"{prefixArray[index]}_{parentName}_{suffixWord}";
            }
            else
            {
                newName = $"{prefixArray[index]}_{suffixWord}";
            }
            
            go.name = newName;
            index = (index + 1) % prefixArray.Length;
        }
    }
    
    void RenameRandomly()
    {
        if (prefixArray.Length == 0) return;
        
        foreach (GameObject go in Selection.gameObjects)
        {
            if (useParentNameV2 && go.transform.parent == null) continue;
            
            Undo.RecordObject(go, "이름 변경 V2");
            
            string newName;
            if (useParentNameV2)
            {
                string parentName = go.transform.parent.name;
                if (!string.IsNullOrEmpty(removeWord))
                {
                    parentName = parentName.Replace(removeWord, "");
                }
                int randomIndex = Random.Range(0, prefixArray.Length);
                newName = $"{prefixArray[randomIndex]}_{parentName}_{suffixWord}";
            }
            else
            {
                int randomIndex = Random.Range(0, prefixArray.Length);
                newName = $"{prefixArray[randomIndex]}_{suffixWord}";
            }
            
            go.name = newName;
        }
    }
} 