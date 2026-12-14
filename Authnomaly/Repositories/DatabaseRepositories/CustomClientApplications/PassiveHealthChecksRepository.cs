using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class PassiveHealthChecksRepository : IUserPassiveHealthChecksRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public PassiveHealthChecksRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<ClusterCustomPassiveHealthCheck> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(ClusterCustomPassiveHealthCheck entity)
    {
        throw new NotImplementedException();
    }
}