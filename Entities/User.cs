using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentNumber2.Entities
{
    public class User
    {
        public int UserId {  get; set; }
        public string UserName { get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string EmailAddress {  get; set; }
        public string PhoneNumber { get; set; }
        public string Role {  get; set; }
        public ICollection<Grades> Grades { get; set; }//one to many user =>Grades
        public ICollection<Course> Courses { get; set; }
        public ICollection<Comments> comments { get; set; }

    }
}
