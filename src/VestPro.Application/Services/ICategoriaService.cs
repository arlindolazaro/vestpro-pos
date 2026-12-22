using VestPro.Domain.Entities;

namespace VestPro.Application.Services;

public interface ICategoriaService
{
    Task<IEnumerable<Categoria>> ListarAsync();
    Task<Categoria> CriarAsync(string nome, string? descricao);
    Task AtualizarAsync(int id, string nome, string? descricao);
    Task ExcluirAsync(int id);
}