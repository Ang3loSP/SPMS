using System;
using System.Collections.Generic;
using SPMS.Models;
using SPMS.Repositories;

namespace SPMS.Services
{
    // FR2, FR4: Manages slot retrieval and enforces valid state transitions.
    public class SlotService
    {
        private readonly ISlotRepository _slotRepo;

        public SlotService(ISlotRepository slotRepo)
        {
            _slotRepo = slotRepo;
        }

        // FR2: Returns all parking slots for display.
        public List<ParkingSlot> GetAllSlots()
        {
            return _slotRepo.GetAll();
        }

        // FR4: Guard used by ReservationService before creating a reservation.
        public bool IsSlotFree(int slotId)
        {
            ParkingSlot slot = _slotRepo.GetById(slotId);
            if (slot == null) return false;
            return slot.Status == SlotStatus.Free;
        }

        // FR4: Enforces the valid transition table:
        //   Free     -> Reserved  (user reserves)
        //   Reserved -> Free      (user cancels / admin resets)
        //   Occupied -> Free      (admin resets only)
        //   All other transitions are rejected.
        public ParkingSlot UpdateStatus(int slotId, SlotStatus newStatus)
        {
            ParkingSlot slot = _slotRepo.GetById(slotId);
            if (slot == null)
                throw new ArgumentException("Slot ID " + slotId + " not found.");

            bool valid = (slot.Status == SlotStatus.Free && newStatus == SlotStatus.Reserved)
                      || (slot.Status == SlotStatus.Reserved && newStatus == SlotStatus.Free)
                      || (slot.Status == SlotStatus.Occupied && newStatus == SlotStatus.Free);

            if (!valid)
                throw new InvalidOperationException(
                    "Cannot transition slot " + slotId
                    + " from " + slot.Status + " to " + newStatus + ".");

            slot.Status = newStatus;
            _slotRepo.Update(slot);
            return slot;
        }

        // FR5: Admin direct reset — sets status to Free regardless of current state.
        // Bypasses the transition guard intentionally.
        public void AdminResetSlot(int slotId)
        {
            ParkingSlot slot = _slotRepo.GetById(slotId);
            if (slot == null)
                throw new ArgumentException("Slot ID " + slotId + " not found.");

            slot.Status = SlotStatus.Free;
            _slotRepo.Update(slot);
        }
    }
}
