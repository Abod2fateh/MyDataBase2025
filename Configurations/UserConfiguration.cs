using AssignmentNumber2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentNumber2.Configurations
{
    internal class UserConfiguration:IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User>builder)
        {
            builder.HasKey(u => u.UserId);

            builder.Property(u => u.FirstName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(u => u.EmailAddress)
                   .HasMaxLength(120)
                   .IsRequired();

            builder.HasIndex(u => u.EmailAddress) 
                   .IsUnique();

            
        }
    }
}
