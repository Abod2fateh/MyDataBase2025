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
    internal class GradeConfiguration : IEntityTypeConfiguration<Grades>
    {
        public void Configure(EntityTypeBuilder<Grades> builder)
        {
            builder.HasKey(g => g.GradeId);

            //Grade withe User>

            builder.HasOne(u=>u.Student)
                   .WithMany(g=>g.Grades)
                   .HasForeignKey(g=>g.StudentId)
                  .OnDelete(DeleteBehavior.Restrict);

            //Grade withe Assignment

            builder.HasOne(a=>a.assignment)
                   .WithMany(g=>g.Grade)
                   .HasForeignKey(g=>g.AssignmentId) 
                   ;

            builder.Property(g => g.Grade).IsRequired(false);
        }
    }
}
