using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class ActiveHealthChecksRepository : IUserActiveHealthChecksRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public ActiveHealthChecksRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<ClusterCustomActiveHealthCheck> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(ClusterCustomActiveHealthCheck entity)
    {
        throw new NotImplementedException();
    }
}