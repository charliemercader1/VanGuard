using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyBullet : MonoBehaviour
{
    Rigidbody rb;
    public float bulletLifeTime = 5f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.velocity = transform.right * 30f;

        Destroy(gameObject, bulletLifeTime);

        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }
    public void OnTriggerEnter(Collider collision)
    {
        PlayerHealth player = collision.GetComponent<PlayerHealth>();
        Destroy(gameObject);

        if (player != null)
        {
            player.PlayerDamage(5f);
            Destroy(gameObject);
            return;  
        }
    }
}
