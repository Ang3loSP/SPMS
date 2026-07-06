using System.Collections.Generic;
using SPMS.Models;

namespace SPMS.Repositories
{
    // Seeded with eight parking bays across two zones.
    public class InMemorySlotRepository : ISlotRepository
    {
        private readonly List<ParkingSlot> _slots;

        public InMemorySlotRepository()
        {
            _slots = new List<ParkingSlot>
            {
                new ParkingSlot(1, "Bay A, Zone 1", SlotStatus.Free),
                new ParkingSlot(2, "Bay B, Zone 1", SlotStatus.Free),
                new ParkingSlot(3, "Bay C, Zone 1", SlotStatus.Occupied),
                new ParkingSlot(4, "Bay D, Zone 1", SlotStatus.Free),
                new ParkingSlot(5, "Bay A, Zone 2", SlotStatus.Reserved),
                new ParkingSlot(6, "Bay B, Zone 2", SlotStatus.Free),
                new ParkingSlot(7, "Bay C, Zone 2", SlotStatus.Free),
                new ParkingSlot(8, "Bay D, Zone 2", SlotStatus.Occupied)
            };
        }

        public ParkingSlot GetById(int slotId)
        {
            foreach (ParkingSlot s in _slots)
            {
                if (s.SlotId == slotId) return s;
            }
            return null;
        }

        public List<ParkingSlot> GetAll() { return _slots; }

        public void Update(ParkingSlot slot)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                if (_slots[i].SlotId == slot.SlotId)
                {
                    _slots[i] = slot;
                    return;
                }
            }
        }
    }
}
