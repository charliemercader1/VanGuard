using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GranadeDrop : MonoBehaviour
{
    public GameObject GranadeDropEffect;
    public void OnCollisionEnter(Collision collision)
    {
         if (collision.gameObject.CompareTag("Player"))
        {
            WeaponSystem weaponSystem = collision.gameObject.GetComponent<WeaponSystem>();

            if (weaponSystem != null) weaponSystem.PickUpGranade(1);
            Instantiate(GranadeDropEffect, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
