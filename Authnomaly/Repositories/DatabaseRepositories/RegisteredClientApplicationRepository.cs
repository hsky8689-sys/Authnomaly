using Authnomaly.Repositories.Interfaces;
using Microsoft.Extensions.Primitives;
using Yarp.ReverseProxy.Configuration;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class DatabaseProxyConfigProvider : IProxyConfigProvider
{
    private volatile IProxyConfig _config;
    private readonly IReverseProxyRepository _repository;

    public DatabaseProxyConfigProvider(IReverseProxyRepository repository)
    {
        _repository = repository;
        _config = LoadConfig();
    }
    public IProxyConfig GetConfig() => _config;

    private IProxyConfig LoadConfig()
    {
        var routes = _repository.GetRoutes();
        var clusters = _repository.GetClusters();
        return new RegisteredClientApplicationRepository(routes, clusters);
    }

    public void Reload()
    {
        _config = LoadConfig();
        //_config.SignalChange();
    }
}
public class RegisteredClientApplicationRepository : IProxyConfig
{
    private CancellationTokenSource _cts = new CancellationTokenSource();

    public RegisteredClientApplicationRepository(IReadOnlyList<RouteConfig> routes, IReadOnlyList<ClusterConfig> clusters)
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
}