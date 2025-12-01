using UnityEngine;

public class OnKillSpawnBehavior : MonoBehaviour
{   
    public GameObject spawnPrefab;
    public int spawnCount = 1;

    public void OnPostDamage(Projectile proj, IDamageable target, bool killed)
    {
        if (!killed) return;

        for (int i = 0; i < spawnCount; i++)
        {
            Instantiate(
                spawnPrefab,
                proj.transform.position,
                Quaternion.identity
            );
        }
    }
}