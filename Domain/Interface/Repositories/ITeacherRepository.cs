using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Repositories
{
    public interface ITeacherRepository : IBaseRepository<Teacher>
    {
        List<Teacher> GetByBranchId(int branchId);
        List<Teacher> GetActiveTeachers(int branchId);
        bool IsExistsByPhone(string phone);
        bool IsExistsByEmail(string email);
    }
}
