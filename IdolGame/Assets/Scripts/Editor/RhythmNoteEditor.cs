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
    private float audioVolume = 0.5f; // 오디오 볼륨 (0.0 ~ 1.0) - 기본값 0.5
    
    private List<NoteData> notes = new List<NoteData>();
    // private int laneCount = 4; // 레인 개수 (S, D, J, K) - 사용하지 않음

    // 실행 취소/다시 실행을 위한 스택
    private Stack<List<NoteData>> undoStack = new Stack<List<NoteData>>();
    private Stack<List<NoteData>> redoStack = new Stack<List<NoteData>>();

    // 인게임 노트 체류 시간 설정
    private float noteTravelTime = 0.28f; // 노트가 생성부터 판정선까지 도달하는 시간 (초) - 기본 0.28초
    private float noteSpawnOffset = 0.2f; // 노트 생성 시간 오프셋 (판정 시간보다 앞서 생성)

    // BPM 관련 설정
    private float songBPM = 120f; // 기본 BPM
    private bool useBPMNormalization = true; // BPM 정규화 사용 여부 (기본값 true)
    private float beatSnap = 0.25f; // 박자 스냅 (1/4박자 = 0.25)
    private SongData currentSongData; // 현재 선택된 곡 데이터

    private float timelineHeight = 100f; // 타임라인 높이
    private Vector2 noteViewerScrollPosition; // 노트 뷰어 스크롤 위치
    private float noteViewerHeight = 300f; // 노트 뷰어 높이
    private float noteViewerZoom = 1f; // 노트 뷰어 줌 레벨
    private Rect noteViewerRect; // 노트 뷰어 영역
    
    // 현재 로드된 JSON 파일 정보
    private string currentJsonFileName = ""; // 현재 로드된 JSON 파일명
 

    
    [MenuItem("Tools/리듬 노트 에디터")]
    public static void ShowWindow()
    {
        GetWindow<RhythmNoteEditor>("리듬 노트 에디터");
    }
    
    private void OnEnable()
    {
        // 에디터 창이 열릴 때 기본 설정 로드
        LoadDefaultAudioAndPattern();
        LoadBPMFromSongData();
        
        // JSON 파일명 초기화 (아무 파일도 로드되지 않은 상태)
        currentJsonFileName = "";
        
        // 스크롤 위치를 맨 아래(시작 부분)로 초기화
        ResetScrollToBottom();
    }
    
    private void OnGUI()
    {
        GUILayout.Label("Rhythm Note Editor", EditorStyles.boldLabel);
        
        // 왼쪽 패널
        EditorGUILayout.BeginVertical(GUILayout.Width(300));
        DrawLeftPanel();
        EditorGUILayout.EndVertical();

        // 키보드 입력 처리 (OnGUI 내에서)
        HandleKeyboardInput();
    }

    private void DrawLeftPanel()
    {
        // 오디오 클립 선택
        EditorGUILayout.BeginHorizontal();
        AudioClip previousClip = currentAudioClip;
        currentAudioClip = (AudioClip)EditorGUILayout.ObjectField("Audio Clip", currentAudioClip, typeof(AudioClip), false);
        if (GUILayout.Button("음악 로드", GUILayout.Width(100)))
        {
            LoadAudioClip();
        }
        EditorGUILayout.EndHorizontal();

        // 오디오 클립이 변경되었을 때 SongData 자동 로드
        if (currentAudioClip != null && currentAudioClip != previousClip)
        {
            LoadSongDataFromAudioClip();
        }
        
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
        float newSpeed = EditorGUILayout.Slider($"Speed ({playSpeed:F2}x)", playSpeed, 0.25f, 3f);
        if (Mathf.Abs(newSpeed - playSpeed) > 0.01f)
        {
            playSpeed = newSpeed;
            // 재생 중일 때 실시간으로 스피드 적용
            if (isPlaying && audioSource != null)
            {
                audioSource.pitch = playSpeed;
            }
        }
        
        // 스피드 조절 버튼들
        if (GUILayout.Button("0.5x", GUILayout.Width(40)))
        {
            playSpeed = 0.5f;
            if (isPlaying && audioSource != null)
            {
                audioSource.pitch = playSpeed;
            }
        }
        if (GUILayout.Button("1.0x", GUILayout.Width(40)))
        {
            playSpeed = 1f;
            if (isPlaying && audioSource != null)
            {
                audioSource.pitch = playSpeed;
            }
        }
        if (GUILayout.Button("1.5x", GUILayout.Width(40)))
        {
            playSpeed = 1.5f;
            if (isPlaying && audioSource != null)
            {
                audioSource.pitch = playSpeed;
            }
        }
        if (GUILayout.Button("2.0x", GUILayout.Width(40)))
        {
            playSpeed = 2f;
            if (isPlaying && audioSource != null)
            {
                audioSource.pitch = playSpeed;
            }
        }
        EditorGUILayout.EndHorizontal();
        
        // 스피드 조절 도움말
        EditorGUILayout.HelpBox("스피드 조절: 슬라이더 또는 버튼 사용\n키보드: Shift++ (증가), - (감소), 0 (리셋)", MessageType.Info);
        
        // 볼륨 조절
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Volume:", GUILayout.Width(60));
        float newVolume = EditorGUILayout.Slider(audioVolume, 0f, 1f, GUILayout.ExpandWidth(true));
        if (Mathf.Abs(newVolume - audioVolume) > 0.01f)
        {
            audioVolume = newVolume;
            if (audioSource != null)
            {
                audioSource.volume = audioVolume;
            }
        }
        EditorGUILayout.EndHorizontal();
        
        // 현재 시간 표시 및 재생 위치 조절
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label($"Current Time: {currentTime:F2}s / {currentAudioClip.length:F2}s", GUILayout.Width(200));
        EditorGUILayout.EndHorizontal();
        
        // 재생 위치 조절 스크롤바
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("재생 위치:", GUILayout.Width(80));
        float newTime = EditorGUILayout.Slider(currentTime, 0f, currentAudioClip.length, GUILayout.ExpandWidth(true));
        EditorGUILayout.EndHorizontal();
        
        // 재생 위치가 변경되었을 때 AudioSource 업데이트
        if (Mathf.Abs(newTime - currentTime) > 0.01f)
        {
            currentTime = newTime;
            if (audioSource != null)
            {
                audioSource.time = currentTime;
            }
        }
        
        // 키보드 입력 안내
        EditorGUILayout.HelpBox("재생 중에 S, D, J, K 키를 눌러서 노트를 생성하세요.\nSpace: 재생/정지, Ctrl+Z: 실행 취소, Ctrl+Y: 다시 실행\n←/→: 1초 이동, Ctrl+←/→: 5초 이동, Home/End: 처음/끝\n↑/↓: 볼륨 조절", MessageType.Info);
        
        // 현재 로드된 JSON 파일 정보 및 로드 기능
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("JSON 패턴 데이터", EditorStyles.boldLabel);
        
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("패턴 파일:", GUILayout.Width(80));
        
        if (string.IsNullOrEmpty(currentJsonFileName))
        {
            GUILayout.Label("로드되지 않음", EditorStyles.miniLabel);
        }
        else
        {
            GUILayout.Label(currentJsonFileName, EditorStyles.boldLabel);
        }
        
        if (GUILayout.Button("로드", GUILayout.Width(60)))
        {
            LoadPattern();
        }
        EditorGUILayout.EndHorizontal();
        
        // 저장/관리 버튼
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Create Pattern", GUILayout.Width(120)))
        {
            CreateNewPattern();
        }
        if (GUILayout.Button("Save Pattern", GUILayout.Width(100)))
        {
            SavePattern();
        }
        if (GUILayout.Button("Clear All", GUILayout.Width(100)))
        {
            ClearAllNotes();
        }
        EditorGUILayout.EndHorizontal();
        
        // 인게임 노트 체류 시간 설정
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("인게임 노트 설정", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("노트 체류 시간: 0.28초", EditorStyles.label);
        EditorGUILayout.HelpBox($"노트가 생성된 후 판정선에 도달하는 시간: 0.28초", MessageType.Info);

        // BPM 설정
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("BPM 설정", EditorStyles.boldLabel);
        
        // SongData에서 BPM 가져오기
        if (currentSongData != null)
        {
            songBPM = currentSongData.BPM;
            EditorGUILayout.LabelField($"곡 BPM: {songBPM} (SongData에서 자동 로드)");
        }
        else
        {
            songBPM = EditorGUILayout.FloatField("BPM", songBPM);
            EditorGUILayout.HelpBox("SongData를 찾을 수 없어 수동으로 BPM을 설정합니다.", MessageType.Warning);
        }
        
        useBPMNormalization = EditorGUILayout.Toggle("BPM 정규화 사용", useBPMNormalization);
        
        if (useBPMNormalization)
        {
            EditorGUI.BeginDisabledGroup(!useBPMNormalization);
            beatSnap = EditorGUILayout.Slider("박자 스냅", beatSnap, 0.125f, 1f);
            EditorGUI.EndDisabledGroup();
            
            // 일괄 정규화 버튼
            EditorGUILayout.Space(5);
            if (GUILayout.Button("모든 노트 정규화", GUILayout.Height(25)))
            {
                NormalizeAllNotes();
            }
            
            float beatInterval = 60f / songBPM; // 한 박자의 시간
            float snapInterval = beatInterval * beatSnap; // 스냅 간격
            EditorGUILayout.HelpBox($"박자 간격: {beatInterval:F3}초, 스냅 간격: {snapInterval:F3}초", MessageType.Info);
        }

        // 타임라인
        DrawTimeline();
        
        // 노트 뷰어 (세로 스크롤 가능)
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Note Viewer Zoom:", GUILayout.Width(120));
        noteViewerZoom = EditorGUILayout.Slider(noteViewerZoom, 0.5f, 3f, GUILayout.Width(200));
        EditorGUILayout.EndHorizontal();
        DrawNoteViewer();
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
                audioSource.volume = audioVolume; // 볼륨 설정
                currentTime = 0f;
                audioSource.time = 0f;
            }

            // SongData에서 BPM 자동 로드
            LoadSongDataFromAudioClip();
        }
    }

    private void LoadSongDataFromAudioClip()
    {
        if (currentAudioClip == null) return;

        // SongData 로드
        TextAsset songDataAsset = Resources.Load<TextAsset>("2Data/Json/SongData");
        if (songDataAsset != null)
        {
            SongDataLoader songDataLoader = JsonUtility.FromJson<SongDataLoader>(songDataAsset.text);
            
            // 오디오 클립 이름과 일치하는 SongData 찾기
            string audioClipName = currentAudioClip.name;
            currentSongData = songDataLoader.data.Find(song => song.Name == audioClipName);
            
            if (currentSongData != null)
            {
                songBPM = currentSongData.BPM;
                Debug.Log($"SongData 로드 완료: {currentSongData.Name}, BPM: {songBPM}");
            }
            else
            {
                Debug.LogWarning($"오디오 클립 '{audioClipName}'에 해당하는 SongData를 찾을 수 없습니다.");
                currentSongData = null;
            }
        }
        else
        {
            Debug.LogWarning("SongData.json 파일을 찾을 수 없습니다.");
        }
    }

    private void LoadBPMFromSongData()
    {
        if (currentSongData != null)
        {
            songBPM = currentSongData.BPM;
            Debug.Log($"BPM 로드: {songBPM}");
        }
        else
        {
            Debug.LogWarning("SongData가 없어서 기본 BPM 사용: 120");
            songBPM = 120f;
        }
    }
    
    private AudioSource audioSource;
    
    private void TogglePlayback()
    {
        // 오디오 클립이 없으면 재생 불가
        if (currentAudioClip == null)
        {
            Debug.LogWarning("재생할 오디오 클립이 없습니다. 먼저 오디오 클립을 로드해주세요.");
            return;
        }

        if (audioSource == null)
        {
            // 임시 GameObject 생성하여 AudioSource 추가
            GameObject tempGO = new GameObject("TempAudioPlayer");
            audioSource = tempGO.AddComponent<AudioSource>();
            audioSource.clip = currentAudioClip;
            audioSource.playOnAwake = false;
            audioSource.volume = audioVolume; // 볼륨 설정
        }
        
        isPlaying = !isPlaying;
        if (isPlaying)
        {
            audioSource.time = currentTime;
            audioSource.pitch = playSpeed; // 스피드 설정
            audioSource.Play();
            EditorApplication.update += UpdatePlayback;
            Debug.Log($"재생 시작: {currentTime:F2}s, Speed: {playSpeed:F2}x");
        }
        else
        {
            audioSource.Pause();
            EditorApplication.update -= UpdatePlayback;
            Debug.Log($"재생 정지: {currentTime:F2}s");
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
            // 스피드 적용: AudioSource의 pitch를 조절하여 재생 속도 변경
            audioSource.pitch = playSpeed;
            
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
                    if (isPlaying) AddNoteAtLaneWithSnap(0);
                    break;
                case KeyCode.D:
                    if (isPlaying) AddNoteAtLaneWithSnap(1);
                    break;
                case KeyCode.J:
                    if (isPlaying) AddNoteAtLaneWithSnap(2);
                    break;
                case KeyCode.K:
                    if (isPlaying) AddNoteAtLaneWithSnap(3);
                    break;
                case KeyCode.Z:
                    if (e.control) // Ctrl+Z
                    {
                        Undo();
                        e.Use();
                    }
                    break;
                case KeyCode.Y:
                    if (e.control) // Ctrl+Y
                    {
                        Redo();
                        e.Use();
                    }
                    break;
                case KeyCode.LeftArrow:
                    if (e.control) // Ctrl+Left: 5초 뒤로
                    {
                        SeekTime(-5f);
                        e.Use();
                    }
                    else // Left: 1초 뒤로
                    {
                        SeekTime(-1f);
                        e.Use();
                    }
                    break;
                case KeyCode.RightArrow:
                    if (e.control) // Ctrl+Right: 5초 앞으로
                    {
                        SeekTime(5f);
                        e.Use();
                    }
                    else // Right: 1초 앞으로
                    {
                        SeekTime(1f);
                        e.Use();
                    }
                    break;
                case KeyCode.Home:
                    // Home: 처음으로
                    SeekTime(-currentTime);
                    e.Use();
                    break;
                case KeyCode.End:
                    // End: 끝으로
                    SeekTime(currentAudioClip.length - currentTime);
                    e.Use();
                    break;
                case KeyCode.Space:
                    // Space: 재생/정지 토글
                    if (currentAudioClip != null)
                    {
                        TogglePlayback();
                    }
                    else
                    {
                        Debug.LogWarning("스페이스바: 재생할 오디오 클립이 없습니다. 먼저 오디오 클립을 로드해주세요.");
                    }
                    e.Use();
                    break;
                case KeyCode.Equals:
                case KeyCode.Plus:
                    // +: 스피드 증가
                    if (e.shift)
                    {
                        playSpeed = Mathf.Clamp(playSpeed + 0.1f, 0.25f, 3f);
                        if (isPlaying && audioSource != null)
                        {
                            audioSource.pitch = playSpeed;
                        }
                        e.Use();
                    }
                    break;
                case KeyCode.Minus:
                    // -: 스피드 감소
                    playSpeed = Mathf.Clamp(playSpeed - 0.1f, 0.25f, 3f);
                    if (isPlaying && audioSource != null)
                    {
                        audioSource.pitch = playSpeed;
                    }
                    e.Use();
                    break;
                case KeyCode.Alpha0:
                    // 0: 스피드 리셋 (1.0x)
                    playSpeed = 1f;
                    if (isPlaying && audioSource != null)
                    {
                        audioSource.pitch = playSpeed;
                    }
                    e.Use();
                    break;
                case KeyCode.UpArrow:
                    // Up: 볼륨 증가
                    audioVolume = Mathf.Clamp01(audioVolume + 0.1f);
                    if (audioSource != null)
                    {
                        audioSource.volume = audioVolume;
                    }
                    Debug.Log($"볼륨 증가: {audioVolume:F1}");
                    e.Use();
                    break;
                case KeyCode.DownArrow:
                    // Down: 볼륨 감소
                    audioVolume = Mathf.Clamp01(audioVolume - 0.1f);
                    if (audioSource != null)
                    {
                        audioSource.volume = audioVolume;
                    }
                    Debug.Log($"볼륨 감소: {audioVolume:F1}");
                    e.Use();
                    break;
            }
        }
    }

    private void SeekTime(float timeOffset)
    {
        if (currentAudioClip == null) return;
        
        float newTime = currentTime + timeOffset;
        newTime = Mathf.Clamp(newTime, 0f, currentAudioClip.length);
        
        currentTime = newTime;
        if (audioSource != null)
        {
            audioSource.time = currentTime;
        }
        
        Debug.Log($"재생 위치 변경: {currentTime:F2}s");
    }

    private void AddNoteAtLane(int lane)
    {
        // 실행 취소를 위해 현재 상태 저장
        SaveStateForUndo();

        float noteTime = currentTime;
        
        // BPM 정규화 적용
        if (useBPMNormalization)
        {
            noteTime = SnapToBeat(noteTime);
        }

        NoteData newNote = new NoteData
        {
            time = noteTime,
            lane = lane,
            type = "normal",
            duration = 0f
        };

        notes.Add(newNote);
        notes.Sort((a, b) => a.time.CompareTo(b.time));

        // 다시 실행 스택 초기화
        redoStack.Clear();

        // Debug.Log($"노트 추가: 시간 {noteTime:F2}s, 레인 {lane}" + (useBPMNormalization ? " (BPM 정규화 적용)" : ""));
    }

    // BPM에 맞춰 시간을 박자에 스냅
    private float SnapToBeat(float time)
    {
        if (!useBPMNormalization || songBPM <= 0)
            return time; // BPM 정규화를 사용하지 않으면 원래 시간 반환
        
        float beatTime = 60f / songBPM; // 1비트 시간
        float quarterBeatTime = beatTime / 4f; // 1/4비트 시간
        
        // 가장 가까운 1/4비트로 스냅
        return Mathf.Round(time / quarterBeatTime) * quarterBeatTime;
    }

    private void NormalizeAllNotes()
    {
        if (notes == null || notes.Count == 0)
        {
            Debug.Log("정규화할 노트가 없습니다.");
            return;
        }

        // 실행 취소를 위해 현재 상태 저장
        SaveStateForUndo();

        int normalizedCount = 0;
        int totalCount = notes.Count;

        foreach (var note in notes)
        {
            if (!IsNoteNormalized(note))
            {
                note.time = SnapToBeat(note.time);
                normalizedCount++;
            }
        }

        Debug.Log($"노트 정규화 완료: {normalizedCount}/{totalCount}개 노트가 정규화되었습니다.");
        
        // 에디터 창 다시 그리기
        Repaint();
    }
    
    private void DrawTimeline()
    {
        Rect timelineRect = GUILayoutUtility.GetRect(position.width, timelineHeight);
        GUI.Box(timelineRect, "Timeline");
        
        if (currentAudioClip == null) return;
        
        // 타임라인 클릭으로 재생 위치 변경
        HandleTimelineClick(timelineRect);
        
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
        
        // BPM 그리드 (정규화 사용 시)
        if (useBPMNormalization)
        {
            DrawBPMGrid(timelineRect, pixelsPerSecond);
        }
        
        // 노트 마커들 그리기
        DrawNoteMarkers(timelineRect, pixelsPerSecond);
        
        // 현재 시간 마커
        float currentX = timelineRect.x + (currentTime * pixelsPerSecond);
        GUI.color = Color.red;
        GUI.DrawTexture(new Rect(currentX - 2, timelineRect.y, 4, timelineRect.height), EditorGUIUtility.whiteTexture);
        GUI.color = Color.white;
    }
    
    private void HandleTimelineClick(Rect timelineRect)
    {
        Event e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 0) // 좌클릭
        {
            Vector2 mousePos = e.mousePosition;
            if (timelineRect.Contains(mousePos))
            {
                // 마우스 위치를 시간으로 변환
                float pixelsPerSecond = timelineRect.width / currentAudioClip.length;
                float clickTime = (mousePos.x - timelineRect.x) / pixelsPerSecond;
                clickTime = Mathf.Clamp(clickTime, 0f, currentAudioClip.length);
                
                // 재생 위치 변경
                currentTime = clickTime;
                if (audioSource != null)
                {
                    audioSource.time = currentTime;
                }
                
                e.Use();
                Repaint();
            }
        }
    }
    
    private void DrawBPMGrid(Rect timelineRect, float pixelsPerSecond)
    {
        float beatInterval = 60f / songBPM; // 한 박자의 시간
        float snapInterval = beatInterval * beatSnap; // 스냅 간격
        
        GUI.color = new Color(0.5f, 0.8f, 1f, 0.3f); // 연한 파란색
        
        for (float time = 0; time <= currentAudioClip.length; time += snapInterval)
        {
            float x = timelineRect.x + (time * pixelsPerSecond);
            GUI.DrawTexture(new Rect(x, timelineRect.y, 2, timelineRect.height), EditorGUIUtility.whiteTexture);
        }
        
        GUI.color = Color.white;
    }
    
    private void DrawNoteMarkers(Rect timelineRect, float pixelsPerSecond)
    {
        if (notes == null || notes.Count == 0) return;
        
        string[] laneColors = { "#FF6B6B", "#4ECDC4", "#45B7D1", "#96CEB4" }; // S, D, J, K 색상
        
        foreach (var note in notes)
        {
            float noteX = timelineRect.x + (note.time * pixelsPerSecond);
            float noteY = timelineRect.y + (note.lane * (timelineRect.height / 4)) + 5;
            float noteWidth = 8;
            float noteHeight = (timelineRect.height / 4) - 10;
            
            // 레인별 색상 적용
            Color noteColor = Color.white;
            if (note.lane < laneColors.Length)
            {
                ColorUtility.TryParseHtmlString(laneColors[note.lane], out noteColor);
            }
            
            GUI.color = noteColor;
            GUI.DrawTexture(new Rect(noteX - noteWidth/2, noteY, noteWidth, noteHeight), EditorGUIUtility.whiteTexture);
            
            // 노트 정보 툴팁
            if (Event.current.type == EventType.MouseMove)
            {
                Vector2 mousePos = Event.current.mousePosition;
                if (mousePos.x >= noteX - noteWidth/2 && mousePos.x <= noteX + noteWidth/2 &&
                    mousePos.y >= noteY && mousePos.y <= noteY + noteHeight)
                {
                    string tooltip = $"Time: {note.time:F2}s\nLane: {note.lane}\nType: {note.type}";
                    GUI.Label(new Rect(mousePos.x + 10, mousePos.y - 20, 150, 40), tooltip);
                }
            }
        }
        
                GUI.color = Color.white;
    }
    
    private void DrawNoteViewer()
    {
        GUILayout.Label("Note Viewer (Y: Time, X: Lane)", EditorStyles.boldLabel);
        
        if (currentAudioClip == null)
        {
            EditorGUILayout.HelpBox("오디오 클립을 로드해주세요.", MessageType.Info);
            return;
        }
        
        // Debug.Log($"DrawNoteViewer: currentAudioClip.length={currentAudioClip.length}, notes.Count={notes?.Count ?? 0}");
        
        // 스크롤 가능한 노트 뷰어 영역
        noteViewerRect = GUILayoutUtility.GetRect(position.width - 20, noteViewerHeight);
        GUI.Box(noteViewerRect, "");
        
        // 스크롤 영역 계산 (Y축: 시간, X축: 레인)
        float totalHeight = currentAudioClip.length * 80f * noteViewerZoom; // Y축: 1초당 80픽셀 * 줌
        float totalWidth = 4 * 100f * noteViewerZoom; // X축: 4개 레인 * 100픽셀 * 줌
        float viewWidth = noteViewerRect.width;
        float viewHeight = noteViewerRect.height;
        
        // Debug.Log($"뷰어 크기: viewWidth={viewWidth}, viewHeight={viewHeight}, totalHeight={totalHeight}, totalWidth={totalWidth}");
        
        // 스크롤바 그리기 (세로 스크롤)
        noteViewerScrollPosition = GUI.BeginScrollView(noteViewerRect, noteViewerScrollPosition, 
            new Rect(0, 0, totalWidth, totalHeight));
        
        // 노트 뷰어 클릭으로 재생 위치 변경
        HandleNoteViewerClick(noteViewerRect, totalWidth, totalHeight);
        
        // 배경 그리드
        DrawNoteViewerGrid(totalWidth, totalHeight);
        
        // 노트들 그리기
        DrawNoteViewerNotes(totalWidth, totalHeight);
        
        // 드래그 업데이트
        UpdateDragging();
        
        // 현재 시간 마커
        DrawCurrentTimeMarker(totalWidth, totalHeight);
        
        // 자동 스크롤 (재생 중에만)
        if (isPlaying)
        {
            AutoScrollToCurrentTime(totalHeight);
        }
        
        GUI.EndScrollView();
    }

    private void HandleNoteViewerClick(Rect viewerRect, float totalWidth, float totalHeight)
    {
        Event e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 0) // 좌클릭
        {
            Vector2 mousePos = e.mousePosition;
            if (noteViewerRect.Contains(mousePos))
            {
                // 스크롤 위치를 고려한 실제 클릭 위치 계산
                Vector2 adjustedMousePos = mousePos - noteViewerRect.position + noteViewerScrollPosition;
                
                // 클릭 위치를 시간으로 변환 (Y축: 아래에서 위로 진행 - 리듬게임 방식)
                float clickTime = (totalHeight - adjustedMousePos.y) / (80f * noteViewerZoom);
                clickTime = Mathf.Clamp(clickTime, 0f, currentAudioClip.length);
                
                // 클릭 위치를 레인으로 변환 (X축: 왼쪽에서 오른쪽)
                float laneWidth = totalWidth / 4; // 레인당 너비
                int clickedLane = Mathf.Clamp(Mathf.FloorToInt(adjustedMousePos.x / laneWidth), 0, 3);
                
                // 재생 위치 변경
                currentTime = clickTime;
                if (audioSource != null)
                {
                    audioSource.time = currentTime;
                }
                
                Debug.Log($"노트 뷰어 클릭: 시간={clickTime:F2}s, 레인={clickedLane}");
                
                e.Use();
                Repaint();
            }
        }
    }
    
    private void DrawNoteViewerGrid(float totalWidth, float totalHeight)
    {
        // BPM 기반 비트 그리드 (가로선)
        if (useBPMNormalization && songBPM > 0)
        {
            DrawBeatGrid(totalWidth, totalHeight);
        }
        else
        {
            // 기존 시간 그리드 (1초 단위)
            for (int i = 0; i <= currentAudioClip.length; i++)
            {
                float y = totalHeight - (i * 80f * noteViewerZoom); // 아래에서 위로 진행 - 리듬게임 방식
                GUI.color = Color.gray;
                GUI.DrawTexture(new Rect(0, y, totalWidth, 1), EditorGUIUtility.whiteTexture);
                
                if (i % 5 == 0)
                {
                    GUI.color = Color.white;
                    GUI.Label(new Rect(5, y - 10, 50, 20), $"{i}s");
                }
            }
        }
        
        // X축 그리드 (레인) - 세로선
        for (int i = 0; i <= 4; i++)
        {
            float x = i * (totalWidth / 4);
            GUI.color = Color.gray;
            GUI.DrawTexture(new Rect(x, 0, 1, totalHeight), EditorGUIUtility.whiteTexture);
            
            // 레인 라벨 (S, D, J, K)
            if (i < 4)
            {
                string[] laneNames = { "S", "D", "J", "K" };
                GUI.color = Color.white;
                GUI.Label(new Rect(x + 5, 5, 20, 20), laneNames[i]);
            }
        }
    }

    private void DrawBeatGrid(float totalWidth, float totalHeight)
    {
        float beatTime = 60f / songBPM; // 1비트 시간
        float quarterBeatTime = beatTime / 4f; // 1/4비트 시간
        
        // 1/4비트 단위로 가로선 그리기
        for (float time = 0; time <= currentAudioClip.length; time += quarterBeatTime)
        {
            float y = totalHeight - (time * 80f * noteViewerZoom); // 아래에서 위로 진행
            
            // 1비트마다 굵은 선, 1/4비트마다 얇은 선
            bool isMainBeat = (time % beatTime < 0.001f);
            GUI.color = isMainBeat ? Color.white : Color.gray;
            int lineHeight = isMainBeat ? 2 : 1;
            
            GUI.DrawTexture(new Rect(0, y, totalWidth, lineHeight), EditorGUIUtility.whiteTexture);
            
            // 1비트마다 시간 라벨 표시
            if (isMainBeat && time > 0)
            {
                GUI.color = Color.white;
                GUI.Label(new Rect(5, y - 10, 50, 20), $"{time:F1}s");
            }
        }
    }
    
    private void DrawNoteViewerNotes(float totalWidth, float totalHeight)
    {
        if (notes == null || notes.Count == 0) 
        {
            // Debug.Log("노트가 없습니다. notes.Count: " + (notes?.Count ?? 0));
            return;
        }
        
        // Debug.Log($"노트 그리기 시작: {notes.Count}개 노트, totalWidth={totalWidth}, totalHeight={totalHeight}");
        
        string[] laneColors = { "#FF6B6B", "#4ECDC4", "#45B7D1", "#96CEB4" };
        string[] laneNames = { "S", "D", "J", "K" };
        
        // 삭제할 노트를 임시로 저장
        NoteData noteToDelete = null;
        
        foreach (var note in notes)
        {
            float laneWidth = totalWidth / 4; // 레인당 너비
            float noteX = note.lane * laneWidth + 10; // X축: 레인 위치
            float noteY = totalHeight - (note.time * 80f * noteViewerZoom) - 25; // Y축: 시간 위치 (아래에서 위로 - 리듬게임 방식)
            float noteWidth = laneWidth - 20; // 노트 너비
            float noteHeight = 0.28f * 80f * noteViewerZoom; // 노트 높이 = 0.28초 * 스케일
            
            // Debug.Log($"노트 그리기: 시간={note.time:F2}s, 레인={note.lane}, X={noteX:F1}, Y={noteY:F1}, W={noteWidth:F1}, H={noteHeight:F1}");
            
            // 노트 정규화 상태에 따른 색상 적용
            Color noteColor;
            if (IsNoteNormalized(note))
            {
                // 정규화된 노트: 흰색
                noteColor = Color.white;
            }
            else
            {
                // 비정규화된 노트: 빨간색
                noteColor = Color.red;
            }
            
            // 노트 배경 (그림자 효과 추가)
            GUI.color = new Color(0, 0, 0, 0.3f);
            GUI.DrawTexture(new Rect(noteX + 2, noteY + 2, noteWidth, noteHeight), EditorGUIUtility.whiteTexture);
            
            // 노트 배경
            GUI.color = noteColor;
            GUI.DrawTexture(new Rect(noteX, noteY, noteWidth, noteHeight), EditorGUIUtility.whiteTexture);
            
            // 노트 테두리
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(noteX, noteY, 1, noteHeight), EditorGUIUtility.whiteTexture); // 왼쪽
            GUI.DrawTexture(new Rect(noteX + noteWidth - 1, noteY, 1, noteHeight), EditorGUIUtility.whiteTexture); // 오른쪽
            GUI.DrawTexture(new Rect(noteX, noteY, noteWidth, 1), EditorGUIUtility.whiteTexture); // 위
            GUI.DrawTexture(new Rect(noteX, noteY + noteHeight - 1, noteWidth, 1), EditorGUIUtility.whiteTexture); // 아래
            
            // 노트 텍스트 (시작 시간만 표시)
            GUI.color = Color.white;
            string noteText = $"{note.time:F1}s";
            GUI.Label(new Rect(noteX + 2, noteY + 2, noteWidth - 4, noteHeight - 4), noteText, 
                new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold });
            
            // 마우스 오버 시 상세 정보 및 우클릭 이벤트
            Vector2 mousePos = Event.current.mousePosition;
            if (mousePos.x >= noteX && mousePos.x <= noteX + noteWidth &&
                mousePos.y >= noteY && mousePos.y <= noteY + noteHeight)
            {
                // 툴팁 표시
                if (Event.current.type == EventType.MouseMove)
                {
                    string tooltip = $"Time: {note.time:F2}s\nLane: {note.lane} ({laneNames[note.lane]})\nType: {note.type}\nRight click to delete";
                    GUI.Label(new Rect(mousePos.x + 10, mousePos.y - 30, 200, 60), tooltip, 
                        new GUIStyle(GUI.skin.label) { normal = { background = EditorGUIUtility.whiteTexture } });
                }
                
                // 마우스 이벤트 처리
                if (Event.current.type == EventType.MouseDown)
                {
                    if (Event.current.button == 1) // 우클릭으로 노트 삭제
                    {
                        noteToDelete = note;
                        Event.current.Use();
                    }
                    else if (Event.current.button == 0) // 좌클릭으로 노트 드래그 시작
                    {
                        StartDraggingNote(note, Event.current.mousePosition);
                        Event.current.Use();
                    }
                }
            }
        }
        
        // foreach 루프가 끝난 후 노트 삭제
        if (noteToDelete != null)
        {
            DeleteNote(noteToDelete);
        }
        
        GUI.color = Color.white;
    }

    private bool IsNoteNormalized(NoteData note)
    {
        if (!useBPMNormalization || songBPM <= 0)
            return true; // BPM 정규화를 사용하지 않으면 모든 노트를 정규화된 것으로 간주
        
        float beatTime = 60f / songBPM; // 1비트 시간
        float quarterBeatTime = beatTime / 4f; // 1/4비트 시간
        
        // 가장 가까운 1/4비트로 스냅된 시간 계산
        float snappedTime = Mathf.Round(note.time / quarterBeatTime) * quarterBeatTime;
        
        // 0.01초 이내의 차이면 정규화된 것으로 간주
        return Mathf.Abs(note.time - snappedTime) < 0.01f;
    }

    private void AddNoteAtLaneWithSnap(int lane)
    {
        if (!isPlaying) return;
        
        float currentTimeSnapped = SnapToBeat(currentTime);
        AddNoteAtLane(lane);
    }


    // 드래그 관련 변수
    private NoteData draggingNote = null;
    private Vector2 dragStartPosition;
    private Vector2 dragStartMousePosition;

    private void StartDraggingNote(NoteData note, Vector2 mousePosition)
    {
        draggingNote = note;
        dragStartPosition = new Vector2(note.lane, note.time);
        dragStartMousePosition = mousePosition;
    }

    private void UpdateDragging()
    {
        if (draggingNote == null) return;

        if (Event.current.type == EventType.MouseDrag)
        {
            Vector2 mouseDelta = Event.current.mousePosition - dragStartMousePosition;
            
            // Y축 변화: 시간 수정 (스냅 적용)
            float timeDelta = -mouseDelta.y / (80f * noteViewerZoom); // 아래에서 위로 진행
            float newTime = dragStartPosition.y + timeDelta;
            float snappedTime = SnapToBeat(newTime);
            
            // X축 변화: 레인 수정
            float laneDelta = mouseDelta.x / (noteViewerRect.width / 4f);
            int newLane = Mathf.Clamp(Mathf.RoundToInt(dragStartPosition.x + laneDelta), 0, 3);
            
            // 드래그 중인 노트 위치 업데이트
            draggingNote.time = snappedTime;
            draggingNote.lane = newLane;
            
            Event.current.Use();
        }
        else if (Event.current.type == EventType.MouseUp)
        {
            // 드래그 종료
            draggingNote = null;
            Event.current.Use();
        }
    }
    
    private void DrawCurrentTimeMarker(float totalWidth, float totalHeight)
    {
        float markerY = totalHeight - (currentTime * 80f * noteViewerZoom); // Y축: 현재 시간 위치 (아래에서 위로 - 리듬게임 방식)
        GUI.color = Color.red;
        GUI.DrawTexture(new Rect(0, markerY - 2, totalWidth, 4), EditorGUIUtility.whiteTexture);
        GUI.color = Color.white;
    }
    

    
    private void SavePattern()
    {
        if (currentAudioClip == null) return;
        
        string defaultPath = Path.Combine(Application.dataPath, "Resources", "2Data", "Json", "Songs");
        string path = EditorUtility.SaveFilePanel("Save Note Pattern", defaultPath,
            $"{currentAudioClip.name}_pattern", "json");
        
        if (!string.IsNullOrEmpty(path))
        {
            // 인게임용 노트 데이터 생성 (체류 시간 고려)
            List<NoteData> gameNotes = new List<NoteData>();
            foreach (var note in notes)
            {
                NoteData gameNote = new NoteData
                {
                    time = note.time + noteSpawnOffset, // 인게임에서는 판정 시간보다 앞서 생성
                    lane = note.lane,
                    type = note.type,
                    duration = note.duration
                };
                gameNotes.Add(gameNote);
            }

            NotePatternData pattern = new NotePatternData
            {
                songID = currentSongData != null ? currentSongData.ID : 1, // SongData ID 사용
                songName = currentAudioClip.name,
                notes = gameNotes,
                bpm = songBPM,
                noteTravelTime = noteTravelTime
            };
            
            string json = JsonUtility.ToJson(pattern, true);
            File.WriteAllText(path, json);
            Debug.Log($"Note pattern saved to: {path} (인게임 체류 시간 {noteTravelTime}초 적용)");
        }
    }
    
    private void CreateNewPattern()
    {
        if (currentAudioClip == null)
        {
            EditorUtility.DisplayDialog("오류", "먼저 오디오 클립을 선택해주세요.", "확인");
            return;
        }
        
        // 노래명으로 자동 파일명 생성
        string songName = currentAudioClip.name;
        string fileName = $"{songName}.json";
        string defaultPath = Path.Combine(Application.dataPath, "Resources", "2Data", "Json", "Songs");
        string fullPath = Path.Combine(defaultPath, fileName);
        
        // 파일이 이미 존재하는지 확인
        if (File.Exists(fullPath))
        {
            bool overwrite = EditorUtility.DisplayDialog("파일 존재", 
                $"'{fileName}' 파일이 이미 존재합니다. 덮어쓰시겠습니까?", 
                "덮어쓰기", "취소");
            
            if (!overwrite)
                return;
        }
        
        try
        {
            // 기본 패턴 데이터 생성
            NotePatternData pattern = new NotePatternData
            {
                notes = new List<NoteData>(), // 빈 노트 리스트
                bpm = songBPM,
                noteTravelTime = noteTravelTime
            };
            
            // JSON으로 변환하여 저장
            string json = JsonUtility.ToJson(pattern, true);
            File.WriteAllText(fullPath, json);
            
            // 실행 취소 스택 초기화
            undoStack.Clear();
            redoStack.Clear();
            
            // 새로 생성된 파일명 설정
            currentJsonFileName = fileName;
            Debug.Log($"새 JSON 파일 생성: {currentJsonFileName}");
            
            // 에디터에서 새 파일 새로고침
            AssetDatabase.Refresh();
            
            Debug.Log($"새 패턴 파일 생성 완료: {fileName}");
            EditorUtility.DisplayDialog("완료", $"새 패턴 파일이 생성되었습니다:\n{fileName}", "확인");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"패턴 파일 생성 실패: {e.Message}");
            EditorUtility.DisplayDialog("오류", $"패턴 파일 생성에 실패했습니다:\n{e.Message}", "확인");
        }
    }
    
    private void LoadPattern()
    {
        string defaultPath = Path.Combine(Application.dataPath, "Resources", "2Data", "Json", "Songs");
        string path = EditorUtility.OpenFilePanel("Load Note Pattern", defaultPath, "json");
        if (!string.IsNullOrEmpty(path))
        {
            try
        {
            // 파일명 저장
            currentJsonFileName = Path.GetFileName(path);
            Debug.Log($"JSON 파일 로드: {currentJsonFileName}");
            
            string json = File.ReadAllText(path);
                Debug.Log($"JSON 내용: {json}");
                
            NotePatternData pattern = JsonUtility.FromJson<NotePatternData>(json);
                
                if (pattern == null)
                {
                    Debug.LogError("패턴 데이터를 파싱할 수 없습니다.");
                    return;
                }
                
                Debug.Log($"패턴 로드: 노트 개수 = {pattern.notes?.Count ?? 0}");
                
                // 에디터용 노트 데이터로 변환 (체류 시간 제거)
                List<NoteData> editorNotes = new List<NoteData>();
                if (pattern.notes != null)
                {
                    foreach (var note in pattern.notes)
                    {
                        NoteData editorNote = new NoteData
                        {
                            time = note.time - noteSpawnOffset, // 에디터에서는 판정 시간으로 표시
                            lane = note.lane,
                            type = note.type,
                            duration = note.duration
                        };
                        editorNotes.Add(editorNote);
                        Debug.Log($"노트 변환: 시간={editorNote.time:F2}s, 레인={editorNote.lane}");
                    }
                }
                
                notes = editorNotes;
                Debug.Log($"최종 노트 개수: {notes.Count}");
                
                // BPM 정보 로드
                if (pattern.bpm > 0)
                {
                    songBPM = pattern.bpm;
                }
                if (pattern.noteTravelTime > 0)
                {
                    noteTravelTime = pattern.noteTravelTime;
                }
                
                Debug.Log($"Note pattern loaded from: {path} (BPM: {songBPM}, 체류시간: {noteTravelTime}초)");
                
                // UI 갱신
                Repaint();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"패턴 로드 중 오류 발생: {e.Message}");
            }
        }
    }
    
    private void ClearAllNotes()
    {
        SaveStateForUndo();
        notes.Clear();
        redoStack.Clear();
        
        // JSON 파일명 초기화
        currentJsonFileName = "";
        Debug.Log("JSON 파일명 초기화됨");
    }

    // 실행 취소/다시 실행 관련 메서드들
    private void SaveStateForUndo()
    {
        // 현재 노트 리스트의 복사본을 저장
        List<NoteData> currentState = new List<NoteData>();
        foreach (var note in notes)
        {
            currentState.Add(new NoteData
            {
                time = note.time,
                lane = note.lane,
                type = note.type,
                duration = note.duration
            });
        }
        undoStack.Push(currentState);
    }

    private void Undo()
    {
        if (undoStack.Count > 0)
        {
            // 현재 상태를 다시 실행 스택에 저장
            List<NoteData> currentState = new List<NoteData>();
            foreach (var note in notes)
            {
                currentState.Add(new NoteData
                {
                    time = note.time,
                    lane = note.lane,
                    type = note.type,
                    duration = note.duration
                });
            }
            redoStack.Push(currentState);

            // 이전 상태로 복원
            notes = undoStack.Pop();
            Debug.Log("실행 취소 완료");
        }
    }

    private void Redo()
    {
        if (redoStack.Count > 0)
        {
            // 현재 상태를 실행 취소 스택에 저장
            List<NoteData> currentState = new List<NoteData>();
            foreach (var note in notes)
            {
                currentState.Add(new NoteData
                {
                    time = note.time,
                    lane = note.lane,
                    type = note.type,
                    duration = note.duration
                });
            }
            undoStack.Push(currentState);

            // 다음 상태로 복원
            notes = redoStack.Pop();
            Debug.Log("다시 실행 완료");
        }
    }

    private void DeleteNote(NoteData noteToDelete)
    {
        SaveStateForUndo();
        notes.Remove(noteToDelete);
        redoStack.Clear();
        Debug.Log($"노트 삭제: 시간 {noteToDelete.time:F2}s, 레인 {noteToDelete.lane}");
    }

    // 재생선 따라 자동 스크롤
        private void AutoScrollToCurrentTime(float totalHeight)
    {
        if (currentAudioClip == null) return;

        float currentTimeY = totalHeight - (currentTime * 80f * noteViewerZoom); // Y축 스크롤 (아래에서 위로 - 리듬게임 방식)
        float viewHeight = noteViewerHeight;

        // 현재 시간이 뷰어의 중앙에 오도록 스크롤 조정
        float targetScrollY = currentTimeY - (viewHeight / 2);

        // 스크롤 범위 제한
        float maxScrollY = (currentAudioClip.length * 80f * noteViewerZoom) - viewHeight;
        targetScrollY = Mathf.Clamp(targetScrollY, 0, Mathf.Max(0, maxScrollY));

        // 부드러운 스크롤 이동
        noteViewerScrollPosition.y = Mathf.Lerp(noteViewerScrollPosition.y, targetScrollY, Time.deltaTime * 2f);
    }

    private void ResetScrollToBottom()
    {
        if (currentAudioClip == null) return;
        
        // 전체 높이 계산
        float totalHeight = currentAudioClip.length * 80f * noteViewerZoom;
        
        // 스크롤을 맨 아래(시작 부분)로 설정
        noteViewerScrollPosition.y = totalHeight - noteViewerHeight;
        
        // 스크롤 범위 제한
        noteViewerScrollPosition.y = Mathf.Max(0, noteViewerScrollPosition.y);
    }
    
    private void LoadDefaultAudioAndPattern()
    {
        // 기본 오디오 클립 로드 ("내꺼야")
        currentAudioClip = Resources.Load<AudioClip>("3Sounds/Song/내꺼야");
        
        if (currentAudioClip != null)
        {
            Debug.Log("기본 오디오 클립 로드: 내꺼야");
            
            // SongData 자동 로드
            LoadSongDataFromAudioClip();
            
            // BPM 로드
            LoadBPMFromSongData();
            
            // 기본 노트 패턴 로드는 제거 (빈 상태로 시작)
            // LoadDefaultPattern();
            
            // 오디오 로드 후 스크롤 위치 재설정
            ResetScrollToBottom();
        }
        else
        {
            Debug.LogWarning("기본 오디오 클립 '내꺼야'를 찾을 수 없습니다.");
        }
    }
    
    private void LoadDefaultPattern()
    {
        // 기본 노트 패턴 파일 로드
        string patternPath = Path.Combine(Application.dataPath, "Resources", "2Data", "Json", "Songs", "내꺼야.json");
        
        if (File.Exists(patternPath))
        {
            try
            {
                // 기본 파일명 설정
                currentJsonFileName = "내꺼야.json";
                Debug.Log($"기본 JSON 파일 로드: {currentJsonFileName}");
                
                string json = File.ReadAllText(patternPath);
                NotePatternData pattern = JsonUtility.FromJson<NotePatternData>(json);
                
                if (pattern != null && pattern.notes != null)
                {
                    // 에디터용 노트 데이터로 변환 (체류 시간 제거)
                    List<NoteData> editorNotes = new List<NoteData>();
                    foreach (var note in pattern.notes)
                    {
                        NoteData editorNote = new NoteData
                        {
                            time = note.time - noteSpawnOffset, // 에디터에서는 판정 시간으로 표시
                            lane = note.lane,
                            type = note.type,
                            duration = note.duration
                        };
                        editorNotes.Add(editorNote);
                    }
                    
                    notes = editorNotes;
                    
                    // BPM 정보 로드
                    if (pattern.bpm > 0)
                    {
                        songBPM = pattern.bpm;
                    }
                    if (pattern.noteTravelTime > 0)
                    {
                        noteTravelTime = pattern.noteTravelTime;
                    }
                    
                    Debug.Log($"기본 노트 패턴 로드 완료: {notes.Count}개 노트, BPM: {songBPM}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"기본 패턴 로드 중 오류: {e.Message}");
            }
        }
        else
        {
            Debug.LogWarning("기본 노트 패턴 파일 '내꺼야.json'을 찾을 수 없습니다.");
        }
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