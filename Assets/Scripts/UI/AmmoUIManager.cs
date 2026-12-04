using System;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class AmmoUIManager : MonoBehaviour
{
    public static AmmoUIManager Instance { get; private set; }
    private Type equippedWeaponType;
    [HideInInspector] public TextMeshProUGUI ammoUIText;

    // TODO: Emit the weapon type on init and on swap
    private void OnEnable()
    {
        GameEvents.current.OnWeaponEquipped += SetEquippedWeaponType;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        ammoUIText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        GameEvents.current.OnAmmoChanged += UpdateAmmoUI;
        GameEvents.current.OnReserveAmmoChanged += UpdateReserveAmmoUI;
    }

    private void UpdateAmmoUI(int currentMag, int currentAmmo)
    {
       if (ammoUIText != null)
        {
            if (equippedWeaponType != null) {
                ammoUIText.text = $"{currentMag} / {currentAmmo}";
            } else
            {
                // Clear Ammo UI when we are not holding a weapon
                ammoUIText.text = null;
            }
        } else
        {
            Debug.LogError("Ammo UI Text is null, check component hierachy");
        }
    }

    private void UpdateReserveAmmoUI(Type ammoType, int reserveAmmo)
    {
        bool matches = ammoType.IsAssignableFrom(equippedWeaponType);

        if (ammoUIText != null)
        {
            if (matches) {
                if (equippedWeaponType != null) {
                    string ammoUICurrentMag = ammoUIText.text.Split('/')[0];
                    ammoUIText.text = $"{ammoUICurrentMag}/ {reserveAmmo}";
                } else
                {
                    // Clear Ammo UI when we are not holding a weapon
                    ammoUIText.text = null;
                }
            }
        } else
        {
            Debug.LogError("Ammo UI Text is null, check component hierachy");
        }
    }

    private void SetEquippedWeaponType(Type weaponType)
    {
        equippedWeaponType = weaponType;
    }

    private void OnDestroy()
    {
        GameEvents.current.OnAmmoChanged -= UpdateAmmoUI;
        GameEvents.current.OnReserveAmmoChanged -= UpdateReserveAmmoUI;
    }

}