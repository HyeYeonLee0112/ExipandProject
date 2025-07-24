using System;
using System.Collections;
using UnityEngine;

public class Managers : MonoBehaviour
{
    #region 0. Instance
<<<<<<< HEAD
    static Managers _instance; //ìœ ì¼ì„± ë³´ì¥
=======
    static Managers _instance; //À¯ÀÏ¼º º¸Àå
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    public static Managers Instance { get { Init(); return _instance; } }

    InputManager _input = new InputManager();
    ResourceManager _resource = new ResourceManager();
    UIManager _ui = new UIManager();
    SceneManagerEx _scene = new SceneManagerEx();
    DataManager _data = new DataManager();
    GameManagerEx _game = new GameManagerEx();
<<<<<<< HEAD
    SoundManager _sound = new SoundManager();
=======
    TimeManager _time = new TimeManager();
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    StoryManager _story = new StoryManager();

    public static ResourceManager Resource { get { return Instance._resource; } }
    public static InputManager Input { get { return Instance._input; } }
    public static UIManager UI { get { return Instance._ui; } }
    public static SceneManagerEx Scene { get { return Instance._scene; } }
    public static DataManager Data { get { return Instance._data; } }
    public static GameManagerEx Game { get { return Instance._game; } }
<<<<<<< HEAD
    public static SoundManager Sound { get { return Instance._sound; } }
=======
    public static TimeManager Time { get {  return Instance._time; } }
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    public static StoryManager Story { get { return Instance._story; } }

    #endregion

<<<<<<< HEAD
    #region ë””ë²„ê¹… ëª¨ë“œ ê´€ë¦¬
=======
    #region µğ¹ö±ë ¸ğµå °ü¸®
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    [Header("Data")]
    public bool Write = false;



    [SerializeField] public float coeffient = 0.5f;

    #endregion

    static Action init;
    public static string savePath;
    public static bool IsPreloaded { get; private set; } = false;

<<<<<<< HEAD
    public static GameObject scene;

/*    public static IEnumerator StartCoroutineStatic(IEnumerator coroutine)
    {
        if (Instance != null)
            yield return _instance.StartCoroutine(coroutine);
    }*/
=======
    public static string GetText(int id)
    {
        // 1?. ÁÖ¾îÁø ID¿¡ ÇØ´çÇÏ´Â ÅØ½ºÆ® µ¥ÀÌÅÍ¸¦ °¡Á®¿È
        if (Managers.Data.UITexts.TryGetValue(id, out UITextData value) == false)
        {
            Debug.Log($"{id}ÀÇ ÅØ½ºÆ® °ª ¾ø¾î¼­ ¸ø³ÖÀ½");
            return ""; // ID°¡ Á¸ÀçÇÏÁö ¾ÊÀ¸¸é ºó ¹®ÀÚ¿­ ¹İÈ¯

        }

        return value.kor;
    }

    public static IEnumerator StartCoroutineStatic(IEnumerator coroutine)
    {
        if (Instance != null)
            yield return _instance.StartCoroutine(coroutine);
    }
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c


    void Start()
    {
        savePath = Application.persistentDataPath + "/SaveData.json";

<<<<<<< HEAD
        //ì„ì‹œì ìœ¼ë¡œ ì—¬ê¸°ì— ë‘ ..
        //ë‚˜ì¤‘ì— ê²Œì„ ë¡œë“œí•˜ëŠ” ë¶€ë¶„ìœ¼ë¡œ ì•„ë˜ ì½”ë“œ ì´ë™ í•„ìš”í•  ê±° ê°™ìŒ
=======
        //ÀÓ½ÃÀûÀ¸·Î ¿©±â¿¡ µÒ..
        //³ªÁß¿¡ °ÔÀÓ ·ÎµåÇÏ´Â ºÎºĞÀ¸·Î ¾Æ·¡ ÄÚµå ÀÌµ¿ ÇÊ¿äÇÒ °Å °°À½
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        StartCoroutine(PreloadData());

        Init();

    }

