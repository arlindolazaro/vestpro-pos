using System.Windows.Controls;
using System.Windows.Input;
using VestPro.WPF.ViewModels;

namespace VestPro.WPF.Views;

public partial class UtilizadoresView : UserControl
{
    public UtilizadoresView()
    {
        InitializeComponent();
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is not DataGrid dataGrid || dataGrid.SelectedItem is null)
            return;

        if (DataContext is UtilizadoresViewModel vm &&
            vm.EditarUtilizadorCommand.CanExecute(dataGrid.SelectedItem))
        {
            vm.EditarUtilizadorCommand.Execute(dataGrid.SelectedItem);
        }
    }
}