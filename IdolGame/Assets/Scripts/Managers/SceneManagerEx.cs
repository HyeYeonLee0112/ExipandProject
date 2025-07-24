<<<<<<< HEAD
﻿
using System;
=======
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerEx 
{
    public BaseScene CurrentScene
    {
        get { return GameObject.FindObjectOfType<BaseScene>(); }
    }
<<<<<<< HEAD

    public void LoadScene(Define.Scene type)
    {

        if (CurrentScene != null)
            CurrentScene.Clear();

        if (type == Define.Scene.GameScene)
            Managers.scene.AddComponent<GameScene>();
        else if (type == Define.Scene.RythmGameScene)
            Managers.scene.AddComponent<RythmGameScene>();

=======
    public void LoadScene(Define.Scene type)
    {
        CurrentScene.Clear();
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        SceneManager.LoadScene(GetSceneName(type));
    }

    string  GetSceneName(Define.Scene type)
    {
        string name = System.Enum.GetName(typeof(Define.Scene), type);
        return name;
    }
}
