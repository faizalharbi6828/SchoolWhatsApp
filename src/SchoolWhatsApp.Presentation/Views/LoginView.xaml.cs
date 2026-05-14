using SchoolWhatsApp.Domain.Interfaces;
using System.Windows;

namespace SchoolWhatsApp.Presentation.Views
{
    public partial class LoginView : Window
    {
        private readonly ILicenseValidator _licenseValidator;

        public LoginView()
        {
            _licenseValidator = App.ServiceProvider.GetRequiredService<ILicenseValidator>();
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Password;
            var licenseCode = LicenseCodeTextBox.Text.Trim();

            if (username != "admin" || password != "admin")
            {
                ErrorTextBlock.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
                return;
            }

            if (!_licenseValidator.IsActivated())
            {
                if (string.IsNullOrEmpty(licenseCode))
                {
                    ErrorTextBlock.Text = "أدخل كود التفعيل";
                    return;
                }

                var activated = _licenseValidator.ActivateAsync(licenseCode).GetAwaiter().GetResult();
                if (!activated)
                {
                    ErrorTextBlock.Text = "كود التفعيل غير صالح";
                    return;
                }
            }

            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}