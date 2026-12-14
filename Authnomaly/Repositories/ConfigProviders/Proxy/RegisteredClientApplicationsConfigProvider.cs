using Authnomaly.Repositories.Interfaces;
using Yarp.ReverseProxy.Configuration;

public class RegisteredClientApplicationsConfigProvider : IProxyConfigProvider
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
        return new DatabaseProxyConfig(routes, clusters);
    }

    public void Reload()
    {
        _config = LoadConfig();
        //_config.SignalChange();
    }
}