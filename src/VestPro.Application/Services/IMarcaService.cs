using VestPro.Domain.Entities;

namespace VestPro.Application.Services;

public interface IMarcaService
{
    Task<IEnumerable<Marca>> ListarAsync();
    Task<Marca> CriarAsync(string nome);
    Task AtualizarAsync(int id, string nome);
    Task ExcluirAsync(int id);
}