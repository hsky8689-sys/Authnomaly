using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Services;

public sealed class ClientApplicationsService
{
    private IRegisteredClientApplicationsRepository _clientApplicationsRepository;
    private IRoutesRepo _routesRepo;
    private IClustersRepo _clustersRepo;
    private IUserCustomHttpClientConfigsRepo _clientConfigsRepo;
    private IUserActiveHealthChecksRepo _activeHealthChecksRepo;
    private IUserPassiveHealthChecksRepo _passiveHealthChecksRepo;
    private IUserCustomSessionAffinityConfigsRepo _sessionAffinityConfigsRepo;
    private IUserCustomHttpRequestConfigsRepo _requestConfigsRepo;
    private IUsersCustomCorsPoliciesRepo _corsPoliciesRepo;
    private IUsersCustomTimeoutPoliciesRepo _timeoutPoliciesRepo;
    public ClientApplicationsService(IRegisteredClientApplicationsRepository clientApplicationsRepository, IRoutesRepo routesRepo, IClustersRepo clustersRepo, IUserCustomHttpClientConfigsRepo clientConfigsRepo, IUserActiveHealthChecksRepo activeHealthChecksRepo, IUserPassiveHealthChecksRepo passiveHealthChecksRepo, IUserCustomSessionAffinityConfigsRepo sessionAffinityConfigsRepo, IUserCustomHttpRequestConfigsRepo requestConfigsRepo, IUsersCustomCorsPoliciesRepo corsPoliciesRepo, IUsersCustomTimeoutPoliciesRepo timeoutPoliciesRepo)
    {
        _clientApplicationsRepository = clientApplicationsRepository;
        _routesRepo = routesRepo;
        _clustersRepo = clustersRepo;
        _clientConfigsRepo = clientConfigsRepo;
        _activeHealthChecksRepo = activeHealthChecksRepo;
        _passiveHealthChecksRepo = passiveHealthChecksRepo;
        _sessionAffinityConfigsRepo = sessionAffinityConfigsRepo;
        _requestConfigsRepo = requestConfigsRepo;
        _corsPoliciesRepo = corsPoliciesRepo;
        _timeoutPoliciesRepo = timeoutPoliciesRepo;
    }
}