using UnityEngine;

public class SnowflakesSpawner : MonoBehaviour
{
    [SerializeField] private float spawnRate = 1f;
    [SerializeField] private GameObject snowflakePrefab;
    [SerializeField] private float lifetime = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnSnowflake", 0f, spawnRate);
    }

    private void SpawnSnowflake()
    {
        float xPosition = Random.Range(-150f, 150f);
        Vector2 spawnPosition = new Vector2(xPosition, 6f);
        GameObject snowflake = Instantiate(snowflakePrefab, spawnPosition, Quaternion.identity);
        Destroy(snowflake, lifetime);
    }
}