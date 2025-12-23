using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class TeacherAttendance
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        public int TeacherId { get; set; }

        public bool Present { get; set; }
        public int? SubstituteTeacherId { get; set; }
        public string Note { get; set; }
    }

}
