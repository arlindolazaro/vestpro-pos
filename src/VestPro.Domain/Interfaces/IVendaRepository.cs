using VestPro.Domain.Entities;

namespace VestPro.Domain.Interfaces;

public interface IVendaRepository : IRepository<Venda>
{
    Task<IEnumerable<Venda>> GetPorPeriodoAsync(DateTime inicio, DateTime fim);
    Task<IEnumerable<Venda>> GetPorUsuarioAsync(int usuarioId);
}