using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentNumber2.Entities
{
    public class Comments
        
    {
        public int CommentId {  get; set; }//PK
        public int AssignmentId {  get; set; }
        public Assignment Assignments {  get; set; }//FK
        public int CreatedByUserId { get; set; }
        public User CreatedByUser {  get; set; }//FK
        public DateTime CreatedDate {  get; set; }
        public string? CommentContent {  get; set; }

    }
}
