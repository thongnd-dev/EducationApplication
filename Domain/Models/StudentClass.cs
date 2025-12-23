using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class StudentClassModel
    {
        public int  Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public DateTime? JoinDate { get; set; }
        public string Status { get; set; }
    }

}
