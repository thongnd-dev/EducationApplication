using EducationApplication.App;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZedGraph;

namespace EducationApplication.Presentation.UC
{
    public partial class ucDashboard : UserControl
    {
        private readonly AppSession _session;
        private readonly IDashboardService _service;
        public ucDashboard(AppSession session, IDashboardService service)
        {
            InitializeComponent();
            _session = session;
            _service = service;
            LoadData();
            LoadAllLineChart();
        }
        private void LoadData()
        {
            try
            {
                var stats = _service.GetBranchOverview(_session.BranchId);
                lbSLHocVien.Text = stats.TotalStudents.ToString();
                lbSoLop.Text = stats.ActiveClasses.ToString();
                lbDoanhThu.Text = stats.MonthlyRevenue.ToString("N0") + " VNĐ";
                lbDangKyMoi.Text = stats.NewRegistrations.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi dữ liệu" + ex.Message);
            }
        }
        public void LoadAllLineChart()
        {
            // Gọi Service để lấy dữ liệu (Service gọi Repo)
            var chartData = _service.GetThreeLineChartsData(_session.BranchId);

            // Vẽ biểu đồ 1: Doanh thu
            SetupLineChart(zgRevenue, "Biểu đồ Doanh thu", chartData.RevenueTrend, Color.Blue);

            // Vẽ biểu đồ 2: Học viên mới
            SetupLineChart(zgStudents, "Học viên mới đăng ký", chartData.StudentEnrollmentTrend, Color.Green);

            // Vẽ biểu đồ 3: Chuyên cần
            SetupLineChart(zgAttendance, "Tỷ lệ học sinh / lớp", chartData.AttendanceTrend, Color.Orange);

        }
        private void SetupLineChart(ZedGraphControl zgc, string title, List<ChartPointDto> data, Color color)
        {
            GraphPane myPane = zgc.GraphPane;
            myPane.CurveList.Clear(); // Xóa dữ liệu cũ nếu có
            myPane.Title.Text = title;
            myPane.XAxis.Title.Text = "Thời gian";
            myPane.YAxis.Title.Text = "Giá trị";

            PointPairList list = new PointPairList();
            string[] labels = new string[data.Count];

            for (int i = 0; i < data.Count; i++)
            {
                list.Add(i, data[i].Value);
                labels[i] = data[i].Label;
            }

            // Tạo đường cong
            LineItem myCurve = myPane.AddCurve(title, list, color, SymbolType.Circle);
           
            myCurve.Line.Width = 2.0f;
            myCurve.Symbol.Fill.Type = FillType.Solid;

            // Cấu hình trục X để hiển thị Text (Tháng/Năm)
            myPane.XAxis.Type = AxisType.Text;
            myPane.XAxis.Scale.TextLabels = labels;

            zgc.AxisChange();
            zgc.Invalidate();
        }
    }
}
