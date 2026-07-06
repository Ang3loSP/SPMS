using System;
using SPMS.Models;
using SPMS.Services;

namespace SPMS.Views
{
    // FR1: Presents the login prompt & returns the authenticated User.
    public class LoginView
    {
        private readonly UserService _userService;

        public LoginView(UserService userService)
        {
            _userService = userService;
        }

        // Loops until valid credentials are entered or the user chooses to exit.
        // Returns null if the user selects Exit (option 0).
        public User Show()
        {
            while (true)
            {
                ConsoleHelper.PrintHeader("Smart Parking Management System — Login");
                Console.WriteLine("  [1] Login");
                Console.WriteLine("  [0] Exit");
                Console.WriteLine();
                Console.Write("  Select option: ");
                string choice = Console.ReadLine();

                if (choice == "0") return null;

                if (choice != "1")
                {
                    ConsoleHelper.PrintError("Invalid option. Please enter 1 to login or 0 to exit.");
                    ConsoleHelper.Pause();
                    continue;
                }

                Console.Write("  Username: ");
                string username = Console.ReadLine();

                Console.Write("  Password: ");
                string password = ReadMaskedPassword();

                User user = _userService.ValidateLogin(username, password);
                if (user != null)
                {
                    ConsoleHelper.PrintSuccess("Welcome, " + user.Username + "! Role: " + user.Role);
                    ConsoleHelper.Pause();
                    return user;
                }

                ConsoleHelper.PrintError("Invalid username or password. Please try again.");
                ConsoleHelper.Pause();
            }
        }

        // Masks password input with '*' characters.
        private string ReadMaskedPassword()
        {
            string password = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(intercept: true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            }
            while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return password;
        }
    }
}
