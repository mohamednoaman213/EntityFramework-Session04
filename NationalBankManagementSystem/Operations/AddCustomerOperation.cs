using NationalBankManagementSystem.Db_Context;
using NationalBankManagementSystem.Helpers;
using NationalBankManagementSystem.Models;
using NationalBankManagementSystem.Models.Enums;

namespace NationalBankManagementSystem.Operations;

public static class AddCustomerOperation
{
    public static void Run(BankDbContext db)
    {
        Console.WriteLine("--- Add New Customer ---");

        string fullName = ConsoleHelper.ReadString("Full Name       : ",
            s => s.Length is >= 3 and <= 100,
            "Full name must be between 3 and 100 characters.");

        string nationalId = ConsoleHelper.ReadString("National ID     : ",
            s => s.Length == 14 && s.All(char.IsDigit),
            "National ID must be exactly 14 digits.");

        if (db.Customers.Any(c => c.NationalId == nationalId))
        {
            ConsoleHelper.Error("A customer with this National ID already exists.");
            return;
        }

        DateTime dob = ConsoleHelper.ReadDate("Date of Birth  : (yyyy-MM-dd) ",
            d => d < DateTime.Today && d > DateTime.Today.AddYears(-120),
            "Date of birth must be in the past.");

        string email = ConsoleHelper.ReadString("Email           : ",
            ConsoleHelper.IsValidEmail,
            "Please enter a valid email address.");

        string phone = ConsoleHelper.ReadString("Phone           : ",
            s => s.Length is >= 7 and <= 15 && s.All(char.IsDigit),
            "Phone must contain only digits (7 to 15 of them).");

        string address = ConsoleHelper.ReadString("Address         : ",
            s => s.Length is >= 3 and <= 200,
            "Address must be between 3 and 200 characters.");

        CustomerType type = ConsoleHelper.ReadEnum<CustomerType>("Customer Type");

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = type
        };

        db.Customers.Add(customer);
        db.SaveChanges();

        Console.WriteLine();
        ConsoleHelper.Success($"Customer created successfully. CustomerId = {customer.Id}");
    }
}