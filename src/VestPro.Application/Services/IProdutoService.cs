using VestPro.Domain.Entities;
using VestPro.Domain.Filtros;

namespace VestPro.Application.Services;

public interface IProdutoService
{
    Task<(IEnumerable<Produto> Itens, int Total)> ListarAsync(ProdutoFiltro filtro);
    Task<IEnumerable<Categoria>> ListarCategoriasAsync();
    Task<IEnumerable<Marca>> ListarMarcasAsync();
    Task<IEnumerable<Cor>> ListarCoresAsync();
    Task<IEnumerable<Tamanho>> ListarTamanhosAsync();
    Task<Produto> CriarAsync(ProdutoInput input);
    Task AtualizarAsync(int id, ProdutoInput input);
    Task ExcluirAsync(int id);
}