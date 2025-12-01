using UnityEngine;

public enum AimMode
{
    NearestEnemy,
    Forward,
    RandomDirection,
    Around360
}

[CreateAssetMenu(fileName = "WeaponData", menuName = "Game/Weapon")]
public class WeaponData : ScriptableObject
{
    [Header("Core")]
    public string weaponName = "Basic Weapon";
    public float cooldown = 0.5f;
    public float damage = 5f;

    [Header("Projectile")]
    public Projectile projectilePrefab;
    public int projectilesPerShot = 1;
    public float spreadAngle = 0f;

    [Header("Aim")]
    public AimMode aimMode = AimMode.NearestEnemy;
    public float range = 12f;

    [Header("Overrides")]
    public float customProjectileSpeed = -1f;  // -1 = use prefab default
}
