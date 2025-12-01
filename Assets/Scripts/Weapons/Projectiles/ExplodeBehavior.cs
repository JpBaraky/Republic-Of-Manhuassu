using UnityEngine;

public class ExplodeBehavior : MonoBehaviour, IProjectileBehavior
{
    [Header("Explosion")]
    public float radius = 2f;
    public float damageMultiplier = 1f;

    public void OnUpdate(Projectile proj)
    {
        // nothing
    }

    public void OnHit(Projectile proj, Collider2D hit)
    {
        Collider2D[] cols = Physics2D.OverlapCircleAll(proj.transform.position, radius);

        foreach (var c in cols)
        {
            if (c.TryGetComponent<IDamageable>(out var dmg))
                dmg.TakeDamage(proj.damage * damageMultiplier);
        }

       // proj.ForceReturnToPool();
    }
}
