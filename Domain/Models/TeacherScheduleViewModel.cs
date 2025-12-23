using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class TeacherScheduleViewModel
    {
        public DateTime Date { get; set; }
        public string ClassName { get; set; }
        public string Room { get; set; }

        public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }

}
