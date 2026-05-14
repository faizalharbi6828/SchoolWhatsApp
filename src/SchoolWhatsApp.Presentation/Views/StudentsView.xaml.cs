using SchoolWhatsApp.Domain.Entities;
using SchoolWhatsApp.Infrastructure.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace SchoolWhatsApp.Presentation.Views
{
    public partial class StudentsView : UserControl
    {
        private readonly StudentRepository _repo;

        public StudentsView()
        {
            _repo = App.ServiceProvider.GetRequiredService<StudentRepository>();
            InitializeComponent();
            Loaded += async (s, e) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var students = await _repo.GetAllAsync();
                StudentsDataGrid.ItemsSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Open add student dialog
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Open import dialog
        }
    }
}