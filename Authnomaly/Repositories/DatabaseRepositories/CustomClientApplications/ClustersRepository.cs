using System.Collections.Immutable;
using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class ClustersRepository : IClustersRepo
{
    private readonly AuthnomalyDatabaseContext _context;
    public ClustersRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }
    public async Task<CustomClusterConfig> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public async Task<string> Add(CustomClusterConfig entity)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<CustomClusterConfig>> GetAll()
    {
        var res = await _context.ClusterConfigs.AsAsyncEnumerable().ToListAsync();
        return res.ToImmutableList();
    }
}