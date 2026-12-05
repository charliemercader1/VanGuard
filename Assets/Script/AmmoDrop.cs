using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoDrop : MonoBehaviour
{
    public GameObject ammoDropEffect;
    public void OnCollisionEnter(Collision collision)
    {
         if (collision.gameObject.CompareTag("Player"))
        {
            WeaponSystem weaponSystem = collision.gameObject.GetComponent<WeaponSystem>();

            if (weaponSystem != null) weaponSystem.PickUpMagazine(1);
            Instantiate(ammoDropEffect, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
