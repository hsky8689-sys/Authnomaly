using Authnomaly.Repositories.ConfigProviders.Proxy;
using Authnomaly.Repositories.Interfaces;
using Yarp.ReverseProxy.Configuration;

public class RegisteredClientApplicationsConfigProvider : IProxyConfigProvider
{
    // the only live config instance; YARP reads it through GetConfig()
    private volatile RegisteredClientApplicationsProxyConfig _config;
    // singleton: the scoped repositories are taken from a fresh scope on every load, never kept in fields
    private readonly IServiceScopeFactory _scopeFactory;

    public RegisteredClientApplicationsConfigProvider(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        _config = LoadConfig();
    }
    public IProxyConfig GetConfig() => _config;

    private RegisteredClientApplicationsProxyConfig LoadConfig()
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IReverseProxyRepository>();
        var routes = repository.GetRoutes();
        var clusters = repository.GetClusters();
        return new RegisteredClientApplicationsProxyConfig(_scopeFactory);
    }

    public void Reload()
    {
        var previous = _config;
        _config = LoadConfig();
        // cancel the OLD config's change token: YARP then calls GetConfig() again and gets the new one
        previous.SignalChange();
    }
}