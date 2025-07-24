using UnityEngine;

public class Define 
{
    public enum Scene
    {
        Unknown,
        Splah,
        Game,
    }

   public enum UIEvent
    {
        Click,
        Enter,
        Exit,

    }

    public const int TitlePopupID = 1001;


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

    public static string[] HomeButtonText = 
    {
            "스케쥴",
            "능력치",
            "헤메코",
            "SNS",
    };
    public static string[] TimePanelText = {
            $"Day: {Managers.Game.Day}Stage: {Managers.Game.Stage}" };
    public static readonly string[] StatText = {
        "보컬",
        "댄스",
        "랩",
        "표현력",
        "비주얼",
        "인성"
    };



    //public const int MAX_ENDING_COUNT = 10;


}
