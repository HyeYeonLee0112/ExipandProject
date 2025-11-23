using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_Training : UI_Scene
{
    #region 열거자
    enum Texts
    {
        Mon_Text,
        Tues_Text,
        Wed_Text,
        Thurs_Text,
        Fri_Text,

    }

    enum GameObjects
    {
        BlockPanel,
    }

    #endregion

    int numsOfChecked = 0; //확인한 요일

    public override bool Init()
    {
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));

        AddUIEvent(GetObject((int)GameObjects.BlockPanel), Click);

        Reset();

        return true;
    }

    void Click(PointerEventData e)
    {
        #region 디버깅 편의
        if(Managers.Instance.훈련_화면_클릭_스킵 == true && numsOfChecked != 5)
        {
            Managers.Game.RoutineExcute();
            return;
        }
        #endregion

        if (numsOfChecked ==  5)
            Managers.Game.RoutineExcute();
        else
            GetText(numsOfChecked++).gameObject.SetActive(true);

    }

    private void Reset()
    {
        for(int i = 0; i < 5; i++)
        {
            GetText(i).gameObject.SetActive(false);
            ref int subject = ref Managers.Game.Subjects[i];
            GetText(i).text = $"{Define.WeekText[i]} : {Define.StatText[subject]} + {Managers.Game.Training(subject)}";

        }

        #region 디버깅 편의
        if (Managers.Instance.훈련_화면_클릭_스킵 == true)
        {
            Debug.LogWarning("디버깅 모드 [skipTraning] On: TrainingSet 일괄 보컬로 채웠습니다. " +
                "\n (Managers인스펙터 창에서 설정 조정 가능)");

            for (int i = 0; i < 5; ++i)
                GetText(i).gameObject.SetActive(true);

            return;
        }
        #endregion
    }
}
