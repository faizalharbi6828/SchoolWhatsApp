using SchoolWhatsApp.Domain.Interfaces;
using SchoolWhatsApp.Infrastructure.Repositories;
using SchoolWhatsApp.Infrastructure.WhatsApp;
using System.Windows.Controls;

namespace SchoolWhatsApp.Presentation.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var studentRepo = App.ServiceProvider.GetRequiredService<StudentRepository>();
                var messageRepo = App.ServiceProvider.GetRequiredService<MessageLogRepository>();
                var licenseValidator = App.ServiceProvider.GetRequiredService<ILicenseValidator>();
                var whatsAppClient = App.ServiceProvider.GetRequiredService<WhatsAppClient>();

                TotalStudentsText.Text = (await studentRepo.CountAsync()).ToString();
                TodayMessagesText.Text = (await messageRepo.CountTodayAsync()).ToString();

                var days = licenseValidator.GetDaysRemaining();
                LicenseDaysText.Text = days?.ToString() ?? "غير مفعل";

                WhatsAppStatusText.Text = whatsAppClient.IsConnected ? "متصل" : "غير متصل";
                WhatsAppStatusText.Foreground = whatsAppClient.IsConnected 
                    ? System.Windows.Media.Brushes.Green 
                    : System.Windows.Media.Brushes.Red;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading dashboard: {ex.Message}");
            }
        }
    }
}