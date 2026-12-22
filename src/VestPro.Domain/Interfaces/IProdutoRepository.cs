using VestPro.Domain.Entities;
using VestPro.Domain.Filtros;

namespace VestPro.Domain.Interfaces;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<(IEnumerable<Produto> Itens, int Total)> BuscarPaginadoAsync(ProdutoFiltro filtro);
    Task<IEnumerable<Produto>> GetAllComVariacoesAsync();
    Task<IEnumerable<ProdutoVariacao>> GetVariacoesComEstoqueBaixoAsync();
    Task<string> GerarProximoCodigoAsync();
    Task<bool> ProdutoFoiVendidoAsync(int produtoId);
    Task<Produto?> GetByIdComVariacoesAsync(int id);
}