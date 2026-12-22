using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using System.IO;
using Microsoft.Win32;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VestPro.Application.Services;
using VestPro.Domain.Entities;
using VestPro.Domain.Enums;

namespace VestPro.WPF.ViewModels;

public partial class VariacaoFormViewModel : ObservableObject
{
    public int? Id { get; set; }
    public TipoProduto TipoProduto { get; set; }

    [ObservableProperty] private Cor? _corSelecionada;
    [ObservableProperty] private Tamanho? _tamanhoSelecionado;
    [ObservableProperty] private decimal? _volumeMl;
    [ObservableProperty] private string? _tipoPerfume;
    [ObservableProperty] private int _quantidade;
    [ObservableProperty] private int _estoqueMinimo;

    [ObservableProperty] private string? _erroQuantidade;
    [ObservableProperty] private string? _erroEstoqueMinimo;
}

public partial class ProdutoDialogViewModel : ObservableObject
{
    private readonly IProdutoService _produtoService;
    private BitmapImage? _fotoPreviewBacking;
    private List<Marca> _todasAsMarcas = new();

    public ObservableCollection<Categoria> Categorias { get; } = new();
    public ObservableCollection<Marca> Marcas { get; } = new();
    public ObservableCollection<Cor> Cores { get; } = new();
    public ObservableCollection<Tamanho> Tamanhos { get; } = new();
    public ObservableCollection<VariacaoFormViewModel> Variacoes { get; } = new();

    public List<TipoProduto> TiposProdutoDisponiveis { get; } = new List<TipoProduto>
    {
        TipoProduto.Vestuario,
        TipoProduto.Perfume
    };

    public bool EhEdicao { get; private set; }
    public int? ProdutoId { get; private set; }
    public string Titulo => EhEdicao ? "Editar Produto" : "Novo Produto";
    public string CodigoExibicao { get; private set; } = "Gerado automaticamente";

    [ObservableProperty] private string _nome = string.Empty;
    [ObservableProperty] private Categoria? _categoriaSelecionada;
    [ObservableProperty] private Marca? _marcaSelecionada;
    [ObservableProperty] private TipoProduto _tipoProdutoSelecionado = TipoProduto.Vestuario;
    [ObservableProperty] private decimal _precoVenda;
    [ObservableProperty] private decimal _precoCompra;
    [ObservableProperty] private bool _emPromocao;
    [ObservableProperty] private decimal? _precoPromocional;

    [ObservableProperty] private string? _fotoPath;

    public BitmapImage? FotoPreview
    {
        get => _fotoPreviewBacking;
        set
        {
            _fotoPreviewBacking = value;
            OnPropertyChanged();
        }
    }

    public string? ErroNome => _validado && string.IsNullOrWhiteSpace(Nome) ? "Nome é obrigatório." : null;
    public string? ErroCategoria => _validado && CategoriaSelecionada is null ? "Selecione uma categoria." : null;
    public string? ErroMarca => _validado && MarcaSelecionada is null ? "Selecione uma marca." : null;
    public string? ErroPrecoVenda => _validado && PrecoVenda <= 0 ? "Preço de venda deve ser maior que zero." : null;
    public string? ErroVariacoes => _validado && !Variacoes.Any() ? "Adicione pelo menos uma variação." : null;

    public string TituloVariacoes => TipoProdutoSelecionado == TipoProduto.Vestuario ? "VARIAÇÕES (COR + TAMANHO)" : "VARIAÇÕES (VOLUME + TIPO)";

    [ObservableProperty] private string? _erroGeral;

    private bool _validado = false;
    private bool _inicializando = false;
    public bool Confirmado { get; private set; } = false;

