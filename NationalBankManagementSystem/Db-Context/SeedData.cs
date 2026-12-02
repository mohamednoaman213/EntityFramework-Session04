using NationalBankManagementSystem.Models;
using NationalBankManagementSystem.Models.Enums;

namespace NationalBankManagementSystem.Db_Context;

public static class SeedData
{
    public static readonly Branch[] Branches =
    {
        new() { Code = "CAI-01", Name = "Cairo Main Branch", Address = "Tahrir Square, Cairo", PhoneNumber = "0223456789" },
        new() { Code = "ALX-01", Name = "Alexandria Branch", Address = "Corniche Road, Alexandria", PhoneNumber = "0345678901" }
    };

    public static readonly Manager[] Managers =
    {
        new() { Id = 1, FullName = "Ahmed Hassan", Email = "ahmed.hassan@nbank.com", PhoneNumber = "01000000001", HireDate = new DateTime(2018, 3, 15), BranchCode = "CAI-01" },
        new() { Id = 2, FullName = "Sara Mahmoud", Email = "sara.mahmoud@nbank.com", PhoneNumber = "01000000002", HireDate = new DateTime(2019, 7, 1),  BranchCode = "ALX-01" }
    };

    public static readonly Customer[] Customers =
    {
        new() { Id = 1, FullName = "Ahmed Ali", NationalId = "29005120100011", DateOfBirth = new DateTime(1990, 5, 12),
                Email = "ahmed.ali@gmail.com", PhoneNumber = "01011111111", Address = "12 Nile St-Cairo-Egypt", CustomerType = CustomerType.Individual },
        new() { Id = 2, FullName = "Nile Trading LLC", NationalId = "30001010200022", DateOfBirth = new DateTime(2000, 1, 1),
                Email = "info@niletrading.com", PhoneNumber = "01022222222", Address = "5 Corniche St-Alexandria-Egypt", CustomerType = CustomerType.Business }
    };

    public static readonly Account[] Accounts =
    {
        new() { AccountNumber = "2001-CUR", AccountType = AccountType.Current,  CurrentBalance = 15400m,  OpeningDate = new DateTime(2022, 1, 10), BranchCode = "CAI-01" },
        new() { AccountNumber = "3000-BUS", AccountType = AccountType.Business, CurrentBalance = 120000m, OpeningDate = new DateTime(2023, 6, 1),  BranchCode = "ALX-01" }
    };

    public static readonly AccountCustomer[] AccountCustomers =
    {
        new() { AccountNumber = "2001-CUR", CustomerId = 1, OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2022, 1, 10), AccountStatus = AccountStatus.Active },
        new() { AccountNumber = "3000-BUS", CustomerId = 2, OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2023, 6, 1),  AccountStatus = AccountStatus.Active }
    };
}