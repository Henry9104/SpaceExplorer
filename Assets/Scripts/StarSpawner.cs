using System.Collections.Generic;
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public List<GameObject> starPrefabs;    // Danh sách prefab ngôi sao
    public BoxCollider2D spawnArea;          // Vùng spawn
    public int starCount = 100;               // Số lượng ngôi sao cần spawn

    private List<GameObject> currentStars = new List<GameObject>();

    void Start()
    {
        SpawnStars(starCount);
    }

    public void SpawnStars(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnStar();
        }
    }

    void SpawnStar()
    {
        if (starPrefabs.Count == 0 || spawnArea == null) return;

        GameObject prefab = starPrefabs[Random.Range(0, starPrefabs.Count)];
        Vector2 spawnPos = GetRandomPointInBounds(spawnArea.bounds);

        GameObject star = Instantiate(prefab, spawnPos, Quaternion.identity);
        currentStars.Add(star);
    }

    Vector2 GetRandomPointInBounds(Bounds bounds)
    {
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = Random.Range(bounds.min.y, bounds.max.y);
        return new Vector2(x, y);
    }

    public void RemoveStar(GameObject star)
    {
        if (currentStars.Contains(star))
        {
            currentStars.Remove(star);
        }
    }

    // Hàm gọi khi một ngôi sao bị thu thập hoặc cần spawn lại
    public void RespawnStars(int count)
    {
        SpawnStars(count);
    }
}
