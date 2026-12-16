// TODO: Define Animation Events -- maybe
using System;
using UnityEditor.Timeline.Actions;
using UnityEngine;

public class GameEvents : TemplateMonoBeheavior
{
    public static GameEvents current;
    private void Awake()
    {
        current = this;
    }
    public event Action<int, int> OnAmmoChanged;
    public event Action<Type, int> OnReserveAmmoChanged;
    public event Action<int> OnEquipmentChanged;
    public event Action<int> OnLevelChanged;
    public event Action OnReloadStarted;
    public event Action OnReloadFinished;
    public event Action<string> OnPlaySFX;
    public event Action<string, Vector3, Quaternion> OnPlayParticleSystem;
    public event Action<string, Vector3, Vector3, Vector3, Transform> OnPlayVFX;
    public event Action<float, float, float> OnHealthAdded;
    public event Action<float, float, float> OnHealthSubtracted;
    public event Action<float, float, float, int> OnExperienceAdded;
    public event Action OnSetCrossHairActivated;
    public event Action OnSetCrossHairDeactivated;
    public event Action OnSetHitMarkerActivated;
    public event Action OnSetHitMarkerDeactivated;
    public event Action OnWeaponFired;
    public event Action OnWeaponReloaded;
    public event Action OnEquipmentPrimed;
    public event Action OnEquipmentThrown;
    public event Action<bool> OnTogglePause;
    public event Action<bool> OnTogglePlayerInventory;
    public event Action<float, bool> OnBloom;
    public event Action<bool, bool> OnCrouch;
    public event Action<GameObject> OnWeaponPickup;
    public event Action<GameObject> OnEquipmentPickup;
    public event Action OnScreenResize;
    public event Action<int> OnEntityDeath;
    public event Action<LootTable, Vector3> OnSpawnDrop;
    public event Action OnPlayerDeath;
    public event Action<Vector3> OnUpdateRespawnPosition;
    public event Action OnLevelEnd;
    public event Action<float> OnPlayerRotation;
    public event Action OnEquipmentThrownComplete;
    public event Action<GameObject, Vector3, Vector3, float> OnSpawnLight;
    public event Action<float> OnToggleMinimumCrossHairsWidth;
    public event Action<int> OnBreakMesh;
    public event Action<Type> OnWeaponEquipped;
    public void AmmoChanged(int currentMag, int currentAmmo)
    {
        OnAmmoChanged?.Invoke(currentMag, currentAmmo);
    }
    public void ReserveAmmoChanged(Type ammoType, int reserveAmmoCount)
    {
        OnReserveAmmoChanged?.Invoke(ammoType, reserveAmmoCount);
    }
    public void EquipmentCountChanged(int currentEquipment)
    {
        OnEquipmentChanged?.Invoke(currentEquipment);
    }
    public void LevelChanged(int level)
    {
        OnLevelChanged?.Invoke(level);
    }
    public void ReloadStarted()
    {
        OnReloadStarted?.Invoke();
    }
    public void ReloadFinished()
    {
        OnReloadFinished?.Invoke();
    }
    public void PlaySFX(string clip)
    {
        OnPlaySFX?.Invoke(clip);
    }
    public void PlayParticleSystem(string particlePrefabName, Vector3 position, Quaternion rotation)
    {
        OnPlayParticleSystem?.Invoke(particlePrefabName, position, rotation);
    }
    public void PlayVFX(string shader, Vector3 position, Vector3 rotation, Vector3 velocity, Transform sourceToFollow)
    {
        OnPlayVFX?.Invoke(shader, position, rotation, velocity, sourceToFollow);
    }
    public void ExperienceAdded(float maxExperiencePoints, float currentExperiencePoints, float previousExperiencePoints, int currentLevel)
    {
        OnExperienceAdded?.Invoke(maxExperiencePoints, currentExperiencePoints, previousExperiencePoints, currentLevel);
    }
    public void HealthAdded(float healing, float maxHealth, float currentHealth)
    {
        OnHealthAdded?.Invoke(healing, maxHealth, currentHealth);
    }
    public void HealthSubtracted(float damage, float maxHealth, float currentHealth)
    {
        OnHealthSubtracted?.Invoke(damage, maxHealth, currentHealth);
    }
    public void SetCrossHairActivated()
    {
        OnSetCrossHairActivated?.Invoke();
    }
    public void SetCrossHairDeactivated()
    {
        OnSetCrossHairDeactivated?.Invoke();
    }
    public void SetHitMarkerActivated()
    {
        OnSetHitMarkerActivated?.Invoke();
    }
    public void SetHitMarkerDeactivated()
    {
        OnSetHitMarkerDeactivated?.Invoke();
    }
    public void WeaponFired()
    {
        OnWeaponFired?.Invoke();
    }
    public void WeaponReloaded()
    {
        OnWeaponReloaded?.Invoke();
    }
    public void EquipmentThrown()
    {
        OnEquipmentThrown?.Invoke();
    }
    public void EquipmentPrimed()
    {
        OnEquipmentPrimed?.Invoke();
    }
    public void TogglePause(bool isPauseToggled)
    {
        OnTogglePause?.Invoke(isPauseToggled);
    }
    public void TogglePlayerInventory(bool isPlayerInventoryToggled)
    {
        OnTogglePause?.Invoke(isPlayerInventoryToggled);
    }

    public void Bloom(float velocity, bool fromShotBullet)
    {
        OnBloom?.Invoke(velocity, fromShotBullet);
    }

    public void Crouch(bool isCrouched, bool isGrounded)
    {
        OnCrouch?.Invoke(isCrouched, isGrounded);
    }

    public void WeaponPickup(GameObject weapon)
    {
        OnWeaponPickup?.Invoke(weapon);
    }

    public void EquipmentPickup(GameObject equipment)
    {
        OnEquipmentPickup?.Invoke(equipment);
    }

    public void ScreenResize()
    {
        OnScreenResize?.Invoke();
    }

    public void EntityDeath(int instanceId)
    {
        OnEntityDeath?.Invoke(instanceId);
    }
    public void SpawnDrop(LootTable lootTable, Vector3 position)
    {
        OnSpawnDrop?.Invoke(lootTable, position);
    }
    public void PlayerDeath()
    {
        OnPlayerDeath?.Invoke();
    }
    public void UpdateRespawnPosition(Vector3 newRespawnPosition)
    {
        OnUpdateRespawnPosition?.Invoke(newRespawnPosition);
    }
    public void LevelEnd()
    {
        OnLevelEnd?.Invoke();
    }
    public void PlayerRotation(float rotation)
    {
        OnPlayerRotation?.Invoke(rotation);
    }
    public void EquipmentThrownComplete()
    {
        OnEquipmentThrownComplete?.Invoke();
    }
    public void SpawnLight(GameObject light, Vector3 position, Vector3 rotation, float destroyTimer)
    {
        OnSpawnLight?.Invoke(light, position, rotation, destroyTimer);
    }

    public void ToggleMinimumCrosshairsWidth(float minimumBloom)
    {
        OnToggleMinimumCrossHairsWidth?.Invoke(minimumBloom);
    }
    public void BreakMesh(int instanceId)
    {
        OnBreakMesh?.Invoke(instanceId);
    }

    public void WeaponEquipped(Type weaponType)
    {
        OnWeaponEquipped?.Invoke(weaponType);
    }
}