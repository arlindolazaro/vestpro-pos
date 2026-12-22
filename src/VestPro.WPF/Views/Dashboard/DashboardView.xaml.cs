using System.Windows;
using System.Windows.Controls;
using VestPro.WPF.ViewModels;

namespace VestPro.WPF.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is DashboardViewModel vm)
            _ = vm.CarregarCommand.ExecuteAsync(null);
    }
}