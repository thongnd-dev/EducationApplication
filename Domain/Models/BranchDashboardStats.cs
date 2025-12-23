using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class BranchDashboardStats
    {
        public int TotalStudents { get; set; }
        public int ActiveClasses { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int NewRegistrations { get; set; }
    }
}
