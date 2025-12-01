using UnityEngine;
using System.Collections.Generic;

public class EnemyTracker : MonoBehaviour
{
    public static EnemyTracker Instance;

    private List<Enemy> enemies = new List<Enemy>();

    void Awake()
    {
        Instance = this;
    }

    public void Register(Enemy e)
    {
        enemies.Add(e);
    }

    public void Unregister(Enemy e)
    {
        enemies.Remove(e);
    }

    public Enemy GetNearest(Vector2 pos, float maxRange)
    {
        Enemy nearest = null;
        float bestDist = maxRange * maxRange;

        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].gameObject.activeSelf) continue;

            float dist = (pos - (Vector2)enemies[i].transform.position).sqrMagnitude;
            if (dist < bestDist)
            {
                bestDist = dist;
                nearest = enemies[i];
            }
        }

        return nearest;
    }
}
