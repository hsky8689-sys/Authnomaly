using Microsoft.Extensions.Primitives;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.Interfaces;

public interface IRegisteredClientRepo : IProxyConfig
{
    List<RouteConfig> GetRoutes();
    List<ClusterConfig> GetClusters();
    void SignalChange();
}