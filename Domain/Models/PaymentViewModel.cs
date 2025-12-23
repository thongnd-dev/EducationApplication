using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class PaymentViewModel
    {
        [DisplayName("Mã thanh toán")] public int PaymentId { get; set; }
        [Browsable(false)] public int StudentId { get; set; }
        [DisplayName("Họ tên ")] public string StudentName { get; set; }
        [Browsable(false)] public int ClassId { get; set; }
        [DisplayName("Lớp")] public string ClassName { get; set; }
        [DisplayName("Thành tiền")] public double Amount { get; set; }
        [DisplayName("Giảm giá")] public double Discount { get; set; }
        [DisplayName("Tổng")] public double Total { get; set; }
        [DisplayName("Ngày thanh toán")] public DateTime PayDate { get; set; }
        [Browsable(false)] public int CreatedBy { get; set; }
        [Browsable(false)] public DateTime CreatedDate { get; set; }
        [Browsable(false)] public int BranchId { get; set; }
        [DisplayName("Phương thức")] public string Method { get; set; }
        [Browsable(false)] public string DisplayAmount => Total.ToString("N0") + " VND";
        [DisplayName("Ghi chú")] public string Note { get; set; }
    }
}
