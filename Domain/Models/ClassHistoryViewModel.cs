using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class ClassHistoryViewModel
    {
        [DisplayName("Mã lớp")] public int ClassId { get; set; }
        [DisplayName("Tên lớp")] public string ClassName { get; set; }
        [DisplayName("Bắt đầu")] public DateTime StartDate { get; set; }
        [DisplayName("Kết thúc")] public DateTime EndDate { get; set; }
        [DisplayName("Khóa học")] public string Course { get; set; }
        [DisplayName("Level")] public string Level { get; set; }

    }
}
