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
    public class ClassRepository : IClassRepository
    {
        private readonly ISqlService _sql;
        public ClassRepository(ISqlService sql)
        {
            _sql = sql;
        }
        int IBaseRepository<ClassModel>.Delete(int id)
        {
            return _sql.Execute(
            "DELETE FROM Classes WHERE ClassId=@id",
            new SqlParameter("@id", id));
        }

        List<ClassModel> IBaseRepository<ClassModel>.GetAll()
        {
            var dt = _sql.Query("SELECT * FROM Classes ORDER BY StartDate DESC");
            return DataMapper.MapToList<ClassModel>(dt);
        }

        List<ClassModel> IClassRepository.GetByBranch(int branchId)
        {
            var dt = _sql.Query(
            "SELECT * FROM Classes WHERE BranchId=@b ORDER BY StartDate DESC",
            new SqlParameter("@b", branchId));

            return DataMapper.MapToList<ClassModel>(dt);
        }

        ClassModel IBaseRepository<ClassModel>.GetById(int id)
        {
            var dt = _sql.Query(
            "SELECT *, Level as Levels FROM Classes WHERE ClassId=@id",
            new SqlParameter("@id", id));

            return dt.Rows.Count == 0
                ? null
                : DataMapper.MapTo<ClassModel>(dt.Rows[0]);
        }

        List<ClassModel> IClassRepository.GetByTeacher(int teacherId)
        {
            var dt = _sql.Query(
                @"SELECT *, Level as  Levels FROM Classes 
                            WHERE TeacherId=@t 
                            ORDER BY StartDate DESC",
            new SqlParameter("@t", teacherId));

            return DataMapper.MapToList<ClassModel>(dt);
        }
        public Dictionary<int, string> GetCurrentClassMap(int branchId)
        {
            var dt = _sql.Query(
            @"SELECT sc.StudentId, c.ClassName
              FROM StudentClass sc
              JOIN Classes c ON sc.ClassId = c.ClassId
              WHERE c.BranchId = @b AND c.Status = 'Studying'",
            new SqlParameter("@b", branchId));
            var map = new Dictionary<int, string>();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                int studentId = Convert.ToInt32(row["StudentId"]);
                string className = row["ClassName"].ToString() ?? "-";
                map[studentId] = className;
            }
            return map;
        }

        string IClassRepository.GetCurrentClassName(int studentId)
        {
            var dt = _sql.Query(
            @"SELECT TOP 1 c.ClassName
              FROM StudentClass sc
              JOIN Classes c ON sc.ClassId = c.ClassId
              WHERE sc.StudentId = @id AND c.Status = 'Studying'",
            new SqlParameter("@id", studentId));

            return dt.Rows.Count == 0 ? "-" : dt.Rows[0]["ClassName"].ToString();
        }

        int IClassRepository.GetStudentCount(int classId)
        {
            var dt = _sql.Query(
            "SELECT COUNT(*) AS Total FROM StudentClass WHERE ClassId=@c",
            new SqlParameter("@c", classId));

            return Convert.ToInt32(dt.Rows[0]["Total"]);
        }

        int IBaseRepository<ClassModel>.Insert(ClassModel c)
        {
            return _sql.Execute(
            @"INSERT INTO Classes
                (ClassName, Level, Course, TeacherId, Room, Schedule, 
                 StartDate, EndDate, MaxStudent, BranchId, Status)
              VALUES
                (@n, @lv, @c, @t, @r, @s, @sd, @ed, @m, @b, @st)",
            new SqlParameter("@n", c.ClassName),
            new SqlParameter("@lv", c.Levels),
            new SqlParameter("@c", c.Course),
            new SqlParameter("@t", (object?)c.TeacherId ?? DBNull.Value),
            new SqlParameter("@r", c.Room),
            new SqlParameter("@s", c.Schedule),
            new SqlParameter("@sd", (object?)c.StartDate ?? DBNull.Value),
            new SqlParameter("@ed", (object?)c.EndDate ?? DBNull.Value),
            new SqlParameter("@m", c.MaxStudent),
            new SqlParameter("@b", c.BranchId),
            new SqlParameter("@st", c.Status)
            );
        }

        int IBaseRepository<ClassModel>.Update(ClassModel c)
        {
            return _sql.Execute(
            @"UPDATE Classes SET 
                ClassName=@n,
                Level=@lv,
                Course=@c,
                TeacherId=@t,
                Room=@r,
                Schedule=@s,
                StartDate=@sd,
                EndDate=@ed,
                MaxStudent=@m,
                BranchId=@b,
                Status=@st
              WHERE ClassId=@id",
            new SqlParameter("@id", c.ClassId),
            new SqlParameter("@n", c.ClassName),
            new SqlParameter("@lv", c.Levels),
            new SqlParameter("@c", c.Course),
            new SqlParameter("@t", (object?)c.TeacherId ?? DBNull.Value),
            new SqlParameter("@r", c.Room),
            new SqlParameter("@s", c.Schedule),
            new SqlParameter("@sd", (object?)c.StartDate ?? DBNull.Value),
            new SqlParameter("@ed", (object?)c.EndDate ?? DBNull.Value),
            new SqlParameter("@m", c.MaxStudent),
            new SqlParameter("@b", c.BranchId),
            new SqlParameter("@st", c.Status)
            );
        }
        public List<ClassHistoryViewModel> GetClassHistory(int studentId)
        {
            var dt = _sql.Query(
            @"SELECT top 30 c.ClassId, c.ClassName, sc.JoinDate AS StartDate, 
                     c.EndDate AS EndDate, c.Course
              FROM StudentClass sc
              JOIN Classes c ON sc.ClassId = c.ClassId
              WHERE sc.StudentId = @id
              ORDER BY sc.JoinDate DESC",
            new SqlParameter("@id", studentId));
            return DataMapper.MapToList<ClassHistoryViewModel>(dt);
        }
        public void UpdateStudentClass(int studentId, int newClassId, int oldClassId)
        {
            // End current class
            _sql.Execute(
            @"UPDATE StudentClass
              SET Status = @st, ClassId = @newClassId
              WHERE StudentId = @sid AND ClassId = @clid",
            new SqlParameter("@clid", oldClassId),
            new SqlParameter("@st", "Studying"),
            new SqlParameter("@sid", studentId));
        }
        public void InsertStudentClass(Student s)
        {
            _sql.Execute(
                @"INSERT INTO StudentClass
                (StudentId, ClassId, JoinDate, State)
              VALUES
                (@n, @lv, @c, @t)"",
            new SqlParameter(""@n"", s.StudentId),
            new SqlParameter(""@lv"", c.Level),  
            new SqlParameter(""@c"", c.Level),
            new SqlParameter(""@t"", c.Course)");
        }
        public void UpdateClassesTeacher(int classId, int teacherId)
        {
            _sql.Execute(
            @"UPDATE Classes SET 
                TeacherId=@t
              WHERE ClassId=@id",
            new SqlParameter("@id", classId),
            new SqlParameter("@t", teacherId)
            );
        }
    }
}