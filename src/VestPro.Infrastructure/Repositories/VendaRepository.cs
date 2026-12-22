using Microsoft.EntityFrameworkCore;
using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;

namespace VestPro.Infrastructure.Repositories;

public class VendaRepository : RepositoryBase<Venda>, IVendaRepository
{
    public VendaRepository(VestProDbContext context) : base(context) { }

    public async Task<IEnumerable<Venda>> GetPorPeriodoAsync(DateTime inicio, DateTime fim)
    {
        return await DbSet
            .Include(v => v.Usuario)
            .Include(v => v.Itens)
                .ThenInclude(i => i.ProdutoVariacao)
                    .ThenInclude(pv => pv!.Produto)
                        .ThenInclude(p => p!.Categoria)
            .Include(v => v.Itens)
                .ThenInclude(i => i.ProdutoVariacao)
                    .ThenInclude(pv => pv!.Produto)
                        .ThenInclude(p => p!.Marca)
            .Where(v => v.DataHora >= inicio && v.DataHora <= fim)
            .OrderByDescending(v => v.DataHora)
            .ToListAsync();
    }

    public async Task<IEnumerable<Venda>> GetPorUsuarioAsync(int usuarioId)
    {
        return await DbSet
            .Include(v => v.Itens)
                .ThenInclude(i => i.ProdutoVariacao!)
                    .ThenInclude(v => v.Produto)
            .Where(v => v.UsuarioId == usuarioId)
            .ToListAsync();
    }
}