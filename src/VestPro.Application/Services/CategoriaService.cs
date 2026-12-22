using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;

namespace VestPro.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Categoria>> ListarAsync()
    {
        var categorias = (await _unitOfWork.Categorias.GetAllAsync()).ToList();
        var produtos = await _unitOfWork.Produtos.GetAllComVariacoesAsync();

        foreach (var categoria in categorias)
        {
            categoria.Produtos = produtos
                .Where(p => p.CategoriaId == categoria.Id)
                .ToList();
        }

        return categorias;
    }

    public async Task<Categoria> CriarAsync(string nome, string? descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome da categoria é obrigatório.");

        var categoria = new Categoria { Nome = nome.Trim(), Descricao = descricao };
        await _unitOfWork.Categorias.AddAsync(categoria);
        await _unitOfWork.SaveChangesAsync();
        return categoria;
    }

    public async Task AtualizarAsync(int id, string nome, string? descricao)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Categoria não encontrada.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("O nome da categoria é obrigatório.");

        categoria.Nome = nome.Trim();
        categoria.Descricao = descricao;

        _unitOfWork.Categorias.Update(categoria);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Categoria não encontrada.");

        var produtos = await _unitOfWork.Produtos.GetAllComVariacoesAsync();
        if (produtos.Any(p => p.CategoriaId == id))
            throw new InvalidOperationException("Não é possível excluir uma categoria com produtos associados.");

        _unitOfWork.Categorias.Remove(categoria);
        await _unitOfWork.SaveChangesAsync();
    }
}