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
    internal class AssignmentConfiguration:IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment>builder )
        {
            builder.HasKey(a=>a.AssignmentId);

            //Assignment withe Coures one to Many Fk

            builder.HasOne(c=>c.Courses)
                   .WithMany(a=>a.Assignments)
                   .HasForeignKey(a=>a.CourseId)
                   ; 

            builder.Property(a => a.Description)
                   .IsRequired(false);

        }
    }
}
