namespace SPMS.Models
{
    // FR4: Three valid states a parking slot can hold.
    // All transitions enforced by SlotService.UpdateStatus().
    public enum SlotStatus
    {
        Free,
        Reserved,
        Occupied
    }
}
