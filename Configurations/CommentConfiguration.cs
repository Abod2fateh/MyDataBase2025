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
    internal class CommentConfiguration : IEntityTypeConfiguration<Comments>
    {
        public void Configure(EntityTypeBuilder<Comments> builder)
        {
            builder.HasKey(c => c.CommentId);

            //Comment Withe Assignment one to many Fk

            builder.HasOne(a=>a.Assignments)
                   .WithMany(a=>a.Comment)
                   .HasForeignKey(c=>c.AssignmentId)
                 .OnDelete(DeleteBehavior.NoAction);

            //Comment Withe User FK

            builder.HasOne(u=>u.CreatedByUser)
                   .WithMany(c=>c.comments)
                   .HasForeignKey(c=>c.CreatedByUserId)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.Property(c => c.CommentContent) 
                   .IsRequired(false).HasColumnType("nvarchar(max)");


        }
    }
}
