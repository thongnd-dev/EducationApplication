using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Repositories
{
    public interface IScheduleRepository
    {
        List<Schedule> GetByTeacher(int teacherId);
        List<Schedule> GetByClass(int classId);

        bool HasConflict(int teacherId, DateTime date, TimeSpan start, TimeSpan end);

        int AssignTeacher(int classId, int teacherId);
    }

}
