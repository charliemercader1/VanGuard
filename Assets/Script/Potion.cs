using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Potion : MonoBehaviour
{
    public GameObject potionEffect;
   public void OnCollisionEnter(Collision other)
    {
        if (other.collider.CompareTag("Player"))
        {
            ItemManager itemManager = other.collider.GetComponent<ItemManager>();
            if (itemManager != null)
            {
                itemManager.AddPotion(1);
                Instantiate(potionEffect, transform.position, transform.rotation);
                Destroy(gameObject);
            }
        }
    }

}