using Avalonia.Controls;
using Avalonia.Interactivity;
using FileAcq_Proto.ViewModels;

namespace FileAcq_Proto.Views;

public partial class Facq : Window
{
    public Facq()
    {
        InitializeComponent();
        DataContext = new FacqViewModel();
    }

    public void CloseViewer(object sender, RoutedEventArgs e)
    {
        var mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();
    }
}