public class ShotgunAmmoPickup : Pickup
{
    public override void HandlePickup()
    {
        PlayerStatsManager.Instance.ShotgunAmmoPickup(8);
        base.HandlePickup();
    }
}