using UnityEngine;

public class HitEffectManager : MonoBehaviour
{
    public GameObject hitEffectPrefab;

    public Transform spawn_D;
    public Transform spawn_F;
    public Transform spawn_J;
    public Transform spawn_K;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            SpawnEffect(spawn_D);
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            SpawnEffect(spawn_F);
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            SpawnEffect(spawn_J);
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            SpawnEffect(spawn_K);
        }
    }

    void SpawnEffect(Transform spawnPoint)
    {
        Instantiate(hitEffectPrefab, spawnPoint.position, Quaternion.identity);
    }
}
