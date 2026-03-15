
using University.Data.Entities;
using University.Data.Context;


namespace University.Data.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly UniversityDbContext _context;

        public StudentRepository(UniversityDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll()
        {
            return _context.Students.ToList();

        }

        public Student GetById(int id)
        {
            return _context.Students.Find(id);

        }

        public void Add(Student student)
        {
            if (student == null)

                throw new ArgumentNullException(nameof(student));
            _context.Students.Add(student);
        }

        public void Update(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            _context.Students.Update(student);
        }
        public void Delete(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));
            _context.Students.Remove(student);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public bool IsExistEmail(string email, int? id = null)
        {
            if (id != null)
            {
                var existingEmail = _context.Students
                    .Where(s => s.Email == email && s.Id != id).FirstOrDefault();
                if (existingEmail == null)
                    return false;
                return true;
            }

            var existingEmailWithoutId = _context.Students
                    .Where(s => s.Email == email).FirstOrDefault();
            if (existingEmailWithoutId == null)
                return false;
            return true;
        }
    }







}

    


