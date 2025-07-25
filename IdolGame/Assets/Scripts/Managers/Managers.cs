using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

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

    public static ResourceManager Resource { get { return Instance._resource; } }
    public static InputManager Input { get { return Instance._input; } }
    public static UIManager UI { get { return Instance._ui; } }
    public static SceneManagerEx Scene { get { return Instance._scene; } }
    public static DataManager Data { get { return Instance._data; } }
    public static GameManagerEx Game { get { return Instance._game; } }
    public static SoundManager Sound { get { return Instance._sound; } }
    public static StoryManager Story { get { return Instance._story; } }

    #endregion

    #region 디버깅 모드 관리
    [Header("Data")]
    public bool Write = false;



    [SerializeField] public float coeffient = 0.5f;

    #endregion

    static Action init;
    public static string savePath;
    public static bool IsPreloaded { get; private set; } = false;

    public static GameObject scene;

/*    public static IEnumerator StartCoroutineStatic(IEnumerator coroutine)
    {
        if (Instance != null)
            yield return _instance.StartCoroutine(coroutine);
    }*/


    void Start()
    {
        savePath = Application.persistentDataPath + "/SaveData.json";

        //임시적으로 여기에 둠..
        //나중에 게임 로드하는 부분으로 아래 코드 이동 필요할 거 같음
        StartCoroutine(PreloadData());

        Init();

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

                scene = GameObject.Find("@Scene");

                if (scene == null)
                {
                    scene = new GameObject { name = "@Scene" };

                    scene.AddComponent<GameScene>(); //오류 발생 예견

                    //Scene.LoadScene(Define.Scene.GameScene);
                }


                DontDestroyOnLoad(scene); //삭제 방지


            };


        }
        else
        {
            //int count = GameObject.FindObjectsOfType<Managers>().Length;
            int count = GameObject.FindObjectsOfType<EventSystem>().Length;
            if (count > 1)
            {
                //야매로 싱글톤
                Debug.LogWarning($"[Managers] 현재 하이어라키에 Managers 오브젝트가 {count}개 있습니다! 중복 생성 주의!");
                GameObject es = GameObject.FindObjectsOfType<EventSystem>()[1].gameObject;
                GameObject parent = es.transform.parent.gameObject;
                Destroy(parent);
            }

/*            if (this != _instance)
            {
                Destroy(this.gameObject)
            }*/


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

    private IEnumerator PreloadData()
    {
        if (IsPreloaded == true) 
            yield break;

        Debug.Log("데이터 이닛");
        yield return Data.Init(); // 데이터 매니저 초기화 (비동기 로딩)
        IsPreloaded = true; // 프리로딩 완료 플래그 설정
        UI.CloseSceneUI();

        init?.Invoke();
    }

    //이건 왜 여기에 있을까
    public static string GetText(int id)
    {
        // 1?. 주어진 ID에 해당하는 텍스트 데이터를 가져옴
        if (Data.UITexts.TryGetValue(id, out UITextData value) == false)
        {
            Debug.Log($"{id}의 텍스트 값 없어서 못넣음");
            return ""; // ID가 존재하지 않으면 빈 문자열 반환

        }

        return value.kor;
    }
}

