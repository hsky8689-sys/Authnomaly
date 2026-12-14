using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.Interfaces;

public interface IReverseProxyRepository : IRepo<RegisteredClientApplication,long>
{
    IReadOnlyList<RouteConfig> GetRoutes();
    IReadOnlyList<ClusterConfig> GetClusters();
}

public interface IRegisteredClientApplicationsRepository : IRepo<RegisteredClientApplication, long>
{
    Task<IList<RegisteredClientApplication>> GetAllClientApplications(long userId); 
}