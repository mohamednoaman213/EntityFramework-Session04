using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NationalBankManagementSystem.Db_Context;
namespace NationalBankManagementSystem.Configuration
{
public class AccountCustomerConfiguration : IEntityTypeConfiguration<AccountCustomer>
    {
        public void Configure (EntityTypeBuilder<AccountCustomer> builder)
        {
            // Composite key
            builder.HasKey(ac => new { ac.AccountNumber, ac.CustomerId });

            builder.Property(ac => ac.OwnershipType).HasConversion<string>().HasMaxLength(20);
            builder.Property(ac => ac.AccountStatus).HasConversion<string>().HasMaxLength(20);
            builder.Property(ac => ac.OwnershipStartDate).HasColumnType("date");

            builder.HasOne(ac => ac.Account)
               .WithMany(a => a.AccountCustomers)
               .HasForeignKey(ac => ac.AccountNumber)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ac => ac.Customer)
                   .WithMany(c => c.AccountCustomers)
                   .HasForeignKey(ac => ac.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasData(SeedData.AccountCustomers);
        }
    }
}
