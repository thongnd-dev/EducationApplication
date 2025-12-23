using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Services
{
    public interface IClassService
    {
        void AddClass(ClassModel cl);
        void SaveClass(ClassModel cl);
        void Delete(int classId);
        List<ClassViewModel> GetClassesByBranch(int branchId);
        ClassViewModel GetClassById(int classId);
        void UpdateStudentClass(int student, int newClassId, int oldClassId);
        List<StudentViewModel> GetStudentsByClass(int classId, int branchId);
    }
}
