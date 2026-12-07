using Avalonia.Controls;

namespace FileAcq_Proto.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenScanWindow(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var scanWindow = new FSScan();
            scanWindow.Show();
            this.Close();
        }
    }
}
