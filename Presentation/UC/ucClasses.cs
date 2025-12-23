using EducationApplication.App;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;
using EducationApplication.Presentation.Form;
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
    public partial class ucClasses : UserControl
    {
        private AppSession _session;
        private IClassService _classService;
        private List<ClassViewModel> classViewModel = new List<ClassViewModel>();
        private int classId = 0;
        public ucClasses(AppSession session, IClassService classService)
        {
            InitializeComponent();
            _classService = classService;
            _session = session;
            LoadClasses();
        }
        public void LoadClasses()
        {
            classViewModel = _classService.GetClassesByBranch(_session.BranchId).ToList();
            dgvClasses.DataSource = classViewModel;
            dgvClasses.Update();
        }
        public void LoadListStudentForClass(int classId)
        {
            var students = _classService.GetStudentsByClass(classId, _session.BranchId);
            dgvStudentDetail.DataSource = students;
            dgvStudentDetail.Update();
        }

        private void dgvClasses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            classId = Convert.ToInt32(dgvClasses.Rows[e.RowIndex].Cells["ClassId"].Value);
            LoadListStudentForClass(classId);
        }

        private void btnAddClasses_Click(object sender, EventArgs e)
        {
            using (FrmAddClass frm = new FrmAddClass(_session, _classService))
            {
                frm.classId = 0;
                DialogResult dialogResult = frm.ShowDialog();
                if (dialogResult == DialogResult.OK)
                    LoadClasses();
            }
            ;
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = tbSearch.Text.ToLower().Trim();
            List<ClassViewModel> temp = new List<ClassViewModel>();
            temp.AddRange(classViewModel);
            temp = temp.Where(s => s.ClassName.ToLower().Contains(keyword))
                .Take(30)
                .ToList();

            dgvClasses.DataSource = temp;
            dgvClasses.Update();
        }

        private void dgvClasses_DoubleClick(object sender, EventArgs e)
        {
            using (FrmAddClass frm = new FrmAddClass(_session, _classService))
            {
                frm.classId = 0;
                DialogResult dialogResult = frm.ShowDialog();
                if (dialogResult == DialogResult.OK)
                    LoadClasses();
            }
            ;
        }

        private void ucClasses_Load(object sender, EventArgs e)
        {
            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
            btnDelete.HeaderText = "Thao tác";
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xoá";
            btnDelete.UseColumnTextForButtonValue = true;
            dgvClasses.Columns.Add(btnDelete);
        }

        private void dgvClasses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvClasses.Columns[e.ColumnIndex].Name == "btnDelete" && e.RowIndex >= 0)
            {
                int classId = (int)dgvClasses.Rows[e.RowIndex].Cells["ClassId"].Value;
                var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xoá lớp này?",
                                                     "Xác nhận xoá",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        _classService.Delete(classId);
                        LoadClasses();
                        MessageBox.Show("Xoá lớp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xoá lớp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
