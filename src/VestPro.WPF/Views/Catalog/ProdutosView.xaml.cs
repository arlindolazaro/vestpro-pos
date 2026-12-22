using System.Windows.Controls;
using System.Windows.Input;
using VestPro.Domain.Entities;
using VestPro.WPF.ViewModels;

namespace VestPro.WPF.Views;

public partial class ProdutosView : UserControl
{
    public ProdutosView()
    {
        InitializeComponent();
    }

    private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is DataGrid dg && DataContext is ProdutosViewModel vm)
            vm.ProdutoSelecionado = dg.SelectedItem as Produto;
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is DataGrid grid && grid.SelectedItem is Produto produto &&
            DataContext is ProdutosViewModel viewModel)
        {
            viewModel.EditarCommand.Execute(produto);
        }
    }
}