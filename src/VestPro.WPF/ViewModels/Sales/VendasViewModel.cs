using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;
using VestPro.WPF.Services;
using VestPro.WPF.Views;

namespace VestPro.WPF.ViewModels;

public partial class VendasViewModel : ObservableObject, IInicializavelAsync
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDbContextFactory<VestProDbContext> _dbContextFactory;
    private readonly ClienteChangeNotifier _clienteChangeNotifier;
    private int _sequenciaCarregamento;

    public ObservableCollection<Venda> Vendas { get; } = new();

    [ObservableProperty] private DateTime _dataInicio = DateTime.Today.AddDays(-30);
    [ObservableProperty] private DateTime _dataFim = DateTime.Today;
    [ObservableProperty] private bool _carregando;
    [ObservableProperty] private Venda? _vendaSelecionada;

    public bool PainelVisivel => VendaSelecionada != null;
    public bool SemResultados => !Carregando && Vendas.Count == 0;
    public decimal TotalPeriodo => Vendas.Where(v => v.Status == StatusVenda.Concluida).Sum(v => v.Total);

    public VendasViewModel(IUnitOfWork uow, ICurrentUserService currentUserService,
        IDbContextFactory<VestProDbContext> dbContextFactory, ClienteChangeNotifier clienteChangeNotifier)
    {
        _uow = uow;
        _currentUserService = currentUserService;
        _dbContextFactory = dbContextFactory;
        _clienteChangeNotifier = clienteChangeNotifier;
    }

    public async Task InicializarAsync() => await CarregarAsync();

    private async Task CarregarAsync()
    {
        var minhaSequencia = ++_sequenciaCarregamento;
        Carregando = true;

        try
        {
            var lista = await _uow.Vendas.GetPorPeriodoAsync(DataInicio, DataFim.Date.AddDays(1).AddTicks(-1));

            if (minhaSequencia != _sequenciaCarregamento) return;

            Vendas.Clear();
            foreach (var v in lista.OrderByDescending(v => v.DataHora))
                Vendas.Add(v);

            OnPropertyChanged(nameof(TotalPeriodo));
        }
        finally
        {
            if (minhaSequencia == _sequenciaCarregamento)
            {
                Carregando = false;
                OnPropertyChanged(nameof(SemResultados));
            }
        }
    }

    partial void OnDataInicioChanged(DateTime value) => _ = CarregarAsync();
    partial void OnDataFimChanged(DateTime value) => _ = CarregarAsync();

    partial void OnVendaSelecionadaChanged(Venda? value) => OnPropertyChanged(nameof(PainelVisivel));

    [RelayCommand]
    private void FecharPainel() => VendaSelecionada = null;

    [RelayCommand]
    private async Task NovaVendaAsync()
    {
        var dialogVm = new VendaDialogViewModel(_uow, _currentUserService, _dbContextFactory, _clienteChangeNotifier);
        var owner = System.Windows.Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.IsActive);

        var dialog = new VendaDialog(dialogVm);
        if (owner != null) dialog.Owner = owner;

        dialog.ShowDialog();

        if (dialogVm.Confirmado)
            await CarregarAsync();
    }

    [RelayCommand]
    private async Task CancelarVendaAsync(Venda venda)
    {
        var resultado = System.Windows.MessageBox.Show(
            $"Cancelar a venda #{venda.Id}? Esta acção não repõe automaticamente o stock.",
            "Confirmar cancelamento",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (resultado != System.Windows.MessageBoxResult.Yes) return;

        venda.Status = StatusVenda.Cancelada;
        await _uow.SaveChangesAsync();
        await CarregarAsync();
    }
}