using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Models;
using NationalBankManagementSystem.Db_Context;
namespace NationalBankManagementSystem.Configuration
{
    public class AccountConfiguration :IEntityTypeConfiguration<Account>
    {
        public void Configure (EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.AccountNumber);
            builder.Property(a => a.AccountNumber).HasMaxLength(20);

            builder.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);

            builder.Property(a => a.CurrentBalance).HasColumnType("decimal(18,2)");

            builder.Property(a => a.OpeningDate).HasColumnType("date");
            

            builder.HasOne(a=>a.Branch)
                .WithMany(b=>b.Accounts)
                .HasForeignKey(a=>a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(a => a.BranchCode).HasMaxLength(10);
            builder.HasData(SeedData.Accounts);

        }
    }
}
