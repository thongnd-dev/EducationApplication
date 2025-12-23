using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Interface.Services;
using EducationApplication.Infrastructure.Data;
using EducationApplication.Infrastructure.Repositories;
using EducationApplication.Services;
using EducationApplication.Presentation.UC;
using Microsoft.Extensions.DependencyInjection;

namespace EducationApplication.App
{
    public static class DependencyInjection
    {
        public static void RegisterServices(IServiceCollection services)
        {
            // Session
            services.AddSingleton<AppSession>();

            // SQL service
            services.AddTransient<ISqlService, SqlService>();

            // Repository
            services.AddTransient<IStudentRepository, StudentRepository>();
            services.AddTransient<ISqlService, SqlService>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IAuthRepository, AuthRepository>();
            services.AddTransient<IBranchesRepository, BranchesRepository>();

            services.AddTransient<ITeacherRepository, TeacherRepository>();
            services.AddTransient<IClassRepository, ClassRepository>();
            services.AddTransient<IScheduleRepository, ScheduleRepository>();
            services.AddTransient<IPaymentRepository, PaymentRepository>();
            services.AddTransient<IDashboardRepository, DashboardRepository>();

            // Services
            services.AddTransient<IStudentService, StudentService>();
            services.AddTransient<ITeacherService, TeacherService>();
            services.AddTransient<IClassService, ClassService>();
            services.AddTransient<IScheduleService, ScheduleService>();
            services.AddTransient<IPaymentService, PaymentService>();
            services.AddTransient<IReportService, ReportService>();
            services.AddTransient<IDashboardService, DashboardService>();

            // Forms, UserControls
            services.AddTransient<FrmLogin>();
        }
    }
}
