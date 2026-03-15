using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;         // Tốc độ tiến/lùi
    public float rotationSpeed = 180f;   // Độ/giây
    public StarSpawner starSpawner;
    public ScoreManager scoreManager;
    public GameManager gameManager;
    public AsteroidSpawner asteroidSpawner;
    private bool isLose = false;
    public GameObject explosionPrefab;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletForce = 10f;
    private void Start()
    {
        PlayerPrefs.SetInt("Score", 0);
    }
    void Update()
    {
        if (isLose) return;
        float rotateInput = -Input.GetAxisRaw("Horizontal");
        transform.Rotate(0, 0, rotateInput * rotationSpeed * Time.deltaTime);

        float moveInput = Input.GetAxisRaw("Vertical");
        transform.Translate(Vector3.up * moveInput * moveSpeed * Time.deltaTime, Space.Self);

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null) return;

        Transform spawnPoint = firePoint != null ? firePoint : transform;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.velocity = spawnPoint.up * bulletForce;
        }
        Bullet bulletScript = bullet.GetComponent<Bullet>();
  
        Destroy(bullet, 5f);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            isLose = true;
            asteroidSpawner.stopSpawm = true;
            gameManager.Lose();
            Destroy(gameObject);

            GameObject newExplosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(newExplosion, 1f);
        
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Star"))
        {
            Destroy(collision.gameObject);
            starSpawner.SpawnStars(1);
            // Mỗi star được 10 score
            scoreManager.AddScore(10);
        }
    }
}
