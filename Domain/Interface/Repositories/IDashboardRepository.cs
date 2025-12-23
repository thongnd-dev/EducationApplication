using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Repositories
{
    public interface IDashboardRepository
    {
        BranchDashboardStats GetBranchDashboardStats(int branchId);

        DashboardChartsDto GetThreeLineChartsData(int branchId);
    }
}
