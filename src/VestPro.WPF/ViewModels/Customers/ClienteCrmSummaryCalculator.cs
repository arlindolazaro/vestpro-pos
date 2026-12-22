using VestPro.Domain.Entities;

namespace VestPro.WPF.ViewModels.Customers;

public static class ClienteCrmSummaryCalculator
{
    public static List<ClienteCrmSummary> Build(IEnumerable<Venda> vendas)
    {
        return vendas
            .Where(v => v.Usuario is not null)
            .GroupBy(v => v.UsuarioId)
            .Select(group =>
            {
                var cliente = group.First().Usuario!;
                var primeiraCompra = group.OrderBy(v => v.DataHora).First();
                var ultimaCompra = group.OrderByDescending(v => v.DataHora).First();
                var quantidadeItens = group.Sum(v => v.Itens.Sum(i => i.Quantidade));

                return new ClienteCrmSummary
                {
                    Id = cliente.Id,
                    Nome = cliente.Nome,
                    Compras = group.Count(),
                    TotalGasto = group.Sum(v => v.Total),
                    QuantidadeItens = quantidadeItens,
                    PrimeiraCompra = primeiraCompra.DataHora,
                    UltimaCompra = ultimaCompra.DataHora,
                    EhRecorrente = group.Count() > 1
                };
            })
            .OrderByDescending(x => x.TotalGasto)
            .ThenByDescending(x => x.Compras)
            .ToList();
    }
}

public class ClienteCrmSummary
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string CodigoPais { get; set; } = "+258";
    public string VendedorNome { get; set; } = string.Empty;
    public int Compras { get; set; }
    public decimal TotalGasto { get; set; }
    public int QuantidadeItens { get; set; }
    public DateTime PrimeiraCompra { get; set; }
    public DateTime UltimaCompra { get; set; }
    public bool EhRecorrente { get; set; }
}
