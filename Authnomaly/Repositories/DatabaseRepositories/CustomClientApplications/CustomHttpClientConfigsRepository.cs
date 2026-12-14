using Authnomaly.Domain;
using Authnomaly.Repositories.Interfaces;

namespace Authnomaly.Repositories.DatabaseRepositories;

public class CustomHttpClientConfigsRepository : IUserCustomHttpClientConfigsRepo
{
    private readonly AuthnomalyDatabaseContext _context;

    public CustomHttpClientConfigsRepository(AuthnomalyDatabaseContext context)
    {
        _context = context;
    }

    public Task<ClusterCustomHttpClientConfig> FindById(string id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Delete(string id)
    {
        throw new NotImplementedException();
    }

    public Task<string> Add(ClusterCustomHttpClientConfig entity)
    {
        throw new NotImplementedException();
    }
}