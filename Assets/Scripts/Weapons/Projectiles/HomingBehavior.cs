using UnityEngine;

public class HomingBehavior : MonoBehaviour, IProjectileBehavior
{
    [Header("Homing")]
    public float turnSpeed = 180f;
    public float range = 10f;

    public void OnUpdate(Projectile proj)
    {
        Enemy target = EnemyTracker.Instance.GetNearest(proj.transform.position, range);
        if (target == null) return;

        Vector2 toTarget = (target.transform.position - proj.transform.position).normalized;
        float step = turnSpeed * Time.deltaTime;

        proj.direction = Vector2.Lerp(proj.direction, toTarget, step).normalized;
    }

    public void OnHit(Projectile proj, Collider2D hit)
    {
        // nothing
    }
}
