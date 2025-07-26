using UnityEngine;

public class Define 
{
    public enum Scene
    {
        Unknown,
        GameScene,
        RythmGameScene,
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

    public static string[] RythmGameSongs =
    {
            null,
            "1내꺼야",
            
    };


    public enum StatType
    {
        Vocal,
        Dance,
        Rap,
        Expression,
        Visual,
        Personality,
        Max,
    }

    public enum Routine
    {
        Training1,
        Weekend,
        Trainging2,
        RythmGame,
    }
    

    #region 텍스트
    public const int TitlePopupID = 1001;

    public static string[] HomeButtonText = 
    {
            "스케쥴",
            "능력치",
            "헤메코",
            "SNS",
    };

    public static readonly string[] StatText = {
        "보컬",
        "댄스",
        "랩",
        "표현력",
        "비주얼",
        "인성"
    };

    public static readonly string[] StartSceneText = {
        "Idol Debut Diary",
        "100%",
        "100%",
        "100%",
        "게임 시작",
        "게임 설정",
        "나가기"
    };

    //public const int MAX_ENDING_COUNT = 10;
    #endregion

}
