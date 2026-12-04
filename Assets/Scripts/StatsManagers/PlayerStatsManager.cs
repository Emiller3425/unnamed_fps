using UnityEngine;

public class PlayerStatsManager : EntityStatsManager
{
    public static PlayerStatsManager Instance { get; private set; }
    private float maxExperiencePoints = 100;
    private float currentExperiencePoints;
    private float experienceToNextLevel;
    protected int maxInventorySize { get; private set; } = 5;
    private static Vector3? respawnPosition;
    public override void Awake()
    {
        base.Awake();
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        } else
        {
            Instance = this;
        }
        experienceToNextLevel = maxExperiencePoints;
    }

    public void OnEnable()
    {
        GameEvents.current.OnUpdateRespawnPosition += UpdatePlayerRespawnPosition;
    }

    // initializes player UI on load with correct values
    private void Start()
    {
        ExperienceAdded(currentExperiencePoints);
        HealthAdded(currentHealth);
        GameEvents.current.LevelChanged(currentLevel);
        if (respawnPosition != null)
        {
            transform.position = respawnPosition.Value;
        }
    }

    public override void BulletDamage(float damage, Vector3 hitNormal)
    {
        base.BulletDamage(damage, hitNormal);
        // Update Health UI
        GameEvents.current.HealthSubtracted(damage, maxHealth, currentHealth);
        if (currentHealth <= 0f)
        {
            HandleDeath(0f);
        }
    }

    public override void ExplosiveDamage(float damage, Vector3 explosionOrigin=default, float explosionRadius=0f, float explosionForce=0f)
    {
        base.ExplosiveDamage(damage);
        // Update Health UI
        GameEvents.current.HealthSubtracted(damage, maxHealth, currentHealth);
        if (currentHealth <= 0f)
        {
            HandleDeath(0f);
        }
    }
    public override void HealthAdded(float healing)
    {
        base.HealthAdded(healing);
        // Update Health UI
        GameEvents.current.HealthAdded(healing, maxHealth, currentHealth);
    }

    public override void EquipmentAdded(int equipmentCount)
    {
        base.EquipmentAdded(equipmentCount);
        GameEvents.current.EquipmentCountChanged(currentEquipment);
    }
    // TODO: Update AmmoChanged (Ammo ui manager) to always know the current weapon ammo type, that way we can just update the reserve ammo 
    // if the picked up type is the equipped type, else we do not update

    public override void PistolAmmoAdded(int pistolAmmoCount)
    {
        base.PistolAmmoAdded(pistolAmmoCount);
        GameEvents.current.ReserveAmmoChanged(typeof(IUsesPistolAmmo), currentPistolAmmo);
    }

    public override void SMGAmmoAdded(int smgAmmoAdded)
    {
        base.SMGAmmoAdded(smgAmmoAdded);
        GameEvents.current.ReserveAmmoChanged(typeof(IUsesSMGAmmo), currentSMGAmmo);
    }

    public override void RifleAmmoAdded(int rifleAmmoAdded)
    {
        base.RifleAmmoAdded(rifleAmmoAdded);
        GameEvents.current.ReserveAmmoChanged(typeof(IUsesRifleAmmo), currentRifleAmmo);
    }

    public override void ShotgunAmmoAdded(int shotgunAmmoAdded)
    {
        base.ShotgunAmmoAdded(shotgunAmmoAdded);
        GameEvents.current.ReserveAmmoChanged(typeof(IUsesRifleAmmo), shotgunAmmoAdded);
    }

    protected override void HandleDeath(float timeToDestroy)
    {
        // base.HandleDeath(timeToDestroy);
        GameEvents.current.PlayerDeath();
    }

    public void ExperienceAdded(float experience, bool isLevelUp = false)
    {
        float previousExperiencePoints;
        previousExperiencePoints = maxExperiencePoints - experienceToNextLevel;

        if (!isLevelUp)
        {
            experienceToNextLevel -= experience;
        } else
        {
            previousExperiencePoints = 0f;
        }

        float currentExperiencePoints = maxExperiencePoints - experienceToNextLevel;

        // Update Experience UI
        GameEvents.current.ExperienceAdded(maxExperiencePoints, currentExperiencePoints, previousExperiencePoints, currentLevel);
        if (experienceToNextLevel <= 0)
        {
            // experience over is negative
            LevelUp(-experienceToNextLevel);
        }
     }
    public int GetPistolAmmo()
    {
        return currentPistolAmmo;
    }
    public void SetPistolAmmo(int ammo)
    {
        currentPistolAmmo = ammo;
    }
    public int GetSMGAmmo()
    {
        return currentSMGAmmo;
    }
    public void SetSMGAmmo(int ammo)
    {
        currentSMGAmmo = ammo;
    }
    public int GetRifleAmmo()
    {
        return currentRifleAmmo;
    }
    public void SetRifleAmmo(int ammo)
    {
        currentRifleAmmo = ammo;
    }
    public int GetShotgunAmmo()
    {
        return currentShotgunAmmo;
    }
    public void SetShotgunAmmo(int ammo)
    {
        currentShotgunAmmo = ammo;
    }
    public int GetMaxInventory()
    {
        return maxInventorySize;
    }
    public void SetMaxInventory(int size)
    {
        maxInventorySize = size;
    }
    public int GetEquipment()
    {
        return currentEquipment;
    }

    public void SetEquipment(int equipmentCount)
    {
        currentEquipment =  equipmentCount;
    }

    public void LevelUp(float experienceOver)
    {
        if (currentLevel < maxLevel)
        {
            currentLevel += 1;
        }
        IncreaseStatsOnLevelUp(experienceOver);
        if (experienceOver > 0)
            ExperienceAdded(experienceOver, true);
    }

    public void IncreaseStatsOnLevelUp(float experienceOver)
    {
        IncreaseHealth();
        IncreaseExperienceToNextLevel(experienceOver);
        // Update Health UI
        GameEvents.current.HealthAdded(0f, maxHealth, currentHealth);
    }

    public void IncreaseExperienceToNextLevel(float experienceOver)
    {
        maxExperiencePoints = currentLevel * 100;
        experienceToNextLevel = maxExperiencePoints - experienceOver;
    }
    public void IncreaseHealth()
    {
        maxHealth += 10f;
        currentHealth = maxHealth;
    }

    public void UpdatePlayerRespawnPosition(Vector3 newRespawnPosition)
    {
        respawnPosition = newRespawnPosition;
    }

    public void OnDisable()
    {
        GameEvents.current.OnUpdateRespawnPosition -= UpdatePlayerRespawnPosition;
    }

    protected override void OnDestroy()
    {
        // TODO: Player death screen
    }
} 