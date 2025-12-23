using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Repositories
{
    public interface IPaymentRepository : IBaseRepository<PaymentModel>
    {
        List<PaymentModel> GetByStudent(int studentId);
        List<PaymentModel> GetByClass(int classId);
        List<PaymentModel> GetByDateRange(DateTime from, DateTime to, int branchId);
        decimal GetTotalRevenue(DateTime from, DateTime to, int branchId);
        bool HasPaid(int studentId, int classId);
        int AddHistory(PaymentHistoryModel history);
        List<PaymentHistoryModel> GetHistory(int paymentId);
        List<PaymentViewModel> GetStudentPaymentsByBranch(int branchId);
    }

}
