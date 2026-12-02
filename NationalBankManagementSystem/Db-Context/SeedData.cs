using NationalBankManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankManagementSystem
{
    public static class SeedData
    {
        public static readonly Branch[] Branches =
        {
        new() { Code = 101, Name = "Alexandria Main Branch", Address = "Corniche Road, Alexandria", PhoneNumber = "034000001" },
        new() { Code = 102, Name = "Cairo Downtown Branch",  Address = "Tahrir Square, Cairo",      PhoneNumber = "022000002" },
        new() { Code = 103, Name = "Giza Branch",            Address = "Pyramids Road, Giza",       PhoneNumber = "023000003" }
    };

        public static readonly Manager[] Managers =
        {
        new() { Id = 1, FullName = "Ahmed Hassan", Email = "ahmed.hassan@nbank.com", PhoneNumber = "01000000001", HireDate = new DateTime(2018, 3, 15), BranchCode = 101 },
        new() { Id = 2, FullName = "Sara Mahmoud", Email = "sara.mahmoud@nbank.com", PhoneNumber = "01000000002", HireDate = new DateTime(2019, 7, 1),  BranchCode = 102 },
        new() { Id = 3, FullName = "Omar Khaled",  Email = "omar.khaled@nbank.com",  PhoneNumber = "01000000003", HireDate = new DateTime(2020, 1, 20), BranchCode = 103 }
    };
    }
}
