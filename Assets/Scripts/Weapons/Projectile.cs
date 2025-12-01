using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 10f;
    public float damage = 5f;
    public float lifetime = 2f;
    public bool destroyOnHit = true;

    [Header("Effects")]
    public GameObject hitEffect;

    [HideInInspector] public Vector2 direction;

    protected float timer;
    protected GameObject sourcePrefab;

    private IProjectileBehavior[] behaviors;

    protected virtual void Awake()
    {
        behaviors = GetComponents<IProjectileBehavior>();
    }

    protected virtual void OnEnable()
    {
        timer = lifetime;
    }

    public void SetSourcePrefab(GameObject prefab)
    {
        sourcePrefab = prefab;
    }

    public virtual void Fire(Vector2 dir, float overrideDamage = -1f, float overrideSpeed = -1f)
    {
        direction = dir.normalized;
        timer = lifetime;

        if (overrideDamage > 0f) damage = overrideDamage;
        if (overrideSpeed > 0f) speed = overrideSpeed;

        behaviors = GetComponents<IProjectileBehavior>();

        gameObject.SetActive(true);
    }

    protected virtual void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        foreach (var b in behaviors)
            b.OnUpdate(this);

        timer -= Time.deltaTime;
        if (timer <= 0f)
            ReturnToPoolInternal();
    }

    protected virtual void OnTriggerEnter2D(Collider2D col)
    {
        foreach (var b in behaviors)
            b.OnHit(this, col);

        if (col.TryGetComponent<IDamageable>(out var dmg))
        {
            dmg.TakeDamage(damage);

            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            if (destroyOnHit)
                ReturnToPoolInternal();
        }
    }

    // ────────────────────────────────────────────────
    // INTERNAL POOL RETURN (protected)
    // ────────────────────────────────────────────────
    protected virtual void ReturnToPoolInternal()
    {
        if (sourcePrefab != null)
            ProjectilePool.Instance.Return(this, sourcePrefab);
        else
            gameObject.SetActive(false);
    }

    // ────────────────────────────────────────────────
    // PUBLIC SAFE RETURN (modules call this)
    // ────────────────────────────────────────────────
    public void ForceReturnToPool()
    {
        ReturnToPoolInternal();
    }
}
