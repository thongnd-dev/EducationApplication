using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class ChartPointDto
    {
        public string Label { get; set; } // Trục X (Tháng/Ngày)
        public double Value { get; set; } // Trục Y (Số lượng/Số tiền)
    }

    public class DashboardChartsDto
    {
        // 1. Biểu đồ Doanh thu (VND)
        public List<ChartPointDto> RevenueTrend { get; set; } = new();
        // 2. Biểu đồ Học viên mới (Số lượng)
        public List<ChartPointDto> StudentEnrollmentTrend { get; set; } = new();
        // 3. Biểu đồ Tỷ lệ chuyên cần (Phần trăm %)
        public List<ChartPointDto> AttendanceTrend { get; set; } = new();
    }
}
