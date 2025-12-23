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
    public class StudentRepository : IStudentRepository
    {
        private readonly ISqlService _sql;

        public StudentRepository(ISqlService sql)
        {
            _sql = sql;
        }

        public Student GetById(int id)
        {
            var dt = _sql.Query("SELECT * FROM Students WHERE StudentId=@id",
                                new SqlParameter("@id", id));

            return dt.Rows.Count == 0 ? null : DataMapper.MapTo<Student>(dt.Rows[0]);
        }

        public List<Student> GetAll()
        {
            return DataMapper.MapToList<Student>(
                _sql.Query("SELECT * FROM Students"));
        }

        List<Student> IStudentRepository.GetByBranchId(int branchId)
        {
            return DataMapper.MapToList<Student>(
                _sql.Query(@"SELECT DISTINCT Top 30 st.StudentId, st.FullName,st.BirthDay, st.Gender, st.Phone
                            ,st.Email, st.Status, b.BranchName , c.ClassName, st.Address, st.ParentName, IsNull(c.ClassId,0) ClassId
                            FROM Students st
                            JOIN Branches b ON st.BranchId = b.BranchId 
                            LEFT JOIN StudentClass sc on st.StudentId = sc.StudentId
                            LEFT JOIN Classes c ON c.ClassId = sc.ClassId AND c.Status = 'Studying'
                            WHERE st.BranchId=@b
                            ORDER BY st.StudentId DESC",
                new SqlParameter("@b", branchId)));
        }
        List<Student> IStudentRepository.GetByClassId(int branchId, int classId)
        {
            return DataMapper.MapToList<Student>(
                _sql.Query(@"SELECT DISTINCT Top 30 st.StudentId, st.FullName,st.BirthDay, st.Gender, st.Phone
                            ,st.Email, st.Status, b.BranchName , c.ClassName, st.Address, st.ParentName, IsNull(c.ClassId,0) ClassId
                            FROM Students st
                            JOIN Branches b ON st.BranchId = b.BranchId 
                            LEFT JOIN StudentClass sc on st.StudentId = sc.StudentId
                            LEFT JOIN Classes c ON c.ClassId = sc.ClassId AND c.Status = 'Studying'
                            WHERE st.BranchId=@b and c.ClassId=@cl
                            ORDER BY st.StudentId DESC",
                new SqlParameter("@b", branchId),
                new SqlParameter("@cl", classId)
                ));
        }
        bool IStudentRepository.IsExistsByPhone(string phone)
        {
            var dt = _sql.Query("SELECT TOP 1 1 FROM Students WHERE Phone=@p",
                                new SqlParameter("@p", phone));
            return dt.Rows.Count > 0;
        }

        int IBaseRepository<Student>.Insert(Student s)
        {
            return _sql.Execute(
                @"INSERT INTO Students 
            (FullName, BirthDay, Gender, Phone, Email, Address, ParentName, ParentPhone, BranchId)
            VALUES (@n, @bd, @g, @p, @e, @a, @pn, @pp, @b)",
                new SqlParameter("@n", s.FullName),
                new SqlParameter("@bd", (object?)s.BirthDay ?? DBNull.Value),
                new SqlParameter("@g", s.Gender),
                new SqlParameter("@p", s.Phone),
                new SqlParameter("@e", s.Email),
                new SqlParameter("@a", s.Address),
                new SqlParameter("@pn", s.ParentName),
                new SqlParameter("@pp", s.ParentPhone),
                new SqlParameter("@b", s.BranchId)
            );
        }

        int IBaseRepository<Student>.Update(Student s)
        {
            return _sql.Execute(
                @"UPDATE Students SET 
              FullName=@n, BirthDay=@bd, Gender=@g, Phone=@p, Email=@e, 
              Address=@a, ParentName=@pn, ParentPhone=@pp
              WHERE StudentId=@id",
                new SqlParameter("@id", s.StudentId),
                new SqlParameter("@n", s.FullName),
                new SqlParameter("@bd", (object?)s.BirthDay ?? DBNull.Value),
                new SqlParameter("@g", s.Gender),
                new SqlParameter("@p", s.Phone),
                new SqlParameter("@e", s.Email),
                new SqlParameter("@a", s.Address),
                new SqlParameter("@pn", s.ParentName),
                new SqlParameter("@pp", s.ParentPhone)
            );
        }

        int IBaseRepository<Student>.Delete(int id)
        {
            string query = @"DELETE FROM StudentClass WHERE StudentId=@id;
                             DELETE FROM Payment WHERE StudentId=@id;
                            DELETE FROM Students WHERE StudentId=@id";
            
            return _sql.Execute(query, new SqlParameter("@id", id));
        }
        
        void IStudentRepository.InsertStudentClass(int classId, int studentId)
        {
            _sql.Execute(
            @"INSERT INTO StudentClass (StudentId, ClassId, JoinDate, Status)
              VALUES (@sid, @cid, @jd, @st)",
            new SqlParameter("@sid", studentId),
            new SqlParameter("@cid", classId),
            new SqlParameter("@jd", DateTime.Now),
            new SqlParameter("@st", "Studying"));
        }

    }

}
