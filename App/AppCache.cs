using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.App
{
    public static class AppCache
    {
        public static List<Student> Students { get; set; }
        public static List<ClassModel> Classes { get; set; }
        public static List<Teacher> Teachers { get; set; }

        public static Dictionary<int, string> CurrentClassMap { get; set; }
        public static Dictionary<int, List<PaymentModel>> PaymentHistoryMap { get; set; }
        public static DateTime LastLoadTime { get; set; }
        public static void PreloadData(int branchId)
        {
            // Load dữ liệu từ database và lưu vào cache
            // Giả sử có các phương thức GetStudentsByBranch và GetClassesByBranch
            // Students = Database.GetStudentsByBranch(branchId);
            // Classes = Database.GetClassesByBranch(branchId);
            LastLoadTime = DateTime.Now;
        }
    }
}
