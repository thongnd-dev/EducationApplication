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
    
    public class ClassService : IClassService
    {
        private readonly IStudentRepository _student;
        private readonly IBranchesRepository _branches;
        private readonly IClassRepository _classese;
        private readonly IPaymentRepository _payment;
        public ClassService(IStudentRepository student,
                                IBranchesRepository branches,
                                IClassRepository classese,
                                IPaymentRepository payment)
        {
            _student = student;
            _branches = branches;
            _classese = classese;
            _payment = payment;
        }
        public void AddClass(ClassModel cl)
        {
            _classese.Insert(cl);
        }
        public void Delete(int classId)
        {
            _classese.Delete(classId);
        }
        public List<ClassViewModel> GetClassesByBranch(int branchId)
        {
            var list =  _classese.GetByBranch(branchId);
            return list.Select(s => new ClassViewModel
            {
                ClassId = s.ClassId,
                ClassName = s.ClassName,
                Levels = s.Levels,
                Course = s.Course,
                Room = s.Room,
                Schedule = s.Schedule,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                MaxStudent = s.MaxStudent,
                Status = s.Status
            }).ToList();
        }
        public void SaveClass(ClassModel cl)
        {
            _classese.Update(cl);
        }
        public void UpdateStudentClass(int studentId, int newClassId, int oldClassId)
        {
            _classese.UpdateStudentClass(studentId, newClassId, oldClassId);
        }
        public List<StudentViewModel> GetStudentsByClass(int classId, int branchId)
        {
            var students = _student.GetByClassId(branchId, classId);
            var studentsInClass = students
                .Select(s => new StudentViewModel
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    Phone = s.Phone,
                    BranchName = s.BranchName,
                    ClassName = s.ClassName,
                    Status = s.Status,
                    Email = s.Email,
                    Gender = s.Gender,
                    BirthDay = s.BirthDay,
                    Address = s.Address,
                    ParentName = s.ParentName
                })
                .ToList();
            return studentsInClass;
        }
        public ClassViewModel GetClassById(int classId)
        {
            var c = _classese.GetById(classId);
            if (c == null) return new ClassViewModel();
            return new ClassViewModel
            {
                ClassId = c.ClassId,
                ClassName = c.ClassName,
                Levels = c.Levels,
                Course = c.Course,
                Room = c.Room,
                Schedule = c.Schedule,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                MaxStudent = c.MaxStudent,
                Status = c.Status
            };
        }
    }
}
