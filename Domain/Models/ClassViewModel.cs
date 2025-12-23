using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class ClassViewModel
    {
        [DisplayName("Mã lớp")] public int ClassId { get; set; }
        [DisplayName("Tên lớp")] public string ClassName { get; set; }
        [DisplayName("Levels")] public string Levels { get; set; }
        [DisplayName("Khóa học")] public string Course { get; set; }
        [DisplayName("Phòng")] public string Room { get; set; }
        [DisplayName("Lịch học")] public string Schedule { get; set; }
        [DisplayName("Ngày bắt đầu")] public DateTime? StartDate { get; set; }
        [DisplayName("Ngày kết thúc")] public DateTime? EndDate { get; set; }
        [DisplayName("Max học sinh")] public int MaxStudent { get; set; }
        [DisplayName("Trạng thái")] public string Status { get; set; }
    }
}
