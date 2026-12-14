using Authnomaly.Domain;
using Microsoft.Extensions.Primitives;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.ConfigProviders.Proxy;

public class RegisteredClientApplicationsProxyConfig : IProxyConfig
{
    private CancellationTokenSource _cts = new CancellationTokenSource();
    private AuthnomalyDatabaseContext _context;
    public RegisteredClientApplicationsProxyConfig(IReadOnlyList<RouteConfig> routes, 
        IReadOnlyList<ClusterConfig> clusters)
    {
        Routes = routes;
        Clusters = clusters;
        ChangeToken = new CancellationChangeToken(_cts.Token);
    }
    public IReadOnlyList<RouteConfig> Routes { get; }
    public IReadOnlyList<ClusterConfig> Clusters { get; }
    public IChangeToken ChangeToken { get; private set; }

    public void SignalChange()
    {
        var previousCts = Interlocked.Exchange(ref _cts, new CancellationTokenSource());
        ChangeToken = new CancellationChangeToken(_cts.Token);
        previousCts.Cancel();
    }

    private RegisteredClientApplication BadResponse()
    {
        User mockUser = new User(0,"","");
        CustomRouteConfig mockConfig = new CustomRouteConfig("not found");
        return new RegisteredClientApplication(0, mockConfig, mockUser);
    }
    
    public IReadOnlyList<RouteConfig> GetRoutes()
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<ClusterConfig> GetClusters()
    {
        throw new NotImplementedException();
    }
}