using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration.Json;
using System;
using System.Windows.Forms;
using EducationApplication.Infrastructure.Data;
using EducationApplication.Infrastructure.Repositories;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Interface.Common;

namespace EducationApplication.App;

internal static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    [STAThread]
    static void Main()
    {
        // Load config
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("./App/appsettings.json", optional: false, reloadOnChange: true)
            .Build();
        

        // Register services
        var services = new ServiceCollection();

        services.AddSingleton<IConfiguration>(config);

        DependencyInjection.RegisterServices(services);

        // Register custom services

        ServiceProvider = services.BuildServiceProvider();

        ApplicationConfiguration.Initialize();
        Application.Run(ServiceProvider.GetRequiredService<FrmLogin>());
    }
}
