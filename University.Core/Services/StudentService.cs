using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Core.DTOs;
using University.Core.Exceptions;
using University.Core.Forms;
using University.Core.Validations;
using University.Data.Entities;
using University.Data.Repositories;

namespace University.Core.Services
{
    public class StudentService:IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentService> _logger;
        public StudentService(IStudentRepository studentRepository, ILogger<StudentService> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }


        public List<StudentDto> GetAll()
        {
            var students = _studentRepository.GetAll();

            return students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email
            }).ToList();
        }


        public StudentDto GetById(int id)
        {
            var student= _studentRepository.GetById(id);
            if (student == null)
            {
                _logger.LogError($"Student with id not found {id}");
                throw new NotFoundException("Student not found");
            }
            return new StudentDto()
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email

            };
        }


        public void Delete(int id)
        {

            var student = _studentRepository.GetById(id);
            if (student == null)
            {
                _logger.LogError($"Student with id not found {id}");
                throw new NotFoundException("Student not found");
            }
            _studentRepository.Delete(student);
            _studentRepository.SaveChanges();
        }


        public void Update(int id, UpdateStudentForm form)
        {
            if (form == null)
            {
                _logger.LogError("UpdateStudentForm is null");
                throw new ArgumentNullException(nameof(form));
            }
            if (id < 0)
            {
                _logger.LogError($"Invalid student id: {id}");
                throw new ArgumentNullException(nameof(id));
            }

            var validation = FormValidator.Validate(form);
            if (!validation.IsValid)
            {
                _logger.LogError($"Validation failed for AddStudentForm: {validation.Errors}");
                throw new BusinessException(validation.Errors);
            }

            var student = _studentRepository.GetById(id);
            if (student == null)
            {
                _logger.LogError($"Student with id not found {id}");
                throw new NotFoundException("Student not found");
            }

            if (_studentRepository.IsExistEmail(form.Email, id))
            {
                _logger.LogError($"Email {form.Email} is already in use");
                throw new BusinessException("this email is already use");
            }


            student.Name = form.Name;
           
            student.Email = form.Email;


            _studentRepository.Update(student);
            _studentRepository.SaveChanges();

        }
    
        public void Create(CreateStudentForm form)
        {
            if (form == null)
            {
                _logger.LogError("AddStudentForm is null");
                throw new ArgumentNullException(nameof(form));
            }

            var validation = FormValidator.Validate(form);
            if (!validation.IsValid)
            {
                _logger.LogError($"Validation failed for AddStudentForm: {validation.Errors}");
                throw new BusinessException(validation.Errors);
            }
            if (_studentRepository.IsExistEmail(form.Email))
            {
                _logger.LogError($"Email {form.Email} is already in use");
                throw new BusinessException("this email is already use");
            }

            var student = new Student()
            {
                Name = form.Name,
                Email = form.Email
            };

            _studentRepository.Add(student);
            _studentRepository.SaveChanges();

        }



    }
}
