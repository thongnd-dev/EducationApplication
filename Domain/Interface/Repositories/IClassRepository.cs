using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Repositories
{
    public interface IClassRepository : IBaseRepository<ClassModel>
    {
        List<ClassModel> GetByBranch(int branchId);
        List<ClassModel> GetByTeacher(int teacherId);
        int GetStudentCount(int classId);
        string GetCurrentClassName(int studentId);
        List<ClassHistoryViewModel> GetClassHistory(int studentId);
        void UpdateStudentClass(int studentId, int newClassId, int oldClassId);
        void UpdateClassesTeacher(int classId, int teacherId);
    }
}
