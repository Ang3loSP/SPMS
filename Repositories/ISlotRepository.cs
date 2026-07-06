using System.Collections.Generic;
using SPMS.Models;

namespace SPMS.Repositories
{
    public interface ISlotRepository
    {
        ParkingSlot GetById(int slotId);
        List<ParkingSlot> GetAll();
        void Update(ParkingSlot slot);
    }
}
