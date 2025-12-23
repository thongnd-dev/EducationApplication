using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Services
{
    public interface ITeacherService
    {
        Teacher GetById(int id);
        List<Teacher> GetAll(int branchId);
        List<Teacher> GetActive(int branchId);

        void AddTeacher(Teacher model);
        void UpdateTeacher(Teacher model);

        bool CanTeachLevel(int teacherId, string level);
        int GetTeachingLoad(int teacherId);

        List<TeacherViewModel> GetTeacherListVM(int branchId);
        bool IsTeacherAvailable(int teacherId, DateTime date, TimeSpan start, TimeSpan end);
        List<ClassViewModel> GetClassesByTeacher(int teacherId);
        List<ClassModel> GetClassesByBranch(int branchId);
        void UpdateClassesTeacher(int classId, int teacherId);
        void Delete(int teacherId);
    }
}
