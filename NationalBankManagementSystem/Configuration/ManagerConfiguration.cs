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
   public class ManagerConfiguration :IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");
            builder.HasKey(b=>b.Id);
            
            builder.Property(b=>b.FullName).HasMaxLength(200).IsRequired();

            builder.Property(b=>b.Email).HasMaxLength(200).IsRequired();
            builder.HasIndex(b => b.Email).IsUnique();
            builder.Property(b=>b.PhoneNumber).HasMaxLength(20).IsRequired();

            builder.Property(b => b.HireDate).HasColumnType("date");

            //one to one
            builder.HasOne(b=>b.Branch)
                .WithOne(m=>m.Manager)
                .HasForeignKey<Manager>(b=>b.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(b => b.BranchCode).IsUnique();
            builder.Property(m => m.BranchCode).HasMaxLength(10);

            // Seed data
            builder.HasData(SeedData.Managers);
        }
    }
}
