using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Services
{
    public interface IDashboardService
    {
        BranchDashboardStats GetBranchOverview(int branchId);
        DashboardChartsDto GetThreeLineChartsData(int branchId);
    }
}
