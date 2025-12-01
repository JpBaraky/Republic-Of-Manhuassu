using System.Collections.Generic;
using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance;

    private readonly Dictionary<GameObject, Queue<Projectile>> pools 
        = new Dictionary<GameObject, Queue<Projectile>>();

    void Awake()
    {
        Instance = this;
    }

    public Projectile Get(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
            pools[prefab] = new Queue<Projectile>();

        Queue<Projectile> q = pools[prefab];

        Projectile proj;
        if (q.Count > 0)
        {
            proj = q.Dequeue();
            proj.gameObject.SetActive(true);
        }
        else
        {
            GameObject go = Instantiate(prefab);
            proj = go.GetComponent<Projectile>();
        }

        return proj;
    }

    public void Return(Projectile proj, GameObject prefab)
    {
        proj.gameObject.SetActive(false);

        if (!pools.ContainsKey(prefab))
            pools[prefab] = new Queue<Projectile>();

        pools[prefab].Enqueue(proj);
    }
}
