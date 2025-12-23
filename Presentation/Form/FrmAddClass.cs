using EducationApplication.Domain.Models;
using System;
using System.Linq;

namespace EducationApplication.Presentation.Form
{
    public partial class FrmAddClass : System.Windows.Forms.Form
    {
        private readonly App.AppSession _session;
        private readonly Domain.Interface.Services.IClassService _classService;
        public int classId { get; set; } = 0;
        private ClassViewModel classViewModel = new ClassViewModel();

        public FrmAddClass(App.AppSession session, Domain.Interface.Services.IClassService classService)
        {
            InitializeComponent();
            _session = session;
            _classService = classService;
        }
        public void LoadClasses()
        {
            classViewModel = _classService.GetClassById(classId);
            tbClassId.Text = classViewModel.ClassId.ToString();
            tbClassName.Text = classViewModel.ClassName;
            tbLevel.Text = classViewModel.Levels;
            tbCourse.Text = classViewModel.Course;
            tbRoom.Text = classViewModel.Room;
            tbLichHoc.Text = classViewModel.Schedule;
            tbMaxStudent.Text = classViewModel.MaxStudent.ToString();
            dtpkStartDate.Value = classViewModel.StartDate ?? DateTime.Now;
            dtpkEndDate.Value = classViewModel.EndDate ?? DateTime.Now;
            tbStatus.Text = classViewModel.Status;
        }
        public void ClearForm()
        {
            tbClassId.Text = "0";
            tbClassName.Text = "";
            tbLevel.Text = "";
            tbCourse.Text = "";
            tbRoom.Text = "";
            tbLichHoc.Text = "";
            tbMaxStudent.Text = "";
            dtpkStartDate.Value = DateTime.Now;
            dtpkEndDate.Value = DateTime.Now;
            tbStatus.Text = "";
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ClassModel classModel = new ClassModel();
            classModel.ClassName = tbClassName.Text.Trim();
            classModel.Levels = tbLevel.Text.Trim();
            classModel.Course = tbCourse.Text.Trim();
            classModel.Room = tbRoom.Text.Trim();
            classModel.Schedule = tbLichHoc.Text.Trim();
            classModel.StartDate = dtpkStartDate.Value;
            classModel.EndDate = dtpkEndDate.Value;
            classModel.MaxStudent = int.Parse(tbMaxStudent.Text.Trim());
            classModel.Status = tbStatus.Text.Trim();
            classModel.BranchId = _session.BranchId;
            if (classId == 0)
            {
                // Add new class
                _classService.AddClass(classModel);
            }
            else
            {
                // Update existing class
                classModel.ClassId = classId;
                _classService.SaveClass(classModel);
            }
        }
    }
}
