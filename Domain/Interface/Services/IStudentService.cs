using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Services
{
    public interface IStudentService
    {
        Student GetById(int id);
        List<StudentViewModel> GetStudentList(int brandId);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        bool IsExistsStudentPhone(string phone);
        string GetCurrentClassName(int studentId);
        List<ClassHistoryViewModel> GetClassHistory(int studentId);
        List<PaymentViewModel> GetpaymentHistory(int studentId);
        List<ClassModel> GetClassesByBranch(int branchId);
        List<Teacher> GetTeacherByBranch(int branchId);
        void AddStudentToClass(int studentId, int classId);
        void UpdateStudentClass(int studentId, int newClassId, int oldClassId);
        void Delete(int studentId);
    }
}
