using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SchoolWhatsApp.Domain.Interfaces;
using SchoolWhatsApp.Infrastructure.Data;
using SchoolWhatsApp.Infrastructure.Licensing;
using SchoolWhatsApp.Infrastructure.Repositories;
using SchoolWhatsApp.Infrastructure.Security;
using SchoolWhatsApp.Infrastructure.WhatsApp;
using Serilog;
using System.IO;
using System.Windows;

namespace SchoolWhatsApp.Presentation
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SchoolWhatsApp", "logs");
            Directory.CreateDirectory(logDir);
            Log.Logger = new LoggerConfiguration().WriteTo.File(Path.Combine(logDir, "app-.log"), rollingInterval: RollingInterval.Day).CreateLogger();

            var host = Host.CreateDefaultBuilder().ConfigureServices((context, services) =>
            {
                var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SchoolWhatsApp", "data", "school.db");
                Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
                services.AddSingleton(new DatabaseContext(dbPath));
                services.AddSingleton<DpapiEncryption>();
                services.AddSingleton<SessionStorage>();
                services.AddSingleton<WhatsAppClient>();
                services.AddSingleton<MessageDispatcher>();
                services.AddSingleton<IStudentRepository, StudentRepository>();
                services.AddSingleton<StageRepository>();
                services.AddSingleton<ClassRepository>();
                services.AddSingleton<TemplateRepository>();
                services.AddSingleton<ViolationRepository>();
                services.AddSingleton<MessageLogRepository>();
                services.AddSingleton<ILicenseValidator, LicenseValidator>();
            }).Build();

            ServiceProvider = host.Services;
            await ServiceProvider.GetRequiredService<DatabaseContext>().InitializeAsync();
            Log.Information("Application started");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.CloseAndFlush();
            base.OnExit(e);
        }
    }
}