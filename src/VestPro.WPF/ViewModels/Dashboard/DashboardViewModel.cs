using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.WPF.Services;

namespace VestPro.WPF.ViewModels;

public class ProdutoMaisVendido
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? FotoPath { get; set; }
    public int QuantidadeVendida { get; set; }
    public int Posicao { get; set; }
}

public class VendaDia
{
    public DateTime Data { get; set; }
    public string Label => Data.ToString("ddd");
    public decimal Total { get; set; }
    public decimal Lucro { get; set; }
    public double Altura { get; set; }
    public bool EhHoje => Data.Date == DateTime.Today;
}

public partial class DashboardViewModel : ObservableObject, IDisposable, IInicializavelAsync
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly DispatcherTimer _relogio;
    private static readonly CultureInfo CulturaPt = new("pt-PT");
    private bool _carregamentoEmCurso;

    // ── Catálogo / estoque ──
    [ObservableProperty] private int _totalProdutos;
    [ObservableProperty] private int _totalEmEstoque;
    [ObservableProperty] private int _produtosEstoqueBaixo;

    // ── Vendas ──
    [ObservableProperty] private int _vendasHoje;
    [ObservableProperty] private decimal _receitaHoje;
    [ObservableProperty] private decimal _receitaMes;
    [ObservableProperty] private decimal _receitaUltimos7Dias;
    [ObservableProperty] private decimal _ticketMedioHoje;
    [ObservableProperty] private decimal _lucroUltimos7Dias;

    [ObservableProperty] private string _dataAtual = string.Empty;
    [ObservableProperty] private string _horaAtual = string.Empty;
    [ObservableProperty] private bool _carregando;

    public ObservableCollection<ProdutoMaisVendido> MaisVendidos { get; } = new();
    public ObservableCollection<VendaDia> VendasUltimos7Dias { get; } = new();

    // Propriedade para estado vazio do Top 5
    public bool SemMaisVendidos => MaisVendidos.Count == 0;

    public DashboardViewModel(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        AtualizarRelogio();
        _relogio = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _relogio.Tick += (_, _) => AtualizarRelogio();
        _relogio.Start();

        // Notifica quando a coleção de mais vendidos mudar
        MaisVendidos.CollectionChanged += (_, _) => OnPropertyChanged(nameof(SemMaisVendidos));
    }

    private void AtualizarRelogio()
    {
        var agora = DateTime.Now;
        DataAtual = agora.ToString("dddd, dd 'de' MMMM 'de' yyyy", CulturaPt);
        HoraAtual = agora.ToString("HH:mm:ss");
    }

    public async Task InicializarAsync()
    {
        // Sempre recarrega quando a navegação chega no Dashboard
        // (permite atualizar dados ao retornar de outros módulos)
        if (_carregamentoEmCurso)
            return;

        _carregamentoEmCurso = true;
        try
        {
            await CarregarDadosAsync();
        }
        finally
        {
            _carregamentoEmCurso = false;
        }
    }

    [RelayCommand]
    public async Task Carregar()
    {
        if (_carregamentoEmCurso)
            return;

        _carregamentoEmCurso = true;
        try
        {
            await CarregarDadosAsync();
        }
        finally
        {
            _carregamentoEmCurso = false;
        }
    }

    private async Task CarregarDadosAsync()
    {
        Carregando = true;
        try
        {
            var produtos = await _unitOfWork.Produtos.GetAllComVariacoesAsync();
            var ativos = produtos.Where(p => p.Ativo).ToList();

            TotalProdutos = ativos.Count;
            TotalEmEstoque = ativos
                .SelectMany(p => p.Variacoes ?? Enumerable.Empty<ProdutoVariacao>())
                .Sum(v => v.Quantidade);

            var baixos = await _unitOfWork.Produtos.GetVariacoesComEstoqueBaixoAsync();
            ProdutosEstoqueBaixo = baixos.Count();

            var hoje = DateTime.Today;
            var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
            var inicioSeteDias = hoje.AddDays(-6);

            var vendasMes = (await _unitOfWork.Vendas.GetPorPeriodoAsync(inicioMes, hoje.AddDays(1).AddTicks(-1)))
                .Where(v => v.Status == StatusVenda.Concluida)
                .ToList();

            var vendas7Dias = (await _unitOfWork.Vendas.GetPorPeriodoAsync(inicioSeteDias, hoje.AddDays(1).AddTicks(-1)))
                .Where(v => v.Status == StatusVenda.Concluida)
                .ToList();

            var vendasDeHoje = vendasMes.Where(v => v.DataHora.Date == hoje).ToList();

            VendasHoje = vendasDeHoje.Count;
            ReceitaHoje = vendasDeHoje.Sum(v => v.Total);
            ReceitaMes = vendasMes.Sum(v => v.Total);
            ReceitaUltimos7Dias = vendas7Dias.Sum(v => v.Total);
            TicketMedioHoje = VendasHoje > 0 ? ReceitaHoje / VendasHoje : 0;
            LucroUltimos7Dias = vendas7Dias.Sum(v => v.Itens
                .Where(i => i.ProdutoVariacao?.Produto != null)
                .Sum(i => i.Quantidade * (i.PrecoUnitario - i.ProdutoVariacao!.Produto!.PrecoCompra)));

            AtualizarVendasUltimos7Dias(vendas7Dias, inicioSeteDias, hoje);

            var topProdutos = vendasMes
                .SelectMany(v => v.Itens)
                .Where(i => i.ProdutoVariacao?.Produto != null)
                .GroupBy(i => i.ProdutoVariacao!.Produto!.Id)
                .Select(g =>
                {
                    var produto = g.First().ProdutoVariacao!.Produto!;
                    return new ProdutoMaisVendido
                    {
                        ProdutoId = produto.Id,
                        Nome = produto.Nome,
                        FotoPath = produto.FotoPath,
                        QuantidadeVendida = g.Sum(i => i.Quantidade)
                    };
                })
                .OrderByDescending(p => p.QuantidadeVendida)
                .Take(5)
                .ToList();

            MaisVendidos.Clear();
            for (int i = 0; i < topProdutos.Count; i++)
            {
                topProdutos[i].Posicao = i + 1;
                MaisVendidos.Add(topProdutos[i]);
            }
        }
        finally
        {
            Carregando = false;
        }
    }

    private void AtualizarVendasUltimos7Dias(List<Venda> vendas7Dias, DateTime inicio, DateTime hoje)
    {
        var dias = Enumerable.Range(0, 7)
            .Select(offset => inicio.AddDays(offset))
            .Select(data => new VendaDia
            {
                Data = data,
                Total = vendas7Dias.Where(v => v.DataHora.Date == data).Sum(v => v.Total),
                Lucro = vendas7Dias.Where(v => v.DataHora.Date == data)
                    .Sum(v => v.Itens
                        .Where(i => i.ProdutoVariacao?.Produto != null)
                        .Sum(i => i.Quantidade * (i.PrecoUnitario - i.ProdutoVariacao!.Produto!.PrecoCompra)))
            })
            .ToList();

        var maxTotal = dias.Max(d => d.Total);
        var maxValue = Math.Max((double)maxTotal, 1.0);

        VendasUltimos7Dias.Clear();
        foreach (var dia in dias)
        {
            // Altura mínima de 4px para o dia não desaparecer visualmente quando Total = 0
            dia.Altura = Math.Max(4.0, (double)dia.Total / maxValue * 120.0);
            VendasUltimos7Dias.Add(dia);
        }
    }

    public void Dispose() => _relogio.Stop();
}