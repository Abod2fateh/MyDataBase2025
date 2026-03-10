using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentNumber2.Entities
{
    public class Grades
    {
        public int GradeId {  get; set; }//PK
        public int AssignmentId {  get; set; }
        public Assignment assignment { get; set; }//FK
        public int StudentId { get; set; }
        public User Student { get; set; }//FK
        public int? Grade {  get; set; }
    }
}
