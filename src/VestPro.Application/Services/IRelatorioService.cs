using VestPro.Domain.Entities;

namespace VestPro.Application.Services;

public class RelatorioVendas
{
    public int TotalVendas { get; set; }
    public decimal TotalReceita { get; set; }
    public decimal TotalDesconto { get; set; }
    public decimal TicketMedio { get; set; }
    public List<ItemRankingProduto> MaisVendidos { get; set; } = new();
    public List<VendaPorDia> VendasPorDia { get; set; } = new();
    public List<VendaPorCategoria> VendasPorCategoria { get; set; } = new();
    public List<VendaPorFormaPagamento> VendasPorFormaPagamento { get; set; } = new();
}

public class ItemRankingProduto
{
    public string NomeProduto { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string? FotoPath { get; set; }
    public int QuantidadeVendida { get; set; }
    public decimal TotalReceita { get; set; }
}

public class VendaPorDia
{
    public DateTime Data { get; set; }
    public int TotalVendas { get; set; }
    public decimal TotalReceita { get; set; }
}

public class VendaPorCategoria
{
    public string Categoria { get; set; } = string.Empty;
    public int TotalVendas { get; set; }
    public decimal TotalReceita { get; set; }
    public decimal Percentagem { get; set; }
}

public class VendaPorFormaPagamento
{
    public string FormaPagamento { get; set; } = string.Empty;
    public int Total { get; set; }
    public decimal Percentagem { get; set; }
}

public interface IRelatorioService
{
    Task<RelatorioVendas> GerarRelatorioVendasAsync(DateTime inicio, DateTime fim);
    Task<IEnumerable<Venda>> ListarVendasAsync(DateTime inicio, DateTime fim);
}