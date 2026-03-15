using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Core.DTOs;
using University.Core.Forms;

namespace University.Core.Services
{
    public interface ICourseService
    {
        List<CourseDto> GetAll();
        CourseDto GetById(int id);
        void Create(CreateCourseForm form);
        void Update(int id, UpdateCourseForm form);
        void Delete(int id);
    }
}
