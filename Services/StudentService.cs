using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Services
{

    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly IBranchesRepository _branches;
        private readonly IClassRepository _classese;
        private readonly IPaymentRepository _payment;
        private readonly ITeacherRepository _teacher;
        public StudentService(IStudentRepository repo, 
                                IBranchesRepository branches,
                                IClassRepository classese,
                                IPaymentRepository payment,
                                ITeacherRepository teacher)
        {
            _repo = repo;
            _branches = branches;
            _classese = classese;
            _payment = payment;
            _teacher = teacher;
        }
        public void AddStudent(Student s)
        {
            if (string.IsNullOrWhiteSpace(s.FullName))
            {
                throw new ArgumentException("Tên học sinh không được để trống.");
            }
            if (_repo.IsExistsByPhone(s.Phone))
            {
                throw new ArgumentException("Số điện thoại đã tồn tại.");
            }
            if(IsExistsStudentPhone(s.Phone))
            {
                throw new ArgumentException("Số điện thoại đã tồn tại trong chi nhánh.");
            }
            s.Status = "Active";
            s.CreatedDate = DateTime.Now;
            _repo.Insert(s);
        }
        public bool IsExistsStudentPhone(string phone)
        {
            return _repo.IsExistsByPhone(phone);
        }
        public List<StudentViewModel> GetStudentList(int branchId)
        {
            var list = _repo.GetByBranchId(branchId);
            return list.Select(s => new StudentViewModel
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
            }).ToList();
        }

        public Student GetById(int id)
        {
            return _repo.GetById(id);
        }

        public List<ClassHistoryViewModel> GetClassHistory(int studentId)
        {
            var history = _classese.GetClassHistory(studentId);
            return history.Select(h => new ClassHistoryViewModel
            {
                ClassId = h.ClassId,
                ClassName = h.ClassName,
                StartDate = h.StartDate,
                EndDate = h.EndDate
            }).ToList();
        }

        public string GetCurrentClassName(int studentId)
        {
            return _classese.GetCurrentClassName(studentId);
        }

        public List<PaymentViewModel> GetpaymentHistory(int studentId)
        {
            var list = _payment.GetStudentPaymentsByBranch(studentId);
            return list.Select(p => new PaymentViewModel
            {
                Amount = p.Amount,
                Discount = p.Discount,
                Total = p.Total,
                StudentId = p.StudentId,
                ClassId = p.ClassId,
                PayDate = p.PayDate,
                Method = p.Method,
                Note = p.Note,
                ClassName = p.ClassName
            }).ToList();
        }

        public void UpdateStudent(Student student)
        {
            if(string.IsNullOrWhiteSpace(student.FullName))
            {
                throw new ArgumentException("Tên học sinh không được để trống.");
            }
            _repo.Update(student);
        }
        public List<ClassModel> GetClassesByBranch(int branchId)
        {
            return _classese.GetByBranch(branchId);
        }
        public List<Teacher> GetTeacherByBranch(int branchId)
        {
            return _teacher.GetByBranchId(branchId);
        }

        public void AddStudentToClass(int studentId, int classId)
        {
             _repo.InsertStudentClass(classId, studentId);
        }
        public void UpdateStudentClass(int studentId, int newClassId, int oldClassId)
        {
            _classese.UpdateStudentClass(studentId, newClassId, oldClassId);
        }
        public void Delete(int studentId)
        {
            _repo.Delete(studentId);
        }   
    }
}
