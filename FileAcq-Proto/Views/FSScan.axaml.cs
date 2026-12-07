using Avalonia.Controls;
using Avalonia.Interactivity;
using FileAcq_Proto.ViewModels;
using FileAcq_Proto.Services;

namespace FileAcq_Proto.Views
{
    public partial class FSScan : Window
    {
        public FSScan()
        {
            InitializeComponent();
            DataContext = new FSScanViewModel(new FolderPickerService(TopLevel.GetTopLevel(this)!));
        }

        private void ExitApp(object? sender, RoutedEventArgs e)
        {
            Close();    
        }
    }
}

