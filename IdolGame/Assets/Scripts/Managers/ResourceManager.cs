using UnityEngine;

public class ResourceManager 
{
    public T Load<T> (string path) where T : Object
    {
        if (Resources.Load<T>(path) == null)
            Debug.Log($"[Load] 로드 실패:{path} ");

        return Resources.Load<T>(path);
    }


    public Sprite LoadSprite (string path)
    {
        Sprite sprite = Resources.Load<Sprite>($"4Art/{path}");
        if(sprite == null)
        {
            Debug.LogWarning($"[Load] 이미지 로드 실패 \n {path} 경로에 없습니다.");
        }

        return sprite;
    }



    public GameObject Instantiate(string path, Transform parent = null)
    {
        GameObject prefab = Load<GameObject>($"1Prefabs/{path}");
        if(prefab == null)
        {
            Debug.Log($"[Instantiate]실패 to load prefab: {path}");
            return null;
        }

        return Object.Instantiate(prefab, parent);
    }

    public void Destroy(GameObject go) {

        if (go == null)
            return;

        Object.Destroy(go);
    }

}
