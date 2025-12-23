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

namespace EducationApplication.Presentation.UC
{
    public partial class ucTeacherDetail : UserControl
    {
        public ITeacherService _service;
        public AppSession _session;
        public event Action<int> OnEditTeacher;
        private Teacher teacher = new Teacher();
        public ucTeacherDetail(AppSession session, ITeacherService service)
        {
            InitializeComponent();
            _session = session;
            _service = service;
        }
        public void LoadTeacherDetails(int teacherId)
        {
            teacher = _service.GetById(teacherId);
            if (teacher != null)
            {
                lbMaGiaoVien.Text = teacher.TeacherId.ToString();
                lbHoTen.Text = teacher.FullName;
                lbDienThoai.Text = teacher.Phone;
                lbMail.Text = teacher.Email;
                lbDiaChiTeacher.Text = teacher.Address;
                lbBangCap.Text = teacher.Degree;
                lbTinChi.Text = teacher.Certificate;
                lbLevels.Text = teacher.Levels;
                lbNgayBatDau.Text = teacher.HireDate.ToString("dd/MM/yyyy");
                lbTrangThai.Text = teacher.Status;
            }
            LoadClassByTeacher(teacherId);
        }
        private void LoadClassByTeacher(int teacherId)
        {
            dgvTeacherClass.DataSource = _service.GetClassesByTeacher(teacherId);
            dgvTeacherClass.Update();
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            OnEditTeacher?.Invoke(teacher.TeacherId);
        }

        private void btnDanhGia_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng đang phát triển", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ucTeacherDetail_Load(object sender, EventArgs e)
        {
            cbClasses.DataSource = _service.GetClassesByBranch(_session.BranchId);
            cbClasses.SelectedIndex = -1;
            cbClasses.DisplayMember = "ClassName";
            cbClasses.ValueMember = "ClassId";
            //dgvLSKhoaHoc.DataSource = _service.GetClassHistory(student.StudentId);

        }
        private void btnAddClass_Click(object sender, EventArgs e)
        {
            try
            {
                _service.UpdateClassesTeacher((int)cbClasses.SelectedValue, teacher.TeacherId);
                LoadClassByTeacher(teacher.TeacherId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        } 
    }
}
