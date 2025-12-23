using EducationApplication.Domain.Models;

namespace EducationApplication.Domain.Interface.Services
{
    public interface ITeacherScheduleService
    {
        bool IsTeacherAvailable(int teacherId, DateTime date, TimeSpan start, TimeSpan end);
        void AssignTeacherToClass(int classId, int teacherId);
        List<Schedule> GetTeacherSchedule(int teacherId);
    }

}
