
using System;
using System.Text.RegularExpressions;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        // Read non-empty text
        public static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }

        // Read a positive integer
        public static int ReadPositiveInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Enter a valid positive number.");
            }
        }

        // Read menu choice
        public static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Enter an integer.");
            }
        }

        // Validate customer name
        public static string ReadName(string message)
        {
            while (true)
            {
                string input = ReadString(message);

                if (Regex.IsMatch(input, @"^[A-Za-z ]+$"))
                {
                    return input;
                }

                Console.WriteLine("Name must contain only letters and spaces.");
            }
        }

        // Validate email
        public static string ReadEmail(string message)
        {
            while (true)
            {
                string input = ReadString(message);

                if (Regex.IsMatch(
                    input,
                    @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
                {
                    return input;
                }

                Console.WriteLine("Invalid email. Example: name@gmail.com");
            }
        }

        // Validate Indian mobile number
        public static string ReadPhoneNumber(string message)
        {
            while (true)
            {
                string input = ReadString(message);

                if (Regex.IsMatch(input, @"^[6-9]\d{9}$"))
                {
                    return input;
                }

                Console.WriteLine(
                    "Enter a valid 10-digit mobile number starting with 6, 7, 8 or 9."
                );
            }
        }

        // Read decimal number
        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(input, out decimal value))
                {
                    return value;
                }

                Console.WriteLine("Enter a valid decimal number.");
            }
        }

        // Read double number
        public static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (double.TryParse(input, out double value))
                {
                    return value;
                }

                Console.WriteLine("Enter a valid number.");
            }
        }

        // Validate address
        public static string ReadAddress(string message)
        {
            while (true)
            {
                string input = ReadString(message);

                if (input.Length >= 5)
                {
                    return input;
                }

                Console.WriteLine("Address must contain at least 5 characters.");
            }
        }
    }
}
