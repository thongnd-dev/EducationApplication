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
    public partial class ucPayment : UserControl
    {
        private readonly AppSession _session;
        private readonly IPaymentService _service;
        private List<PaymentViewModel> paymentViewModel = new List<PaymentViewModel>();

        public ucPayment(AppSession session, IPaymentService service)
        {
            InitializeComponent();
            _session = session;
            _service = service;
            LoadListStudent();
        }
        public ucPayment()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbClassName.Text = "";
            tbPaymentId.Text = "0";
            tbStudentName.Text = "";
            tbAmount.Text = "0";
            tbDiscount.Text = "0";
            tbTotal.Text = "0";
            cbPhuongThuc.SelectedIndex = 0;
            tbNote.Text = "";
        }
        private void LoadListStudent()
        {
            var list = _service.GetStudentList(_session.BranchId);
            dgvStudentList.DataSource = list;
            dgvStudentList.Update();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = tbSearch.Text.ToLower().Trim();
            List<PaymentViewModel> temp = new List<PaymentViewModel>();
            temp.AddRange(paymentViewModel);
            temp = temp.Where(s => s.ClassName.ToLower().Contains(keyword))
                .Take(30)
                .ToList();

            dgvStudentList.DataSource = temp;
            dgvStudentList.Update();
        }

        private void dgvStudentList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            var selectedStudent = dgvStudentList.Rows[e.RowIndex].DataBoundItem as PaymentViewModel;

            if (selectedStudent != null)
            {
                tbPaymentId.Text = selectedStudent.PaymentId.ToString();
                tbStudentName.Text = selectedStudent.StudentName;
                tbClassName.Text = selectedStudent.ClassName;
                tbAmount.Text = selectedStudent.Amount.ToString();
                tbDiscount.Text = selectedStudent.Discount.ToString();
                tbTotal.Text = selectedStudent.Total.ToString();
                cbPhuongThuc.Text = selectedStudent.Method;
                tbNote.Text = selectedStudent.Note;
            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Lưu thành công", "Thông báo", MessageBoxButtons.OK);
        }
    }
}
