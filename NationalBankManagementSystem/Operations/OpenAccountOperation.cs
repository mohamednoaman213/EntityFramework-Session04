using NationalBankManagementSystem.Db_Context;
using NationalBankManagementSystem.Helpers;
using NationalBankManagementSystem.Models;
using NationalBankManagementSystem.Models.Enums;

namespace NationalBankManagementSystem.Operations;

public static class OpenAccountOperation
{
    public static void Run(BankDbContext db)
    {
        Console.WriteLine("--- Open New Account ---");

        string accountNumber = ConsoleHelper.ReadString("Account Number : ",
            s => s.Length is >= 1 and <= 20 && !s.Contains(' '),
            "Account number must be 1-20 characters with no spaces.");

        AccountType accountType = ConsoleHelper.ReadEnum<AccountType>("Account Type");

        string branchCode = ConsoleHelper.ReadString("Branch Code    : ",
            s => s.Length is >= 1 and <= 10,
            "Branch code is required (e.g. CAI-01).");

        int customerId = ConsoleHelper.ReadInt("Customer Id    : ");

        OwnershipType role = ConsoleHelper.ReadEnum<OwnershipType>("Ownership Role");

        ConsoleHelper.Success($"Validating branch '{branchCode}' and customer #{customerId}...");

        var branch = db.Branches.Find(branchCode);
        if (branch == null)
        {
            ConsoleHelper.Error($"Branch '{branchCode}' does not exist. Account was not created.");
            return;
        }

        var customer = db.Customers.Find(customerId);
        if (customer == null)
        {
            ConsoleHelper.Error($"Customer #{customerId} does not exist. Account was not created.");
            return;
        }

        var existing = db.Accounts.Find(accountNumber);

        if (existing == null)
        {
            db.Accounts.Add(new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branch.Code,
                CurrentBalance = 0,
                OpeningDate = DateTime.Today
            });
        }
        else
        {
            if (role != OwnershipType.CoHolder)
            {
                ConsoleHelper.Error("This account number already exists. Use role CoHolder to add another holder.");
                return;
            }

            if (db.AccountCustomers.Any(ac => ac.AccountNumber == accountNumber && ac.CustomerId == customerId))
            {
                ConsoleHelper.Error("This customer is already linked to that account.");
                return;
            }
        }

        db.AccountCustomers.Add(new AccountCustomer
        {
            AccountNumber = accountNumber,
            CustomerId = customerId,
            OwnershipType = role,
            OwnershipStartDate = DateTime.Today,
            AccountStatus = AccountStatus.Active
        });

        db.SaveChanges();

        string roleText = role == OwnershipType.Primary ? "Primary owner" : "CoHolder";
        ConsoleHelper.Success($"Account '{accountNumber}' created and linked to customer {customerId} as {roleText}.");
    }
}