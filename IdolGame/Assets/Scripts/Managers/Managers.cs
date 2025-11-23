using System;
using UnityEngine;

public class Managers : MonoBehaviour
{
    #region 0. Instance
    static Managers _instance; //유일성 보장
    public static Managers Instance { get { Init(); return _instance; } }

    InputManager _input = new InputManager();
    ResourceManager _resource = new ResourceManager();
    UIManager _ui = new UIManager();
    SceneManagerEx _scene = new SceneManagerEx();
    DataManager _data = new DataManager();
    GameManagerEx _game = new GameManagerEx();
    SoundManager _sound = new SoundManager();
    StoryManager _story = new StoryManager();
    RankManager _rank = new RankManager();

    public static ResourceManager Resource { get { return Instance._resource; } }
    public static InputManager Input { get { return Instance._input; } }
    public static UIManager UI { get { return Instance._ui; } }
    public static SceneManagerEx Scene { get { return Instance._scene; } }
    public static DataManager Data { get { return Instance._data; } }
    public static GameManagerEx Game { get { return Instance._game; } }
    public static SoundManager Sound { get { return Instance._sound; } }
    public static StoryManager Story { get { return Instance._story; } }
    public static RankManager Rank { get { return Instance._rank; } }

    #endregion

    [Header("부분 스킵")]
    public bool 인트로_스킵; //인트로(스타트씬+캐릭터 선택) 생략
    public bool 훈련_화면_클릭_스킵 = true; //트레이닝 개별 클릭 생략

    [Header("스케쥴")]
    public bool 수업_입력_일괄_스킵 = true; //수업 선택 생략
    public Define.StatType 선택할_수업 = 0; //수업 일괄 선택

    [Header("리듬게임 테스트")]
    public bool 리듬게임_테스트 = false;
    public Define.Songs 테스트곡 ;

    [Header("주인공")]
    public bool 주인공_테스트 = false;
    public Define.Characters 캐릭터 = Define.Characters.Jian;

    [Header("플레이어 순위")]
    public bool 플레이어_순위_강제설정 = false; //플레이어 순위를 강제로 설정할지 여부
    [Range(1, 66)]
    public int 플레이어_순위_값 = 1; //1위~66위

    static Action init;
    public static string savePath;
    public static bool IsPreloaded { get; private set; } = false;

    public static GameObject scene;

    void Start()
    {
        savePath = Application.persistentDataPath + "/SaveData.json";

        //임시적으로 여기에 둠..
        //나중에 게임 로드하는 부분으로 아래 코드 이동 필요할 거 같음
        Init();
        PreloadData();

    }

    static void Init()
    {
        if (_instance == null)
        {

            GameObject go = GameObject.Find("@Managers");

            //매니저스 게임 오브젝트
            if (go == null)
            {
                go = new GameObject { name = "@Managers" };
                go.AddComponent<Managers>();
                Debug.Log("매니저스 게임 오브젝트 생성");

            }

            _instance = go.GetComponent<Managers>();

            DontDestroyOnLoad(go);

            init += () =>
            {
                Sound.Init();
                Game.Init();
                Rank.Init();

                scene = GameObject.Find("@Scene");

                if (scene == null)
                {
                    scene = new GameObject { name = "@Scene" };

                    scene.AddComponent<GameScene>();
                }

                DontDestroyOnLoad(scene); //삭제 방지


            };


        }

    }
/*
    static void Clear()
    {
        Input.Clear(); /
        Sound.Clear();
        Scene.Clear();
        UI.Clear();
    }*/

    private void PreloadData()
    {
        if (IsPreloaded == true)
            return;

        Data.Init(); // 데이터 매니저 초기화 (비동기 로딩)

        IsPreloaded = true; // 프리로딩 완료 플래그 설정
        UI.CloseSceneUI();

        init?.Invoke();
    }

    private void Update()
    {
        // InputManager 업데이트 호출
        Input.OnUpdate();
    }

}

