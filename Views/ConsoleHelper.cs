using System;

namespace SPMS.Views
{
    // Shared console helpers — used by all view classes.
    public static class ConsoleHelper
    {
        public static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.WriteLine("=========================================");
            Console.WriteLine("  " + title);
            Console.WriteLine("=========================================");
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[OK]  " + message);
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[ERR] " + message);
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[..] " + message);
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press ENTER to continue...");
            Console.ReadLine();
        }

        // Reads a non-empty integer from the console.
        // Returns false and sets value = -1 on invalid input.
        public static bool TryReadInt(string prompt, out int value)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out value))
                return true;
            value = -1;
            return false;
        }

        // Reads a yes/no confirmation. Returns true only for 'Y' or 'y'.
        public static bool Confirm(string prompt)
        {
            Console.Write(prompt + " (Y/N): ");
            string input = Console.ReadLine();
            return string.Equals(input, "Y", StringComparison.OrdinalIgnoreCase);
        }
    }
}
