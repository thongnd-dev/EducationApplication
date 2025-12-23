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
    public partial class ucTeacherList : UserControl
    {
        private readonly ITeacherService _service;
        private readonly AppSession _session;
        public event Action<int> OnTeacherSelected;
        public event Action<int> OnTeacherAddTeacher;
        private List<TeacherViewModel> teacherViewModels = new List<TeacherViewModel>();
        public ucTeacherList(AppSession session, ITeacherService service)
        {
            InitializeComponent();
            _service = service;
            _session = session;
        }
        public void LoadTeacherList()
        {
            teacherViewModels = _service.GetTeacherListVM(_session.BranchId).ToList();
            dgvTeacher.DataSource = teacherViewModels;
            dgvTeacher.Update();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = tbSearch.Text.ToLower().Trim();
            List<TeacherViewModel> temp = new List<TeacherViewModel>();
            temp.AddRange(teacherViewModels);
            temp = temp.Where(s => s.FullName.ToLower().Contains(keyword) || s.Phone.Contains(keyword))
                .Take(30)
                .ToList();

            dgvTeacher.DataSource = temp;
            dgvTeacher.Update();
        }

        private void btnAddTeach_Click(object sender, EventArgs e)
        {
            OnTeacherAddTeacher?.Invoke(0);
        }
        private int teacherId = -1;
        private void dgvTeacher_DoubleClick(object sender, EventArgs e)
        {
            OnTeacherSelected?.Invoke(teacherId);
        }

        private void dgvTeacher_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            teacherId = (int)dgvTeacher.Rows[e.RowIndex].Cells["TeacherId"].Value;
        }

        private void ucTeacherList_Load(object sender, EventArgs e)
        {
            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
            btnDelete.HeaderText = "Xoá";
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xoá";
            btnDelete.UseColumnTextForButtonValue = true;
            dgvTeacher.Columns.Add(btnDelete);
        }

        private void dgvTeacher_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dgvTeacher.Columns[e.ColumnIndex].Name == "btnDelete" && e.RowIndex >=0)
            {
                int teacherId = (int)dgvTeacher.Rows[e.RowIndex].Cells["TeacherId"].Value;
                var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xoá giáo viên này?", 
                                                     "Xác nhận xoá", 
                                                     MessageBoxButtons.YesNo, 
                                                     MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        _service.Delete(teacherId);
                        LoadTeacherList();
                        MessageBox.Show("Xoá giáo viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xoá giáo viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
