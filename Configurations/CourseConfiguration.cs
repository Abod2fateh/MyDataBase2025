using AssignmentNumber2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentNumber2.Configurations
{
    internal class CourseConfiguration:IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course>builder)
        {
            builder.HasKey(e => e.CourseId);
            //course withe User one to many FK

            builder.HasOne(c=>c.Teacher)
                   .WithMany(e=>e.Courses)
                   .HasForeignKey(c=>c.Teacherid)
                   ;

            

            
           

        }
    }
}
