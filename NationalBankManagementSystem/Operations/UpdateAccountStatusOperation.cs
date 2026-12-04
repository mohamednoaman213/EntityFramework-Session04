using NationalBankManagementSystem.Db_Context;
using NationalBankManagementSystem.Helpers;
using NationalBankManagementSystem.Models.Enums;

namespace NationalBankManagementSystem.Operations;

public static class UpdateAccountStatusOperation
{
    public static void Run(BankDbContext db)
    {
        Console.WriteLine("--- Update Account Status ---");

        string accountNumber = ConsoleHelper.ReadString("Account Number : ",
            s => s.Length > 0, "Account number is required.");

        int customerId = ConsoleHelper.ReadInt("Customer Id    : ");

        var link = db.AccountCustomers.Find(accountNumber, customerId);
        if (link == null)
        {
            ConsoleHelper.Error("No link found between that account and customer.");
            return;
        }

        AccountStatus newStatus = ConsoleHelper.ReadEnum<AccountStatus>("New Status");

        link.AccountStatus = newStatus;
        db.SaveChanges();

        ConsoleHelper.Success($"Status updated to {newStatus}.");
    }
}