using System.Windows;
using System.Windows.Controls;
using VestPro.WPF.ViewModels;

namespace VestPro.WPF;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void PerfilButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.ContextMenu is null)
            return;

        button.ContextMenu.PlacementTarget = button;
        button.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
        button.ContextMenu.IsOpen = true;
        e.Handled = true;
    }

    private void NotificacoesButton_Click(object sender, RoutedEventArgs e)
    {
        NotificacoesPopup.IsOpen = !NotificacoesPopup.IsOpen;
    }
}