using NationalBankManagementSystem.Db_Context;
using NationalBankManagementSystem.Helpers;

namespace NationalBankManagementSystem.Operations;

public static class RemoveAccountOperation
{
    public static void Run(BankDbContext db)
    {
        Console.WriteLine("--- Remove Account From Customer ---");

        string accountNumber = ConsoleHelper.ReadString("Account Number : ",
            s => s.Length > 0, "Account number is required.");

        int customerId = ConsoleHelper.ReadInt("Customer Id    : ");

        var link = db.AccountCustomers.Find(accountNumber, customerId);
        if (link == null)
        {
            ConsoleHelper.Error("No link found between that account and customer.");
            return;
        }

        db.AccountCustomers.Remove(link);
        db.SaveChanges();

        Console.WriteLine();
        ConsoleHelper.Success("  Ownership link deleted.");

        bool hasOtherOwners = db.AccountCustomers.Any(ac => ac.AccountNumber == accountNumber);
        if (hasOtherOwners) return;

        // That was the last owner
        if (db.Transactions.Any(t => t.AccountNumber == accountNumber))
        {
            Console.WriteLine("  That was the last owner, but the account has transactions, so it was kept.");
            return;
        }

        var account = db.Accounts.Find(accountNumber);
        if (account != null)
        {
            db.Accounts.Remove(account);
            db.SaveChanges();
            ConsoleHelper.Success($"  That was the last owner - account '{accountNumber}' was also removed.");
        }
    }
}