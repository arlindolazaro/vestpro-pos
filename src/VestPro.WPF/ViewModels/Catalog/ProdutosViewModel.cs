using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Application.Services;
using VestPro.Domain.Entities;
using VestPro.Domain.Enums;
using VestPro.Domain.Filtros;
using VestPro.Domain.Interfaces;
using VestPro.WPF.Views;

namespace VestPro.WPF.ViewModels;

public record TipoFiltroItem(string Label, TipoProduto? Valor);

public partial class ProdutosViewModel : ObservableObject
{
    private const int TamanhoPagina = 15;

    private readonly IProdutoService _produtoService;
    private readonly ICurrentUserService _currentUserService;

    public ObservableCollection<Produto> Produtos { get; } = new();
    public ObservableCollection<Categoria> CategoriasFiltro { get; } = new();
    public ObservableCollection<TipoFiltroItem> TiposFiltro { get; } = new();

    public bool EhGestor => _currentUserService.UsuarioAtual?.Perfil == Perfil.Gestor;

    [ObservableProperty] private string _textoBusca = string.Empty;
    [ObservableProperty] private Categoria? _categoriaFiltro;
    [ObservableProperty] private TipoFiltroItem? _tipoFiltro;
    [ObservableProperty] private bool _mostrarInativos;
    [ObservableProperty] private int _paginaAtual = 1;
    [ObservableProperty] private bool _semResultados;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalPaginas))]
    [NotifyPropertyChangedFor(nameof(TextoPaginacao))]
    [NotifyPropertyChangedFor(nameof(PodeAvancar))]
    [NotifyPropertyChangedFor(nameof(PodeVoltar))]
    private int _totalRegistros;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PainelVisivel))]
    private Produto? _produtoSelecionado;

    public bool PainelVisivel => ProdutoSelecionado is not null;

    public int TotalPaginas => TotalRegistros == 0 ? 1 : (int)Math.Ceiling(TotalRegistros / (double)TamanhoPagina);
    public bool PodeAvancar => PaginaAtual < TotalPaginas;
    public bool PodeVoltar => PaginaAtual > 1;
    public string TextoPaginacao
    {
        get
        {
            if (TotalRegistros == 0) return "Nenhum produto encontrado";
            var inicio = (PaginaAtual - 1) * TamanhoPagina + 1;
            var fim = Math.Min(PaginaAtual * TamanhoPagina, TotalRegistros);
            return $"Mostrando {inicio}-{fim} de {TotalRegistros}";
        }
    }

    public ProdutosViewModel(IProdutoService produtoService, ICurrentUserService currentUserService)
    {
        _produtoService = produtoService;
        _currentUserService = currentUserService;
        _ = InicializarAsync();
    }

    private async Task InicializarAsync()
    {
        var cats = (await _produtoService.ListarCategoriasAsync()).OrderBy(c => c.Nome);
        CategoriasFiltro.Clear();
        CategoriasFiltro.Add(new Categoria { Id = 0, Nome = "Todas as categorias" });
        foreach (var c in cats) CategoriasFiltro.Add(c);

        TiposFiltro.Clear();
        TiposFiltro.Add(new TipoFiltroItem("Todos os tipos", null));
        TiposFiltro.Add(new TipoFiltroItem("Vestuário", TipoProduto.Vestuario));
        TiposFiltro.Add(new TipoFiltroItem("Perfume", TipoProduto.Perfume));

        await CarregarProdutosAsync();
    }

    private async Task CarregarProdutosAsync()
    {
        var filtro = new ProdutoFiltro
        {
            Termo = TextoBusca,
            CategoriaId = CategoriaFiltro is { Id: > 0 } ? CategoriaFiltro.Id : null,
            ApenasAtivos = !MostrarInativos,
            Pagina = PaginaAtual,
            TamanhoPagina = TamanhoPagina,
            TipoProduto = TipoFiltro?.Valor
        };

        var (itens, total) = await _produtoService.ListarAsync(filtro);

        Produtos.Clear();
        foreach (var p in itens) Produtos.Add(p);
        TotalRegistros = total;
        SemResultados = !Produtos.Any();

        ProdutoSelecionado = null;
    }

    partial void OnTextoBuscaChanged(string value) => _ = PesquisarAsync();
    partial void OnCategoriaFiltroChanged(Categoria? value) => _ = PesquisarAsync();
    partial void OnTipoFiltroChanged(TipoFiltroItem? value) => _ = PesquisarAsync();
    partial void OnMostrarInativosChanged(bool value) => _ = PesquisarAsync();

    private async Task PesquisarAsync() { PaginaAtual = 1; await CarregarProdutosAsync(); }

    [RelayCommand]
    private async Task PaginaAnteriorAsync()
    {
        if (!PodeVoltar) return;
        PaginaAtual--;
        await CarregarProdutosAsync();
    }

    [RelayCommand]
    private async Task PaginaSeguinteAsync()
    {
        if (!PodeAvancar) return;
        PaginaAtual++;
        await CarregarProdutosAsync();
    }

    [RelayCommand]
    private async Task NovoAsync()
    {
        if (!EhGestor) return;
        await AbrirDialogAsync(null);
    }

    [RelayCommand]
    private async Task EditarAsync(Produto? produto)
    {
        if (produto is null || !EhGestor) return;
        await AbrirDialogAsync(produto);
    }

    [RelayCommand]
    private void FecharPainel() => ProdutoSelecionado = null;

    private async Task AbrirDialogAsync(Produto? produto)
    {
        var dialogVm = new ProdutoDialogViewModel(_produtoService);
        await dialogVm.InicializarAsync(produto);

        var owner = System.Windows.Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.IsActive && !(w is ProdutoDialog))
            ?? System.Windows.Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(w => w.IsVisible && !(w is ProdutoDialog));

        var dialog = new ProdutoDialog(dialogVm);

        if (owner != null && !ReferenceEquals(owner, dialog))
            dialog.Owner = owner;

        dialog.ShowDialog();

        if (dialogVm.Confirmado)
            await CarregarProdutosAsync();
    }

    [RelayCommand]
    private async Task ExcluirAsync(Produto? produto)
    {
        if (produto is null || !EhGestor) return;

        var resultado = MessageBox.Show(
            $"Confirma a exclusão do produto '{produto.Nome}'?\n\nSe já existirem vendas registadas, o produto será apenas marcado como inactivo.",
            "Confirmar exclusão",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (resultado != MessageBoxResult.Yes) return;

        try
        {
            await _produtoService.ExcluirAsync(produto.Id);
            await CarregarProdutosAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Não foi possível excluir",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}