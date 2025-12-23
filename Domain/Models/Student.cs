using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public DateTime? BirthDay { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ParentName { get; set; }
        public string ParentPhone { get; set; }
        public int BranchId { get; set; }
        public int ClassId { get; set; } = 0;
        public string BranchName { get; set; }
         public string ClassName { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
