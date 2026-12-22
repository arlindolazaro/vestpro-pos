using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using VestPro.Domain.Entities;
using VestPro.Domain.Enums;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;
using VestPro.WPF.Services;
using VestPro.WPF.ViewModels.Customers;

namespace VestPro.WPF.ViewModels;

public partial class ItemCarrinho : ObservableObject
{
    public Produto Produto { get; }
    public ProdutoVariacao Variacao { get; }

    [ObservableProperty] private int _quantidade;

    public decimal PrecoUnitario => Produto.EmPromocao && Produto.PrecoPromocional.HasValue
        ? Produto.PrecoPromocional.Value
        : Produto.PrecoVenda;

    public decimal Subtotal => PrecoUnitario * Quantidade;

    public string Descricao =>
        Variacao.TipoProduto == TipoProduto.Perfume
            ? $"{Variacao.VolumeMl}ml"
            : $"{Variacao.Cor?.Nome} / {Variacao.Tamanho?.Nome}";

    public ItemCarrinho(Produto produto, ProdutoVariacao variacao, int quantidade)
    {
        Produto = produto;
        Variacao = variacao;
        Quantidade = quantidade;
    }

    partial void OnQuantidadeChanged(int value) => OnPropertyChanged(nameof(Subtotal));
}

public class ResultadoBusca
{
    public Produto Produto { get; }
    public ProdutoVariacao Variacao { get; }

    public string Descricao =>
        Variacao.TipoProduto == TipoProduto.Perfume
            ? $"{Variacao.VolumeMl}ml"
            : $"{Variacao.Cor?.Nome} / {Variacao.Tamanho?.Nome}";

    public decimal PrecoVenda => Produto.EmPromocao && Produto.PrecoPromocional.HasValue
        ? Produto.PrecoPromocional.Value
        : Produto.PrecoVenda;

    public int QuantidadeDisponivel => Variacao.Quantidade;

    public ResultadoBusca(Produto produto, ProdutoVariacao variacao)
    {
        Produto = produto;
        Variacao = variacao;
    }
}

