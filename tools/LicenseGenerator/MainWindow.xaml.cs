using System.Windows;

namespace LicenseGenerator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            LicenseTextBlock.Text = "License: 6816828";
        }
    }
}