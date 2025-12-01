using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    public EnemyStats stats;

    private float currentHealth;
    private Rigidbody2D rb;
    private Transform target;
    private Vector2 moveDirection;

    private bool isAlive = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        EnemyTracker.Instance.Register(this);
        currentHealth = stats.maxHealth;
        isAlive = true;

        // Cache target once for performance
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
    }
    void OnDisable()
    {
        EnemyTracker.Instance.Unregister(this);
    }

    void FixedUpdate()
    {
        if (!isAlive || target == null) return;

        MoveTowardsTarget();
    }

    private void MoveTowardsTarget()
    {
        moveDirection = (target.position - transform.position).normalized;
        rb.linearVelocity = moveDirection * stats.moveSpeed;
    }

    public void TakeDamage(float amount)
    {
        if (!isAlive) return;

        currentHealth -= amount;

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        isAlive = false;
        rb.linearVelocity = Vector2.zero;

        // If using pooling, just disable
        gameObject.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!isAlive) return;

        if (col.collider.CompareTag("Player"))
        {
            // Player damage system will handle receiving this
            // Enemy just reports damage on contact
            // Call: player.TakeDamage(stats.damageOnContact);
        }
    }
    public interface IDamageable
{
    void TakeDamage(float amount);
}
}
    