using UnityEngine;

public class NoteEffect : MonoBehaviour
{
    public GameObject hitEffectPrefab;  // 👉 Hit_02 연결해줄 자리
    public Transform spawnPoint;        // 👉 이펙트가 나올 위치

    //아마 불필요한 코드
/*    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))   // 원하는 키 입력
        {
            PlayEffect();
        }
    }

    void PlayEffect()
    {
        GameObject effect = Instantiate(hitEffectPrefab, spawnPoint.position, Quaternion.identity);
        Destroy(effect, 2f); // 2초 뒤 제거
    }*/
}
