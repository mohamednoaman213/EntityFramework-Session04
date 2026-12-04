using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Db_Context;
using NationalBankManagementSystem.Helpers;
using NationalBankManagementSystem.Operations;

namespace NationalBankManagementSystem.Menu;

public static class MainMenu
{
    public static void Run(BankDbContext db)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Show();

            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1": AddCustomerOperation.Run(db); break;
                    case "2": OpenAccountOperation.Run(db); break;
                    case "3": UpdateAccountStatusOperation.Run(db); break;
                    case "4": RemoveAccountOperation.Run(db); break;
                    case "5": ListCustomersOperation.Run(db); break;
                    case "0": running = false; continue;
                    default: ConsoleHelper.Error("Invalid choice. Please enter a number from the menu."); break;
                }
            }
            catch (DbUpdateException ex)
            {
                ConsoleHelper.Error("Database error: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                ConsoleHelper.Error("Something went wrong: " + ex.Message);
            }

            ConsoleHelper.Pause();
        }
    }

    private static void Show()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("      National Bank - Management");
        Console.WriteLine("========================================");
        Console.WriteLine(" 1) Add a new Customer");
        Console.WriteLine(" 2) Open a new Account for a Customer");
        Console.WriteLine(" 3) Update Account Status (Active / Closed)");
        Console.WriteLine(" 4) Remove an Account from a Customer");
        Console.WriteLine(" 5) List all Customers (with accounts)");
        Console.WriteLine(" 0) Exit");
        Console.WriteLine("----------------------------------------");
        Console.Write(" Enter choice: ");
    }
}