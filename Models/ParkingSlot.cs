namespace SPMS.Models
{
    public class ParkingSlot
    {
        public int SlotId { get; set; }
        public string Location { get; set; }
        public SlotStatus Status { get; set; }

        public ParkingSlot(int slotId, string location, SlotStatus status)
        {
            SlotId = slotId;
            Location = location;
            Status = status;
        }
    }
}
