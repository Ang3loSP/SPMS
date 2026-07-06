using System;
using System.Collections.Generic;
using SPMS.Models;
using SPMS.Repositories;

namespace SPMS.Services
{
    // FR3: Creates and cancels reservations, coordinating with SlotService for state changes.
    public class ReservationService
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly SlotService _slotService;

        public ReservationService(IReservationRepository reservationRepo, SlotService slotService)
        {
            _reservationRepo = reservationRepo;
            _slotService = slotService;
        }

        // Returns the new Reservation on success, or null with an out error message on failure.
        public Reservation CreateReservation(int userId, int slotId, out string errorMessage)
        {
            errorMessage = null;

            if (!_slotService.IsSlotFree(slotId))
            {
                errorMessage = "Slot " + slotId + " is not available. Please choose a FREE slot.";
                return null;
            }

            Reservation reservation = new Reservation(0, userId, slotId, DateTime.Now);
            _reservationRepo.Add(reservation);

            // FR4: transition slot from Free -> Reserved
            _slotService.UpdateStatus(slotId, SlotStatus.Reserved);

            return reservation;
        }

        // Returns true on success, false if the reservation was not found or does not belong to this user.
        public bool CancelReservation(int reservationId, int userId, out string errorMessage)
        {
            errorMessage = null;
            Reservation reservation = _reservationRepo.GetById(reservationId);

            if (reservation == null)
            {
                errorMessage = "No reservation found with ID " + reservationId + ".";
                return false;
            }

            if (reservation.UserId != userId)
            {
                errorMessage = "Reservation " + reservationId + " does not belong to your account.";
                return false;
            }

            // FR4: transition slot from Reserved -> Free
            _slotService.UpdateStatus(reservation.SlotId, SlotStatus.Free);
            _reservationRepo.Delete(reservationId);
            return true;
        }

        public List<Reservation> GetReservationsForUser(int userId)
        {
            return _reservationRepo.GetByUserId(userId);
        }

        // FR5: Admin view of all reservations.
        public List<Reservation> GetAllReservations()
        {
            return _reservationRepo.GetAll();
        }
    }
}
