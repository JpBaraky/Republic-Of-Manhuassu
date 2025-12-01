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

    protected float timer;
    [HideInInspector]
    public Vector2 direction;

    protected GameObject sourcePrefab;

    // Cached behaviors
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

        gameObject.SetActive(true);
    }

    protected virtual void Update()
    {
        Move();
        TickLifetime();

        for (int i = 0; i < behaviors.Length; i++)
            behaviors[i].OnUpdate(this);
    }

    protected virtual void Move()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    protected virtual void TickLifetime()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            ReturnToPool();
    }

    protected virtual void OnTriggerEnter2D(Collider2D col)
    {
        // call behaviors first
        for (int i = 0; i < behaviors.Length; i++)
            behaviors[i].OnHit(this, col);

        // normal damage logic
        if (col.TryGetComponent<IDamageable>(out var dmg))
        {
            dmg.TakeDamage(damage);

            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            if (destroyOnHit)
                ReturnToPool();
        }
    }

    protected virtual void ReturnToPool()
    {
        if (sourcePrefab != null)
            ProjectilePool.Instance.Return(this, sourcePrefab);
        else
            gameObject.SetActive(false);
    }
}
