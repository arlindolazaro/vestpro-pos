using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using VestPro.Infrastructure.Data;
using VestPro.WPF.Services;

namespace VestPro.WPF.ViewModels.Customers;

/// <summary>
/// Ecrã de consulta do CRM: lista clientes, valores gastos e histórico
/// de compras. O registo de novos clientes acontece apenas durante uma
/// venda (ver VendaDialogViewModel) — não existe aqui um formulário
/// de cadastro avulso, de propósito.
/// </summary>
public partial class ClientesViewModel : ObservableObject, IInicializavelAsync, IDisposable
{
    private readonly IDbContextFactory<VestProDbContext> _dbContextFactory;
    private readonly ClienteChangeNotifier _clienteChangeNotifier;
    private List<ClienteCrmSummary> _clientesBase = new();

    [ObservableProperty]
    private ObservableCollection<ClienteCrmSummary> _clientesVisiveis = new();

    [ObservableProperty]
    private ObservableCollection<HistoricoCompraItem> _historicoCompras = new();

    [ObservableProperty]
    private ClienteCrmSummary? _clienteSelecionado;

    [ObservableProperty]
    private string _textoBusca = string.Empty;

    [ObservableProperty]
    private int _totalClientes;

    [ObservableProperty]
    private int _clientesRecorrentes;

    [ObservableProperty]
    private decimal _valorTotal;

    [ObservableProperty]
    private string _mensagemStatus = "A carregar clientes...";

    public bool TemClientes => ClientesVisiveis.Count > 0;
    public bool TemClienteSelecionado => ClienteSelecionado != null;

    public ClientesViewModel(IDbContextFactory<VestProDbContext> dbContextFactory, ClienteChangeNotifier clienteChangeNotifier)
    {
        _dbContextFactory = dbContextFactory;
        _clienteChangeNotifier = clienteChangeNotifier;
        _clienteChangeNotifier.ClientesAtualizados += OnClientesAtualizados;
    }

    public Task InicializarAsync()
    {
        CarregarDados();
        return Task.CompletedTask;
    }

    partial void OnTextoBuscaChanged(string value) => AplicarFiltro();

    partial void OnClienteSelecionadoChanged(ClienteCrmSummary? value)
    {
        OnPropertyChanged(nameof(TemClienteSelecionado));
        CarregarHistorico(value);
    }

    private void OnClientesAtualizados()
    {
        CarregarDados();
    }

    private void CarregarDados()
    {
        using var db = _dbContextFactory.CreateDbContext();

        var clientesDb = db.Clientes
            .AsNoTracking()
            .Include(c => c.Vendedor)
            .OrderByDescending(c => c.DataCadastro)
            .ToList();

        var vendas = db.Vendas
            .AsNoTracking()
            .Where(v => v.ClienteId.HasValue)
            .Include(v => v.Itens)
                .ThenInclude(i => i.ProdutoVariacao!)
                    .ThenInclude(pv => pv.Produto)
            .OrderByDescending(v => v.DataHora)
            .ToList();

        var clientes = clientesDb.Select(cliente =>
        {
            var vendasCliente = vendas.Where(v => v.ClienteId == cliente.Id).ToList();
            return new ClienteCrmSummary
            {
                Id = cliente.Id,
                Nome = cliente.NomeCompleto,
                Telefone = cliente.TelefoneCompleto,
                CodigoPais = cliente.CodigoPais,
                VendedorNome = cliente.Vendedor?.Nome ?? "Sistema",
                Compras = vendasCliente.Count,
                TotalGasto = vendasCliente.Sum(v => v.Total),
                QuantidadeItens = vendasCliente.Sum(v => v.Itens?.Sum(i => i.Quantidade) ?? 0),
                PrimeiraCompra = vendasCliente.OrderBy(v => v.DataHora).FirstOrDefault()?.DataHora ?? cliente.DataCadastro,
                UltimaCompra = vendasCliente.OrderByDescending(v => v.DataHora).FirstOrDefault()?.DataHora ?? cliente.DataCadastro,
                EhRecorrente = vendasCliente.Count > 1
            };
        }).OrderByDescending(c => c.TotalGasto).ThenByDescending(c => c.Compras).ToList();

        _clientesBase = clientes;
        ClientesVisiveis = new ObservableCollection<ClienteCrmSummary>(clientes);

        TotalClientes = clientes.Count;
        ClientesRecorrentes = clientes.Count(c => c.EhRecorrente);
        ValorTotal = clientes.Sum(c => c.TotalGasto);
        MensagemStatus = clientes.Count == 0
            ? "Ainda não existem clientes registados. O primeiro cliente é registado ao concluir uma venda."
            : $"{clientes.Count} clientes registados.";

        ClienteSelecionado = clientes.FirstOrDefault();
        if (clientes.Count == 0) HistoricoCompras.Clear();

        AplicarFiltro();
        OnPropertyChanged(nameof(TemClientes));
    }

    private void AplicarFiltro()
    {
        var filtro = TextoBusca?.Trim() ?? string.Empty;

        var clientesFiltrados = string.IsNullOrWhiteSpace(filtro)
            ? _clientesBase.ToList()
            : _clientesBase.Where(c =>
                    c.Nome.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    c.Telefone.Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .ToList();

        ClientesVisiveis = new ObservableCollection<ClienteCrmSummary>(clientesFiltrados);
        OnPropertyChanged(nameof(TemClientes));

        if (ClienteSelecionado is not null && !ClientesVisiveis.Contains(ClienteSelecionado))
        {
            ClienteSelecionado = ClientesVisiveis.FirstOrDefault();
        }
    }

    private void CarregarHistorico(ClienteCrmSummary? cliente)
    {
        HistoricoCompras.Clear();
        if (cliente is null) return;

        using var db = _dbContextFactory.CreateDbContext();

        var vendas = db.Vendas
            .AsNoTracking()
            .Where(v => v.ClienteId == cliente.Id)
            .Include(v => v.Itens)
                .ThenInclude(i => i.ProdutoVariacao!)
                    .ThenInclude(pv => pv.Produto)
            .OrderByDescending(v => v.DataHora)
            .ToList();

        foreach (var venda in vendas)
        {
            var produtos = venda.Itens?
                .Select(i => i.ProdutoVariacao?.Produto?.Nome)
                .Where(nome => !string.IsNullOrWhiteSpace(nome))
                .Select(nome => nome!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(3)
                .ToList() ?? new List<string>();

            HistoricoCompras.Add(new HistoricoCompraItem
            {
                IdVenda = venda.Id,
                Data = venda.DataHora,
                Total = venda.Total,
                Produtos = string.Join(", ", produtos),
                Status = venda.Status.ToString()
            });
        }
    }

    public void Dispose()
    {
        _clienteChangeNotifier.ClientesAtualizados -= OnClientesAtualizados;
    }
}

public class HistoricoCompraItem
{
    public int IdVenda { get; set; }
    public DateTime Data { get; set; }
    public decimal Total { get; set; }
    public string Produtos { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}