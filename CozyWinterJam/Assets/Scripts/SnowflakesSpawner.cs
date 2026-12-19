using UnityEngine;

public class SnowflakesSpawner : MonoBehaviour
{
    [SerializeField] private float spawnRate = 1f;
    [SerializeField] private GameObject snowflakePrefab;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float spawnZ = 7f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnSnowflake", 0f, spawnRate);
    }

    private void SpawnSnowflake()
    {
        float xPosition = Random.Range(-100f, -10f);
        Vector3 spawnPosition = new Vector3(xPosition, 20f, spawnZ);
        GameObject snowflake = Instantiate(snowflakePrefab, spawnPosition, Quaternion.identity);
        Destroy(snowflake, lifetime);
    }
}