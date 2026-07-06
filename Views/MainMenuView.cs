using System;
using SPMS.Models;

namespace SPMS.Views
{
    // Routes the logged-in user to the correct view based on their menu choice.
    // FR5: Admin-only option is only rendered for Administrator role.
    public class MainMenuView
    {
        private readonly SlotView _slotView;
        private readonly AdminView _adminView;

        public MainMenuView(SlotView slotView, AdminView adminView)
        {
            _slotView = slotView;
            _adminView = adminView;
        }

        public void Show(User currentUser)
        {
            bool running = true;
            while (running)
            {
                ConsoleHelper.PrintHeader("Main Menu — Welcome, " + currentUser.Username);
                Console.WriteLine("  [1] View Parking Slots");
                Console.WriteLine("  [2] Reserve a Slot");
                Console.WriteLine("  [3] Cancel a Reservation");
                Console.WriteLine("  [4] View My Reservations");

                if (currentUser.Role == UserRole.Administrator)
                    Console.WriteLine("  [5] Admin Panel");

                Console.WriteLine("  [0] Logout");
                Console.WriteLine();
                Console.Write("  Select option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": _slotView.DisplayAllSlots(); break;
                    case "2": _slotView.ReserveSlot(currentUser); break;
                    case "3": _slotView.CancelReservation(currentUser); break;
                    case "4": _slotView.ViewMyReservations(currentUser); break;
                    case "5":
                        if (currentUser.Role == UserRole.Administrator)
                            _adminView.Show();
                        else
                            ConsoleHelper.PrintError("Access denied.");
                        break;
                    case "0":
                        ConsoleHelper.PrintInfo("Logging out. Goodbye, " + currentUser.Username + ".");
                        running = false;
                        break;
                    default:
                        ConsoleHelper.PrintError("Invalid option. Please try again.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }
    }
}
