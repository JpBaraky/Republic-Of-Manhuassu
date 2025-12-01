using UnityEngine;

public class BounceBehavior : MonoBehaviour, IProjectileBehavior
{
    private Camera cam;
    private float halfW, halfH;
    private float radius;

    void Awake()
    {
        cam = Camera.main;
        halfH = cam.orthographicSize;
        halfW = halfH * cam.aspect;

        var col = GetComponent<CircleCollider2D>();
        radius = col != null ? col.radius * transform.localScale.x : 0.1f;
    }

    public void OnUpdate(Projectile proj)
    {
        Vector3 pos = proj.transform.position;

        if (pos.x - radius < -halfW || pos.x + radius > halfW)
            proj.direction.x = -proj.direction.x;

        if (pos.y - radius < -halfH || pos.y + radius > halfH)
            proj.direction.y = -proj.direction.y;
    }

    public void OnHit(Projectile proj, Collider2D hit)
    {
        // do nothing on hit
    }
}
