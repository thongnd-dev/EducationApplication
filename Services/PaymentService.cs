using EducationApplication.App;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IStudentRepository _studentRepo;
        private readonly IClassRepository _classRepo;
        private readonly AppSession _session;

        public PaymentService(
            IPaymentRepository payRepo,
            IStudentRepository studentRepo,
            IClassRepository classRepo,
            AppSession session)
        {
            _paymentRepo = payRepo;
            _studentRepo = studentRepo;
            _classRepo = classRepo;
            _session = session;
        }

        // =======================================
        // MAIN PAYMENT LOGIC
        // =======================================
        public void Pay(PaymentModel p)
        {
            // Validate student & class existence
            var stu = _studentRepo.GetById(p.StudentId);
            var cls = _classRepo.GetById(p.ClassId);

            if (stu == null)
                throw new Exception("Học viên không tồn tại.");

            if (cls == null)
                throw new Exception("Lớp học không tồn tại.");

            // Validate amount
            if (p.Amount <= 0)
                throw new Exception("Học phí phải lớn hơn 0.");

            if (p.Discount < 0 || p.Discount > p.Amount)
                throw new Exception("Giảm giá không hợp lệ.");

            p.Total = p.Amount - p.Discount;

            if (p.Total <= 0)
                throw new Exception("Số tiền thanh toán phải lớn hơn 0.");

            // Set system data
            p.CreatedBy = _session.UserId;
            p.BranchId = _session.BranchId;
            p.PayDate = DateTime.Now;

            // Insert into database
            _paymentRepo.Insert(p);
        }

        // =======================================
        // GET PAYMENT LIST FOR UI
        // =======================================
        public List<PaymentViewModel> GetPaymentsByStudent(int studentId)
        {
            var payments = _paymentRepo.GetByStudent(studentId);

            return payments.Select(p => new PaymentViewModel
            {
                PaymentId = p.PaymentId,
                StudentId = p.StudentId,
                ClassId = p.ClassId,
                Total = p.Total,
                Amount = p.Amount,
                Discount = p.Discount,
                Method = p.Method,
                PayDate = p.PayDate,
                ClassName = _classRepo.GetById(p.ClassId)?.ClassName,
                Note = p.Note
            }).ToList();
        }

        public bool HasPaid(int studentId, int classId)
            => _paymentRepo.HasPaid(studentId, classId);
        public List<PaymentViewModel> GetStudentList(int branchId)
        {
            var list = _paymentRepo.GetStudentPaymentsByBranch(branchId);
            return list.ToList();
        }
    }

}
