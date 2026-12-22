namespace VestPro.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProdutoRepository Produtos { get; }
    IUsuarioRepository Usuarios { get; }
    IVendaRepository Vendas { get; }
    ICategoriaRepository Categorias { get; }
    IMarcaRepository Marcas { get; }
    ICorRepository Cores { get; }
    ITamanhoRepository Tamanhos { get; }

    Task<int> SaveChangesAsync();
}