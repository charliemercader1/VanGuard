using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class distructable : MonoBehaviour
{
    public float Distructable = 40f;
    public void TakeDamage(float damage)
    {
        Distructable -= damage;
        if (Distructable <= 0f)
        {
            Destroy(gameObject);
        }
    }
}