public partial class VendaDialogViewModel : ObservableObject
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDbContextFactory<VestProDbContext> _dbContextFactory;
    private readonly ClienteChangeNotifier _clienteChangeNotifier;
    private List<Produto> _produtosCache = new();
    private List<Cliente> _clientesCache = new();

    public ObservableCollection<ItemCarrinho> Carrinho { get; } = new();
    public ObservableCollection<ResultadoBusca> ResultadosBusca { get; } = new();
    public ObservableCollection<Cliente> ClientesFiltrados { get; } = new();

    public IReadOnlyList<PaisOption> Paises => PaisesDisponiveis.Todos;

    [ObservableProperty] private string _textoBusca = string.Empty;
    [ObservableProperty] private decimal _desconto;
    [ObservableProperty] private FormaPagamento _formaPagamentoSelecionada = FormaPagamento.Dinheiro;
    [ObservableProperty] private decimal _valorRecebido;
    [ObservableProperty] private string? _mensagemErro;
    [ObservableProperty] private bool _processando;

    // ── Cliente ──
    [ObservableProperty] private string _buscaCliente = string.Empty;
    [ObservableProperty] private Cliente? _clienteSelecionado;
    [ObservableProperty] private bool _mostrandoNovoCliente;
    [ObservableProperty] private string _novoClienteNome = string.Empty;
    [ObservableProperty] private string _novoClienteTelefone = string.Empty;
    [ObservableProperty] private string _novoClienteCodigoPais = "+258";
    [ObservableProperty] private PaisOption? _novoClientePaisSelecionado;
    [ObservableProperty] private string? _mensagemCliente;

    public List<FormaPagamento> FormasPagamento { get; } = Enum.GetValues<FormaPagamento>().ToList();

    public bool Confirmado { get; private set; }
    public event Action? SolicitarFechar;

    public decimal Subtotal => Carrinho.Sum(i => i.Subtotal);
    public decimal Total => Math.Max(0, Subtotal - Desconto);
    public decimal Troco => FormaPagamentoSelecionada == FormaPagamento.Dinheiro && ValorRecebido > Total
        ? ValorRecebido - Total
        : 0;
    public bool ExigeValorRecebido => FormaPagamentoSelecionada == FormaPagamento.Dinheiro;
    public bool TemResultadosBusca => ResultadosBusca.Count > 0;
    public bool TemItensCarrinho => Carrinho.Count > 0;
    public bool SemResultados => !string.IsNullOrWhiteSpace(TextoBusca) && !TemResultadosBusca;
    public bool TemClienteSelecionado => ClienteSelecionado != null;
    public bool TemClientesFiltrados => ClientesFiltrados.Count > 0;
    public bool MostrarBuscaCliente => !TemClienteSelecionado && !MostrandoNovoCliente;

    private bool PodeConfirmar => Carrinho.Count > 0 &&
                                (FormaPagamentoSelecionada != FormaPagamento.Dinheiro || ValorRecebido >= Total);

    public VendaDialogViewModel(IUnitOfWork uow, ICurrentUserService currentUserService,
        IDbContextFactory<VestProDbContext> dbContextFactory, ClienteChangeNotifier clienteChangeNotifier)
    {
        _uow = uow;
        _currentUserService = currentUserService;
        _dbContextFactory = dbContextFactory;
        _clienteChangeNotifier = clienteChangeNotifier;

        ResultadosBusca.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(TemResultadosBusca));
            OnPropertyChanged(nameof(SemResultados));
        };

        ClientesFiltrados.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(TemClientesFiltrados));
        };

        Carrinho.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(TemItensCarrinho));
            AtualizarTotais();
        };

        NovoClientePaisSelecionado = PaisesDisponiveis.Padrao;
    }

    public async Task InicializarAsync()
    {
        var produtos = await _uow.Produtos.GetAllComVariacoesAsync();
        _produtosCache = produtos.Where(p => p.Ativo).ToList();
        AtualizarResultadosBusca();

        await using var db = await _dbContextFactory.CreateDbContextAsync();
        _clientesCache = await db.Clientes
            .AsNoTracking()
            .OrderBy(c => c.NomeCompleto)
            .ToListAsync();
        AtualizarClientesFiltrados();
    }

    partial void OnTextoBuscaChanged(string value) => AtualizarResultadosBusca();

    private void AtualizarResultadosBusca()
    {
        ResultadosBusca.Clear();

        if (_produtosCache.Count == 0)
        {
            OnPropertyChanged(nameof(SemResultados));
            return;
        }

        var termo = TextoBusca?.Trim() ?? string.Empty;
        var encontrados = _produtosCache
            .Where(p => string.IsNullOrWhiteSpace(termo) ||
                        p.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                        p.CodigoAuto.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                        p.Variacoes.Any(v => v.CodigoBarras != null && v.CodigoBarras.Contains(termo, StringComparison.OrdinalIgnoreCase)))
            .SelectMany(p => p.Variacoes.Where(v => v.Quantidade > 0)
                .Select(v => new ResultadoBusca(p, v)))
            .Take(50);

        foreach (var r in encontrados) ResultadosBusca.Add(r);

        OnPropertyChanged(nameof(TemResultadosBusca));
        OnPropertyChanged(nameof(SemResultados));
    }

    // ── Cliente: busca ──
    partial void OnBuscaClienteChanged(string value) => AtualizarClientesFiltrados();

    private void AtualizarClientesFiltrados()
    {
        ClientesFiltrados.Clear();

        var termo = BuscaCliente?.Trim() ?? string.Empty;
        var encontrados = string.IsNullOrWhiteSpace(termo)
            ? _clientesCache.Take(20)
            : _clientesCache.Where(c =>
                    c.NomeCompleto.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    c.Telefone.Contains(termo, StringComparison.OrdinalIgnoreCase))
                .Take(20);

        foreach (var c in encontrados) ClientesFiltrados.Add(c);
    }

    partial void OnClienteSelecionadoChanged(Cliente? value)
    {
        OnPropertyChanged(nameof(TemClienteSelecionado));
        OnPropertyChanged(nameof(MostrarBuscaCliente));
    }

    partial void OnMostrandoNovoClienteChanged(bool value) => OnPropertyChanged(nameof(MostrarBuscaCliente));

    [RelayCommand]
    private void SelecionarCliente(Cliente cliente)
    {
        ClienteSelecionado = cliente;
        BuscaCliente = string.Empty;
        MostrandoNovoCliente = false;
    }

    [RelayCommand]
    private void RemoverClienteSelecionado()
    {
        ClienteSelecionado = null;
    }

    [RelayCommand]
    private void AbrirNovoCliente()
    {
        MensagemCliente = null;
        MostrandoNovoCliente = true;
    }

    [RelayCommand]
    private void FecharNovoCliente()
    {
        MostrandoNovoCliente = false;
        MensagemCliente = null;
    }

    [RelayCommand]
    private async Task RegistarNovoClienteAsync()
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();

        var codigoPais = NovoClientePaisSelecionado?.Code ?? NovoClienteCodigoPais;
        var telefoneNormalizado = ClienteRegistrationValidator.NormalizePhone(NovoClienteTelefone);

        var jaExiste = await db.Clientes
            .AsNoTracking()
            .AnyAsync(c => c.CodigoPais == codigoPais && c.Telefone == telefoneNormalizado);

        var erroValidacao = ClienteRegistrationValidator.Validate(NovoClienteNome, codigoPais, NovoClienteTelefone, jaExiste);
        if (erroValidacao is not null)
        {
            MensagemCliente = erroValidacao;
            return;
        }

        var cliente = new Cliente
        {
            NomeCompleto = NovoClienteNome.Trim(),
            CodigoPais = codigoPais,
            Telefone = telefoneNormalizado,
            VendedorId = _currentUserService.UsuarioAtual?.Id,
            Observacoes = "Registado durante uma venda"
        };

        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();

        _clienteChangeNotifier.NotifyClientesAtualizados();
        _clientesCache.Insert(0, cliente);
        ClienteSelecionado = cliente;
        MostrandoNovoCliente = false;
        MensagemCliente = null;

        NovoClienteNome = string.Empty;
        NovoClienteTelefone = string.Empty;
        NovoClienteCodigoPais = "+258";
        NovoClientePaisSelecionado = PaisesDisponiveis.Padrao;
    }

    [RelayCommand]
    private void AdicionarAoCarrinho(ResultadoBusca resultado)
    {
        MensagemErro = null;
        var existente = Carrinho.FirstOrDefault(i => i.Variacao.Id == resultado.Variacao.Id);

        if (existente != null)
        {
            if (existente.Quantidade + 1 > resultado.Variacao.Quantidade)
            {
                MensagemErro = "Quantidade indisponível em stock.";
                return;
            }
            existente.Quantidade++;
        }
        else
        {
            Carrinho.Add(new ItemCarrinho(resultado.Produto, resultado.Variacao, 1));
        }

        AtualizarTotais();
    }

    [RelayCommand]
    private void AumentarQuantidade(ItemCarrinho item)
    {
        if (item.Quantidade + 1 > item.Variacao.Quantidade)
        {
            MensagemErro = "Quantidade indisponível em stock.";
            return;
        }
        item.Quantidade++;
        AtualizarTotais();
    }

    [RelayCommand]
    private void DiminuirQuantidade(ItemCarrinho item)
    {
        if (item.Quantidade <= 1) Carrinho.Remove(item);
        else item.Quantidade--;
        AtualizarTotais();
    }

    [RelayCommand]
    private void RemoverItem(ItemCarrinho item)
    {
        Carrinho.Remove(item);
        AtualizarTotais();
    }

    partial void OnDescontoChanged(decimal value) => AtualizarTotais();
    partial void OnValorRecebidoChanged(decimal value) => AtualizarTotais();
    partial void OnFormaPagamentoSelecionadaChanged(FormaPagamento value)
    {
        OnPropertyChanged(nameof(ExigeValorRecebido));
        AtualizarTotais();
    }

    private void AtualizarTotais()
    {
        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(Troco));
        ConfirmarCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(PodeConfirmar))]
    private async Task ConfirmarAsync()
    {
        MensagemErro = null;

        if (Carrinho.Count == 0)
        {
            MensagemErro = "Adicione pelo menos um produto à venda.";
            return;
        }

        if (FormaPagamentoSelecionada == FormaPagamento.Dinheiro && ValorRecebido < Total)
        {
            MensagemErro = "O valor recebido é inferior ao total da venda.";
            return;
        }

        // Revalida stock no momento da confirmação — pode ter mudado
        // desde que a busca foi feita (ex: outra venda em paralelo).
        foreach (var item in Carrinho)
        {
            if (item.Quantidade > item.Variacao.Quantidade)
            {
                MensagemErro = $"Stock insuficiente para {item.Produto.Nome} ({item.Descricao}).";
                return;
            }
        }

        var usuario = _currentUserService.UsuarioAtual;
        if (usuario == null)
        {
            MensagemErro = "Não foi possível identificar o utilizador actual.";
            return;
        }

        Processando = true;
        try
        {
            var venda = new Venda
            {
                UsuarioId = usuario.Id,
                ClienteId = ClienteSelecionado?.Id,
                DataHora = DateTime.Now,
                Subtotal = Subtotal,
                Desconto = Desconto,
                Total = Total,
                ValorRecebido = FormaPagamentoSelecionada == FormaPagamento.Dinheiro ? ValorRecebido : Total,
                Troco = Troco,
                FormaPagamento = FormaPagamentoSelecionada,
                Status = StatusVenda.Concluida,
                Itens = Carrinho.Select(i => new ItemVenda
                {
                    ProdutoVariacaoId = i.Variacao.Id,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                }).ToList()
            };

            foreach (var item in Carrinho)
                item.Variacao.Quantidade -= item.Quantidade;

            await _uow.Vendas.AddAsync(venda);
            await _uow.SaveChangesAsync();

            _clienteChangeNotifier.NotifyClientesAtualizados();
            Confirmado = true;
            SolicitarFechar?.Invoke();
        }
        catch (Exception ex)
        {
            MensagemErro = $"Falha ao gravar a venda: {ex.Message}";
        }
        finally
        {
            Processando = false;
        }
    }

    [RelayCommand]
    private void Cancelar()
    {
        Confirmado = false;
        SolicitarFechar?.Invoke();
    }
}