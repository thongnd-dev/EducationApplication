using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public int ClassId { get; set; }

        public int LessonNumber { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public string Room { get; set; }
        public int? TeacherId { get; set; }

        public string Status { get; set; }
        public string Note { get; set; }
    }

}
