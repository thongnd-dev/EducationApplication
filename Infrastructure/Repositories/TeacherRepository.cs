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
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ISqlService _sql;

        public TeacherRepository(ISqlService sql)
        {
            _sql = sql;
        }

        // =============================
        // GET BY ID
        // =============================
        public Teacher GetById(int id)
        {
            var dt = _sql.Query(
                "SELECT * FROM Teachers WHERE TeacherId=@id",
                new SqlParameter("@id", id));

            return dt.Rows.Count == 0
                ? null
                : DataMapper.MapTo<Teacher>(dt.Rows[0]);
        }

        // =============================
        // GET ALL
        // =============================
        public List<Teacher> GetAll()
        {
            return DataMapper.MapToList<Teacher>(
                _sql.Query("SELECT * FROM Teachers ORDER BY FullName"));
        }

        // =============================
        // GET BY BRANCH
        // =============================
        public List<Teacher> GetByBranchId(int branchId)
        {
            var dt = _sql.Query(
                "SELECT * FROM Teachers WHERE BranchId=@b ORDER BY FullName",
                new SqlParameter("@b", branchId));

            return DataMapper.MapToList<Teacher>(dt);
        }

        // =============================
        // GET ACTIVE TEACHERS
        // =============================
        public List<Teacher> GetActiveTeachers(int branchId)
        {
            var dt = _sql.Query(
                @"SELECT * FROM Teachers 
              WHERE BranchId=@b AND Status='Active'
              ORDER BY FullName",
                new SqlParameter("@b", branchId));

            return DataMapper.MapToList<Teacher>(dt);
        }

        // =============================
        // CHECK DUPLICATE PHONE
        // =============================
        public bool IsExistsByPhone(string phone)
        {
            var dt = _sql.Query(
                "SELECT TOP 1 1 FROM Teachers WHERE Phone=@p",
                new SqlParameter("@p", phone));

            return dt.Rows.Count > 0;
        }

        // =============================
        // CHECK DUPLICATE EMAIL
        // =============================
        public bool IsExistsByEmail(string email)
        {
            var dt = _sql.Query(
                "SELECT TOP 1 1 FROM Teachers WHERE Email=@e",
                new SqlParameter("@e", email));

            return dt.Rows.Count > 0;
        }

        // =============================
        // INSERT TEACHER
        // =============================
        public int Insert(Teacher t)
        {
            return _sql.Execute(
            @"INSERT INTO Teachers 
        (FullName, Phone, Email, Address, Degree, Certificate, Levels, BranchId, HireDate, Status)
        VALUES
        (@n, @p, @e, @a, @d, @c, @lv, @b, @hd, @st)",
            new SqlParameter("@n", t.FullName),
            new SqlParameter("@p", t.Phone),
            new SqlParameter("@e", t.Email),
            new SqlParameter("@a", t.Address),
            new SqlParameter("@d", t.Degree),
            new SqlParameter("@c", t.Certificate),
            new SqlParameter("@lv", t.Levels),
            new SqlParameter("@b", t.BranchId),
            new SqlParameter("@hd", t.HireDate),
            new SqlParameter("@st", t.Status)
            );
        }

        // =============================
        // UPDATE TEACHER
        // =============================
        public int Update(Teacher t)
        {
            return _sql.Execute(
            @"UPDATE Teachers SET
            FullName=@n,
            Phone=@p,
            Email=@e,
            Address=@a,
            Degree=@d,
            Certificate=@c,
            Levels=@lv,
            BranchId=@b,
            HireDate=@hd,
            Status=@st
          WHERE TeacherId=@id",
            new SqlParameter("@id", t.TeacherId),
            new SqlParameter("@n", t.FullName),
            new SqlParameter("@p", t.Phone),
            new SqlParameter("@e", t.Email),
            new SqlParameter("@a", t.Address),
            new SqlParameter("@d", t.Degree),
            new SqlParameter("@c", t.Certificate),
            new SqlParameter("@lv", t.Levels),
            new SqlParameter("@b", t.BranchId),
            new SqlParameter("@hd", t.HireDate),
            new SqlParameter("@st", t.Status)
            );
        }

        // =============================
        // DELETE
        // =============================
        public int Delete(int teacherId)
        {
            return _sql.Execute(
                "DELETE FROM Teachers WHERE TeacherId=@id",
                new SqlParameter("@id", teacherId));
        }
    }

}
