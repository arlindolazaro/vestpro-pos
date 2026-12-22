using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;

namespace VestPro.Infrastructure.Repositories;

public class MarcaRepository : RepositoryBase<Marca>, IMarcaRepository
{
    public MarcaRepository(VestProDbContext context) : base(context) { }
}