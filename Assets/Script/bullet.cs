using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bullet : MonoBehaviour
{
    private Rigidbody rb;
    public float bulletLifeTime = 5f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.velocity = transform.right * 30f;
        
        Destroy(gameObject, bulletLifeTime);

        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }
    public void OnTriggerEnter(Collider other)
    {
        enemy enemy = other.GetComponent<enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(10f);
            Destroy(gameObject);
        }
    }
}
