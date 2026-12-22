using VestPro.Domain.Entities;

namespace VestPro.Application.Services;

public interface ICorService
{
    Task<IEnumerable<Cor>> ListarAsync();
    Task<Cor> CriarAsync(string nome, string? codigoHex);
    Task AtualizarAsync(int id, string nome, string? codigoHex);
    Task ExcluirAsync(int id);
}