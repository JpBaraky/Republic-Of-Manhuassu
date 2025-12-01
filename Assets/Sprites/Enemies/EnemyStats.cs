using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Game/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    public float maxHealth = 10f;
    public float moveSpeed = 1.5f;
    public float damageOnContact = 5f;
}