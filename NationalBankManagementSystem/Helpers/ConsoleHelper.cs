using System.Net.Mail;

namespace NationalBankManagementSystem.Helpers;

public static class ConsoleHelper
{
    public static void Success(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }

    public static string ReadString(string prompt, Func<string, bool> isValid, string errorMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (isValid(input)) return input;
            Error("  Invalid input: " + errorMessage);
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value > 0)
                return value;

            Error("  Invalid input: please enter a positive whole number.");
        }
    }

    public static DateTime ReadDate(string prompt, Func<DateTime, bool> isValid, string errorMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParse(Console.ReadLine()?.Trim(), out DateTime value))
            {
                if (isValid(value)) return value.Date;
                Error("  Invalid date: " + errorMessage);
            }
            else
            {
                Error("  Invalid input: please use the format yyyy-MM-dd (e.g. 1995-04-23).");
            }
        }
    }

    public static T ReadEnum<T>(string label) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();

        while (true)
        {
            Console.WriteLine($"{label}:");
            for (int i = 0; i < values.Length; i++)
                Console.WriteLine($"    {i + 1}) {values[i]}");
            Console.Write("  Choice: ");

            if (int.TryParse(Console.ReadLine()?.Trim(), out int n) && n >= 1 && n <= values.Length)
                return values[n - 1];

            Error("  Invalid input: please choose one of the numbers listed.");
        }
    }

    public static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email && email.Contains('.');
        }
        catch
        {
            return false;
        }
    }
}