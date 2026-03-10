using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentNumber2.Entities
{
    public class Assignment
    {
        public int AssignmentId {  get; set; }
        public int CourseId {  get; set; }
        public Course Courses { get; set; }//FK
        public string AssignmentTitle {  get; set; }
        public string? Description { get; set; }
        public float Weight {  get; set; }
        public int MaxGrade {  get; set; }
        public DateTime DueDate {  get; set; }
        public ICollection<Grades> Grade {  get; set; }
        public ICollection<Comments> Comment { get; set; }
    }
}
