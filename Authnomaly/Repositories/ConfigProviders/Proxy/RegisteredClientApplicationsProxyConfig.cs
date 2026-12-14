using System.Collections.Immutable;
using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;
using Authnomaly.Utils;
using Microsoft.Extensions.Primitives;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.ConfigProviders.Proxy;

public class RegisteredClientApplicationsProxyConfig : IProxyConfig
{
    private CancellationTokenSource _cts = new CancellationTokenSource();
    private readonly IServiceScopeFactory _scopeFactory;
    public RegisteredClientApplicationsProxyConfig(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        Routes = ImmutableList<RouteConfig>.Empty;
        Clusters = ImmutableList<ClusterConfig>.Empty;
        ChangeToken = new CancellationChangeToken(_cts.Token); 
    }
    public IReadOnlyList<RouteConfig> Routes { get; private set; }
    public IReadOnlyList<ClusterConfig> Clusters { get; private set; }
    public IChangeToken ChangeToken { get; private set; }

    public void SignalChange()
    {
        var previousCts = Interlocked.Exchange(ref _cts, new CancellationTokenSource());
        ChangeToken = new CancellationChangeToken(_cts.Token);
        previousCts.Cancel();
    }
    
    public IReadOnlyList<RouteConfig> GetRoutes()
    {
        using var scope = _scopeFactory.CreateScope();
        var routesRepo = scope.ServiceProvider.GetRequiredService<IRoutesRepo>();
        Task<IReadOnlyList<CustomRouteConfig>> routes = routesRepo.GetAll();
        while(!routes.IsCompleted){}
        Routes = routes.Result.Select(r=>CustomRouteConfigMapper.ToRouteConfig(r)).ToImmutableList();
        return Routes;
    }

    public IReadOnlyList<ClusterConfig> GetClusters()
    {
        using var scope = _scopeFactory.CreateScope();
        var clustersRepo = scope.ServiceProvider.GetRequiredService<IClustersRepo>();
        Task<IReadOnlyList<CustomClusterConfig>> clusters = clustersRepo.GetAll();
        while (!clusters.IsCompleted){}
        Clusters = clusters.Result.Select(r=>CustomClusterConfigMapper.ToClusterConfig(r)).ToImmutableList();
        return Clusters;
    }
}