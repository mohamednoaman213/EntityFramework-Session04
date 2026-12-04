using NationalBankManagementSystem.Models.Enums;

namespace NationalBankManagementSystem.Models
{
   public class Account
    {
        public string AccountNumber{ get; set; }
        public AccountType AccountType { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime OpeningDate { get; set; }


        //Navigation


        public Branch Branch { get; set; }
        public string BranchCode { get; set; } = null!;



        public ICollection<AccountCustomer> AccountCustomers { get; set; } = new List<AccountCustomer>();
        




        public ICollection<Transaction> Transactions { get; set; }= new List<Transaction>();
      
        


}
}
