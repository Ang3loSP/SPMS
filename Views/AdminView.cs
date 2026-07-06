using System;
using System.Collections.Generic;
using SPMS.Models;
using SPMS.Services;
using SPMS.Repositories;

namespace SPMS.Views
{
    // FR5: Administrator-only view. Role check performed in MainMenuView before this is called.
    public class AdminView
    {
        private readonly SlotService _slotService;
        private readonly ReservationService _reservationService;
        private readonly IUserRepository _userRepo;

        public AdminView(SlotService slotService, ReservationService reservationService, IUserRepository userRepo)
        {
            _slotService = slotService;
            _reservationService = reservationService;
            _userRepo = userRepo;
        }

        public void Show()
        {
            bool running = true;
            while (running)
            {
                ConsoleHelper.PrintHeader("Admin Panel");
                Console.WriteLine("  [1] View All Active Reservations");
                Console.WriteLine("  [2] Reset Slot Status");
                Console.WriteLine("  [0] Back to Main Menu");
                Console.WriteLine();
                Console.Write("  Select option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ViewAllReservations(); break;
                    case "2": ResetSlot(); break;
                    case "0": running = false; break;
                    default:
                        ConsoleHelper.PrintError("Invalid option. Please enter 1, 2 or 0.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void ViewAllReservations()
        {
            ConsoleHelper.PrintHeader("All Active Reservations");
            List<Reservation> all = _reservationService.GetAllReservations();

            if (all.Count == 0)
            {
                ConsoleHelper.PrintInfo("No active reservations in the system.");
            }
            else
            {
                Console.WriteLine(string.Format("  {0,-6} {1,-12} {2,-10} {3}", "Res ID", "Username", "Slot ID", "Created At"));
                Console.WriteLine("  " + new string('-', 52));
                foreach (Reservation r in all)
                {
                    User u = _userRepo.GetById(r.UserId);
                    string uname = u != null ? u.Username : "Unknown";
                    Console.WriteLine(string.Format("  {0,-6} {1,-12} {2,-10} {3}", r.ReservationId, uname, r.SlotId, r.CreatedAt));
                }
            }
            ConsoleHelper.Pause();
        }

        private void ResetSlot()
        {
            ConsoleHelper.PrintHeader("Reset Slot Status");

            int slotId;
            if (!ConsoleHelper.TryReadInt("  Enter Slot ID to reset to FREE: ", out slotId))
            {
                ConsoleHelper.PrintError("Input not recognised. Please enter a number.");
                ConsoleHelper.Pause();
                return;
            }

            if (!ConsoleHelper.Confirm("  Reset slot " + slotId + " to FREE?"))
            {
                ConsoleHelper.PrintInfo("Reset aborted.");
                ConsoleHelper.Pause();
                return;
            }

            try
            {
                _slotService.AdminResetSlot(slotId);
                ConsoleHelper.PrintSuccess("Slot " + slotId + " has been reset to FREE.");
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }

            ConsoleHelper.Pause();
        }
    }
}
