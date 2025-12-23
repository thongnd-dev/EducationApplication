using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class StudentViewModel
    {
        [DisplayName("Mã học sinh")]
        public int StudentId { get; set; }
        [DisplayName("Họ tên")]
        public string  FullName { get; set; }
        [DisplayName("Số điện thoại")]
        public string Phone { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("Giới tính")]
        public string Gender {get;set; }
        [DisplayName("Địa chỉ")]
        public string Address { get; set; }
        [DisplayName("Phụ huynh")]
        public string ParentName { get; set; }
        [DisplayName("Ngày sinh")]
        public DateTime? BirthDay { get; set; }
        [DisplayName("Chi nhánh")]
        public string BranchName { get; set; }

        [DisplayName("Lớp")]
        public string ClassName { get; set; }
        [DisplayName("Trạng thái")]
        public string Status { get; set; }

    }
}
