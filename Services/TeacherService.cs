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
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _repo;
        private readonly IClassRepository _classRepo;

        public TeacherService(ITeacherRepository repo, IClassRepository classRepository)
        {
            _repo = repo;
            _classRepo = classRepository;
        }

        // ================================
        // GET
        // ================================
        public Teacher GetById(int id) => _repo.GetById(id);

        public List<Teacher> GetAll(int branchId)
            => _repo.GetByBranchId(branchId);

        public List<Teacher> GetActive(int branchId)
            => _repo.GetActiveTeachers(branchId);


        // ================================
        // ADD TEACHER (with validation)
        // ================================
        public void AddTeacher(Teacher model)
        {
            if (string.IsNullOrWhiteSpace(model.FullName))
                throw new Exception("Tên giáo viên không được để trống.");

            if (_repo.IsExistsByPhone(model.Phone))
                throw new Exception("Số điện thoại đã tồn tại.");

            if (_repo.IsExistsByEmail(model.Email))
                throw new Exception("Email đã tồn tại.");

            model.Status = "Active";
            model.HireDate = DateTime.Now;

            _repo.Insert(model);
        }


        // ================================
        // UPDATE TEACHER
        // ================================
        public void UpdateTeacher(Teacher model)
        {
            if (string.IsNullOrWhiteSpace(model.FullName))
                throw new Exception("Tên giáo viên không hợp lệ.");

            _repo.Update(model);
        }


        // ================================
        // CHECK IF TEACHER CAN TEACH A LEVEL
        // ================================
        public bool CanTeachLevel(int teacherId, string level)
        {
            var teacher = _repo.GetById(teacherId);

            if (teacher == null || string.IsNullOrEmpty(teacher.Levels))
                return false;

            return teacher.Levels.Split(',')
                                 .Select(x => x.Trim().ToLower())
                                 .Contains(level.ToLower());
        }


        // ================================
        // GET TEACHER'S TEACHING LOAD
        // ================================
        public int GetTeachingLoad(int teacherId)
        {
            // Giáo viên đang dạy bao nhiêu lớp (status=Studying)
            var classes = _classRepo.GetByTeacher(teacherId);

            return classes.Count(c => c.Status == "Studying");
        }


        // ================================
        // MAPPING TO VIEWMODEL
        // ================================
        public List<TeacherViewModel> GetTeacherListVM(int branchId)
        {
            var teachers = _repo.GetByBranchId(branchId);

            return teachers.Select(t => new TeacherViewModel
            {
                TeacherId = t.TeacherId,
                FullName = t.FullName,
                Phone = t.Phone,
                Email = t.Email,
                BranchId = t.BranchId,
                Levels = t.Levels,
                Status = t.Status,
                Address = t.Address,
                Degree = t.Degree,
                Cetificate = t.Certificate,
                TeachingLoad = GetTeachingLoad(t.TeacherId)
            }).ToList();
        }

        public bool IsTeacherAvailable(int teacherId, DateTime date, TimeSpan start, TimeSpan end)
        {
            throw new NotImplementedException();
        }
        public List<ClassViewModel> GetClassesByTeacher(int teacherId)
        {
            return _classRepo.GetByTeacher(teacherId)
                .Select(c => new ClassViewModel
                {
                    ClassId = c.ClassId,
                    ClassName = c.ClassName,
                    Levels = c.Levels,
                    Course = c.Course,
                    Room = c.Room,
                    Schedule = c.Schedule,
                    StartDate = c.StartDate ?? DateTime.Now,
                    EndDate = c.EndDate ?? DateTime.Now,
                    MaxStudent = c.MaxStudent,
                    Status = c.Status
                }).ToList();
        }
        public List<ClassModel> GetClassesByBranch(int branchId)
        {
            return _classRepo.GetByBranch(branchId);
        }
        public void UpdateClassesTeacher(int classId, int teacherId)
        {
            var classModel = _classRepo.GetById(classId);
            if (classModel == null)
                throw new Exception("Lớp học không tồn tại.");
            if (classModel.TeacherId == teacherId)
            {
                throw new Exception("Giáo viên đã được gán cho lớp học này.");
            }
            else
            {
                classModel.TeacherId = teacherId;
                _classRepo.Insert(classModel);
            }
        }
        public void Delete(int teacherId)
        {
            var teacher = _repo.GetById(teacherId);
            if (teacher == null)
                throw new Exception("Giáo viên không tồn tại.");
            // Kiểm tra nếu giáo viên đang dạy lớp nào đó
            var classes = _classRepo.GetByTeacher(teacherId);
            if (classes.Any(c => c.Status == "Studying"))
                throw new Exception("Không thể xóa giáo viên đang dạy lớp.");
            _repo.Delete(teacherId);
        }
    }
}
