using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public WaveSequence waveSequence;
    public Transform player;
    public Camera cam;

    [Header("Spawn Offset Outside Screen")]
    public float outsideOffset = 2f;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        StartCoroutine(RunSpawner());
    }

    private IEnumerator RunSpawner()
    {
        while (true)
        {
            for (int i = 0; i < waveSequence.waves.Length; i++)
            {
                yield return StartCoroutine(RunWave(waveSequence.waves[i]));
                yield return new WaitForSeconds(waveSequence.waves[i].delayAfterWave);
            }

            if (!waveSequence.loopWaves)
                yield break;
        }
    }

    private IEnumerator RunWave(EnemyWave wave)
    {
        for (int i = 0; i < wave.entries.Length; i++)
        {
            EnemySpawnEntry e = wave.entries[i];

            for (int j = 0; j < e.count; j++)
            {
                SpawnEnemyOutsideCamera(e.enemyPrefab);
                yield return new WaitForSeconds(e.interval);
            }
        }
    }

    // -------------------------------------------------------------
    // CAMERA-BASED OUTSIDE SCREEN SPAWN
    // -------------------------------------------------------------
    private void SpawnEnemyOutsideCamera(GameObject prefab)
    {
        Vector3 pos = GetPointOutsideCamera();
        Instantiate(prefab, pos, Quaternion.identity);
    }

    private Vector3 GetPointOutsideCamera()
    {
        float h = cam.orthographicSize;
        float w = h * cam.aspect;

        // pick one of 4 sides
        int side = Random.Range(0, 4);

        Vector3 pos = Vector3.zero;

        switch (side)
        {
            case 0: // Left
                pos.x = cam.transform.position.x - w - outsideOffset;
                pos.y = cam.transform.position.y + Random.Range(-h, h);
                break;

            case 1: // Right
                pos.x = cam.transform.position.x + w + outsideOffset;
                pos.y = cam.transform.position.y + Random.Range(-h, h);
                break;

            case 2: // Top
                pos.y = cam.transform.position.y + h + outsideOffset;
                pos.x = cam.transform.position.x + Random.Range(-w, w);
                break;

            case 3: // Bottom
                pos.y = cam.transform.position.y - h - outsideOffset;
                pos.x = cam.transform.position.x + Random.Range(-w, w);
                break;
        }

        return pos;
    }
}
