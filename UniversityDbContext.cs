using AssignmentNumber2.Configurations;
using AssignmentNumber2.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AssignmentNumber2
{
    public class UniversityDbContext:DbContext
    {
        

        public DbSet<User>      Users { get; set; }
        public DbSet<Course>    Courses { get; set; }  
        public DbSet<Assignment>Assignments { get; set; }
        public DbSet<Comments>  Comments { get; set; }
        public DbSet<Grades>    Grades { get; set; }
        public DbSet<Syllabus>  Syllabus { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            modelBuilder.ApplyConfiguration(new AssignmentConfiguration());
            modelBuilder.ApplyConfiguration(new CommentConfiguration());
            modelBuilder.ApplyConfiguration(new GradeConfiguration());
           

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=UniversityDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
