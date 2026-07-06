// Smart Parking Management System (SPMS)
// NQF Level 5 — SDLC Formative Assessment 1
// Developer: Angelo Puza
// Description: A C# console application for managing CBD parking slot reservations.
// MIT Licence applies to all open-source .NET components used herein.

using SPMS.Repositories;
using SPMS.Services;
using SPMS.Views;
using SPMS.Models;

namespace SPMS
{
    class Program
    {
        static void Main(string[] args)
        {
            // Compose all dependencies at the entry point (manual dependency injection).
            IUserRepository userRepo = new InMemoryUserRepository();
            ISlotRepository slotRepo = new InMemorySlotRepository();
            IReservationRepository reservationRepo = new InMemoryReservationRepository();

            SlotService slotService = new SlotService(slotRepo);
            UserService userService = new UserService(userRepo);
            ReservationService reservationService = new ReservationService(reservationRepo, slotService);

            LoginView loginView = new LoginView(userService);
            SlotView slotView = new SlotView(slotService, reservationService);
            AdminView adminView = new AdminView(slotService, reservationService, userRepo);
            MainMenuView mainMenuView = new MainMenuView(slotView, adminView);

            // Application loop: show login, then main menu, then return to login on logout.
            bool appRunning = true;
            while (appRunning)
            {
                User currentUser = loginView.Show();

                if (currentUser == null)
                {
                    // User selected Exit from the login screen.
                    System.Console.WriteLine();
                    System.Console.WriteLine("  Thank you for using SPMS. Goodbye.");
                    appRunning = false;
                }
                else
                {
                    mainMenuView.Show(currentUser);
                    // After logout, loop back to the login screen.
                }
            }
        }
    }
}
