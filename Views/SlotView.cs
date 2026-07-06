using System;
using System.Collections.Generic;
using SPMS.Models;
using SPMS.Services;

namespace SPMS.Views
{
    // FR2, FR3, FR4: Displays slot list and handles reserve/cancel interactions.
    public class SlotView
    {
        private readonly SlotService _slotService;
        private readonly ReservationService _reservationService;

        public SlotView(SlotService slotService, ReservationService reservationService)
        {
            _slotService = slotService;
            _reservationService = reservationService;
        }

        // FR2: Print all slots in a formatted table.
        public void DisplayAllSlots()
        {
            ConsoleHelper.PrintHeader("Parking Slot Overview");
            List<ParkingSlot> slots = _slotService.GetAllSlots();

            Console.WriteLine(string.Format("  {0,-6} {1,-20} {2}", "ID", "Location", "Status"));
            Console.WriteLine("  " + new string('-', 40));

            foreach (ParkingSlot slot in slots)
            {
                string status = slot.Status.ToString().ToUpper();
                if (slot.Status == SlotStatus.Free)
                    Console.ForegroundColor = ConsoleColor.Green;
                else if (slot.Status == SlotStatus.Reserved)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                else
                    Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(string.Format("  {0,-6} {1,-20} {2}", slot.SlotId, slot.Location, status));
                Console.ResetColor();
            }
            ConsoleHelper.Pause();
        }

        // FR3: Reserve a slot for the logged-in user.
        public void ReserveSlot(User currentUser)
        {
            ConsoleHelper.PrintHeader("Reserve a Parking Slot");
            DisplayAllSlots();

            int slotId;
            if (!ConsoleHelper.TryReadInt("  Enter Slot ID to reserve: ", out slotId))
            {
                ConsoleHelper.PrintError("Input not recognised. Please enter a number.");
                ConsoleHelper.Pause();
                return;
            }

            string error;
            var reservation = _reservationService.CreateReservation(currentUser.UserId, slotId, out error);

            if (reservation != null)
                ConsoleHelper.PrintSuccess(
                    "Slot " + slotId + " reserved. Reservation ID: " + reservation.ReservationId);
            else
                ConsoleHelper.PrintError(error);

            ConsoleHelper.Pause();
        }

        // FR3: Cancel the current user's reservation.
        public void CancelReservation(User currentUser)
        {
            ConsoleHelper.PrintHeader("Cancel a Reservation");

            List<Reservation> myReservations = _reservationService.GetReservationsForUser(currentUser.UserId);
            if (myReservations.Count == 0)
            {
                ConsoleHelper.PrintInfo("You have no active reservations.");
                ConsoleHelper.Pause();
                return;
            }

            Console.WriteLine(string.Format("  {0,-6} {1,-10} {2}", "Res ID", "Slot ID", "Created At"));
            Console.WriteLine("  " + new string('-', 40));
            foreach (Reservation r in myReservations)
                Console.WriteLine(string.Format("  {0,-6} {1,-10} {2}", r.ReservationId, r.SlotId, r.CreatedAt));

            int resId;
            if (!ConsoleHelper.TryReadInt("\n  Enter Reservation ID to cancel: ", out resId))
            {
                ConsoleHelper.PrintError("Input not recognised. Please enter a number.");
                ConsoleHelper.Pause();
                return;
            }

            if (!ConsoleHelper.Confirm("  Are you sure you want to cancel reservation " + resId + "?"))
            {
                ConsoleHelper.PrintInfo("Cancellation aborted.");
                ConsoleHelper.Pause();
                return;
            }

            string error;
            bool success = _reservationService.CancelReservation(resId, currentUser.UserId, out error);

            if (success)
                ConsoleHelper.PrintSuccess("Reservation " + resId + " cancelled. Slot is now FREE.");
            else
                ConsoleHelper.PrintError(error);

            ConsoleHelper.Pause();
        }

        // Shows only the current user's reservations.
        public void ViewMyReservations(User currentUser)
        {
            ConsoleHelper.PrintHeader("My Reservations");
            List<Reservation> myReservations = _reservationService.GetReservationsForUser(currentUser.UserId);

            if (myReservations.Count == 0)
            {
                ConsoleHelper.PrintInfo("You have no active reservations.");
            }
            else
            {
                Console.WriteLine(string.Format("  {0,-6} {1,-10} {2}", "Res ID", "Slot ID", "Created At"));
                Console.WriteLine("  " + new string('-', 40));
                foreach (Reservation r in myReservations)
                    Console.WriteLine(string.Format("  {0,-6} {1,-10} {2}", r.ReservationId, r.SlotId, r.CreatedAt));
            }
            ConsoleHelper.Pause();
        }
    }
}
