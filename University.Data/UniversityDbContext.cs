using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Data.Entities;

namespace University.Data
{
    public class UniversityDbContext:DbContext
    {
     public  DbSet<Student> Students {  get; set; }
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options) { }
    }
}
