public class PistolAmmoPickup : Pickup
{
    public override void HandlePickup()
    {
        PlayerStatsManager.Instance.PistolAmmoAdded(24);
        base.HandlePickup();
    }
}