    static void Init()
    {

        if (_instance == null)
        {
<<<<<<< HEAD

            GameObject go = GameObject.Find("@Managers");

=======
            GameObject go = GameObject.Find("@Managers");
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
            if (go == null)
            {
                go = new GameObject { name = "@Managers" };
                go.AddComponent<Managers>();
<<<<<<< HEAD
                Debug.Log("ë§¤ë‹ˆì €ìŠ¤ ìƒì„±");


            }
            else{
                int count = GameObject.FindObjectsOfType<Managers>().Length;
                if (count > 1)
                {
                    Debug.LogWarning($"[Managers] í˜„ì¬ í•˜ì´ì–´ë¼í‚¤ì— Managers ì˜¤ë¸Œì íŠ¸ê°€ {count}ê°œ ìˆìŠµë‹ˆë‹¤! ì¤‘ë³µ ìƒì„± ì£¼ì˜!");
                }
            }

            DontDestroyOnLoad(go);



=======
            }



            DontDestroyOnLoad(go); //»èÁ¦ ¹æÁö
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

            _instance = go.GetComponent<Managers>();


            init += () =>
            {
<<<<<<< HEAD


                Sound.Init();
                Game.Init();

                scene = GameObject.Find("@Scene");
=======
                GameObject scene = GameObject.Find("@Scene");
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
                if (scene == null)
                {
                    scene = new GameObject { name = "@Scene" };

<<<<<<< HEAD
                    scene.AddComponent<GameScene>(); //ì˜¤ë¥˜ ë°œìƒ ì˜ˆê²¬

                    //Scene.LoadScene(Define.Scene.GameScene);
                }
                else
                {
           
                    int count = GameObject.FindObjectsOfType<Managers>().Length;
                    if (count > 1)
                    {
                        Debug.LogWarning($"[Managers] í˜„ì¬ í•˜ì´ì–´ë¼í‚¤ì— Managers ì˜¤ë¸Œì íŠ¸ê°€ {count}ê°œ ìˆìŠµë‹ˆë‹¤! ì¤‘ë³µ ìƒì„± ì£¼ì˜!");
                    }

                }


                DontDestroyOnLoad(scene); //ì‚­ì œ ë°©ì§€

=======
                    //ÃßÈÄ ¼öÁ¤ ÇÊ¿ä
                    scene.AddComponent<GameScene>(); //¿À·ù ¹ß»ı ¿¹°ß

                }

                DontDestroyOnLoad(scene); //»èÁ¦ ¹æÁö

                Game.Init();
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

            };


        }

    }
<<<<<<< HEAD
/*
    static void Clear()
    {
        Input.Clear(); /
        Sound.Clear();
        Scene.Clear();
        UI.Clear();
    }*/
=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

    private IEnumerator PreloadData()
    {
        if (IsPreloaded == true) 
            yield break;

<<<<<<< HEAD
        Debug.Log("ë°ì´í„° ì´ë‹›");
        yield return Data.Init(); // ë°ì´í„° ë§¤ë‹ˆì € ì´ˆê¸°í™” (ë¹„ë™ê¸° ë¡œë”©)
        IsPreloaded = true; // í”„ë¦¬ë¡œë”© ì™„ë£Œ í”Œë˜ê·¸ ì„¤ì •
        UI.CloseSceneUI();

        init?.Invoke();
    }

    //ì´ê±´ ì™œ ì—¬ê¸°ì— ìˆì„ê¹Œ
    public static string GetText(int id)
    {
        // 1?. ì£¼ì–´ì§„ IDì— í•´ë‹¹í•˜ëŠ” í…ìŠ¤íŠ¸ ë°ì´í„°ë¥¼ ê°€ì ¸ì˜´
        if (Data.UITexts.TryGetValue(id, out UITextData value) == false)
        {
            Debug.Log($"{id}ì˜ í…ìŠ¤íŠ¸ ê°’ ì—†ì–´ì„œ ëª»ë„£ìŒ");
            return ""; // IDê°€ ì¡´ì¬í•˜ì§€ ì•Šìœ¼ë©´ ë¹ˆ ë¬¸ìì—´ ë°˜í™˜

        }

        return value.kor;
    }
=======
        Debug.Log("µ¥ÀÌÅÍ ÀÌ´Ö");
        yield return Data.Init(); // µ¥ÀÌÅÍ ¸Å´ÏÀú ÃÊ±âÈ­ (ºñµ¿±â ·Îµù)
        IsPreloaded = true; // ÇÁ¸®·Îµù ¿Ï·á ÇÃ·¡±× ¼³Á¤
        UI.CloseSceneUI();

        init.Invoke();
    }

>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
}

