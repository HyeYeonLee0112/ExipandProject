using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_Ranking : UI_Scene
{
    #region Enum
    enum Btns {
        SkipButton,
    }
    enum GameObjects
    {
        CharacterObj,
    }

    enum Trans
    { 
        DebutTransform,
        OtherTransform,
    }
    #endregion

    public override bool Init()
    {
        Bind<Button>(typeof(Btns));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Transform>(typeof(Trans));
        AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);
        
        // OtherTransform에 있는 CharacterObj를 15개로 복사
        CreateCharacterObjects();
        
        return true;
    }
    
    void CreateCharacterObjects()
    {
        Transform otherTransform = Get<Transform>((int)Trans.OtherTransform);
        GameObject originalCharacterObj = Get<GameObject>((int)GameObjects.CharacterObj);
        
        if (otherTransform == null || originalCharacterObj == null)
        {
            Debug.LogError("OtherTransform 또는 CharacterObj를 찾을 수 없습니다.");
            return;
        }
        
        // 원본 CharacterObj를 OtherTransform으로 이동
        originalCharacterObj.transform.SetParent(otherTransform, false);
        
        // 14개 더 복사 (총 15개가 되도록)
        for (int i = 1; i < 15; i++)
        {
            GameObject newCharacterObj = Instantiate(originalCharacterObj, otherTransform);
            newCharacterObj.name = $"CharacterObj_{i}";
        }
    }

    // 스킵 버튼용: 다음 루틴 강제 진행
    public void OnClickSkip(PointerEventData e)
    {
        Managers.Game.RoutineExcute();
    }
} 