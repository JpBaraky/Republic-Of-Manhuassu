using UnityEngine;

[CreateAssetMenu(menuName = "BH/Wave Sequence")]
public class WaveSequence : ScriptableObject
{
    public EnemyWave[] waves;
    public bool loopWaves = true;
}
