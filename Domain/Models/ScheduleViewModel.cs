using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public  class ScheduleViewModel
    {
        public int ScheduleId { get; set; }
        public DateTime Date { get; set; }
        public string LessonNumber { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Room { get; set; }
        public string Status { get; set; }
    }
}
