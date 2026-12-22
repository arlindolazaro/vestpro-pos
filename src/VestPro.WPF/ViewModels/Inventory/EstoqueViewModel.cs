using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using VestPro.Domain.Entities;
using VestPro.Domain.Enums;
using VestPro.Infrastructure.Data;
using VestPro.WPF.Services;

namespace VestPro.WPF.ViewModels;

public class LinhaEstoque
{
    public ProdutoVariacao Variacao { get; set; } = null!;
    public Produto Produto { get; set; } = null!;
    public bool StockBaixo { get; set; }

    public string Descricao =>
        Variacao.TipoProduto == TipoProduto.Perfume
            ? $"{Variacao.VolumeMl}ml"
            : $"{Variacao.Cor?.Nome} / {Variacao.Tamanho?.Nome}";
}

public partial class EstoqueViewModel : ObservableObject, IInicializavelAsync
{
    private readonly IDbContextFactory<VestProDbContext> _dbContextFactory;
    private int _sequenciaCarregamento;
    private List<LinhaEstoque> _todasLinhas = new();

    public ObservableCollection<LinhaEstoque> Linhas { get; } = new();

    [ObservableProperty] private string _textoBusca = string.Empty;
    [ObservableProperty] private bool _apenasStockBaixo;
    [ObservableProperty] private bool _carregando;
    [ObservableProperty] private LinhaEstoque? _linhaSelecionada;
    [ObservableProperty] private int _totalAlertas;
    [ObservableProperty] private int _quantidadeEditavel;

    public bool PainelVisivel => LinhaSelecionada != null;
    public bool SemResultados => !Carregando && Linhas.Count == 0;

    public EstoqueViewModel(IDbContextFactory<VestProDbContext> dbContextFactory)
        => _dbContextFactory = dbContextFactory;

    public async Task InicializarAsync() => await CarregarAsync();

    private async Task CarregarAsync()
    {
        var minhaSequencia = ++_sequenciaCarregamento;
        Carregando = true;
        try
        {
            await using var db = await _dbContextFactory.CreateDbContextAsync();

            var produtos = await db.Produtos
                .AsNoTracking()
                .Include(p => p.Variacoes).ThenInclude(v => v.Cor)
                .Include(p => p.Variacoes).ThenInclude(v => v.Tamanho)
                .Where(p => p.Ativo)
                .ToListAsync();

            var idsComEstoqueBaixo = (await db.Variacoes
                .AsNoTracking()
                .Where(v => v.Produto!.Ativo && v.Quantidade <= v.EstoqueMinimo)
                .Select(v => v.Id)
                .ToListAsync())
                .ToHashSet();

            if (minhaSequencia != _sequenciaCarregamento) return;

            _todasLinhas = produtos
                .SelectMany(p => p.Variacoes.Select(v => new LinhaEstoque
                {
                    Produto = p,
                    Variacao = v,
                    StockBaixo = idsComEstoqueBaixo.Contains(v.Id)
                }))
                .ToList();

            TotalAlertas = _todasLinhas.Count(l => l.StockBaixo);
            AplicarFiltro();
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

    private void AplicarFiltro()
    {
        var query = _todasLinhas.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(TextoBusca))
            query = query.Where(l => l.Produto.Nome.Contains(TextoBusca, StringComparison.OrdinalIgnoreCase));

        if (ApenasStockBaixo)
            query = query.Where(l => l.StockBaixo);

        Linhas.Clear();
        foreach (var l in query.OrderBy(l => l.Produto.Nome)) Linhas.Add(l);
        OnPropertyChanged(nameof(SemResultados));
    }

    partial void OnTextoBuscaChanged(string value) => AplicarFiltro();
    partial void OnApenasStockBaixoChanged(bool value) => AplicarFiltro();

    partial void OnLinhaSelecionadaChanged(LinhaEstoque? value)
    {
        OnPropertyChanged(nameof(PainelVisivel));
        QuantidadeEditavel = value?.Variacao.Quantidade ?? 0;
    }

    [RelayCommand]
    private void FecharPainel() => LinhaSelecionada = null;

    [RelayCommand]
    private async Task AjustarStockAsync(string delta)
    {
        if (LinhaSelecionada == null || !int.TryParse(delta, out var d)) return;
        var novaQtd = LinhaSelecionada.Variacao.Quantidade + d;
        if (novaQtd < 0) return;

        await AtualizarQuantidadeNaBaseAsync(LinhaSelecionada.Variacao.Id, novaQtd);
        await CarregarAsync();
    }

    [RelayCommand]
    private async Task DefinirStockAsync()
    {
        if (LinhaSelecionada == null || QuantidadeEditavel < 0) return;

        await AtualizarQuantidadeNaBaseAsync(LinhaSelecionada.Variacao.Id, QuantidadeEditavel);
        await CarregarAsync();
    }

    private async Task AtualizarQuantidadeNaBaseAsync(int variacaoId, int novaQuantidade)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();
        var variacao = await db.Variacoes.FirstOrDefaultAsync(v => v.Id == variacaoId);
        if (variacao is null) return;

        variacao.Quantidade = novaQuantidade;
        await db.SaveChangesAsync();
    }
}