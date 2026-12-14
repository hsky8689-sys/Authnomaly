using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomTimeoutPoliciesRepository : IUsersCustomTimeoutPoliciesRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomTimeoutPoliciesRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<CustomTimeoutPolicy> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(CustomTimeoutPolicy entity)
    {
        throw new NotImplementedException();
    }
}