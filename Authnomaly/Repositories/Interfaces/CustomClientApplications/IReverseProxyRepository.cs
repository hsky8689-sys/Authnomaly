using Authnomaly.Domain;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.Interfaces;

public interface IReverseProxyRepository : IRepo<RegisteredClientApplication,Guid>
{
    IReadOnlyList<RouteConfig> GetRoutes();
    IReadOnlyList<ClusterConfig> GetClusters();
}

public interface IRegisteredClientApplicationsRepository : IRepo<RegisteredClientApplication, Guid>
{
    Task<IList<RegisteredClientApplication>> GetAllClientApplications(long userId); 
}