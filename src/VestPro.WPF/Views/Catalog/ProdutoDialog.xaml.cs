using System.Windows;
using VestPro.WPF.ViewModels;

namespace VestPro.WPF.Views;

public partial class ProdutoDialog : Window
{
    public ProdutoDialogViewModel ViewModel { get; }

    public ProdutoDialog(ProdutoDialogViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = viewModel;
        viewModel.PedirFecho += (_, _) => Close();
    }
}