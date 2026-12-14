using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomHttpRequestConfigsRepository : IUserCustomHttpRequestConfigsRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomHttpRequestConfigsRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<ClusterCustomHttpRequestConfig> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(ClusterCustomHttpRequestConfig entity)
    {
        throw new NotImplementedException();
    }
}