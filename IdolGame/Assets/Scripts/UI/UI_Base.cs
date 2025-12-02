using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class UI_Base : MonoBehaviour
{
    //UI 오브젝트 변수들을 관리하는 딕셔너리
    [SerializeField] protected Dictionary<Type, UnityEngine.Object[]> _objects = new Dictionary<Type, UnityEngine.Object[]>();
    
    [SerializeField] protected bool _init = false;

    public void Start()
    {
        Init();
    }

    public virtual bool Init()
    {
        if (_init)
            return false;

        return _init = true;
    }

    #region Bind계열 메서드
    //UI프리팹의 오브젝트를 딕셔너리에 넣는 메서드
    protected void Bind<T>(Type type, bool includeInactive = false) where T : UnityEngine.Object
    {
        string[] names = Enum.GetNames(type); //사실상 type은 enum이다
        Type _type = typeof(T);
        UnityEngine.Object[] objects;
        int startIndex;

        if (_objects.ContainsKey(_type) == true)
        {
            // 키 충돌 대응: 기존 배열 확장
            var existingObjects = _objects[_type];
            startIndex = existingObjects.Length;
            objects = new UnityEngine.Object[startIndex + names.Length];
            
            // 기존 객체들을 새 배열로 복사
            Array.Copy(existingObjects, objects, startIndex);
            
            //Debug.Log($"[UI_Base] Bind 기존 키 있음: {_type.Name} 배열 확장 ({startIndex} -> {objects.Length})");
        }
        else
        {
            objects = new UnityEngine.Object[names.Length];
            startIndex = 0;
            //Debug.Log($"[UI_Base] Bind 새 키 생성: {_type.Name} 배열 크기 {objects.Length}");
        }

        _objects[_type] = objects; //딕셔너리에 추가, 그러나 아직 맵핑은 X

        //탐색하며 오브젝트 맵핑 : 최상단 obj밑으로 쭉 순회하며 같은 이름 있는 지
        for (int i = 0; i < names.Length; i++)
        {
            //컴포넌트가 아닌 게임 오브젝트를 매핍할 경우 예외
            if (typeof(T) == typeof(GameObject))
            {
                objects[startIndex + i] = Util.FindChild(gameObject, names[i], true, includeInactive);
            }

            //컴포넌트 맵핑할 경우
            else
            {
                objects[startIndex + i] = Util.FindChild<T>(gameObject, names[i], true, includeInactive);
            }

/*            if (objects[i] == null)
                Debug.LogError($"[Bind] 실패 to find object: {names[i]}");
            else
                Debug.Log($"[Bind 성공]: {names[i]}");*/


        }

    }


    protected void BindNested<T>(Type type, string childName = null, bool includeInactive = true) where T : UnityEngine.Object
    {
        string[] parentNames = Enum.GetNames(type);
        int startIndex;
        Type _type = typeof(T);
        UnityEngine.Object[] objects;

        if (_objects.ContainsKey(_type) == true)
        {
            // 키 충돌 대응: 기존 배열 확장
            var existingObjects = _objects[_type];
            startIndex = existingObjects.Length;
            objects = new UnityEngine.Object[startIndex + parentNames.Length];
            
            // 기존 객체들을 새 배열로 복사
            Array.Copy(existingObjects, objects, startIndex);
            
            //Debug.Log($"[UI_Base] BindNested 기존 키 있음: {_type.Name} 배열 확장 ({startIndex} -> {objects.Length})");
        }
        else
        {
            objects = new UnityEngine.Object[parentNames.Length];
            startIndex = 0;
            //Debug.Log($"[UI_Base] BindNested 새 키 생성: {_type.Name} 배열 크기 {objects.Length}");
        }

        for (int i = 0; i < parentNames.Length; i++)
        {
            GameObject parent = Util.FindChild(gameObject, parentNames[i], true, includeInactive);
            objects[startIndex+i] = Util.FindChild<T>(parent, childName, false, includeInactive);
        }

        _objects[_type] = objects;
    }
    #endregion

    #region Get계열함수

    protected T Get<T>(int idx) where T : UnityEngine.Object
    {
        UnityEngine.Object[] objects = null;
        //딕셔너리에 _objects의 타입이 있으면 꺼내기, 없으면 걍 null반환&종료
        if (_objects.TryGetValue(typeof(T), out objects) == false)
            return null;

        try
        {
            //있으면 UnityEngine.Object 타입에서 T로 캐스팅해서 반환
            return objects[idx] as T;
        }
        catch (IndexOutOfRangeException e)
        {
            Debug.LogError($"{idx}:{e}");
            return objects[0] as T;
        }
    }

    //자주 사용하는 요소에 대한 겟함수 별도로 3개
    protected TextMeshProUGUI GetText(int idx)
    {
        return Get<TextMeshProUGUI>(idx);
    }
    
    protected Button GetButton(int idx) { return Get<Button>(idx); }

    protected Image GetImage(int idx) { return Get<Image>(idx); }

    protected GameObject GetObject(int idx) { return Get<GameObject>(idx);  }

    protected Sprite GetCharacter(Define.Characters character, bool isBasic = true)
    {
        try
        {
            return Managers.Data.Characters[(int)character].GetStandingImage(isBasic);
        }
        catch (System.Collections.Generic.KeyNotFoundException)
        {
            Debug.LogWarning($"[GetCharacter] 캐릭터 키 {(int)character} ({character})가 딕셔너리에 없습니다. 화자 이름을 확인하세요.");
            return null;
        }
    }
    
    // 의상 타입을 명시적으로 지정하는 오버로드
    protected Sprite GetCharacter(Define.Characters character, string costumeType)
    {
        try
        {
            // costumeType이 "School"이면 isBasic=true, "Training"이면 isBasic=false
            bool isBasic = string.IsNullOrEmpty(costumeType) || 
                          costumeType.Equals("School", System.StringComparison.OrdinalIgnoreCase);
            return Managers.Data.Characters[(int)character].GetStandingImage(isBasic);
        }
        catch (System.Collections.Generic.KeyNotFoundException)
        {
            Debug.LogWarning($"[GetCharacter] 캐릭터 키 {(int)character} ({character})가 딕셔너리에 없습니다. 화자 이름을 확인하세요.");
            return null;
        }
    }

    protected Sprite GetBackground(string key)
    {
        if (string.IsNullOrEmpty(key))
            return null;

        string normalized = key.Trim();
        if (normalized.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
            normalized.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
        {
            normalized = System.IO.Path.GetFileNameWithoutExtension(normalized);
        }
        normalized = normalized.Replace('\\', '/');

        return Managers.Resource.LoadSprite($"Backgrounds/{normalized}");
    }

    #endregion


    //특정 UI 오브젝트에 상호작용 기능을 붙여주는 메서드
    public static void AddUIEvent(GameObject go, Action<PointerEventData> action, Define.UIEvent type = Define.UIEvent.Click)
    {
        /*로직:
        go 게임 오브젝트에 붙여놓았던 스크립트(UI_EventHandler)를 GetComponent(추출) => evt
        그 이벤트에 메소드(action) 구독시키기.
        이벤트 중 핸들러 고르기 (Define에서 정의)
         */
        UI_EventHandler evt = Util.GetOrAddComponent<UI_EventHandler>(go);

        if (evt == null)
        {
            Debug.LogError($"[AddUIEvent] {go.name}에 UI_EventHandler를 추가할 수 없음.");
            return;
        }
        

        switch (type)
        {
            case Define.UIEvent.Click:
                evt.OnClickHandler -= action;
                evt.OnClickHandler += action;
                break;

            case Define.UIEvent.Enter:
                evt.OnEnterHandler -= action;
                evt.OnEnterHandler += action;
                break;

            case Define.UIEvent.Exit:
                evt.OnExitHandler -= action;
                evt.OnExitHandler += action;
                break;
        }

    }

    public virtual void Bind()
    {
    }

    public virtual void Gets()
    {
    }
    

}
