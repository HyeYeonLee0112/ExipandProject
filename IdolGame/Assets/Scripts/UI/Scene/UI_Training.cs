using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_Training : UI_Scene
{
    #region ¿­°ÅÀÚ
    enum Texts
    {
        ResultText,
        TypeText,
        ValueText,
    }

    enum Images
    {

    }

    enum GameObjects
    {
        BlockPanel,
        SubjectSlider
    }

    #endregion

    public override bool Init()
    {
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));

        AddUIEvent(GetObject((int)GameObjects.BlockPanel), NextScene );

        Reset();

        return true;
    }

    void NextScene(PointerEventData e)
    {
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_StoryScene>();
    }

    private void Reset()
    {
        
    }
}
