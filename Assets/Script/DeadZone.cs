using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadZone : MonoBehaviour
{
    public GameObject gameOverUI;
    public GameObject player;
  public void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            gameOverUI.SetActive(true);
        }
    }

    public void FreezePlayer()
    {
        player.GetComponent<playermovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
    }
}
