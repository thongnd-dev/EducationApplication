using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class ClassModel
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public string Levels { get; set; }
        public string Course { get; set; }

        public int? TeacherId { get; set; }
        public string Room { get; set; }
        public string Schedule { get; set; }  // T2-T4-T6 18:00

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int MaxStudent { get; set; }
        public int BranchId { get; set; }

        public string Status { get; set; }
    }

}
