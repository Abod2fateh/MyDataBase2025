using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Data.Context;
using University.Data.Entities;

namespace University.Data.Repositories
{
    public class CourseRepository:ICourseRepository
    {
        private readonly UniversityDbContext _context;
       public CourseRepository(UniversityDbContext context)
        {
            _context = context;
        }
      public  List<Course> GetAll()
        {
            return _context.Courses.ToList();
        }

        public Course GetById(int id)
        {
            return _context.Courses.Find(id);
        }

        public void Add (Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));
                _context.Courses.Add(course);
        }

        public void Delete(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));
                _context.Courses.Remove(course);
        }

        public void Update(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));
                 _context.Courses.Update(course);
        }
       public void SaveChanges()
        {
            _context.SaveChanges();
        }

    }
}
