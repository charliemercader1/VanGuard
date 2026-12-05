using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopScript : InteractSystem
{
   public GameObject InteractFrame;
   public GameObject OpenShop;
   public Transform SpawnPoint;
   public GameObject Magazine;
   public GameObject Potion;
   public GameObject Granade;

   public ItemManager item;
   public WeaponSystem weapon;

   public int PotionCost = 5;
   public int GranadeCost = 10;
   public int MagazineCost = 5;

    public override void OnInteract()
    {
        OpenShop.SetActive(true);
        weapon.fireAction.action.Disable();
        Cursor.visible = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InteractFrame.SetActive(true);
            item = other.GetComponent<ItemManager>();
            weapon = other.GetComponent<WeaponSystem>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InteractFrame.SetActive(false);
            OpenShop.SetActive(false);
            weapon.fireAction.action.Enable();
            item = null;
            Cursor.visible = false;
        }
        
    }

 public void buyPotion()
    {
        if (item == null || item.coin < PotionCost) return;
        {
            item.coin -= PotionCost;
            Instantiate(Potion, SpawnPoint.position, SpawnPoint.rotation);
        }
    }
    public void buyGranade()
    {
        if (item == null || item.coin < GranadeCost) return;
        {
            item.coin -= GranadeCost;
            Instantiate(Granade, SpawnPoint.position, SpawnPoint.rotation);
        }
    }
    public void buyMagazine()
    {
        if (item == null || item.coin < MagazineCost) return;
        {
            item.coin -= MagazineCost;
            Instantiate(Magazine, SpawnPoint.position, SpawnPoint.rotation);
        }
    }

}
