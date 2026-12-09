using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.Interfaces;

public interface IReverseProxyRepository
{
    IReadOnlyList<RouteConfig> GetRoutes();
    IReadOnlyList<ClusterConfig> GetClusters();
}