using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.Core.Forms
{
    public class CreateCourseForm
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [Range(0,10)]
        public int Credit {  get; set; }
    }
}
