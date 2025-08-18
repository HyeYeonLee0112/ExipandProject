
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerEx 
{
    public BaseScene CurrentScene  //현재 씬
    { get { return GameObject.FindObjectOfType<BaseScene>(); } }

    Define.Scene _curSceneType; //현재 씬 종류

    public Define.Scene CurrentSceneType
    {
        get { 

            if (_curSceneType != Define.Scene.Unknown)
                return _curSceneType;

            //현재 씬이 없으면 그냥 베이직 씬 
            return CurrentScene.SceneType; 


        }
        set { _curSceneType = value; }
    }


    public void ChangeScene(Define.Scene type)
    {

        if (CurrentScene != null)
        {
            //Debug.Log(CurrentScene);
            CurrentScene.Clear();

        }

        CurrentSceneType = type;

        if (type == Define.Scene.GameScene)
            Managers.scene.AddComponent<GameScene>();
        else if (type == Define.Scene.RythmGameScene)
            Managers.scene.AddComponent<RythmGameScene>();

        SceneManager.LoadScene(GetSceneName(type));


    }


    string  GetSceneName(Define.Scene type)
    {
        string name = System.Enum.GetName(typeof(Define.Scene), type);
        return name;
    }
}
