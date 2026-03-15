using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject explosionPrefab;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            // nổ asteroid
            if (explosionPrefab != null)
            {
                GameObject ex = Instantiate(
                    explosionPrefab,
                    collision.transform.position,
                    Quaternion.identity
                );

                Destroy(ex, 1f);
            }

            Destroy(collision.gameObject);

            Destroy(gameObject);
        }
    }
}
