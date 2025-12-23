using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Repositories;

public interface IStudentRepository : IBaseRepository<Student>
{
    List<Student> GetByBranchId(int branchId);
    bool IsExistsByPhone(string phone);
    void InsertStudentClass(int classId, int studentId);
    List<Student> GetByClassId(int branchId, int classId);
}
