using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class PaymentModel
    {
        public int PaymentId { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }

        public double Amount { get; set; }
        public double Discount { get; set; }
        public double Total { get; set; }

        public DateTime PayDate { get; set; }
        public string Method { get; set; }
        public string Note { get; set; }

        public int CreatedBy { get; set; }
        public int BranchId { get; set; }
    }

}
