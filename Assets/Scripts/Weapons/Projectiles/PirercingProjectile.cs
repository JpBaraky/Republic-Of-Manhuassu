using UnityEngine;

public class PierceBehavior : MonoBehaviour, IProjectileBehavior
{
    public int pierceCount = 3;

    public void OnUpdate(Projectile projectile) { }

    public void OnHit(Projectile projectile, Collider2D hit)
    {
        pierceCount--;
        if (pierceCount <= 0)
         projectile.ForceReturnToPool();
           // Destroy(projectile.gameObject);
    }
}
