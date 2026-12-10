using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FileAcq_Proto.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenScanWindow(object sender, RoutedEventArgs e)
        {
            var scanWindow = new FSScan();
            scanWindow.Show();
            this.Close();
        }

        private void OpenViewWindow(object sender, RoutedEventArgs e)
        {
            var viewWindow = new Facq();
            viewWindow.Show();
            this.Close();
        }

        private void ExitApp(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


    }
}
