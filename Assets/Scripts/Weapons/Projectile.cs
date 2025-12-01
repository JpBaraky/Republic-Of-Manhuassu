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

    private float timer;
    private Vector2 direction;

    // For pooling
    private GameObject sourcePrefab;

    public void SetSourcePrefab(GameObject prefab)
    {
        sourcePrefab = prefab;
    }

    public void Fire(Vector2 dir, float overrideDamage = -1f, float overrideSpeed = -1f)
    {
        direction = dir.normalized;
        timer = lifetime;

        if (overrideDamage > 0f) damage = overrideDamage;
        if (overrideSpeed > 0f) speed = overrideSpeed;

        gameObject.SetActive(true);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.TryGetComponent<IDamageable>(out var dmg))
        {
            dmg.TakeDamage(damage);

            if (hitEffect != null)
                Instantiate(hitEffect, transform.position, Quaternion.identity);

            if (destroyOnHit)
            {
                ReturnToPool();
            }
        }
    }

    private void ReturnToPool()
    {
        if (sourcePrefab != null)
            ProjectilePool.Instance.Return(this, sourcePrefab);
        else
            gameObject.SetActive(false);
    }
}
