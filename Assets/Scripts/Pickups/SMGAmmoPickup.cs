public class SMGAmmoPickup : Pickup
{
    public override void HandlePickup()
    {
        PlayerStatsManager.Instance.smgAmmoAdded(72);
        base.HandlePickup();
    }
}