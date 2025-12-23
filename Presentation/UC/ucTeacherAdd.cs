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
    public partial class ucTeacherAdd : UserControl
    {
        public ITeacherService _service;
        public AppSession _session;
        private bool IsEdit { get; set; } = false;
        public ucTeacherAdd(AppSession session, ITeacherService service)
        {
            InitializeComponent();
            _session = session;
            _service = service;
        }
        public void LoadTeacherForCreate()
        {
            ClearForm();
        }
        public void LoadTeacherForEdit(int teacherId)
        {   
            var teacher = _service.GetById(teacherId);
            if (teacher != null)
            {
                tbMaGiaoVien.Text = teacher.TeacherId.ToString();
                tbHoTen.Text = teacher.FullName;
                tbPhone.Text = teacher.Phone;
                tbMail.Text = teacher.Email;
                tbDiaChi.Text = teacher.Address;
                tbBangCap.Text = teacher.Degree;
                tbTinChi.Text = teacher.Certificate;
                tbLevels.Text = teacher.Levels;
                dtpkNgayBatDau.Value = teacher.HireDate;
                tbTrangThai.Text = teacher.Status;
                IsEdit = true;
            }
        }
        private void ClearForm()
        {
            tbHoTen.Text = "";
            tbPhone.Text = "";
            tbLevels.Text = "";
            tbMail.Text = "";
            tbDiaChi.Text = "";
            tbBangCap.Text = "";
            tbTinChi.Text = "";
            dtpkNgayBatDau.Value = DateTime.Now;
            tbTrangThai.Text = "";
            tbMaGiaoVien.Text = "";
        }
        private void btnTaiAnh_Click(object sender, EventArgs e)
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

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var teacher = new Teacher();
            teacher.TeacherId = int.Parse(string.IsNullOrWhiteSpace(tbMaGiaoVien.Text) ? "0" : tbMaGiaoVien.Text);
            teacher.FullName = tbHoTen.Text.Trim();
            teacher.Phone = tbPhone.Text.Trim();
            teacher.Email = tbMail.Text.Trim();
            teacher.Address = tbDiaChi.Text.Trim();
            teacher.Degree = tbBangCap.Text.Trim();
            teacher.Certificate = tbTinChi.Text.Trim();
            teacher.Levels = tbLevels.Text.Trim();
            teacher.HireDate = dtpkNgayBatDau.Value;
            teacher.Status = tbTrangThai.Text.Trim();
            teacher.BranchId = _session.BranchId;

            if (IsEdit)
            {
                try
                {
                    _service.UpdateTeacher(teacher);
                    MessageBox.Show("Cập nhật giáo viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi cập nhật giáo viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                try
                {
                    _service.AddTeacher(teacher);
                    MessageBox.Show("Thêm giáo viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi thêm giáo viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
