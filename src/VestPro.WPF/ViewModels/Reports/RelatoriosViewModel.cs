using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Application.Services;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.WPF.ViewModels.Reports;

public class PeriodoItem
{
    public string Label { get; set; } = string.Empty;
    public DateTime Inicio { get; set; }
    public DateTime Fim { get; set; }
}

public partial class RelatoriosViewModel : ObservableObject
{
    private readonly IRelatorioService _relatorioService;

    public ObservableCollection<PeriodoItem> Periodos { get; } = new();
    public ObservableCollection<ItemRankingProduto> MaisVendidos { get; } = new();
    public ObservableCollection<VendaPorDia> VendasPorDia { get; } = new();
    public ObservableCollection<VendaPorCategoria> VendasPorCategoria { get; } = new();
    public ObservableCollection<VendaPorFormaPagamento> VendasPorFormaPagamento { get; } = new();
    public ObservableCollection<Venda> UltimasVendas { get; } = new();

    [ObservableProperty] private PeriodoItem? _periodoSelecionado;
    [ObservableProperty] private DateTime _dataInicio = DateTime.Today;
    [ObservableProperty] private DateTime _dataFim = DateTime.Today;
    [ObservableProperty] private bool _usarPeriodoPersonalizado;
    [ObservableProperty] private bool _carregando;
    [ObservableProperty] private bool _semDados;

    [ObservableProperty] private int _totalVendas;
    [ObservableProperty] private decimal _totalReceita;
    [ObservableProperty] private decimal _totalDesconto;
    [ObservableProperty] private decimal _ticketMedio;
    [ObservableProperty] private decimal _maxReceitaDia;
    [ObservableProperty] private decimal _maxReceitaCategoria;

    public RelatoriosViewModel(IRelatorioService relatorioService)
    {
        _relatorioService = relatorioService;

        var hoje = DateTime.Today;
        Periodos.Add(new PeriodoItem { Label = "Hoje", Inicio = hoje, Fim = hoje });
        Periodos.Add(new PeriodoItem { Label = "Esta semana", Inicio = hoje.AddDays(-6), Fim = hoje });
        Periodos.Add(new PeriodoItem { Label = "Este mês", Inicio = new DateTime(hoje.Year, hoje.Month, 1), Fim = hoje });
        Periodos.Add(new PeriodoItem { Label = "Últimos 30 dias", Inicio = hoje.AddDays(-29), Fim = hoje });
        Periodos.Add(new PeriodoItem { Label = "Últimos 3 meses", Inicio = hoje.AddMonths(-3), Fim = hoje });
        Periodos.Add(new PeriodoItem { Label = "Este ano", Inicio = new DateTime(hoje.Year, 1, 1), Fim = hoje });
        Periodos.Add(new PeriodoItem { Label = "Personalizado", Inicio = hoje, Fim = hoje });

        PeriodoSelecionado = Periodos[2]; // Este mês por defeito
    }

    partial void OnPeriodoSelecionadoChanged(PeriodoItem? value)
    {
        if (value is null) return;
        UsarPeriodoPersonalizado = value.Label == "Personalizado";
        if (!UsarPeriodoPersonalizado)
        {
            DataInicio = value.Inicio;
            DataFim = value.Fim;
            _ = CarregarAsync();
        }
    }

    [RelayCommand]
    private void SelecionarPeriodo(PeriodoItem? periodo)
    {
        if (periodo is null) return;
        PeriodoSelecionado = periodo;
    }

    [RelayCommand]
    private async Task AplicarPeriodoPersonalizadoAsync()
    {
        if (DataInicio > DataFim)
        {
            MessageBox.Show("A data de início não pode ser posterior à data de fim.",
                "Datas inválidas", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        await CarregarAsync();
    }

    [RelayCommand]
    private async Task AtualizarAsync() => await CarregarAsync();

    private async Task CarregarAsync()
    {
        Carregando = true;
        SemDados = false;
        try
        {
            var relatorio = await _relatorioService.GerarRelatorioVendasAsync(DataInicio, DataFim);

            TotalVendas = relatorio.TotalVendas;
            TotalReceita = relatorio.TotalReceita;
            TotalDesconto = relatorio.TotalDesconto;
            TicketMedio = relatorio.TicketMedio;

            MaisVendidos.Clear();
            foreach (var item in relatorio.MaisVendidos) MaisVendidos.Add(item);

            VendasPorDia.Clear();
            foreach (var v in relatorio.VendasPorDia) VendasPorDia.Add(v);
            MaxReceitaDia = relatorio.VendasPorDia.Any()
                ? relatorio.VendasPorDia.Max(v => v.TotalReceita) : 1;

            VendasPorCategoria.Clear();
            foreach (var c in relatorio.VendasPorCategoria) VendasPorCategoria.Add(c);
            MaxReceitaCategoria = relatorio.VendasPorCategoria.Any()
                ? relatorio.VendasPorCategoria.Max(c => c.TotalReceita) : 1;

            VendasPorFormaPagamento.Clear();
            foreach (var p in relatorio.VendasPorFormaPagamento) VendasPorFormaPagamento.Add(p);

            var vendas = await _relatorioService.ListarVendasAsync(DataInicio, DataFim);
            UltimasVendas.Clear();
            foreach (var v in vendas.Take(20)) UltimasVendas.Add(v);

            SemDados = TotalVendas == 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erro ao carregar relatório",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            Carregando = false;
        }
    }
}