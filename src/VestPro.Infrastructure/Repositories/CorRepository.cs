using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;

namespace VestPro.Infrastructure.Repositories;

public class CorRepository : RepositoryBase<Cor>, ICorRepository
{
    public CorRepository(VestProDbContext context) : base(context) { }
}