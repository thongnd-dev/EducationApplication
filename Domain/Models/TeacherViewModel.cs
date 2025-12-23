using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class TeacherViewModel
    {
        [DisplayName("Mã giáo viên")] 
        public int TeacherId { get; set; }
        [DisplayName("Họ tên")]
        public string FullName { get; set; }
        [DisplayName("Số điện thoại")]
        public string Phone { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("Levels")]
        public string Levels { get; set; }
        [Browsable(false)]
        public int BranchId { get; set; }
        [DisplayName("Trạng thái")]
        public string Status { get; set; }
        [DisplayName("Địa chỉ")]
        public string Address { get; set; }
        [DisplayName("Bằng cấp")]
        public string Degree { get; set; }
        [DisplayName("Tín chỉ")]
        public string Cetificate { get; set; }
        [Browsable(false)]
        public int TeachingLoad { get; set; }  // số lớp đang dạy
        [Browsable(false)]
        public string Display => $"{FullName} ({Phone})";
    }
}
