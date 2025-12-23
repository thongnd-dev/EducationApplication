using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repo;
        public DashboardService(IDashboardRepository repo)
        {
            _repo = repo;
        }
        public BranchDashboardStats GetBranchOverview(int branchID)
        {
            return _repo.GetBranchDashboardStats(branchID);
        }
        public DashboardChartsDto GetThreeLineChartsData(int branchId)
        {
            return _repo.GetThreeLineChartsData(branchId);
        }
    }
}
