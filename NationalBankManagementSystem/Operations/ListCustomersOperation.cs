using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Db_Context;

namespace NationalBankManagementSystem.Operations;

public static class ListCustomersOperation
{
    public static void Run(BankDbContext db)
    {
        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

        var customers = db.Customers
            .Include(c => c.AccountCustomers)
                .ThenInclude(ac => ac.Account)
                    .ThenInclude(a => a.Branch)
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("  No customers found.");
            return;
        }

        foreach (var c in customers)
        {
            Console.WriteLine($"  #{c.Id} {c.FullName} ({c.CustomerType})");

            if (c.AccountCustomers.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var ac in c.AccountCustomers)
            {
                var a = ac.Account;
                Console.WriteLine(
                    $"      {a.AccountNumber,-10}{a.AccountType,-10} Balance: {a.CurrentBalance,12:N2}   " +
                    $"{ac.OwnershipType,-9}{ac.AccountStatus,-8} @ {a.Branch.Name}");
            }
        }
    }
}