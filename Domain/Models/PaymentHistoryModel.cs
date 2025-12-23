using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class PaymentHistoryModel
    {
        public int HistoryId { get; set; }
        public int PaymentId { get; set; }
        public double OldAmount { get; set; }
        public double OldDiscount { get; set; }
        public double OldTotal { get; set; }
        public int EditedBy { get; set; }
        public DateTime EditedDate { get; set; }
        public string Note { get; set; }
    }
}
