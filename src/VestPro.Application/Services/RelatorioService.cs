using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.Application.Services;

public class RelatorioService : IRelatorioService
{
    private readonly IUnitOfWork _unitOfWork;

    public RelatorioService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<Venda>> ListarVendasAsync(DateTime inicio, DateTime fim)
    {
        return await _unitOfWork.Vendas.GetPorPeriodoAsync(inicio, fim.AddDays(1).AddSeconds(-1));
    }

    public async Task<RelatorioVendas> GerarRelatorioVendasAsync(DateTime inicio, DateTime fim)
    {
        var vendas = (await _unitOfWork.Vendas.GetPorPeriodoAsync(
            inicio, fim.AddDays(1).AddSeconds(-1))).ToList();

        var concluidas = vendas.Where(v => v.Status == StatusVenda.Concluida).ToList();

        var totalReceita = concluidas.Sum(v => v.Total);
        var totalDesconto = concluidas.Sum(v => v.Desconto);

        var maisVendidos = concluidas
            .SelectMany(v => v.Itens)
            .GroupBy(i => i.ProdutoVariacao?.Produto?.Nome ?? "Desconhecido")
            .Select(g => new ItemRankingProduto
            {
                NomeProduto = g.Key,
                Categoria = g.First().ProdutoVariacao?.Produto?.Categoria?.Nome ?? "—",
                FotoPath = g.First().ProdutoVariacao?.Produto?.FotoPath,
                QuantidadeVendida = g.Sum(i => i.Quantidade),
                TotalReceita = g.Sum(i => i.Subtotal)
            })
            .OrderByDescending(x => x.QuantidadeVendida)
            .Take(10)
            .ToList();

        var vendasPorDia = concluidas
            .GroupBy(v => v.DataHora.Date)
            .Select(g => new VendaPorDia
            {
                Data = g.Key,
                TotalVendas = g.Count(),
                TotalReceita = g.Sum(v => v.Total)
            })
            .OrderBy(v => v.Data)
            .ToList();

        var vendasPorCategoria = concluidas
            .SelectMany(v => v.Itens)
            .GroupBy(i => i.ProdutoVariacao?.Produto?.Categoria?.Nome ?? "Sem categoria")
            .Select(g => new VendaPorCategoria
            {
                Categoria = g.Key,
                TotalVendas = g.Select(i => i.VendaId).Distinct().Count(),
                TotalReceita = g.Sum(i => i.Subtotal)
            })
            .OrderByDescending(c => c.TotalReceita)
            .ToList();

        var totalGeralCat = vendasPorCategoria.Sum(c => c.TotalReceita);
        foreach (var cat in vendasPorCategoria)
            cat.Percentagem = totalGeralCat > 0 ? Math.Round(cat.TotalReceita / totalGeralCat * 100, 1) : 0;

        var vendasPorPagamento = concluidas
            .GroupBy(v => v.FormaPagamento.ToString())
            .Select(g => new VendaPorFormaPagamento
            {
                FormaPagamento = g.Key,
                Total = g.Count()
            })
            .ToList();

        var totalPag = vendasPorPagamento.Sum(p => p.Total);
        foreach (var pag in vendasPorPagamento)
            pag.Percentagem = totalPag > 0 ? Math.Round((decimal)pag.Total / totalPag * 100m, 1) : 0;

        return new RelatorioVendas
        {
            TotalVendas = concluidas.Count,
            TotalReceita = totalReceita,
            TotalDesconto = totalDesconto,
            TicketMedio = concluidas.Any() ? Math.Round(totalReceita / concluidas.Count, 2) : 0,
            MaisVendidos = maisVendidos,
            VendasPorDia = vendasPorDia,
            VendasPorCategoria = vendasPorCategoria,
            VendasPorFormaPagamento = vendasPorPagamento
        };
    }
}