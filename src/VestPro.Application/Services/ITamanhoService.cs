using VestPro.Domain.Entities;

namespace VestPro.Application.Services;

public interface ITamanhoService
{
    Task<IEnumerable<Tamanho>> ListarAsync();
    Task<Tamanho> CriarAsync(string nome, int ordem);
    Task AtualizarAsync(int id, string nome, int ordem);
    Task ExcluirAsync(int id);
}