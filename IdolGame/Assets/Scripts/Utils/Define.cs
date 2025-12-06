using UnityEngine;

public class Define 
{
    public enum Scene
    {
        Unknown,
        GameScene,
    }

   public enum UIEvent
    {
        Click,
        Enter,
        Exit,

    }

    public enum Sound
    {
        Bgm,
        Effect,
        Max,  
    }

    public enum ComboType
    {
        Perfect ,
        Good,
        Bad,
        Miss,
    }
    public static int numsOfComboType = 4;

    public enum StageAssessmentType
    {
        Good,
        Normal,
        Bad,
    }

    //리듬게임 노래
    public enum Songs
    {
        내꺼야 = 1,
        슈퍼소닉,
        맘마미아,
        날바라바라봐,
        위아래,
        핑크베놈,
        필마이리듬,
        Max,


    }

    public enum Routine
    {
        Week1,
        Ranking,
        SelectSong,
        Week2,
        Story,
        Week3,
        RythmGame,
        CharacterSelect,
    }

    public enum Characters { 
        Choha = 1,
        Jian,
        Yeonwoo,
        Seungyeon,
        Chahyun,
        Heena,

        MC,
        RapM,
        VocalM,
        DanceM,

        YeSeul,
        GyeongHyeon,
        EunSeo,

    }

    public enum Concept {
        Fresh,    // 청량 틴크러쉬
        Mature,   // 성숙 우아
        Cute,     // 큐티 발랄
        Sexy,     // 섹시 카리스마
        Hiphop,   // 힙합 걸크러쉬
        Pure      // 청순 몽환
    }

    public enum StatType
    {
        Vocal,
        Dance,
        Rap,
        Expression,
        Visual,
        Personality,
        Max,
        None,
    }

    public enum AlertContent
    {
        Restart,
        GoHome
    }


    #region 텍스트
    public static string[] AlertText =
    {
        $"저장된 버전이 있습니다. \n 새로 시작하겠습니까?",
        $"저장하지 않고 나가면 현재 데이터가 사라집니다. \n 홈으로 나가겠습니까?",
        
    };

    public static string[] HomeButtonText = 
    {
        "스케쥴",
        "능력치",
        "SNS",
        $"Stage {Managers.Game.Stage}",
        $"{Managers.Game.Week}주 차",
    };

    public static readonly string[] StatText = {
        "보컬",
        "댄스",
        "랩",
        "표현력",
        "비주얼",
        "인성"
    };

    public static readonly string[] WeekText = {
        "월요일",
        "화요일",
        "수요일",
        "목요일",
        "금요일",
    };

    public static readonly string[] StartSceneText = {
        "시작",
        "로드",
        //"설정",
        "종료",
    };

    public static readonly string[] StageAssessmentText = {
        "현장 열기가 매우 뜨거웠다. \n 관객들은 다음 무대가 시작된 후에도 환호성을 멈추지 않았다.",
        "특별한 이슈 없이 무난한 무대였다.",
        "당신의 처참한 실력에 관객들은 안타까워 했다.",
    };

    public static readonly string[] SubjectAssessmentText = {
        "완벽했어! 이 정도면 다음 무대 센터는 내 거 아냐?",
        "오늘도 할당량은 채웠다! 내일은 좀 더 집중해 봐야지.",
        "온몸에 힘이 안 들어가. 오늘은 뭘 해도 안 되는 날이네. ",
    };
    #endregion

}
