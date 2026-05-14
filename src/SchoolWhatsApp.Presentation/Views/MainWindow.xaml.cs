using System.Windows;
using System.Windows.Controls;

namespace SchoolWhatsApp.Presentation
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new Views.DashboardView();
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.DashboardView();
        private void StudentsButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.StudentsView();
        private void StagesButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.StagesClassesView();
        private void TemplatesButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.TemplatesView();
        private void ViolationsButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.ViolationsView();
        private void SendButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.SendMessageView();
        private void ArchiveButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.MessageArchiveView();
        private void ReportsButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.ReportsView();
        private void SettingsButton_Click(object sender, RoutedEventArgs e) => MainContent.Content = new Views.SettingsView();

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new Views.LoginView().Show();
            Close();
        }
    }
}