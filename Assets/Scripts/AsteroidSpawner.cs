using UnityEngine;
using System.Collections.Generic;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public List<GameObject> asteroidPrefabs;       // Danh sách prefab thiên thạch
    public BoxCollider2D spawnArea;                // Vùng spawn
    public int maxAsteroids = 200;                 // Số lượng tối đa
    public bool stopSpawm = false;
    private List<GameObject> currentAsteroids = new List<GameObject>();

    void Start()
    {
        SpawnInitialAsteroids();
    }

    void SpawnInitialAsteroids()
    {
        for (int i = 0; i < maxAsteroids; i++)
        {
            SpawnAsteroid();
        }
    }

    void SpawnAsteroid()
    {
        if (asteroidPrefabs.Count == 0 || spawnArea == null) return;

        GameObject prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Count)];
        Vector2 spawnPos = GetRandomPointInBounds(spawnArea.bounds);

        GameObject asteroid = Instantiate(prefab, spawnPos, Quaternion.identity);
        currentAsteroids.Add(asteroid);
        float randomScale = Random.Range(1f, 1.5f);
        asteroid.transform.localScale = Vector3.one * randomScale;
        // Gắn callback cho việc bị hủy (nếu cần)
        var asteroidComp = asteroid.GetComponent<Asteroid>();
        if (asteroidComp != null)
        {
            asteroidComp.spawner = this; // Truyền tham chiếu spawner cho asteroid
        }
    }

    Vector2 GetRandomPointInBounds(Bounds bounds)
    {
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = Random.Range(bounds.min.y, bounds.max.y);
        return new Vector2(x, y);
    }

    // Hàm gọi để spawn lại khi thiên thạch bị xóa
    public void RespawnAsteroids(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnAsteroid();
        }
    }
    public bool IsInsideBounds(Vector2 position)
    {
        if (spawnArea == null) return false;

        return spawnArea.bounds.Contains(position);
    }

    // Gỡ bỏ khỏi danh sách khi thiên thạch bị xóa
    public void RemoveAsteroid(GameObject asteroid)
    {
        if (currentAsteroids.Contains(asteroid))
        {
            currentAsteroids.Remove(asteroid);
        }
    }
}
