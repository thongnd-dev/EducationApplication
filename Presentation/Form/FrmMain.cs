using EducationApplication.App;
using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Presentation.UC;
using EducationApplication.Share;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace EducationApplication
{
    public partial class FrmMain : System.Windows.Forms.Form
    {
        private AppSession _session;
        private readonly IStudentService _studentService = Program.ServiceProvider.GetService(typeof(IStudentService)) as IStudentService;
        private readonly ITeacherService _teacherService = Program.ServiceProvider.GetService(typeof(ITeacherService)) as ITeacherService;
        private readonly IClassService _classService = Program.ServiceProvider.GetService(typeof(IClassService)) as IClassService;
        private readonly IDashboardService _dashboardService = Program.ServiceProvider.GetService(typeof(IDashboardService)) as IDashboardService;
        private readonly IPaymentService _paymentService = Program.ServiceProvider.GetService(typeof(IPaymentService)) as IPaymentService;
        private UserControl _currentControl;
        public FrmMain(AppSession session)
        {
            InitializeComponent();
            _session = session;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitializeSidebar();
            if (_session != null && _session.UserName != null)
            {
                this.Text = $"User: {_session.UserName}";
            }
            if (_session.UserName != "admin")
            {
                btnDashboard.Visible = false;
                btnSetting.Visible = false;
                btnReport.Visible = false;
                btnTeachers_Click(null, null);
            }
            else
            {
                btnDashboard.Visible = true;
                btnSetting.Visible = true;
                btnReport.Visible = true;
                btnDashboard_Click(null, null);
            }
        }
        private void InitializeSidebar()
        {
            Button[] buttons =
            {
                btnDashboard, btnStudents, btnClasses,
                btnTeachers, btnPayments, btnReport,btnDayTime,btnReport
            };

            foreach (Button btn in buttons)
            {
                ShareUI.StyleMenuButton(btn);

                btn.MouseEnter += ShareUI.btn_MouseEnter;
                btn.MouseLeave += ShareUI.btn_MouseLeave;
                btn.Click += (s, e) => ShareUI.ActivateButton(btn);
            }
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ucDashboard ucDashboard1 = new ucDashboard(_session, _dashboardService);
            pnContrlMain.Controls.Clear();
            ucDashboard1.Dock = DockStyle.Fill;
            pnContrlMain.Controls.Add(ucDashboard1);
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            if (flpMenu.Width < 200)
            {
                flpMenu.Width = 200;
                btnToggle.Location = new Point(163, 9);
                lbAdmin.Visible = true;
            }
            else
            {
                flpMenu.Width = 42;
                btnToggle.Location = new Point(12, 9);
                lbAdmin.Visible = false;
            }
        } 

        private void btnExit_Click(object sender, EventArgs e)
        {
            IAuthRepository auth = Program.ServiceProvider.GetService(typeof(IAuthRepository)) as IAuthRepository;
            this.Hide();
            using (FrmLogin frm = new FrmLogin(auth))
            {
                frm.ShowDialog();
                this.Close();
            }
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            ucStudent ucStudent1 = new ucStudent(_studentService, _session);
            pnContrlMain.Controls.Clear();
            ucStudent1.Dock = DockStyle.Fill;
            pnContrlMain.Controls.Add(ucStudent1);

        }

        private void btnTeachers_Click(object sender, EventArgs e)
        {
            ucTeachers ucTeachers1 = new ucTeachers(_teacherService, _session);
            pnContrlMain.Controls.Clear();
            ucTeachers1.Dock = DockStyle.Fill;
            pnContrlMain.Controls.Add(ucTeachers1);
        }

        private void btnClasses_Click(object sender, EventArgs e)
        {
            ucClasses ucClasses1 = new ucClasses(_session, _classService);
            pnContrlMain.Controls.Clear();
            ucClasses1.Dock = DockStyle.Fill;
            pnContrlMain.Controls.Add(ucClasses1);
        }
        private void btnPayments_Click(object sender, EventArgs e)
        {
            ucPayment ucPayment1 = new ucPayment(_session, _paymentService);
            pnContrlMain.Controls.Clear();
            ucPayment1.Dock = DockStyle.Fill;
            pnContrlMain.Controls.Add(ucPayment1);
        }
        private void btnDayTime_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng đang phát triển!");
        }
        private void btnReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng đang phát triển!");
        }
        private void btnSetting_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng đang phát triển!");
        }
    }
}
