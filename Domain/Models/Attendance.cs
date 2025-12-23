using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public int ScheduledId { get; set; }
        public int StudentId { get; set; }
        public bool Present { get; set; }
        public string Note { get; set; }
    }

}
