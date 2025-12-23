using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class Branch
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; } = "";
        public string Address { get; set; } = "";
        public long PhoneNumber { get; set; }
        public string Email { get; set; } = "";
        public bool IsActive { get; set; }
    }
}
