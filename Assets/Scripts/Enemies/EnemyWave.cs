using UnityEngine;

[CreateAssetMenu(menuName = "BH/Wave")]
public class EnemyWave : ScriptableObject
{
    public EnemySpawnEntry[] entries;
    public float delayAfterWave = 2f;
}
