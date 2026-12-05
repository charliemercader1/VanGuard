using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class WeaponSystem : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference fireAction;
    public InputActionReference throwGranadeAction;
    public InputActionReference reloadAction;

    [Header("UI")]
    public GameObject ammoDisplay;
    public TextMeshProUGUI MagazineText;
    public TextMeshProUGUI AmmoText;
    public TextMeshProUGUI GranadeText;

    [Header("Bullet")]
    public GameObject Bullet;
    public GameObject Granade;
    public Transform firePoint;
    Animator animator;

    [Header("Weapon Stats")]
    public float MagazineCapacity = 20;
    public float CurrentBullet = 20;
    public float MagazineAmount = 3;
    public float GranadeAmount = 3;
    public float PickUpMagazineAmount;
    public float reloadTime = 1f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    void OnEnable()
    {
        fireAction.action.Enable();
        reloadAction.action.Enable();
        throwGranadeAction.action.Enable();
    }

    void OnDisable()
    {
        fireAction.action.Disable();
        reloadAction.action.Disable();
        throwGranadeAction.action.Disable();
    }

    void Update()
    {
        AmmoChecker();
        AmmoCounter();
        MagazineText.text = "x " + MagazineAmount.ToString();
        GranadeText.text = "x " + GranadeAmount.ToString();

        if (fireAction.action.WasPressedThisFrame())
        {
            Fire();
        }

        if (reloadAction.action.WasPressedThisFrame())
        {
            Reload();
        }
        if (throwGranadeAction.action.WasPressedThisFrame())
        {
            ThrowGranade();
        }
        
    }

    private void Fire()
    {
        if (CurrentBullet <= 0) return;
        ammoDisplay.SetActive(false);
        Instantiate(Bullet, firePoint.position, firePoint.rotation);
        CurrentBullet--;
        animator.Play("shoot", 0, 0f);
    }
    public void ThrowGranade()
    {
        if (GranadeAmount <= 0) return;
        Instantiate(Granade, firePoint.position, firePoint.rotation);
        GranadeAmount--;
    }

    public void Reload()
    {
        if (MagazineAmount <= 0)
        {
            ammoDisplay.SetActive(true);
            return;
        }
        
        if(CurrentBullet == MagazineCapacity)
        {
            return;
        }

        MagazineAmount--;
        CurrentBullet = MagazineCapacity;
    }

    public void AmmoChecker()
    {
        ammoDisplay.SetActive(CurrentBullet <= 0);
    }

    public void PickUpMagazine(float amount)
    {
        MagazineAmount += amount;
    }
    public void PickUpGranade(float amount)
    {
        GranadeAmount += amount;
    }

    void AmmoCounter()
    {
        AmmoText.text = "Ammo: " + CurrentBullet.ToString();
    }

}