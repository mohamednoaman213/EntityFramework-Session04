using NationalBankManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalBankManagementSystem.Models
{
   public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public DateTime DateOfBirth { get; set; } 
        public string Email {  get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public CustomerType CustomerType { get; set; }



        //navigation
        public ICollection<AccountCustomer> AccountCustomers { get; set; } = new List<AccountCustomer>();
     

    }
}
