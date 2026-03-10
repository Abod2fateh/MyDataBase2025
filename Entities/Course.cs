using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentNumber2.Entities
{
    public class Course
    {
        public int CourseId {  get; set; }//PK
        public string CourseName {  get; set; }
        public int Teacherid { get; set; }
        public User Teacher { get; set; }//Fk
        public DateTime StartDate {  get; set; }
        public DateTime EndDate { get; set; }
        public int? Syllabusid { get; set; }
        public Syllabus syllabus { get; set; }//FK
        public ICollection<Assignment> Assignments {  get; set; }


    }
}
