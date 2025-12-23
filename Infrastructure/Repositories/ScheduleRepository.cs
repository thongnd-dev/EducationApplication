using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Models;
using EducationApplication.Infrastructure.Mapping;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Infrastructure.Repositories
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly ISqlService _sql;

        public ScheduleRepository(ISqlService sql)
        {
            _sql = sql;
        }

        public List<Schedule> GetByTeacher(int teacherId)
        {
            var dt = _sql.Query(
                @"SELECT * FROM Schedule 
              WHERE TeacherId=@t 
              ORDER BY Date, StartTime",
                new SqlParameter("@t", teacherId));

            return DataMapper.MapToList<Schedule>(dt);
        }

        public List<Schedule> GetByClass(int classId)
        {
            var dt = _sql.Query(
                @"SELECT * FROM Schedule 
              WHERE ClassId=@c 
              ORDER BY LessonNumber",
                new SqlParameter("@c", classId));

            return DataMapper.MapToList<Schedule>(dt);
        }

        // ===========================================
        // CHECK CONFLICT
        // ===========================================
        public bool HasConflict(int teacherId, DateTime date, TimeSpan start, TimeSpan end)
        {
            var dt = _sql.Query(
                @"SELECT TOP 1 1
              FROM Schedule
              WHERE TeacherId = @t
                AND Date = @d
                AND (
                        (@start BETWEEN StartTime AND EndTime)
                     OR (@end   BETWEEN StartTime AND EndTime)
                     OR (StartTime BETWEEN @start AND @end)
                    )",
                new SqlParameter("@t", teacherId),
                new SqlParameter("@d", date),
                new SqlParameter("@start", start),
                new SqlParameter("@end", end)
            );

            return dt.Rows.Count > 0;
        }

        // ===========================================
        // ASSIGN TEACHER TO CLASS (update Classes)
        // ===========================================
        public int AssignTeacher(int classId, int teacherId)
        {
            return _sql.Execute(
                @"UPDATE Classes
              SET TeacherId=@t
              WHERE ClassId=@c",
                new SqlParameter("@t", teacherId),
                new SqlParameter("@c", classId));
        }
    }

}
