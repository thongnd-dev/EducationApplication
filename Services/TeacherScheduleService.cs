using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;
using EducationApplication.Infrastructure.Mapping;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Services
{
    public class TeacherScheduleService : ITeacherScheduleService
    {
        private readonly IScheduleRepository _scheduleRepo;
        private readonly IClassRepository _classRepo;
        private readonly ITeacherRepository _teacherRepo;

        public TeacherScheduleService(
            IScheduleRepository scheduleRepo,
            IClassRepository classRepo,
            ITeacherRepository teacherRepo)
        {
            _scheduleRepo = scheduleRepo;
            _classRepo = classRepo;
            _teacherRepo = teacherRepo;
        }

        // ===========================================
        // CHECK IF TEACHER HAS NO CONFLICT
        // ===========================================
        public bool IsTeacherAvailable(
            int teacherId, DateTime date, TimeSpan start, TimeSpan end)
        {
            return !_scheduleRepo.HasConflict(teacherId, date, start, end);
        }

        // ===========================================
        // ASSIGN TEACHER TO CLASS
        // ===========================================
        public void AssignTeacherToClass(int classId, int teacherId)
        {
            var teacher = _teacherRepo.GetById(teacherId);

            if (teacher == null)
                throw new Exception("Giáo viên không tồn tại.");

            var classInfo = _classRepo.GetById(classId);

            if (classInfo == null)
                throw new Exception("Lớp học không tồn tại.");

            // 1. Lấy lịch học của lớp
            var schedule = _scheduleRepo.GetByClass(classId);

            // 2. Kiểm tra trùng giờ buổi nào
            foreach (var buoi in schedule)
            {
                if (!IsTeacherAvailable(teacherId, buoi.Date, buoi.StartTime.Value, buoi.EndTime.Value))
                    throw new Exception($"Giáo viên bị trùng lịch vào ngày {buoi.Date:dd/MM/yyyy}.");
            }

            // 3. Gán giáo viên
            _scheduleRepo.AssignTeacher(classId, teacherId);
        }

        // ===========================================
        // GET FULL TEACHER SCHEDULE
        // ===========================================
        public List<Schedule> GetTeacherSchedule(int teacherId)
        {
            return _scheduleRepo.GetByTeacher(teacherId);
        }
    }


}
