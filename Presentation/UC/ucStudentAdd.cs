using EducationApplication.App;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;
using EducationApplication.Infrastructure.Repositories;
using EducationApplication.Services;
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
    public partial class ucStudentAdd : UserControl
    {
        public IStudentService _service;
        public AppSession _session;
        private bool IsEdit { get; set; }
        private int OldClassId { get; set; }
        public ucStudentAdd(AppSession session, IStudentService service)
        {
            InitializeComponent();
            _session = session;
            _service = service;
            IsEdit = false;
        }
        public void LoadStudentForEdit(int studentId)
        {
            var student = _service.GetById(studentId);
            if (student != null)
            {
                tbMaHocVien.Text = student.StudentId.ToString();
                tbHoTen.Text = student.FullName;
                dtpkNgaySinh.Value = student.BirthDay ?? DateTime.Now;
                tbPhone.Text = student.Phone;
                tbEmail.Text = student.Email;
                tbDiaChi.Text = student.Address;
                tbPhuHuynh.Text = student.ParentName;
                tbPhuHuynhPhone.Text = student.ParentPhone;
                //cbClass.SelectedValue = student.ClassId;
                rdMale.Checked = student.Gender == "Male";
                rdFemale.Checked = student.Gender == "Female";
                OldClassId = student.ClassId;
            }
        }
        public void ClearForm()
        {
            tbHoTen.Text = "";
            dtpkNgaySinh.Value = DateTime.Now;
            tbPhone.Text = "";
            tbEmail.Text = "";
            tbDiaChi.Text = "";
            tbPhuHuynh.Text = "";
            tbPhuHuynhPhone.Text = "";
            //cbClass.SelectedIndex = 0;
        }
        public void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Student s = new Student
                {
                    StudentId = string.IsNullOrEmpty(tbMaHocVien.Text) ? 0 : int.Parse(tbMaHocVien.Text),
                    FullName = tbHoTen.Text.Trim(),
                    BirthDay = dtpkNgaySinh.Value,
                    Phone = tbPhone.Text.Trim(),
                    Email = tbEmail.Text.Trim(),
                    Address = tbDiaChi.Text.Trim(),
                    Gender = rdMale.Checked ? "Male" : "Female",
                    BranchId = _session.BranchId,
                    ClassId = 0, //(int)cbClass.SelectedValue,
                    ParentName = tbPhuHuynh.Text.Trim(),
                    ParentPhone = tbPhuHuynhPhone.Text.Trim(),
                    Status = "Active",
                    CreatedDate = DateTime.Now
                };
                if (IsEdit)
                {
                    _service.UpdateStudent(s);
                    _service.UpdateStudentClass(s.StudentId, s.ClassId, OldClassId);
                }
                else _service.AddStudent(s);
                MessageBox.Show("Thêm học viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm học viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadStudentForCreate()
        {
            ClearForm();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ucStudentAdd_Load(object sender, EventArgs e)
        {
            //cbClass.DataSource = _service.GetClassesByBranch(_session.BranchId);
            //cbClass.SelectedIndex = -1;
            //cbClass.DisplayMember = "ClassName";
            //cbClass.ValueMember = "ClassId";
            //cbGiaoVien.DataSource = _service.GetTeacherByBranch(_session.BranchId);
            //cbGiaoVien.SelectedIndex = -1;
            //cbGiaoVien.DisplayMember = "FullName";
            //cbGiaoVien.ValueMember = "TeacherId";
        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp tin của bạn";
                ofd.Filter = "Tệp văn bản (*.txt)|*.txt|Tất cả các tệp (*.*)|*.*";
                ofd.InitialDirectory = @"C:\";

                // Hiển thị hộp thoại và kiểm tra nếu người dùng nhấn OK
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Lấy đường dẫn tệp đã chọn
                    string filePath = ofd.FileName;

                    pictureBox1.Image = Image.FromFile(filePath);

                    // Tùy chỉnh cách hiển thị ảnh (Co giãn vừa khít PictureBox)
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }
    }
}
