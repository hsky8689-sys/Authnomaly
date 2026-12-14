using Authnomaly.Domain;
using Authnomaly.Repositories.DatabaseRepositories;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Services;

public class RatelimitService
{
    private IRateLimitKeysRepo _repo;
    public RatelimitService(IRateLimitKeysRepo repo)
    {
        _repo = repo;
    }

    public IList<EndpointLimitData> Get()
    {
        throw new NotImplementedException();
    }
}