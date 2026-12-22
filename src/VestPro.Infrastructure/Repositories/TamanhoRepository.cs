using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;

namespace VestPro.Infrastructure.Repositories;

public class TamanhoRepository : RepositoryBase<Tamanho>, ITamanhoRepository
{
    public TamanhoRepository(VestProDbContext context) : base(context) { }
}