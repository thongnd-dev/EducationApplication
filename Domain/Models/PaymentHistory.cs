using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class PaymentHistory
    {
        public int HistoryId { get; set; }
        public int PaymentId { get; set; }
        public decimal OldAmount { get; set; }
        public decimal OldDiscount { get; set; }
        public decimal OldTotal { get; set; }
        public int EditedBy { get; set; }
        public DateTime EditedDate { get; set; }
        public string Note { get; set; }
    }

}
