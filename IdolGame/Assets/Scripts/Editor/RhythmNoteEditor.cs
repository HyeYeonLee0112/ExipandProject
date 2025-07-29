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
    
    private List<RythmNoteData> notes = new List<RythmNoteData>();
    private int selectedLane = 0;
    private int laneCount = 4;
    
    private Vector2 scrollPosition;
    private float timelineHeight = 100f;
    private float laneHeight = 50f;
    
    [MenuItem("Tools/Rhythm Note Editor")]
    public static void ShowWindow()
    {
        GetWindow<RhythmNoteEditor>("Rhythm Note Editor");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("Rhythm Note Editor", EditorStyles.boldLabel);
        
        // 오디오 클립 선택
        EditorGUILayout.BeginHorizontal();
        currentAudioClip = (AudioClip)EditorGUILayout.ObjectField("Audio Clip", currentAudioClip, typeof(AudioClip), false);
        if (GUILayout.Button("Load Audio", GUILayout.Width(100)))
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
        
        // 타임라인
        DrawTimeline();
        
        // 레인별 노트 배치
        DrawLanes();
        
        // 노트 추가 버튼
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Note", GUILayout.Width(100)))
        {
            AddNote();
        }
        selectedLane = EditorGUILayout.IntSlider("Lane", selectedLane, 0, laneCount - 1);
        EditorGUILayout.EndHorizontal();
        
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
    }
    
    private void LoadAudioClip()
    {
        string path = EditorUtility.OpenFilePanel("Select Audio File", "Assets/Resources/3Sounds/Song", "mp3,wav");
        if (!string.IsNullOrEmpty(path))
        {
            string relativePath = path.Replace(Application.dataPath, "Assets");
            currentAudioClip = AssetDatabase.LoadAssetAtPath<AudioClip>(relativePath);
        }
    }
    
    private void TogglePlayback()
    {
        isPlaying = !isPlaying;
        if (isPlaying)
        {
            EditorApplication.update += UpdatePlayback;
        }
        else
        {
            EditorApplication.update -= UpdatePlayback;
        }
    }
    
    private void StopPlayback()
    {
        isPlaying = false;
        currentTime = 0f;
        EditorApplication.update -= UpdatePlayback;
    }
    
    private void UpdatePlayback()
    {
        if (isPlaying && currentAudioClip != null)
        {
            currentTime += Time.deltaTime * playSpeed;
            if (currentTime >= currentAudioClip.length)
            {
                currentTime = 0f;
            }
            Repaint();
        }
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
        for (int i = 0; i < laneCount; i++)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label($"Lane {i}", GUILayout.Width(60));
            
            Rect laneRect = GUILayoutUtility.GetRect(position.width - 80, laneHeight);
            GUI.Box(laneRect, "");
            
            // 해당 레인의 노트들 그리기
            foreach (var note in notes)
            {
                if (note.lane == i)
                {
                    float noteX = laneRect.x + (note.time / currentAudioClip.length) * laneRect.width;
                    float noteWidth = 20f;
                    Rect noteRect = new Rect(noteX - noteWidth/2, laneRect.y + 5, noteWidth, laneRect.height - 10);
                    
                    GUI.color = selectedLane == i ? Color.yellow : Color.blue;
                    GUI.Box(noteRect, "");
                    GUI.color = Color.white;
                }
            }
            
            EditorGUILayout.EndHorizontal();
        }
    }
    
    private void AddNote()
    {
        RythmNoteData newNote = new RythmNoteData
        {
            time = currentTime,
            lane = selectedLane,
            type = "normal",
            duration = 0f
        };
        
        notes.Add(newNote);
        notes.Sort((a, b) => a.time.CompareTo(b.time));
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
}