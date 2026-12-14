using System.Collections.Immutable;
using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class ReverseProxyRepository : IReverseProxyRepository
{
    private readonly AuthnomalyDatabaseContext _context;

    public ReverseProxyRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<RegisteredClientApplication> FindById(long id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(long id)
    {
        throw new NotImplementedException();
    }

    public Task<long> Add(RegisteredClientApplication entity)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<RouteConfig> GetRoutes()
    {
        return new List<RouteConfig>();
    }

    public IReadOnlyList<ClusterConfig> GetClusters()
    {
        return new List<ClusterConfig>();
    }
}