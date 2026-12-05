using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Granade : MonoBehaviour
{
    [Header("Granade Stats")]
    public float GranadeLifeTime = 2f;
    public float GranadeDamage = 50f;
    public float GranadeRadius = 5f;
    public float GranadeForce = 20f;
    public LayerMask  EnemyLayer;
    public bool hasExploded = false;
    private Rigidbody rb;
    public GameObject GranadeEffect;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(transform.right * GranadeForce, ForceMode.Impulse);

        Invoke(nameof(Explode), GranadeLifeTime);
    }

    // Update is called once per frame
    void Explode()
    {
    
        if(hasExploded) return;
        hasExploded = true;
        Collider [] hitenemy = Physics.OverlapSphere(transform.position, GranadeRadius, EnemyLayer);

        foreach(Collider hit in hitenemy){
            enemy enemy = hit.GetComponent<enemy>();
            if(enemy != null)
            {
                enemy.TakeDamage(GranadeDamage);
                Instantiate(GranadeEffect, transform.position, transform.rotation);
            }
        }
        Instantiate(GranadeEffect, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}