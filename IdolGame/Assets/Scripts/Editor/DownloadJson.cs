#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Networking;
using System.IO;
using System;

public class CustomWindow : EditorWindow
{
    //매우 중요!!!! 다운 로드해야 하는 데이터 시트 이름 넣기
    enum data
    {
        StoryData,
        SongData,
        SNSData,
        TutorialData,

        //개인 스토리 데이터
        ChohaData,
        JianData,
        YeonWooData,
        SeungYeonData,
        ChaHyunData,
        HeeNaData

    }

	[MenuItem("Custom/DownloadJson")] // 체크박스 창 열기
	private static void ShowWindow()
	{
		CustomWindow window = GetWindow<CustomWindow>("Download Json");
		window.minSize = new Vector2(420, 480);
		window.Show();
	}

    [MenuItem("Custom/Test Google Sheets URL")] // URL 테스트용 메뉴
    private static void TestGoogleSheetsUrl()
    {
        Debug.Log("[DownloadJson] 구글 시트 URL 테스트 시작");
        Debug.Log($"[DownloadJson] 기본 URL: {googleSheetsBaseUrl}");
        
        // 첫 번째 시트로 테스트
        string testSheetName = "StoryData";
        string testUrl = googleSheetsBaseUrl + "?sheet=" + testSheetName;
        Debug.Log($"[DownloadJson] 테스트 URL: {testUrl}");
        
        SaveSheetToJson(testSheetName);
    }


	bool[] isSelected = new bool[Enum.GetNames(typeof(data)).Length];
	Vector2 _scroll;

	private void OnEnable()
	{
		// enum 변경 시 길이 동기화
		var names = Enum.GetNames(typeof(data));
		if (isSelected == null || isSelected.Length != names.Length)
			isSelected = new bool[names.Length];
	}

	private void OnGUI()
	{
		EditorGUILayout.Space();
		EditorGUILayout.LabelField("다운로드할 Google 시트를 선택하세요", EditorStyles.boldLabel);
		EditorGUILayout.Space();

		// Select/Clear All
		EditorGUILayout.BeginHorizontal();
		if (GUILayout.Button("전체 선택"))
		{
			for (int i = 0; i < isSelected.Length; i++) isSelected[i] = true;
		}
		if (GUILayout.Button("전체 해제"))
		{
			for (int i = 0; i < isSelected.Length; i++) isSelected[i] = false;
		}
		EditorGUILayout.EndHorizontal();

		EditorGUILayout.Space();

		// Enum 목록 토글 렌더
		string[] names = Enum.GetNames(typeof(data));
		_scroll = EditorGUILayout.BeginScrollView(_scroll);
		for (int i = 0; i < names.Length; i++)
		{
			EditorGUILayout.BeginHorizontal();
			isSelected[i] = EditorGUILayout.ToggleLeft(names[i], isSelected[i]);
			EditorGUILayout.EndHorizontal();
		}
		EditorGUILayout.EndScrollView();

		EditorGUILayout.Space();
		if (GUILayout.Button("선택 항목 다운로드", GUILayout.Height(32)))
		{
			DownloadSelected(names);
		}
	}

	private void DownloadSelected(string[] names)
	{
		if (names == null || names.Length == 0) return;

		try
		{
			for (int i = 0; i < names.Length; i++)
			{
				if (!isSelected[i]) continue;
				SaveSheetToJson(names[i]);
			}
			EditorUtility.DisplayDialog("Download Json", "선택된 시트 다운로드가 완료되었습니다.", "OK");
		}
		catch (Exception e)
		{
			Debug.LogError($"[DownloadJson] 다운로드 중 오류: {e.Message}\n{e.StackTrace}");
			EditorUtility.DisplayDialog("Download Json", "다운로드 중 오류가 발생했습니다. 콘솔을 확인하세요.", "OK");
		}
	}

    private static string JsonPath = "2Data/Json";
    private const string googleSheetsBaseUrl =
        "https://script.google.com/macros/s/AKfycbwm61DxwuMUZZckzDj8Z3k1XVg52vuwYCqj36ccsLSk-RacSm9UddI-jW8-v0OHtms_/exec";
        
    
    public static void SaveSheetToJson(string sheetName)
    {
        string url = googleSheetsBaseUrl + "?sheet=" + sheetName;
        Debug.Log($"[DownloadJson] 시트 '{sheetName}' 다운로드 시작");
        Debug.Log($"[DownloadJson] 요청 URL: {url}");

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            var operation = request.SendWebRequest();

            while(operation.isDone == false)
            {
                //다 다운 될때까지 수동 대기
            }

            //요청이 성공적인지 체크
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[DownloadJson] {sheetName} 로드 실패:");
                Debug.LogError($"  - 오류: {request.error}");
                Debug.LogError($"  - 응답 코드: {request.responseCode}");
                Debug.LogError($"  - 응답 내용: {request.downloadHandler.text}");
                return;
            }

            string jsonData = request.downloadHandler.text;
            Debug.Log($"[DownloadJson] {sheetName} 응답 받음 (길이: {jsonData.Length})");
            
            //데이터를 스트링으로 잘 변환했는지(빈 문자열이 아닌지)
            if (string.IsNullOrEmpty(jsonData))
            {
                Debug.LogError($"[DownloadJson] {sheetName} 로드 실패: 데이터 없음");
                return;
            }

            // JSON 데이터의 첫 200자만 로그로 출력 (디버깅용)
            string preview = jsonData.Length > 200 ? jsonData.Substring(0, 200) + "..." : jsonData;
            Debug.Log($"[DownloadJson] {sheetName} 데이터 미리보기: {preview}");

            string path = Path.Combine(Application.dataPath, $"Resources/{JsonPath}/{sheetName}.json"); // 저장 경로
            
            // 디렉토리가 없으면 생성
            string directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                Debug.Log($"[DownloadJson] 디렉토리 생성: {directory}");
            }
            
            // JSON 구조 통일: "sheetName"을 "data"로 변경
            string processedJsonData = jsonData;
            if (jsonData.Contains("\"sheetName\""))
            {
                processedJsonData = jsonData.Replace("\"sheetName\"", "\"data\"");
                Debug.Log($"[DownloadJson] {sheetName} JSON 키 이름 변경: sheetName -> data");
            }
            
            File.WriteAllText(path, processedJsonData); // 로컬 파일 저장
            Debug.Log($"[DownloadJson] {sheetName} 저장 완료: {path}");
        }

    }
}
#endif