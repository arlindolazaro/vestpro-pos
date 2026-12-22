using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;

namespace VestPro.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly VestProDbContext _context;

    public IProdutoRepository Produtos { get; }
    public IUsuarioRepository Usuarios { get; }
    public IVendaRepository Vendas { get; }
    public ICategoriaRepository Categorias { get; }
    public IMarcaRepository Marcas { get; }
    public ICorRepository Cores { get; }
    public ITamanhoRepository Tamanhos { get; }

    public UnitOfWork(VestProDbContext context)
    {
        _context = context;
        Produtos = new ProdutoRepository(context);
        Usuarios = new UsuarioRepository(context);
        Vendas = new VendaRepository(context);
        Categorias = new CategoriaRepository(context);
        Marcas = new MarcaRepository(context);
        Cores = new CorRepository(context);
        Tamanhos = new TamanhoRepository(context);
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}