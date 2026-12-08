using Avalonia.Controls;
using Avalonia.Interactivity;
using FileAcq_Proto.Services;
using FileAcq_Proto.ViewModels;
using System.IO;
using System;

namespace FileAcq_Proto.Views
{
    public partial class FSScan : Window
    {
        private const string SiegfriedDir = "External";
        private static readonly string SfHome = Path.Combine(AppContext.BaseDirectory, SiegfriedDir);
        private static readonly string SfPath = Path.Combine(SfHome, "sf.exe");
        public FSScan()
        {
            InitializeComponent();
            DataContext = new FSScanViewModel(new FolderPickerService(this), new SiegfriedService(SfHome, SfPath));
        }

        private void ExitApp(object? sender, RoutedEventArgs e)
        {
            Close();    
        }
    }
}

