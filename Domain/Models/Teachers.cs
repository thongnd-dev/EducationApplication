using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public string Degree { get; set; }
        public string Certificate { get; set; }
        public string Levels { get; set; }

        public int BranchId { get; set; }
        public DateTime HireDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
