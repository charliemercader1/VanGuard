using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public float enemyhealth = 40f;
    public Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void TakeDamage(float damage)
    {
        enemyhealth -= damage;
        if (enemyhealth <= 0f)
        {
            Destroy(gameObject);
        }
    }
}