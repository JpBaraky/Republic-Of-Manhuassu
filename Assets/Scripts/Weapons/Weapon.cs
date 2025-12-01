using UnityEngine;

public class Weapon
{
    private WeaponData data;
    private Transform owner;
    private float cooldownTimer;

    public Weapon(WeaponData weaponData, Transform ownerTransform)
    {
        data = weaponData;
        owner = ownerTransform;
        cooldownTimer = 0f;
    }

    public void Update(float dt)
    {
        cooldownTimer -= dt;
        if (cooldownTimer <= 0f)
        {
            Fire();
            cooldownTimer = data.cooldown;
        }
    }

    private void Fire()
    {
        Vector2 baseDir = GetBaseDirection();
        Vector2[] dirs = GenerateSpreadDirections(baseDir);

        for (int i = 0; i < dirs.Length; i++)
        {
            Projectile proj = ProjectilePool.Instance.Get(data.projectilePrefab.gameObject);
            proj.transform.position = owner.position;

            proj.damage = data.damage;

            if (data.customProjectileSpeed > 0f)
                proj.speed = data.customProjectileSpeed;

            proj.Fire(dirs[i]);
        }
    }

    // -----------------------------------------------------------
    // Direction calculation
    // -----------------------------------------------------------

    private Vector2 GetBaseDirection()
    {
        switch (data.aimMode)
        {
            case AimMode.NearestEnemy:
                return FindNearestEnemyDirection();

            case AimMode.Forward:
                return owner.right.normalized;

            case AimMode.RandomDirection:
                return Random.insideUnitCircle.normalized;

            case AimMode.Around360:
                return Vector2.right; // base direction is irrelevant for 360-shot

            default:
                return Vector2.right;
        }
    }

    // Returns multiple shot directions, applying spread
    private Vector2[] GenerateSpreadDirections(Vector2 baseDir)
    {
        int count = data.projectilesPerShot;

        // 360 mode uses full circular distribution
        if (data.aimMode == AimMode.Around360)
            return Get360Directions();

        // Single shot
        if (count == 1)
            return new Vector2[] { baseDir };

        // Multi-shot with spread angle
        Vector2[] dirs = new Vector2[count];
        float totalSpread = data.spreadAngle;
        float step = 0f;

        if (count > 1)
            step = totalSpread / (count - 1);

        float start = -totalSpread * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float angle = start + step * i;
            dirs[i] = Rotate(baseDir, angle);
        }

        return dirs;
    }

    private Vector2 Rotate(Vector2 dir, float angleDegrees)
    {
        float rad = angleDegrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        return new Vector2(
            dir.x * cos - dir.y * sin,
            dir.x * sin + dir.y * cos
        ).normalized;
    }

    private Vector2 FindNearestEnemyDirection()
    {
        Enemy nearest = EnemyTracker.Instance.GetNearest(owner.position, data.range);
        if (nearest == null)
            return Random.insideUnitCircle.normalized;

        return ((Vector2)nearest.transform.position - (Vector2)owner.position).normalized;
    }

    private Vector2[] Get360Directions()
    {
        int count = data.projectilesPerShot;
        Vector2[] dirs = new Vector2[count];

        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float angle = step * i * Mathf.Deg2Rad;
            dirs[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        return dirs;
    }
}
