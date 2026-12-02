using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Db_Context;
using NationalBankManagementSystem.Menu;

namespace NationalBankManagementSystem;

public class Program
{
    public static void Main()
    {
        using var db = new BankDbContext();
        db.Database.Migrate();

        MainMenu.Run(db);

        db.Database.CloseConnection();
        Console.WriteLine("Connection closed. Goodbye!");
    }
}