public class ShotgunAmmoPickup : Pickup
{
    public override void HandlePickup()
    {
        PlayerStatsManager.Instance.ShotgunAmmoAdded(8);
        base.HandlePickup();
    }
}