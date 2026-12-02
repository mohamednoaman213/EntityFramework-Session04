using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NationalBankManagementSystem.Models.Enums;

namespace NationalBankManagementSystem.Models
{
  public class Transaction
    {
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public TransactionType TransactionType { get; set; }



        //navigation
        public Account Account { get; set; }
        public string AccountNumber { get; set; }
    }
}
