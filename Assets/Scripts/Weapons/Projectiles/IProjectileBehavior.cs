using UnityEngine;
public interface IProjectileBehavior
{
    void OnUpdate(Projectile projectile);
    void OnHit(Projectile projectile, Collider2D hit);

}
