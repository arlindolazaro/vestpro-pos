using System.Windows;
using VestPro.WPF.ViewModels;

namespace VestPro.WPF.Views
{
    public partial class VendaDialog : Window
    {
        private readonly VendaDialogViewModel _viewModel;

        public VendaDialog(VendaDialogViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            viewModel.SolicitarFechar += () => Close();
            Loaded += async (s, e) => await viewModel.InicializarAsync();
        }
    }
}