    public ProdutoDialogViewModel(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    public async Task InicializarAsync(Produto? produtoParaEditar = null)
    {
        _inicializando = true;
        try
        {
            var cats = (await _produtoService.ListarCategoriasAsync()).OrderBy(c => c.Nome);
            var marcas = (await _produtoService.ListarMarcasAsync()).OrderBy(m => m.Nome);
            var cores = (await _produtoService.ListarCoresAsync()).OrderBy(c => c.Nome);
            var tamanhos = (await _produtoService.ListarTamanhosAsync()).OrderBy(t => t.Ordem);

            Categorias.Clear(); foreach (var c in cats) Categorias.Add(c);
            _todasAsMarcas = marcas.ToList();
            AtualizarMarcasFiltradas();
            Cores.Clear(); foreach (var c in cores) Cores.Add(c);
            Tamanhos.Clear(); foreach (var t in tamanhos) Tamanhos.Add(t);

            if (produtoParaEditar is not null)
            {
                EhEdicao = true;
                ProdutoId = produtoParaEditar.Id;
                CodigoExibicao = produtoParaEditar.CodigoAuto;
                Nome = produtoParaEditar.Nome;
                CategoriaSelecionada = Categorias.FirstOrDefault(c => c.Id == produtoParaEditar.CategoriaId);
                MarcaSelecionada = Marcas.FirstOrDefault(m => m.Id == produtoParaEditar.MarcaId);
                TipoProdutoSelecionado = produtoParaEditar.TipoProduto;
                PrecoCompra = produtoParaEditar.PrecoCompra;
                PrecoVenda = produtoParaEditar.PrecoVenda;
                EmPromocao = produtoParaEditar.EmPromocao;
                PrecoPromocional = produtoParaEditar.PrecoPromocional;
                FotoPath = produtoParaEditar.FotoPath;

                if (!string.IsNullOrEmpty(FotoPath))
                {
                    var caminhoCompleto = Path.Combine(App.PastaImagens, FotoPath);
                    if (File.Exists(caminhoCompleto))
                    {
                        CarregarPreviewFoto(caminhoCompleto);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Imagem não encontrada: {caminhoCompleto}");
                        FotoPreview = null;
                    }
                }

                foreach (var v in produtoParaEditar.Variacoes)
                    Variacoes.Add(new VariacaoFormViewModel
                    {
                        Id = v.Id,
                        TipoProduto = v.TipoProduto,
                        CorSelecionada = Cores.FirstOrDefault(c => c.Id == v.CorId),
                        TamanhoSelecionado = Tamanhos.FirstOrDefault(t => t.Id == v.TamanhoId),
                        VolumeMl = v.VolumeMl,
                        TipoPerfume = v.TipoPerfume,
                        Quantidade = v.Quantidade,
                        EstoqueMinimo = v.EstoqueMinimo
                    });
            }
            else
            {
                EhEdicao = false;
                AdicionarNovaVariacao();
            }

            OnPropertyChanged(nameof(Titulo));
            OnPropertyChanged(nameof(CodigoExibicao));
            OnPropertyChanged(nameof(TituloVariacoes));
            OnPropertyChanged(nameof(FotoPreview));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao inicializar: {ex.Message}");
        }
        finally
        {
            _inicializando = false;
        }
    }

    private void AtualizarMarcasFiltradas()
    {
        var filtradas = _todasAsMarcas
            .Where(m => m.TipoProduto is null || m.TipoProduto == TipoProdutoSelecionado)
            .OrderBy(m => m.Nome);

        Marcas.Clear();
        foreach (var m in filtradas)
            Marcas.Add(m);
    }

    partial void OnTipoProdutoSelecionadoChanged(TipoProduto value)
    {
        OnPropertyChanged(nameof(TituloVariacoes));

        if (_inicializando) return;

        AtualizarMarcasFiltradas();
        if (MarcaSelecionada is not null &&
            MarcaSelecionada.TipoProduto is not null &&
            MarcaSelecionada.TipoProduto != value)
        {
            MarcaSelecionada = null;
        }

        Variacoes.Clear();
        AdicionarNovaVariacao();
    }

    [RelayCommand]
    private void AdicionarVariacao() => AdicionarNovaVariacao();

    private void AdicionarNovaVariacao()
    {
        var nova = new VariacaoFormViewModel
        {
            TipoProduto = TipoProdutoSelecionado
        };

        if (TipoProdutoSelecionado == TipoProduto.Vestuario)
        {
            nova.CorSelecionada = Cores.FirstOrDefault();
            nova.TamanhoSelecionado = Tamanhos.FirstOrDefault();
        }
        else
        {
            nova.VolumeMl = 100;
            nova.TipoPerfume = "Eau de Parfum";
        }

        Variacoes.Add(nova);
    }

    [RelayCommand]
    private void RemoverVariacao(VariacaoFormViewModel? v)
    {
        if (v is null || Variacoes.Count <= 1) return;
        Variacoes.Remove(v);
    }

    [RelayCommand]
    private void EscolherFoto()
    {
        try
        {
            var dlg = new OpenFileDialog
            {
                Title = "Escolher foto do produto",
                Filter = "Imagens|*.jpg;*.jpeg;*.png;*.webp|Todos os ficheiros|*.*"
            };
            if (dlg.ShowDialog() != true) return;

            var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(dlg.FileName)}";
            var caminhoDestino = Path.Combine(App.PastaImagens, nomeArquivo);

            File.Copy(dlg.FileName, caminhoDestino, true);
            FotoPath = nomeArquivo;
            CarregarPreviewFoto(caminhoDestino);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao escolher foto: {ex.Message}");
            FotoPath = null;
            FotoPreview = null;
            MessageBox.Show("Erro ao copiar a imagem.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void RemoverFoto()
    {
        try
        {
            if (!string.IsNullOrEmpty(FotoPath))
            {
                var caminho = Path.Combine(App.PastaImagens, FotoPath);
                if (File.Exists(caminho))
                    File.Delete(caminho);
            }

            FotoPath = null;
            FotoPreview = null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao remover foto: {ex.Message}");
        }
    }

    private void CarregarPreviewFoto(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                FotoPreview = null;
                return;
            }

            var img = new BitmapImage();
            img.BeginInit();
            img.UriSource = new Uri(path);
            img.CacheOption = BitmapCacheOption.OnLoad;
            img.DecodePixelWidth = 300;
            img.DecodePixelHeight = 300;
            img.EndInit();
            img.Freeze();

            FotoPreview = img;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar preview: {ex.Message}");
            FotoPreview = null;
        }
    }

    [RelayCommand]
    private async Task ConfirmarAsync()
    {
        _validado = true;
        NotificarErros();

        var variacoesValidas = true;
        foreach (var v in Variacoes)
        {
            v.ErroQuantidade = v.Quantidade < 0 ? "Não pode ser negativo." : null;
            v.ErroEstoqueMinimo = v.EstoqueMinimo < 0 ? "Não pode ser negativo." : null;
            if (v.ErroQuantidade is not null || v.ErroEstoqueMinimo is not null)
                variacoesValidas = false;
        }

        if (ErroNome is not null || ErroCategoria is not null || ErroMarca is not null ||
            ErroPrecoVenda is not null || ErroVariacoes is not null || !variacoesValidas)
        {
            ErroGeral = null;
            return;
        }

        try
        {
            var input = new ProdutoInput
            {
                Nome = Nome.Trim(),
                CategoriaId = CategoriaSelecionada!.Id,
                MarcaId = MarcaSelecionada!.Id,
                TipoProduto = TipoProdutoSelecionado,
                PrecoCompra = PrecoCompra,
                PrecoVenda = PrecoVenda,
                EmPromocao = EmPromocao,
                PrecoPromocional = EmPromocao ? PrecoPromocional : null,
                FotoPath = FotoPath,
                Variacoes = Variacoes.Select(v =>
                {
                    var variacao = new VariacaoInput
                    {
                        Id = v.Id,
                        TipoProduto = v.TipoProduto,
                        Quantidade = v.Quantidade,
                        EstoqueMinimo = v.EstoqueMinimo,
                        CodigoBarras = null
                    };

                    if (TipoProdutoSelecionado == TipoProduto.Vestuario)
                    {
                        variacao.CorId = v.CorSelecionada?.Id;
                        variacao.TamanhoId = v.TamanhoSelecionado?.Id;
                    }
                    else
                    {
                        variacao.VolumeMl = v.VolumeMl;
                        variacao.TipoPerfume = v.TipoPerfume;
                    }

                    return variacao;
                }).ToList()
            };

            if (!EhEdicao)
                await _produtoService.CriarAsync(input);
            else
                await _produtoService.AtualizarAsync(ProdutoId!.Value, input);

            Confirmado = true;
            PedirFecho?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ErroGeral = ex.Message;
        }
    }

    [RelayCommand]
    private void Cancelar()
    {
        Confirmado = false;
        PedirFecho?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? PedirFecho;

    private void NotificarErros()
    {
        OnPropertyChanged(nameof(ErroNome));
        OnPropertyChanged(nameof(ErroCategoria));
        OnPropertyChanged(nameof(ErroMarca));
        OnPropertyChanged(nameof(ErroPrecoVenda));
        OnPropertyChanged(nameof(ErroVariacoes));
    }
}