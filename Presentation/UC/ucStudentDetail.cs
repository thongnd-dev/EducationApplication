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
using System.Xml.Linq;

namespace EducationApplication.Presentation.UC
{
    public partial class ucStudentDetail : UserControl
    {
        public IStudentService _service;
        public AppSession _session;
        public event Action<int> OnEditStudent;
        private Student student = new Student();
        public ucStudentDetail(AppSession session, IStudentService studentService)
        {
            InitializeComponent();
            _service = studentService;
            _session = session;
        }
        public void LoadStudentDetails(int studentId)
        {
            student = _service.GetById(studentId);
            if (student != null)
            {
                lbMaHocVien.Text = student.StudentId.ToString();
                lbHoTen.Text = student.FullName;
                lbNgaySinh.Text = student.BirthDay?.ToString("dd/MM/yyyy");
                lbPhone.Text = student.Phone;
                lbEmail.Text = student.Email;
                lbDiaChi.Text = student.Address;
                lbGioiTinh.Text = student.Gender == "Male" ? "Nam" : "Nữ";
                lbPhuHuynh.Text = student.ParentName;
                ucStudentDetail_Load(null, null);
            }
        }

        private void button1_Click(object sender, EventArgs e)// Btn Đánh giá
        {
            MessageBox.Show("Chức năng đang phát triển", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            OnEditStudent?.Invoke(student.StudentId);
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            _service.AddStudentToClass(student.StudentId, (int)cbClass.SelectedValue);
            ucStudentDetail_Load(null, null);
        }

        private void ucStudentDetail_Load(object sender, EventArgs e)
        {
            cbClass.DataSource = _service.GetClassesByBranch(_session.BranchId);
            cbClass.SelectedIndex = -1;
            cbClass.DisplayMember = "ClassName";
            cbClass.ValueMember = "ClassId";
            dgvLSKhoaHoc.DataSource = _service.GetClassHistory(student.StudentId);
            dgvLSKhoaHoc.Update();
            dgvLSThuPhi.DataSource = _service.GetpaymentHistory(student.StudentId);
            dgvLSThuPhi.Update();
        }
    }
}
