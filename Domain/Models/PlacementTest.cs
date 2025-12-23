using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Models
{
    public class PlacementTest
    {
        public int TestId { get; set; }
        public int StudentId { get; set; }
        public int Listening { get; set; }
        public int Reading { get; set; }
        public int Writing { get; set; }
        public int Speaking { get; set; }

        public string LevelRecommendation { get; set; }
        public DateTime TestDate { get; set; }
    }


}
