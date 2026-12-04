public class RifleAmmoPickup : Pickup
{
    public override void HandlePickup()
    {
        PlayerStatsManager.Instance.RifleAmmoPickup(72);
        base.HandlePickup();
    }
}