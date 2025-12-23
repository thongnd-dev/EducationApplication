using EducationApplication.App;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;

using Microsoft.Extensions.DependencyInjection;
using System.Data;

namespace EducationApplication.Presentation.UC
{
    public partial class ucStudentList : UserControl
    {
        public IStudentService _service;
        public AppSession _session;

        public event Action<int> OnStudentSelected;
        public event Action<int> OnStudentAddStudent;
        private List<StudentViewModel> studentViews = new List<StudentViewModel>();
        public ucStudentList()
        {
            InitializeComponent();
        }
        public void RefreshStudentList()
        {
            LoadStudentList();
        }
        private void LoadStudentList()
        {
            studentViews = _service.GetStudentList(_session.BranchId);
            dgvStudents.DataSource = studentViews;
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = tbSearch.Text.ToLower().Trim();
            List<StudentViewModel> temp = new List<StudentViewModel>();
            temp.AddRange(studentViews);
            temp = temp.Where(s => s.FullName.ToLower().Contains(keyword) || s.Phone.Contains(keyword))
                .Take(30)
                .ToList();

            dgvStudents.DataSource = temp;
            dgvStudents.Update();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            OnStudentAddStudent?.Invoke(0);
        }
        private int studentId = -1;
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            studentId = (int)dgvStudents.Rows[e.RowIndex].Cells["StudentId"].Value;
        }

        private void dgvStudents_DoubleClick(object sender, EventArgs e)
        {
            OnStudentSelected?.Invoke(studentId);
        }

        private void ucStudentList_Load(object sender, EventArgs e)
        {
            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
            btnDelete.Name = "btnDelete";
            btnDelete.HeaderText = "Xóa";
            btnDelete.Text = "Xóa";
            btnDelete.UseColumnTextForButtonValue = true;
            dgvStudents.Columns.Add(btnDelete);
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStudents.Columns[e.ColumnIndex].Name == "btnDelete" && e.RowIndex >= 0)
            {
                int id = (int)dgvStudents.Rows[e.RowIndex].Cells["StudentId"].Value;
                var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa học viên này?", 
                                                     "Xác nhận xóa", 
                                                     MessageBoxButtons.YesNo, 
                                                     MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        _service.Delete(id);
                        MessageBox.Show("Xóa học viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStudentList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa học viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
