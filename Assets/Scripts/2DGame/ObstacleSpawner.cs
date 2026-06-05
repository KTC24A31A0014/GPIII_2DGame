using UnityEngine;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("障害物")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private GameObject allow;

    [Header("スポーン")]
    [SerializeField] private float minInterval = 1f;
    [SerializeField] private float maxInterval = 3f;
    [SerializeField] private float spawnX      = 12f;

    [Header("飛行物の高さ候補")]
    [SerializeField] private float[] flyingObstacleHeights = { -0.5f, 0f, 1.5f };

    [Header("飛行物出現閾値")]
    [SerializeField] private int flyUnlockScore = 300;

    private Coroutine spawnRoutine;

    // --API--
    public void StartSpawning() => spawnRoutine = StartCoroutine(SpawnLoop());

    public void StopSpawning()
    {
        if (spawnRoutine != null) StopCoroutine(spawnRoutine);

        foreach (var ob in FindObjectsByType<ObstacleMover>(FindObjectsSortMode.None))
        {
            Destroy(ob.gameObject);
        }
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(1.5f);

        while (true)
        {
            float speedFactor = 5f / Mathf.Max(1f, GameManager.Instance.CurrentSpeed);
            float wait = Random.Range(minInterval, maxInterval) * speedFactor;
            yield return new WaitForSeconds(wait);

            SpawnNext();
        }
    }

    private void SpawnNext()
    {
        bool canSpawnFlying = GameManager.Instance.Score >= flyUnlockScore;
        bool spawnFlying = canSpawnFlying && Random.value < 0.3f;

        if (spawnFlying)
        {
            float flyY = flyingObstacleHeights[Random.Range(0, flyingObstacleHeights.Length)];
            Vector3 pos = new Vector3(spawnX, flyY, 0f);
            Instantiate(allow, pos, Quaternion.identity);
        }
        else if (obstaclePrefabs.Length > 0)
        {
            int idx = Random.Range(0, obstaclePrefabs.Length);
            Vector3 pos = new Vector3(spawnX, -1.44f, 0f);
            Instantiate(obstaclePrefabs[idx], pos, Quaternion.identity);
        }
    }
}
