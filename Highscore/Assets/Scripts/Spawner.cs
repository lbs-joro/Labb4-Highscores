using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject fallingPrefab;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float xRange = 8f;

    private float timer;

    void Update()
    {
        if(GameManager.Instance.IsGameOver == true)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObject();
            timer = 0f;
        }
    }

    void SpawnObject()
    {
        Vector2 spawnPos = new Vector2(Random.Range(-xRange, xRange), transform.position.y);
        Instantiate(fallingPrefab, spawnPos, Quaternion.identity);
    }
}