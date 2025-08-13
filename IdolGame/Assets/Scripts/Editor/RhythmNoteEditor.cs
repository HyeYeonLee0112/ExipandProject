using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class RhythmNoteEditor : EditorWindow
{
    private AudioClip currentAudioClip;
    private float currentTime = 0f;
    private bool isPlaying = false;
    private float playSpeed = 1f;
    
    private List<NoteData> notes = new List<NoteData>();
    //private int selectedLane = 0;
    private int laneCount = 4; // 레인 개수 (S, D, J, K)
    
    private Vector2 scrollPosition; // 스크롤 위치
    private float timelineHeight = 100f; // 타임라인 높이
    //private float laneHeight = 50f; // 레인 높이
    
    [MenuItem("Tools/리듬 노트 에디터")]
    public static void ShowWindow()
    {
        GetWindow<RhythmNoteEditor>("리듬 노트 에디터");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("Rhythm Note Editor", EditorStyles.boldLabel);
        
        // 오디오 클립 선택
        EditorGUILayout.BeginHorizontal();
        currentAudioClip = (AudioClip)EditorGUILayout.ObjectField("Audio Clip", currentAudioClip, typeof(AudioClip), false);
        if (GUILayout.Button("음악 로드", GUILayout.Width(100)))
        {
            LoadAudioClip();
        }
        EditorGUILayout.EndHorizontal();
        
        if (currentAudioClip == null)
        {
            EditorGUILayout.HelpBox("오디오 클립을 선택해주세요.", MessageType.Warning);
            return;
        }
        
        // 재생 컨트롤
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button(isPlaying ? "Pause" : "Play", GUILayout.Width(60)))
        {
            TogglePlayback();
        }
        if (GUILayout.Button("Stop", GUILayout.Width(60)))
        {
            StopPlayback();
        }
        playSpeed = EditorGUILayout.Slider("Speed", playSpeed, 0.1f, 2f);
        EditorGUILayout.EndHorizontal();
        
        // 현재 시간 표시
        GUILayout.Label($"Current Time: {currentTime:F2}s / {currentAudioClip.length:F2}s");
        
        // 키보드 입력 안내
        EditorGUILayout.HelpBox("재생 중에 S, D, J, K 키를 눌러서 노트를 생성하세요.", MessageType.Info);
        
        // 타임라인
        DrawTimeline();
        
        // 레인 정보
        DrawLanes();
        
        // 저장/로드 버튼
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save Pattern", GUILayout.Width(100)))
        {
            SavePattern();
        }
        if (GUILayout.Button("Load Pattern", GUILayout.Width(100)))
        {
            LoadPattern();
        }
        if (GUILayout.Button("Clear All", GUILayout.Width(100)))
        {
            ClearAllNotes();
        }
        EditorGUILayout.EndHorizontal();
        
        // 노트 리스트
        DrawNoteList();
        
        // 키보드 입력 처리 (OnGUI 내에서)
        if (isPlaying)
        {
            HandleKeyboardInput();
        }
    }
    
    private void LoadAudioClip()
    {
        string path = EditorUtility.OpenFilePanel("Select Audio File", "Assets/Resources/3Sounds/Song", "mp3,wav");
        if (!string.IsNullOrEmpty(path))
        {
            string relativePath = path.Replace(Application.dataPath, "Assets");
            currentAudioClip = AssetDatabase.LoadAssetAtPath<AudioClip>(relativePath);
            
            // AudioSource 업데이트
            if (audioSource != null)
            {
                audioSource.clip = currentAudioClip;
                currentTime = 0f;
                audioSource.time = 0f;
            }
        }
    }
    
    private AudioSource audioSource;
    
    private void TogglePlayback()
    {
        if (audioSource == null)
        {
            // 임시 GameObject 생성하여 AudioSource 추가
            GameObject tempGO = new GameObject("TempAudioPlayer");
            audioSource = tempGO.AddComponent<AudioSource>();
            audioSource.clip = currentAudioClip;
            audioSource.playOnAwake = false;
        }
        
        isPlaying = !isPlaying;
        if (isPlaying)
        {
            audioSource.time = currentTime;
            audioSource.Play();
            EditorApplication.update += UpdatePlayback;
        }
        else
        {
            audioSource.Pause();
            EditorApplication.update -= UpdatePlayback;
        }
    }
    
    private void StopPlayback()
    {
        isPlaying = false;
        currentTime = 0f;
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.time = 0f;
        }
        EditorApplication.update -= UpdatePlayback;
    }
    
    private void UpdatePlayback()
    {
        if (isPlaying && audioSource != null && audioSource.clip != null)
        {
            currentTime = audioSource.time;
            if (currentTime >= audioSource.clip.length)
            {
                currentTime = 0f;
                audioSource.time = 0f;
            }
            
            Repaint();
        }
    }
    
    private void HandleKeyboardInput()
    {
        // 키보드 이벤트 처리 - null 체크 추가
        Event e = Event.current;
        if (e == null) return;
        
        if (e.type == EventType.KeyDown)
        {
            switch (e.keyCode)
            {
                case KeyCode.S:
                    AddNoteAtLane(0);
                    break;
                case KeyCode.D:
                    AddNoteAtLane(1);
                    break;
                case KeyCode.J:
                    AddNoteAtLane(2);
                    break;
                case KeyCode.K:
                    AddNoteAtLane(3);
                    break;
            }
        }
    }
    
    private void AddNoteAtLane(int lane)
    {
        NoteData newNote = new NoteData
        {
            time = currentTime,
            lane = lane,
            type = "normal",
            duration = 0f
        };
        
        notes.Add(newNote);
        notes.Sort((a, b) => a.time.CompareTo(b.time));
        
        Debug.Log($"노트 추가: 시간 {currentTime:F2}s, 레인 {lane}");
    }
    
    private void DrawTimeline()
    {
        Rect timelineRect = GUILayoutUtility.GetRect(position.width, timelineHeight);
        GUI.Box(timelineRect, "Timeline");
        
        // 시간 마커
        float pixelsPerSecond = timelineRect.width / currentAudioClip.length;
        for (int i = 0; i <= currentAudioClip.length; i++)
        {
            float x = timelineRect.x + (i * pixelsPerSecond);
            GUI.DrawTexture(new Rect(x, timelineRect.y, 1, timelineRect.height), EditorGUIUtility.whiteTexture);
            if (i % 5 == 0)
            {
                GUI.Label(new Rect(x + 2, timelineRect.y, 50, 20), i.ToString());
            }
        }
        
        // 현재 시간 마커
        float currentX = timelineRect.x + (currentTime * pixelsPerSecond);
        GUI.color = Color.red;
        GUI.DrawTexture(new Rect(currentX - 2, timelineRect.y, 4, timelineRect.height), EditorGUIUtility.whiteTexture);
        GUI.color = Color.white;
    }
    
    private void DrawLanes()
    {
        GUILayout.Label("Lanes:", EditorStyles.boldLabel);
        string[] laneKeys = { "S", "D", "J", "K" };
        
        for (int i = 0; i < laneCount; i++)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label($"Lane {i} ({laneKeys[i]})", GUILayout.Width(80));
            
            // 해당 레인의 노트 개수 표시
            int noteCount = 0;
            foreach (var note in notes)
            {
                if (note.lane == i) noteCount++;
            }
            GUILayout.Label($"Notes: {noteCount}", GUILayout.Width(100));
            
            EditorGUILayout.EndHorizontal();
        }
    }
    

    
    private void DrawNoteList()
    {
        GUILayout.Label("Notes:", EditorStyles.boldLabel);
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(200));
        
        for (int i = 0; i < notes.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label($"{i}: Time={notes[i].time:F2}s, Lane={notes[i].lane}, Type={notes[i].type}");
            
            if (GUILayout.Button("Delete", GUILayout.Width(60)))
            {
                notes.RemoveAt(i);
                break;
            }
            EditorGUILayout.EndHorizontal();
        }
        
        EditorGUILayout.EndScrollView();
    }
    
    private void SavePattern()
    {
        if (currentAudioClip == null) return;
        
        string path = EditorUtility.SaveFilePanel("Save Note Pattern", "Assets/Resources/2Data/Json", 
            $"{currentAudioClip.name}_pattern", "json");
        
        if (!string.IsNullOrEmpty(path))
        {
            NotePatternData pattern = new NotePatternData
            {
                songID = 1, // 임시 ID
                songName = currentAudioClip.name,
                notes = notes
            };
            
            string json = JsonUtility.ToJson(pattern, true);
            File.WriteAllText(path, json);
            Debug.Log($"Note pattern saved to: {path}");
        }
    }
    
    private void LoadPattern()
    {
        string path = EditorUtility.OpenFilePanel("Load Note Pattern", "Assets/Resources/2Data/Json", "json");
        if (!string.IsNullOrEmpty(path))
        {
            string json = File.ReadAllText(path);
            NotePatternData pattern = JsonUtility.FromJson<NotePatternData>(json);
            notes = pattern.notes;
            Debug.Log($"Note pattern loaded from: {path}");
        }
    }
    
    private void ClearAllNotes()
    {
        notes.Clear();
    }
    
    private void OnDestroy()
    {
        // 에디터 창이 닫힐 때 AudioSource 정리
        if (audioSource != null)
        {
            audioSource.Stop();
            DestroyImmediate(audioSource.gameObject);
        }
        EditorApplication.update -= UpdatePlayback;
    }
}