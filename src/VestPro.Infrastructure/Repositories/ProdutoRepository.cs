using Microsoft.EntityFrameworkCore;
using VestPro.Domain.Entities;
using VestPro.Domain.Enums;
using VestPro.Domain.Filtros;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;

namespace VestPro.Infrastructure.Repositories;

public class ProdutoRepository : RepositoryBase<Produto>, IProdutoRepository
{
    public ProdutoRepository(VestProDbContext context) : base(context) { }

    public async Task<(IEnumerable<Produto> Itens, int Total)> BuscarPaginadoAsync(ProdutoFiltro filtro)
    {
        var query = DbSet
            .Include(p => p.Categoria)
            .Include(p => p.Marca)
            .Include(p => p.Variacoes).ThenInclude(v => v.Cor)
            .Include(p => p.Variacoes).ThenInclude(v => v.Tamanho)
            .AsQueryable();

        if (filtro.ApenasAtivos)
            query = query.Where(p => p.Ativo);

        if (!string.IsNullOrWhiteSpace(filtro.Termo))
        {
            query = query.Where(p =>
                p.Nome.Contains(filtro.Termo) ||
                p.CodigoAuto.Contains(filtro.Termo) ||
                p.Variacoes.Any(v => v.CodigoBarras != null && v.CodigoBarras.Contains(filtro.Termo)));
        }

        if (filtro.CategoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == filtro.CategoriaId.Value);

        if (filtro.MarcaId.HasValue)
            query = query.Where(p => p.MarcaId == filtro.MarcaId.Value);

        if (filtro.CorId.HasValue)
            query = query.Where(p => p.Variacoes.Any(v => v.CorId == filtro.CorId.Value));

        if (filtro.TamanhoId.HasValue)
            query = query.Where(p => p.Variacoes.Any(v => v.TamanhoId == filtro.TamanhoId.Value));

        if (filtro.PrecoMin.HasValue)
            query = query.Where(p => p.PrecoVenda >= filtro.PrecoMin.Value);

        if (filtro.PrecoMax.HasValue)
            query = query.Where(p => p.PrecoVenda <= filtro.PrecoMax.Value);

        if (filtro.ApenasComEstoque)
            query = query.Where(p => p.Variacoes.Any(v => v.Quantidade > 0));

        if (filtro.ApenasEmPromocao.HasValue)
            query = query.Where(p => p.EmPromocao == filtro.ApenasEmPromocao.Value);

        if (filtro.TipoProduto.HasValue)
            query = query.Where(p => p.TipoProduto == filtro.TipoProduto.Value);

        var total = await query.CountAsync();

        var itens = await query
            .OrderBy(p => p.Nome)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina)
            .ToListAsync();

        return (itens, total);
    }

    public async Task<IEnumerable<ProdutoVariacao>> GetVariacoesComEstoqueBaixoAsync()
    {
        return await Context.Variacoes
            .Include(v => v.Produto)
            .Include(v => v.Cor)
            .Include(v => v.Tamanho)
            .Where(v => v.Produto!.Ativo && v.Quantidade <= v.EstoqueMinimo)
            .ToListAsync();
    }

    public async Task<string> GerarProximoCodigoAsync()
    {
        var ultimoId = await DbSet
            .OrderByDescending(p => p.Id)
            .Select(p => p.Id)
            .FirstOrDefaultAsync();

        return $"PRD{(ultimoId + 1):D5}";
    }

    public async Task<IEnumerable<Produto>> GetAllComVariacoesAsync()
    {
        return await DbSet
            .Include(p => p.Categoria)
            .Include(p => p.Marca)
            .Include(p => p.Variacoes).ThenInclude(v => v.Cor)
            .Include(p => p.Variacoes).ThenInclude(v => v.Tamanho)
            .OrderBy(p => p.Nome)
            .ToListAsync();
    }

    public async Task<bool> ProdutoFoiVendidoAsync(int produtoId)
    {
        return await Context.ItensVenda.AnyAsync(i => i.ProdutoVariacao!.ProdutoId == produtoId);
    }

    public async Task<Produto?> GetByIdComVariacoesAsync(int id)
    {
        return await DbSet
            .Include(p => p.Variacoes)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}