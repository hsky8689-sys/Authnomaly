using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomCorsPoliciesRepository : IUsersCustomCorsPoliciesRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomCorsPoliciesRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<CustomCorsPolicy> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(CustomCorsPolicy entity)
    {
        throw new NotImplementedException();
    }
}