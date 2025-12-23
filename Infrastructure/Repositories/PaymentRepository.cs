using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Models;
using EducationApplication.Infrastructure.Mapping;
using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ISqlService _sql;

        public PaymentRepository(ISqlService sql)
        {
            _sql = sql;
        }

        // ==================================================
        // GET PAYMENT BY ID
        // ==================================================
        public PaymentModel GetById(int id)
        {
            var dt = _sql.Query(
                "SELECT * FROM Payment WHERE PaymentId=@id",
                new SqlParameter("@id", id));

            return dt.Rows.Count == 0 ? null : DataMapper.MapTo<PaymentModel>(dt.Rows[0]);
        }

        // ==================================================
        // GET ALL PAYMENTS
        // ==================================================
        public List<PaymentModel> GetAll()
        {
            return DataMapper.MapToList<PaymentModel>(
                _sql.Query("SELECT * FROM Payment ORDER BY PayDate DESC"));
        }

        // ==================================================
        // GET PAYMENT BY STUDENT
        // ==================================================
        public List<PaymentModel> GetByStudent(int studentId)
        {
            var dt = _sql.Query(
                @"SELECT * FROM Payment 
              WHERE StudentId=@id 
              ORDER BY PayDate DESC",
                new SqlParameter("@id", studentId));

            return DataMapper.MapToList<PaymentModel>(dt);
        }

        // ==================================================
        // GET PAYMENT BY CLASS
        // ==================================================
        public List<PaymentModel> GetByClass(int classId)
        {
            var dt = _sql.Query(
                @"SELECT * FROM Payment 
              WHERE ClassId=@c 
              ORDER BY PayDate DESC",
                new SqlParameter("@c", classId));

            return DataMapper.MapToList<PaymentModel>(dt);
        }

        // ==================================================
        // GET PAYMENT BY DATE RANGE + BRANCH (for report)
        // ==================================================
        public List<PaymentModel> GetByDateRange(DateTime from, DateTime to, int branchId)
        {
            var dt = _sql.Query(
                @"SELECT * FROM Payment
              WHERE PayDate BETWEEN @f AND @t
                AND BranchId=@b
              ORDER BY PayDate",
                new SqlParameter("@f", from),
                new SqlParameter("@t", to),
                new SqlParameter("@b", branchId));

            return DataMapper.MapToList<PaymentModel>(dt);
        }

        // ==================================================
        // GET TOTAL REVENUE (for dashboard/report)
        // ==================================================
        public decimal GetTotalRevenue(DateTime from, DateTime to, int branchId)
        {
            var dt = _sql.Query(
                @"SELECT SUM(Total) AS Revenue
              FROM Payment
              WHERE PayDate BETWEEN @f AND @t AND BranchId=@b",
                new SqlParameter("@f", from),
                new SqlParameter("@t", to),
                new SqlParameter("@b", branchId));

            return dt.Rows[0]["Revenue"] == DBNull.Value
                ? 0
                : Convert.ToDecimal(dt.Rows[0]["Revenue"]);
        }

        // ==================================================
        // CHECK IF STUDENT ALREADY PAID FOR CLASS
        // ==================================================
        public bool HasPaid(int studentId, int classId)
        {
            var dt = _sql.Query(
                @"SELECT TOP 1 1 
              FROM Payment
              WHERE StudentId=@s AND ClassId=@c",
                new SqlParameter("@s", studentId),
                new SqlParameter("@c", classId));

            return dt.Rows.Count > 0;
        }

        // ==================================================
        // INSERT PAYMENT
        // ==================================================
        public int Insert(PaymentModel p)
        {
            return _sql.Execute(
                @"INSERT INTO Payment 
                (StudentId, ClassId, Amount, Discount, Total, Method, Note, PayDate, CreatedBy, BranchId)
              VALUES
                (@stu, @cls, @amt, @disc, @tot, @met, @note, @date, @by, @br)",
                new SqlParameter("@stu", p.StudentId),
                new SqlParameter("@cls", p.ClassId),
                new SqlParameter("@amt", p.Amount),
                new SqlParameter("@disc", p.Discount),
                new SqlParameter("@tot", p.Total),
                new SqlParameter("@met", p.Method),
                new SqlParameter("@note", p.Note),
                new SqlParameter("@date", p.PayDate),
                new SqlParameter("@by", p.CreatedBy),
                new SqlParameter("@br", p.BranchId)
            );
        }

        // ==================================================
        // UPDATE PAYMENT
        // ==================================================
        public int Update(PaymentModel p)
        {
            return _sql.Execute(
                @"UPDATE Payment SET
                Amount=@amt,
                Discount=@disc,
                Total=@tot,
                Method=@met,
                Note=@note
              WHERE PaymentId=@id",
                new SqlParameter("@id", p.PaymentId),
                new SqlParameter("@amt", p.Amount),
                new SqlParameter("@disc", p.Discount),
                new SqlParameter("@tot", p.Total),
                new SqlParameter("@met", p.Method),
                new SqlParameter("@note", p.Note)
            );
        }

        // ==================================================
        // DELETE PAYMENT
        // ==================================================
        public int Delete(int id)
        {
            return _sql.Execute(
                "DELETE FROM Payment WHERE PaymentId=@id",
                new SqlParameter("@id", id));
        }

        // ==================================================
        // INSERT PAYMENT HISTORY
        // ==================================================
        public int AddHistory(PaymentHistoryModel h)
        {
            return _sql.Execute(
                @"INSERT INTO PaymentHistory
                (PaymentId, OldAmount, OldDiscount, OldTotal, EditedBy, EditedDate, Note)
              VALUES
                (@p, @oa, @od, @ot, @by, @dt, @note)",
                new SqlParameter("@p", h.PaymentId),
                new SqlParameter("@oa", h.OldAmount),
                new SqlParameter("@od", h.OldDiscount),
                new SqlParameter("@ot", h.OldTotal),
                new SqlParameter("@by", h.EditedBy),
                new SqlParameter("@dt", h.EditedDate),
                new SqlParameter("@note", h.Note)
            );
        }

        // ==================================================
        // GET PAYMENT HISTORY
        // ==================================================
        public List<PaymentHistoryModel> GetHistory(int paymentId)
        {
            var dt = _sql.Query(
                @"SELECT * FROM PaymentHistory 
              WHERE PaymentId=@id ORDER BY EditedDate DESC",
                new SqlParameter("@id", paymentId));

            return DataMapper.MapToList<PaymentHistoryModel>(dt);
        }
        public Dictionary<int, List<PaymentModel>> GetPaymentsForBranch(int branchId)
        {
            var dt = _sql.Query(@"
            SELECT *
            FROM Payment
            WHERE BranchId = @b
            ", new SqlParameter("@b", branchId));

            var map = new Dictionary<int, List<PaymentModel>>();


            foreach (DataRow r in dt.Rows)
            {
                int sid = (int)r["StudentId"];
                if (!map.ContainsKey(sid))
                    map[sid] = new List<PaymentModel>();

                map[sid].Add(DataMapper.MapTo<PaymentModel>(r));
            }

            return map;
        }
        public List<PaymentViewModel> GetStudentPaymentsByBranch(int branchId)
        {
            var dt = _sql.Query(@"
                select p.PaymentId, s.StudentId, s.FullName StudentName, c.ClassId, c.ClassName, ISNULL(p.Amount, 0) Amount, 
                    ISNULL(p.Discount, 0) Discount,  ISNULL(p.Total, 0) Total, p.PayDate, p.Method, p.CreatedBy, p.CreatedBy, p.BranchId 
                from Students s
                left join Payment p on p.StudentId = s.StudentId
                left join StudentClass sc on s.StudentId = sc.StudentId
                left join Classes c on c.ClassId = sc.ClassId
                where s.BranchId = @b
                ORDER BY p.PayDate DESC
            ", new SqlParameter("@b", branchId));
            return DataMapper.MapToList<PaymentViewModel>(dt);
        }
    }

}
