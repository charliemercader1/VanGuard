using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100f;
    public float Maxhealth = 100f;
    public TextMeshProUGUI healthText;
    public GameObject death;
    void Start()
    {
        healthText.text = health.ToString();
    }
    public void PlayerDamage(float damage)
    {
        health -= damage;
        healthText.text = health.ToString();
        if(health <= 0)
        {
            gameObject.SetActive(false);
            death.SetActive(true);
            Cursor.visible = true;
        }
    }
    public void regen(float heal)
    {
        health += heal;
        if(health > Maxhealth)
        {
            health = Maxhealth;
        }
        healthText.text = health.ToString();
    }
}
