using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Services
{
    public interface IPaymentService
    {
        void Pay(PaymentModel model);
        List<PaymentViewModel> GetPaymentsByStudent(int studentId);
        bool HasPaid(int studentId, int classId);
        List<PaymentViewModel> GetStudentList(int branchId);

    }

}
