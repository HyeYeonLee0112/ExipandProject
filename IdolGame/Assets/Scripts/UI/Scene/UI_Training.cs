using TMPro;
using UnityEngine;
using UnityEngine.UI;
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

        Mon_Dialogue,
        Tues_Dialogue,
        Wed_Dialogue,
        Thurs_Dialogue,
        Fri_Dialogue,

        Mon_Value,
        Tues_Value,
        Wed_Value,
        Thurs_Value,
        Fri_Value,
    }

    enum GameObjects
    {
        BlockPanel,
    }

    Image Character;

    #endregion

    int numsOfChecked = 0; //확인한 요일

    public override bool Init()
    {
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));

        AddUIEvent(GetObject((int)GameObjects.BlockPanel), Click);
        Character = Util.FindChild<Image>(this.gameObject, "Character", true);

        if (Character == null)
            Debug.LogError($"[UI_Training] Character Image component not found in {gameObject.name}");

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
        {
            var weekText = GetText(numsOfChecked);
            var dialogueText = GetText(numsOfChecked + 5);
            var valueText = GetText(numsOfChecked + 10);

            if (weekText != null)
                weekText.gameObject.SetActive(true);
            if (dialogueText != null)
                dialogueText.gameObject.SetActive(true);
            if (valueText != null)
                valueText.gameObject.SetActive(true);
            
            numsOfChecked++;

        }

    }

    private void Reset()
    {
        for (int i = 0; i < 5; i++)
        {


            ref int subject = ref Managers.Game.Subjects[i];

            var weekText = GetText(i);
            var dialogueText = GetText(i + 5);
            var valueText = GetText(i + 10);

            weekText.text = $"{Define.WeekText[i]}: ";
            float efficiency = Managers.Game.Training(subject);
            valueText.text = $"{Define.StatText[subject]} + {efficiency}";

            if (efficiency == Managers.Data.Valance.statTrainingDeltaMin)
                dialogueText.text = $"{Define.SubjectAssessmentText[2]}";
            else if (efficiency < 6)
                dialogueText.text = $"{Define.SubjectAssessmentText[1]}";
            else
                dialogueText.text = $"{Define.SubjectAssessmentText[0]}";

            weekText.gameObject.SetActive(false);
            dialogueText.gameObject.SetActive(false);
            valueText.gameObject.SetActive(false);

        }


        if (Character != null)
        {
            var sprite = Managers.Resource.LoadSprite($"Characters/Reaction/{Managers.Game.MainCharacter.NameKR}_P");
            if (sprite != null)
                Character.sprite = sprite;
            else
                Debug.LogWarning($"[UI_Training] Failed to load sprite: Characters/Reaction/{Managers.Game.MainCharacter.NameKR}_P");
        }
        #region 디버깅 편의
        if (Managers.Instance.훈련_화면_클릭_스킵 == true)
        {
            Debug.LogWarning("디버깅 모드 [skipTraning] On: TrainingSet 일괄 보컬로 채웠습니다. " +
                "\n (Managers인스펙터 창에서 설정 조정 가능)");

            for (int i = 0; i < 5; ++i)
            {
                var text = GetText(i);
                if (text != null)
                    text.gameObject.SetActive(true);
            }

            return;
        }
        #endregion
    }


}
