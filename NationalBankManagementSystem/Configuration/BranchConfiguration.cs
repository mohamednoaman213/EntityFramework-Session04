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
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure (EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches");

            builder.HasKey(b=>b.Code);
            builder.Property(b=>b.Code).HasMaxLength(10);

            builder.Property(b=>b.Name).HasMaxLength(100).IsRequired();

            builder.Property(b => b.Address).HasMaxLength(200).IsRequired();

            builder.Property(b=>b.PhoneNumber).HasMaxLength(20).IsRequired();

            //seeding
            builder.HasData(SeedData.Branches);
        }
    }
}
