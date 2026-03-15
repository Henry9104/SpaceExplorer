using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [HideInInspector]
    public AsteroidSpawner spawner;
    public float speed = 2f;           // Tốc độ di chuyển
    public float rotationSpeed = 100f; // Tốc độ xoay (độ/giây)
    private Vector2 direction;         // Hướng di chuyển
    public GameObject explosionPrefab;
    void Start()
    {
        // Chọn hướng di chuyển ngẫu nhiên
        direction = Random.insideUnitCircle.normalized;
    }

    void Update()
    {
        if (spawner.stopSpawm) { return; }
        // Di chuyển
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        // Xoay quanh trục Z (2D)
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        // Kiểm tra ngoài vùng spawn thì hủy và spawn lại
        if (spawner != null && !spawner.IsInsideBounds(transform.position))
        {
            spawner.RemoveAsteroid(gameObject);
            spawner.RespawnAsteroids(1);
            Destroy(gameObject);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Giả sử va chạm làm thiên thạch bị hủy
        if (collision.gameObject.CompareTag("Asteroid") || collision.gameObject.CompareTag("Player"))
        {
            if (spawner != null)
            {
                spawner.RemoveAsteroid(gameObject);
                spawner.RespawnAsteroids(1);
            }
            GameObject newExplosion = Instantiate(explosionPrefab,transform.position,Quaternion.identity);
            Destroy(newExplosion,1f);

            Destroy(gameObject);
        }
    }
}
