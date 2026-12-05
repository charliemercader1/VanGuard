using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using TMPro;

public class ItemManager : MonoBehaviour
{
    public float potion = 0;
    public float coin = 0;
    public float prisoner = 0;
    public TextMeshProUGUI PotionText;
    public TextMeshProUGUI CoinText;
    public TextMeshProUGUI PrisonerText;
    public InputActionReference useitem;
    public PlayerHealth player;

    // Start is called before the first frame update
    void Start()
    {
        player = GetComponent<PlayerHealth>();
        UpdateAmount();
    }
    void OnEnable()
    {
        useitem.action.Enable();
    }
    void OnDisable()
    {
        useitem.action.Disable();
    }

    void Update()
    {
        if (useitem.action.WasPerformedThisFrame())
        {
            addhealth();
        }
        CoinText.text = "Coin: " + coin.ToString();
        PrisonerText.text = "Prisoner: " + prisoner.ToString();
    }

    public void AddPotion(int amount)
    {
        potion += amount;
        PotionText.text = "x " + potion.ToString();
    }
    void UpdateAmount()
    {
        PotionText.text = "x " + potion.ToString();
        
    }
    void addhealth()
    {
        if(player != null && potion > 0 && player.health < player.Maxhealth)
        {
            player.regen(20f);
            potion--;
            UpdateAmount();
        }
    }
    public void AddCoin(float amount)
    {
        coin += amount;
    }
    public void AddPrisoner(float amount)
    {
        prisoner += amount;
    }
}
