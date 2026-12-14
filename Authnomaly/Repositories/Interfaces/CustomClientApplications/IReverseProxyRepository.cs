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
public interface IUserActiveHealthChecksRepository : IRepo<ClusterCustomActiveHealthCheck, string>
{
       
}
public interface IUserPassiveHealthChecksRepository : IRepo<ClusterCustomPassiveHealthCheck, string>
{
    
}