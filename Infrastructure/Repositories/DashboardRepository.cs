using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Models;
using EducationApplication.Infrastructure.Mapping;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Infrastructure.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ISqlService _sql;
        public DashboardRepository(ISqlService sql)
        {
            _sql = sql;
        }
        public BranchDashboardStats GetBranchDashboardStats(int branchId)
        {
            string sql = @"
                SELECT 
                    (SELECT COUNT(*) FROM Students WHERE BranchId = @bid) as TotalStudents,
                    (SELECT COUNT(*) FROM Classes WHERE BranchId = @bid AND Status = 'Studying') as ActiveClasses,
                    (SELECT SUM(Total) FROM Payment WHERE BranchId = @bid AND Month(PayDate) = Month(GETDATE())) as MonthlyRevenue,
                    (SELECT COUNT(*) FROM Students WHERE BranchId = @bid  AND Month(CreatedDate) = Month(GETDATE())) as NewRegistrations";
            var dt = _sql.Query(sql, new SqlParameter("@bid", branchId));
            return dt.Rows.Count == 0
                ? null
                : DataMapper.MapTo<BranchDashboardStats>(dt.Rows[0]);
        }
        public DashboardChartsDto GetThreeLineChartsData(int branchId)
        {
            var data = new DashboardChartsDto();

            // Query 1: Doanh thu 6 tháng gần nhất
            string sqlRevenue = @"SELECT FORMAT(PayDate, 'dd/MM/yyyy') as Label, SUM(Total) as Value 
                              FROM Payment WHERE BranchId = @bid 
                              GROUP BY FORMAT(PayDate, 'dd/MM/yyyy')";
            var revenueTrend = _sql.Query(sqlRevenue, new SqlParameter("@bid", branchId));
            data.RevenueTrend = DataMapper.MapToList<ChartPointDto>(revenueTrend);

            // Query 2: Số học viên mới đăng ký
            string sqlStudents = @"SELECT FORMAT(CreatedDate, 'dd/MM/yyyy') as Label, COUNT(*) as Value 
                               FROM Students WHERE BranchId = @bid 
                               GROUP BY FORMAT(CreatedDate, 'dd/MM/yyyy')";
            var studentEnrollmentTrend = _sql.Query(sqlStudents, new SqlParameter("@bid", branchId));
            data.StudentEnrollmentTrend = DataMapper.MapToList<ChartPointDto>(studentEnrollmentTrend);

            // Query 3: Tỷ lệ lắp đầy học sinh
            string sqlAttendance = @"
                    DECLARE @TotalCapacity INT;
                    SELECT @TotalCapacity = SUM(MaxStudent) 
                    FROM Classes 
                    WHERE BranchId = @bid  AND Status = 'Active'; 

                    IF @TotalCapacity IS NULL OR @TotalCapacity = 0 SET @TotalCapacity = 1;

                    SELECT 
                        FORMAT(s.StartDate, 'dd/MM/yyyy') as [Label],
                        (CAST(COUNT(sc.StudentId) AS FLOAT) / @TotalCapacity) * 100 as Value
                    FROM Classes s
                    JOIN StudentClass sc ON s.ClassId = sc.ClassId
                    WHERE s.BranchId = @bid 
                      AND s.StartDate >= DATEADD(MONTH, -12, GETDATE())
                    GROUP BY FORMAT(s.StartDate, 'dd/MM/yyyy'), YEAR(s.StartDate), MONTH(s.StartDate)
                    ORDER BY YEAR(s.StartDate), MONTH(s.StartDate);
                    ";

            var attendanceTrend = _sql.Query(sqlAttendance, new SqlParameter("@bid", branchId));
            data.AttendanceTrend = DataMapper.MapToList<ChartPointDto>(attendanceTrend);

            return data;
        }
    }
}
