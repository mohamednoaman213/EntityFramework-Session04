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
    public class CustomerConfiguration :IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c=>c.Id); 

            builder.Property(c=>c.FullName).HasMaxLength(200).IsRequired();

            builder.Property(c=>c.Address).HasMaxLength(200).IsRequired();

            builder.Property(c=>c.Email).HasMaxLength(100).IsRequired();
            



            builder.Property(c => c.DateOfBirth).HasColumnType("date");

            builder.Property(c=>c.PhoneNumber).HasMaxLength(100);

            builder.Property(c=>c.NationalId).HasMaxLength(100).IsRequired();
            builder.HasIndex(c=>c.NationalId).IsUnique();

            builder.Property(c=>c.CustomerType).HasConversion<string>().HasMaxLength(100);

            builder.HasData(SeedData.Customers);

        }
    }
}
