public class RifleAmmoPickup : Pickup
{
    public override void HandlePickup()
    {
        PlayerStatsManager.Instance.RifleAmmoAdded(72);
        base.HandlePickup();
    }
}