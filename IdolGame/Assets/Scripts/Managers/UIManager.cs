<<<<<<< HEAD
ï»¿using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/*
 1. sort orderê´€ë¦¬
=======
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/*
 1. sort order°ü¸®
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
 */
public class UIManager 
{
    int _order = 10; 

    Stack<UI_Popup> _popupStack = new Stack<UI_Popup>();
    UI_Scene _sceneUI = null;

    public GameObject Root
    {
<<<<<<< HEAD
        //í´ë” í˜•ì‹ìœ¼ë¡œ ì •ë¦¬
=======
        //Æú´õ Çü½ÄÀ¸·Î Á¤¸®
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        get
        {
            GameObject root = GameObject.Find("@UI_Root");
            if (root == null)
<<<<<<< HEAD
            {
                root = new GameObject { name = "@UI_Root" };
                Object.DontDestroyOnLoad(root); // ì”¬ êµì²´ ì‹œ íŒŒê´´ ë°©ì§€
            }
=======
                root = new GameObject { name = "@UI_Root" };
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
            return root;
        }
    }

    public void SetCanvas(GameObject go, bool sort = true)
    {
        Canvas canvas = Util.GetOrAddComponent<Canvas>(go);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true; 
<<<<<<< HEAD
        //ìº”ë²„ìŠ¤ 2ê°œ ì´ìƒ ì¤‘ì²©ì‹œ, ë¶€ëª¨ì™€ ê´€ê³„ì—†ì´ ê³ ìœ í•œ sorting orderê°€ì§
=======
        //Äµ¹ö½º 2°³ ÀÌ»ó ÁßÃ¸½Ã, ºÎ¸ð¿Í °ü°è¾øÀÌ °íÀ¯ÇÑ sorting order°¡Áü
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

        if(sort)
        {
            canvas.sortingOrder = _order;
            _order++;
        }
        else
        {
            canvas.sortingOrder = 0;
        }
    }
    public T ShowSceneUI<T>(string name = null) where T : UI_Scene
    {
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

<<<<<<< HEAD
        //ë¡œì§
=======
        //·ÎÁ÷
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        GameObject go = Managers.Resource.Instantiate($"UI/Scene/{name}");
        T sceneUI = Util.GetOrAddComponent<T>(go);
        _sceneUI = sceneUI;

<<<<<<< HEAD
        go.transform.SetParent(Root.transform); //í´ë” ì •ë¦¬ & ë¶€ëª¨ì§€ì •
=======
        go.transform.SetParent(Root.transform); //Æú´õ Á¤¸® & ºÎ¸ðÁöÁ¤
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

        return sceneUI;

    }
    public T ShowPopupUI<T>(string name = null) where T : UI_Popup
    {
<<<<<<< HEAD
        /*ì¸ìž ì„¤ëª…
         *T: ê¸°ë³¸ ì´ë¦„(nameì´ nullì´ë©´)
         *name: í”„ë¦¬íŒ¹ ì´ë¦„, ì˜µì…˜
         */

        //ì˜ˆì™¸ì²˜ë¦¬
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

        //ë¡œì§
=======
        /*ÀÎÀÚ ¼³¸í
         *T: ±âº» ÀÌ¸§(nameÀÌ nullÀÌ¸é)
         *name: ÇÁ¸®ÆÕ ÀÌ¸§, ¿É¼Ç
         */

        //¿¹¿ÜÃ³¸®
        if (string.IsNullOrEmpty(name))
            name = typeof(T).Name;

        //·ÎÁ÷
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        GameObject go = Managers.Resource.Instantiate($"UI/Popup/{name}");
        T popup = Util.GetOrAddComponent<T>(go);

        _popupStack.Push(popup);

        go.transform.SetParent(Root.transform);

        Root.transform.SetParent(Util.FindFirstCanvasInHierarchy().transform, false);

        return popup;
    }

    public void ClosePopupUI(UI_Popup popup)
    {
<<<<<<< HEAD
        //ëª…ì‹œì ìœ¼ë¡œ í™•ì¸í•´ì„œ ì‚­ì œí•˜ëŠ” ë²„ì „
=======
        //¸í½ÃÀûÀ¸·Î È®ÀÎÇØ¼­ »èÁ¦ÇÏ´Â ¹öÀü
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        if (_popupStack.Count == 0) return;

        if (_popupStack.Peek() != popup)
            Debug.Log($"Close Pop Failed, top is [{popup}]");

        ClosePopupUI();
    }

    public void ClosePopupUI()
    {
<<<<<<< HEAD
        //ì˜ˆì™¸ì²˜ë¦¬: ì¢…ë£Œ
=======
        //¿¹¿ÜÃ³¸®: Á¾·á
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        if (_popupStack.Count == 0) return;

        UI_Popup popup = _popupStack.Pop();
        Managers.Resource.Destroy(popup.gameObject);
        popup.AsUnityNull();

        _order--;
    }

    public void CloseAllPopupUI()
    {
        while (_popupStack.Count > 0)
            _popupStack.Pop();
        
    }

    public void CloseSceneUI()
    {
        if (_sceneUI == null)
            return;

        Managers.Resource.Destroy(_sceneUI.gameObject);
        _sceneUI = null;
    }



}
