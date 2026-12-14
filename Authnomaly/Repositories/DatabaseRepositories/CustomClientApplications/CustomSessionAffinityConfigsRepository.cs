using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomSessionAffinityConfigsRepository : IUserCustomSessionAffinityConfigsRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomSessionAffinityConfigsRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<ClusterCustomSessionAffinity> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(ClusterCustomSessionAffinity entity)
    {
        throw new NotImplementedException();
    }
}