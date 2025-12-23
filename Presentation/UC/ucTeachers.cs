using EducationApplication.App;
using EducationApplication.Domain.Interface.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EducationApplication.Presentation.UC
{
    public partial class ucTeachers : UserControl
    {
        public ITeacherService _service;
        public AppSession _session;
        private ucTeacherList ucTeacherList1;
        private ucTeacherAdd ucTeacherAdd1;
        private ucTeacherDetail ucTeacherDetail1;
        public ucTeachers(ITeacherService service, AppSession session)
        {
            InitializeComponent();
            _session = session;
            _service = service;

            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
            tabControl1.SelectedTab = tabList;
            TabControl1_SelectedIndexChanged(null, null);
        }
        private void TabControl1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabList)
            {
                if (ucTeacherList1 == null)
                {
                    ucTeacherList1 = new ucTeacherList(_session, _service);
                    tabList.Controls.Add(ucTeacherList1);
                    ucTeacherList1.Dock = DockStyle.Fill;

                    ucTeacherList1.OnTeacherSelected += UcTeacherList1_OnTeacherSelected;
                    ucTeacherList1.OnTeacherAddTeacher += UcTeacherList1_OnTeacherAddTeacher;
                    ucTeacherList1.LoadTeacherList();
                }
                else
                {
                    ucTeacherList1.LoadTeacherList();
                }
            }
            else if (tabControl1.SelectedTab == tabDetail && ucTeacherDetail1 == null)
            {
                ucTeacherDetail1 = new ucTeacherDetail(_session, _service);
                tabDetail.Controls.Add(ucTeacherDetail1);
                ucTeacherDetail1.Dock = DockStyle.Fill;

                ucTeacherDetail1.OnEditTeacher += ucTeacherDetail1_OnEditTeacher;
                var teacherId = ucTeacherList1.dgvTeacher.Rows.Count > 0 ?
                    (int)ucTeacherList1.dgvTeacher.Rows[0].Cells["TeacherId"].Value : 0;
                ucTeacherDetail1.LoadTeacherDetails(teacherId);

            }
            else if(tabControl1.SelectedTab == tabAdd && tabAdd == null)
            {
                ucTeacherAdd1 = new ucTeacherAdd(_session, _service);
                tabAdd.Controls.Add(ucTeacherAdd1);
                ucTeacherAdd1.Dock = DockStyle.Fill;
            }
        }
        private void ucTeacherDetail1_OnEditTeacher(int teacherId)
        {
            tabControl1.SelectedTab = tabAdd;
            if (ucTeacherAdd1 == null)
            {
                ucTeacherAdd1 = new ucTeacherAdd(_session, _service);
                tabAdd.Controls.Add(ucTeacherAdd1);
                ucTeacherAdd1.Dock = DockStyle.Fill;
                ucTeacherAdd1.LoadTeacherForEdit(teacherId);
            }
            else
            {
                ucTeacherAdd1.LoadTeacherForEdit(teacherId);
            }
        }
        private void UcTeacherList1_OnTeacherAddTeacher(int teacherId)
        {
            tabControl1.SelectedTab = tabAdd;
            if (ucTeacherAdd1 == null)
            {
                ucTeacherAdd1 = new ucTeacherAdd(_session, _service);
                tabAdd.Controls.Add(ucTeacherAdd1);
                ucTeacherAdd1.Dock = DockStyle.Fill;
                ucTeacherAdd1.LoadTeacherForCreate();
            }
            else
            {
                ucTeacherAdd1.LoadTeacherForCreate();
            }
        }

        private void UcTeacherList1_OnTeacherSelected(int teacherId)
        {
            if (ucTeacherDetail1 == null)
            {
                ucTeacherDetail1 = new ucTeacherDetail(_session, _service);
                tabDetail.Controls.Add(ucTeacherDetail1);
                ucTeacherDetail1.Dock = DockStyle.Fill;
                ucTeacherDetail1.LoadTeacherDetails(teacherId);
            }
            else
            {
                ucTeacherDetail1.LoadTeacherDetails(teacherId);
                tabControl1.SelectedTab = tabDetail;
            }
        }
    }
}
