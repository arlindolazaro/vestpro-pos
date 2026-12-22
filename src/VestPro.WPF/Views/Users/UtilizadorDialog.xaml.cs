using System.Windows;
using VestPro.WPF.ViewModels;

namespace VestPro.WPF.Views;

public partial class UtilizadorDialog : Window
{
    public UtilizadorDialog(UtilizadorDialogViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
        viewModel.PedirFecho += (_, _) => Close();
    }
}