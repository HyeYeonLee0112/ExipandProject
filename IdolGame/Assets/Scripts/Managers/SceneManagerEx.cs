
using UnityEngine;

//Unity의 씬 관리 아님.
public class SceneManagerEx 
{
    public BaseScene CurrentScene
    {
        get { return GameObject.FindObjectOfType<BaseScene>(); }
    }

    public void LoadScene(Define.Scene type)
    {
        if (CurrentScene != null)
            CurrentScene.Clear();

        // UI 완전 정리
        Managers.UI.CloseSceneUI();
        Managers.UI.CloseAllPopupUI();

        // @Scene에서 기존 씬 스크립트 컴포넌트 모두 제거
        if (Managers.scene != null)
        {
            // BaseScene을 상속받는 모든 컴포넌트 제거
            BaseScene[] existingScenes = Managers.scene.GetComponents<BaseScene>();
            foreach (BaseScene scene in existingScenes)
            {
                if (scene != null)
                    UnityEngine.Object.Destroy(scene);
            }
        }

/*        if (type == Define.Scene.GameScene)
            Managers.scene.AddComponent<GameScene>();
        else
            Managers.scene.AddComponent<RythmGameScene>();*/


    }

    string  GetSceneName(Define.Scene type)
    {
        string name = System.Enum.GetName(typeof(Define.Scene), type);
        return name;
    }
}
