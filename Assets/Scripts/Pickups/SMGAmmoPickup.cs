public class SMGAmmoPickup : Pickup
{
    public override void HandlePickup()
    {
        PlayerStatsManager.Instance.SMGAmmoAdded(72);
        base.HandlePickup();
    }
}