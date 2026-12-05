using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cage : InteractSystem
{
    public GameObject InteractFrame;
    public GameObject Prisoner;
    public bool isOpen = false;
    public ItemManager manager;
    // Start is called before the first frame update
    public override void OnInteract()
    {
         if (manager == null){
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            manager = player.GetComponent<ItemManager>();
        }
        if(isOpen == false){
            Destroy(Prisoner);
            isOpen = true;
            Addcoin(20);
            Addprisoner(1);
        }
    }
    void Start()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpen)
        {
            InteractFrame.SetActive(true);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            InteractFrame.SetActive(false);
        }
    }

    public void Addcoin(float amount)
    {
        manager.AddCoin(amount);
    }
    public void Addprisoner(float amount)
    {
        manager.AddPrisoner(amount);
    }
}
