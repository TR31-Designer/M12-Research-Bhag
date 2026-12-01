using System.Collections.Generic;
using UnityEngine;

public class RedBallSpawner : MonoBehaviour
{
    public GameObject redBallPrefab;

    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 5.5f;

    public float minSpawnInterval = 1.0f;
    public float maxSpawnInterval = 2.5f;

    private float timer;
    private readonly List<GameObject> activeRedBalls = new List<GameObject>();

    public bool isSpawningActive = false;

    void Start()
    {
        ResetTimer();
    }

    void Update()
    {
        if (!isSpawningActive || redBallPrefab == null)
        {
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnRedBall();
            ResetTimer();
        }
    }

    void SpawnRedBall()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        GameObject ballObj = Instantiate(redBallPrefab, spawnPos, Quaternion.identity);
        ballObj.transform.position = spawnPos;
        activeRedBalls.Add(ballObj);
    }

    void ResetTimer()
    {
        timer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    public void ClearAllRedBalls()
    {
        foreach (GameObject ball in activeRedBalls)
        {
            if (ball != null)
            {
                Destroy(ball);
            }
        }
        activeRedBalls.Clear();
    }
}