using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Escape : MonoBehaviour
{
    public TextMeshProUGUI requireText;
    public GameObject player;
    void Start()
    {
        Cursor.visible = false;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ItemManager manager = other.GetComponent<ItemManager>();
            if(manager.prisoner < 3)
            {
                requireText.text = "Rescue all prisoners".ToString();
            }else if(manager.prisoner >= 3)
            {
                SceneController.instance.NextLevel();
            }
        }
    }
    public void OnTriggerExit()
    {
        requireText.text = "";
    }
}
