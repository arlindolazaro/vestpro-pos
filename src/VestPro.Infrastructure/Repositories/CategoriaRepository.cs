using VestPro.Domain.Entities;
using VestPro.Domain.Interfaces;
using VestPro.Infrastructure.Data;

namespace VestPro.Infrastructure.Repositories;

public class CategoriaRepository : RepositoryBase<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(VestProDbContext context) : base(context) { }
}