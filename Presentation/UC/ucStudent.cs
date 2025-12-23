using EducationApplication.App;
using EducationApplication.Domain.Interface.Services;

namespace EducationApplication.Presentation.UC
{
    public partial class ucStudent : UserControl
    {
        public IStudentService _studentService;
        public AppSession _session;
        private ucStudentList ucStudentList1;
        private ucStudentDetail ucStudentDetail1;
        private ucStudentClassHistory ucStudentClassHistory1;
        private ucStudentPayment ucStudentPayment1;
        private ucStudentAttendance ucStudentAttendance1;
        private ucStudentAdd ucStudentAdd1;
        public ucStudent(IStudentService studentService, AppSession session)
        {
            InitializeComponent();
            _session = session;
            _studentService = studentService;

            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
            tabControl1.SelectedTab = tabList;
            TabControl1_SelectedIndexChanged(null, null);
        }
        private void TabControl1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabList)
            {
                if (ucStudentList1 == null)
                {
                    ucStudentList1 = new ucStudentList();
                    tabList.Controls.Add(ucStudentList1);
                    ucStudentList1.Dock = DockStyle.Fill;

                    ucStudentList1.OnStudentSelected += UcStudentList1_OnStudentSelected;
                    ucStudentList1.OnStudentAddStudent += UcStudentList1_OnStudentAddStudent;
                    ucStudentList1._session = _session;
                    ucStudentList1._service = _studentService;
                    ucStudentList1.RefreshStudentList();
                }
                else
                {
                    ucStudentList1.RefreshStudentList();
                }
            }
            else if (tabControl1.SelectedTab == tabDetail && ucStudentDetail1 == null)
            {
                ucStudentDetail1 = new ucStudentDetail(_session, _studentService);
                tabDetail.Controls.Add(ucStudentDetail1);
                ucStudentDetail1.Dock = DockStyle.Fill;

                ucStudentDetail1.OnEditStudent += ucStudentDetail1_OnEditStudent;
                var studentId = ucStudentList1.dgvStudents.Rows.Count > 0 ?
                    (int)ucStudentList1.dgvStudents.Rows[0].Cells["StudentId"].Value : 0;
                ucStudentDetail1.LoadStudentDetails(studentId);
            }
            else if (tabControl1.SelectedTab == tabAdd && ucStudentAdd1 == null)
            {
                ucStudentAdd1 = new ucStudentAdd(_session, _studentService);
                tabAdd.Controls.Add(ucStudentAdd1);
                ucStudentAdd1.Dock = DockStyle.Fill;
            }
            else if(tabControl1.SelectedTab == tabAttendance)
            {
                MessageBox.Show("Chức năng đang phát triển", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void ucStudentDetail1_OnEditStudent(int studentId)
        {
            tabControl1.SelectedTab = tabAdd;
            if (ucStudentAdd1 == null)
            {
                ucStudentAdd1 = new ucStudentAdd(_session, _studentService);
                tabAdd.Controls.Add(ucStudentAdd1);
                ucStudentAdd1.Dock = DockStyle.Fill;
                ucStudentAdd1.LoadStudentForEdit(studentId);
            }
            else
            {
                ucStudentAdd1.LoadStudentForEdit(studentId);
            }
        }
        private void UcStudentList1_OnStudentAddStudent(int studentId)
        {
            tabControl1.SelectedTab = tabAdd;
            if (ucStudentAdd1 == null)
            {
                ucStudentAdd1 = new ucStudentAdd(_session, _studentService);
                tabAdd.Controls.Add(ucStudentAdd1);
                ucStudentAdd1.Dock = DockStyle.Fill;
                ucStudentAdd1.LoadStudentForCreate();
            }
            else
            {
                ucStudentAdd1.LoadStudentForCreate();
            }
        }

        private void UcStudentList1_OnStudentSelected(int studentId)
        {
            // Load student details into the detail tab
            tabControl1.SelectedTab = tabDetail;
            if (ucStudentDetail1 == null)
            {
                ucStudentDetail1 = new ucStudentDetail(_session, _studentService);
                tabDetail.Controls.Add(ucStudentDetail1);
                ucStudentDetail1.Dock = DockStyle.Fill;
                ucStudentDetail1.OnEditStudent += ucStudentDetail1_OnEditStudent;
                ucStudentDetail1.LoadStudentDetails(studentId);
            }
            else
            {
                ucStudentDetail1.LoadStudentDetails(studentId);
            }
        }
    }
}
